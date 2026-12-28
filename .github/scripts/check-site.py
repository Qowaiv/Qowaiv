"""Checks a build of qowaiv.org (docs/ built by Jekyll) against its navigation.

Usage: python3 -I .github/scripts/check-site.py <_site> <docs>

<_site> is the built site, <docs> the source folder: its _data/navigation.yml and _config.yml are
read. The Docs workflow (.github/workflows/docs.yaml) runs it on every pull request that changes
docs/. It fails on the first four, and only reports the last:
  - pages that were built but are not in the navigation tree (or its unlisted pages)
  - navigation entries that point to no built page
  - internal links (href="/...") in built pages that point to nothing
  - links to a page's Markdown (llms.txt, llms-full.txt, "View as Markdown") that point to nothing
  - pages whose <title> still contains Markdown (a heading with `code` or a link)
"""
import html
import os
import re
import sys
from urllib.parse import urlparse

INDEX = "index.html"

def nav_urls(path):
    """The url of every entry in the navigation file (header and tree), without fragments."""
    urls = []
    with open(path, encoding="utf-8") as f:
        for line in f:
            m = re.match(r"\s*(?:-\s*)?url:\s*(\S+)", line)
            if m and not m.group(1).startswith("http"):
                urls.append(m.group(1).split("#")[0])
    return urls


def top_level_list(path, key):
    """The items of a top-level YAML list of plain values (`key:` followed by `  - value` lines)."""
    items, inside = [], False
    with open(path, encoding="utf-8") as f:
        for line in f:
            if re.match(rf"{re.escape(key)}:\s*$", line):
                inside = True
            elif inside:
                m = re.match(r"\s+-\s*(\S+)", line)
                if m:
                    items.append(m.group(1))
                elif line.strip() and not line.lstrip().startswith("#"):
                    break
    return items


def site_host(config):
    """The host of the site's url in _config.yml (qowaiv.org)."""
    with open(config, encoding="utf-8") as f:
        for line in f:
            m = re.match(r"url:\s*(\S+)", line)
            if m:
                return urlparse(m.group(1).strip("\"'")).netloc
    return ""


def built_pages(site):
    """Every built HTML page (outside assets/), by its url."""
    pages = {}
    for dirpath, _, files in os.walk(site):
        for name in files:
            if not name.endswith(".html"):
                continue
            full = os.path.join(dirpath, name)
            rel = os.path.relpath(full, site).replace(os.sep, "/")
            if rel.startswith("assets/"):
                continue
            url = "/" + rel
            if url.endswith("/" + INDEX):
                url = url[: -len(INDEX)]
            pages[url] = full
    return pages


def exists(site, url):
    """Whether a site-relative url points to a built file."""
    url = html.unescape(url.split("#")[0].split("?")[0])
    if not url or url == "/":
        return True
    target = os.path.join(site, url.lstrip("/"))
    if url.endswith("/"):
        return os.path.isfile(os.path.join(target, INDEX))
    return os.path.isfile(target) or os.path.isfile(target + ".html") or os.path.isfile(os.path.join(target, INDEX))


def markdown_links(site, pages, host):
    """Links to a .md on the site itself, from llms.txt, llms-full.txt and every page."""
    links = {}
    for name in ("llms.txt", "llms-full.txt"):
        path = os.path.join(site, name)
        if not os.path.isfile(path):
            links.setdefault("/" + name, set()).add("(not built)")
            continue
        with open(path, encoding="utf-8") as f:
            text = f.read()
        found = re.findall(r"\]\((https?://[^)\s]+\.md)\)", text)
        found += re.findall(r"^(?:Source|The full table): (https?://\S+\.md)$", text, re.M)
        for url in found:
            links.setdefault(url, set()).add("/" + name)
    for url, path in pages.items():
        with open(path, encoding="utf-8") as f:
            for href in re.findall(r'href="(https?://[^"]+\.md)"', f.read()):
                links.setdefault(href, set()).add(url)
    # Links elsewhere, such as GitHub's copy of README.md, aren't in the build.
    return {u: w for u, w in links.items() if not u.startswith("http") or urlparse(u).netloc == host}


def report(title, items):
    print(f"\n{title} ({len(items)}):")
    for item in items:
        print("  " + item)


def where(sources):
    return ", ".join(sorted(sources)[:4]) + (" ..." if len(sources) > 4 else "")


def scan_pages(site, pages):
    """The dead internal links (with the pages that have them) and the titles with Markdown."""
    dead_links = {}
    bad_titles = []
    for url, path in pages.items():
        with open(path, encoding="utf-8") as f:
            text = f.read()
        for href in re.findall(r'href="(/[^"]*)"', text):
            if not href.startswith("//") and not exists(site, href):
                dead_links.setdefault(href, set()).add(url)
        m = re.search(r"<title>(.*?)</title>", text, re.S)
        # Backticks or brackets: a heading's Markdown that ended up in the title. (&lt;T&gt; is fine.)
        if m and re.search(r"[`\[\]]", m.group(1)):
            bad_titles.append(f"{url}: {m.group(1).strip()}")
    return dead_links, bad_titles


def dead_markdown(site, pages, docs):
    """The links to a page's Markdown that point to no file, with where they are."""
    links = markdown_links(site, pages, site_host(os.path.join(docs, "_config.yml")))
    return {
        url: sources
        for url, sources in links.items()
        if "(not built)" in sources or not os.path.isfile(os.path.join(site, urlparse(url).path.lstrip("/")))
    }


def main():
    if len(sys.argv) != 3:
        print(__doc__)
        return 2
    site, docs = sys.argv[1], sys.argv[2]
    nav = os.path.join(docs, "_data", "navigation.yml")
    pages = built_pages(site)
    tree = set(nav_urls(nav))
    skip = {"/", "/404.html"} | set(top_level_list(nav, "unlisted"))

    missing_from_nav = sorted(u for u in pages if u not in tree and u not in skip)
    dead_nav = sorted(u for u in tree if not exists(site, u))
    dead_links, bad_titles = scan_pages(site, pages)
    dead_md = dead_markdown(site, pages, docs)

    print(f"{len(pages)} pages built, {len(tree)} navigation entries")
    report("Built but not in the navigation", missing_from_nav)
    report("Navigation entries without a page", dead_nav)
    report("Dead internal links", [f"{h}  <- {where(w)}" for h, w in sorted(dead_links.items())])
    report("Markdown links without a file", [f"{u}  <- {where(w)}" for u, w in sorted(dead_md.items())])
    report("Titles with markup (not an error)", bad_titles)

    failed = missing_from_nav or dead_nav or dead_links or dead_md
    if failed and os.environ.get("GITHUB_ACTIONS"):
        print("::error title=Site check::The built site doesn't match its navigation, or has dead links; see the log.")
    return 1 if failed else 0


if __name__ == "__main__":
    sys.exit(main())
