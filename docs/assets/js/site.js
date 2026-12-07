/*
 * qowaiv.org's scripts, without libraries. The starting theme is set in _includes/head.html, before
 * the first paint.
 */
(function () {
  'use strict';

  var root = document.documentElement;
  var body = document.body;
  var scriptUrl = document.currentScript ? document.currentScript.src : '';

  function $(selector, scope) { return (scope || document).querySelector(selector); }
  function $$(selector, scope) { return Array.prototype.slice.call((scope || document).querySelectorAll(selector)); }

  function escapeHtml(text) {
    return String(text).replace(/[&<>"']/g, function (c) {
      return { '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c];
    });
  }

  function escapeRegExp(text) { return text.replace(/[.*+?^${}()|[\]\\]/g, '\\$&'); }

  /* ---------- theme ---------- */
  function storedTheme() {
    try { return localStorage.getItem('qowaiv-theme'); } catch (e) { return null; }
  }

  $$('.theme-btn').forEach(function (button) {
    button.addEventListener('click', function () {
      var next = root.dataset.theme === 'light' ? 'dark' : 'light';
      root.dataset.theme = next;
      try { localStorage.setItem('qowaiv-theme', next); } catch (e) { }
    });
  });

  // Follow the system's setting while it changes, until the visitor picks a theme themselves.
  if (window.matchMedia) {
    var light = window.matchMedia('(prefers-color-scheme: light)');
    var follow = function () {
      var choice = storedTheme();
      if (choice !== 'light' && choice !== 'dark') {
        root.dataset.theme = light.matches ? 'light' : 'dark';
      }
    };
    if (light.addEventListener) { light.addEventListener('change', follow); } else if (light.addListener) { light.addListener(follow); }
  }

  /* ---------- navigation drawer (small screens) ---------- */
  var menuButton = $('.menu-btn');
  var scrim = $('.scrim');
  var sidebar = $('#sidebar');

  function setDrawer(open) {
    if (!menuButton) { return; }
    body.classList.toggle('nav-open', open);
    menuButton.setAttribute('aria-expanded', open ? 'true' : 'false');
    menuButton.setAttribute('aria-label', open ? 'Close navigation' : 'Open navigation');
    if (scrim) { scrim.hidden = !open; }
    if (open && sidebar) {
      var current = $('a.current', sidebar);
      if (current) { current.scrollIntoView({ block: 'center' }); }
    }
  }

  if (menuButton) {
    menuButton.addEventListener('click', function () { setDrawer(!body.classList.contains('nav-open')); });
  }
  if (scrim) { scrim.addEventListener('click', function () { setDrawer(false); }); }

  // Keep the current page in view in the (scrolling) tree.
  if (sidebar) {
    var currentLink = $('a.current', sidebar);
    if (currentLink && window.matchMedia('(min-width: 801px)').matches) {
      var linkTop = currentLink.offsetTop;
      if (linkTop > sidebar.clientHeight - 80) { sidebar.scrollTop = linkTop - sidebar.clientHeight / 2; }
    }
  }

  /* ---------- navigation filter ---------- */
  var navFilter = $('.nav-filter');
  if (navFilter && sidebar) {
    var groups = $$('details', sidebar);
    var wasOpen = groups.map(function (d) { return d.open; });
    var noMatch = document.createElement('div');
    noMatch.className = 'no-match';
    noMatch.textContent = 'No page matches.';
    noMatch.hidden = true;
    sidebar.appendChild(noMatch);

    navFilter.addEventListener('input', function () {
      var query = navFilter.value.trim().toLowerCase();
      var any = false;
      groups.forEach(function (details, i) {
        var items = $$('li', details);
        if (!query) {
          items.forEach(function (li) { li.hidden = false; });
          details.hidden = false;
          details.open = wasOpen[i];
          return;
        }
        var groupMatches = details.querySelector('summary').textContent.toLowerCase().indexOf(query) >= 0;
        var count = 0;
        items.forEach(function (li) {
          if (li.classList.contains('nav-section')) { li.hidden = true; return; }
          // A rule's link shows "QW0017 Arithmetic…"; its title has the whole "QW0017: Arithmetic on non-nullables"
          var link = li.querySelector('a');
          var text = li.textContent + (link && link.title ? ' ' + link.title : '');
          var match = groupMatches || text.toLowerCase().indexOf(query) >= 0;
          li.hidden = !match;
          if (match) { count++; }
        });
        details.hidden = count === 0;
        details.open = count > 0;
        if (count > 0) { any = true; }
      });
      noMatch.hidden = !query || any;
    });

    navFilter.addEventListener('keydown', function (e) {
      if (e.key === 'Enter') {
        var first = $$('li:not([hidden]) a', sidebar).filter(function (a) { return !a.closest('details').hidden; })[0];
        if (first) { window.location.href = first.href; }
      } else if (e.key === 'Escape') {
        navFilter.value = '';
        navFilter.dispatchEvent(new Event('input'));
      }
    });
  }

  /* ---------- headings: anchor links and "On this page" ---------- */
  var article = $('article.markdown');
  var tocList = $('.toc-list');

  if (article) {
    $$('h2[id], h3[id]', article).forEach(function (heading) {
      var anchor = document.createElement('a');
      anchor.className = 'anchor';
      anchor.href = '#' + heading.id;
      anchor.setAttribute('aria-label', 'Link to this section');
      anchor.textContent = '#';
      heading.appendChild(anchor);
    });
  }

  if (article && tocList && body.classList.contains('has-toc')) {
    var headings = $$('h2[id]', article);
    var tocLinks = headings.map(function (heading) {
      var li = document.createElement('li');
      var a = document.createElement('a');
      a.href = '#' + heading.id;
      // The heading's own text, without the anchor's "#".
      a.textContent = Array.prototype.map.call(heading.childNodes, function (node) {
        return node.nodeType === 1 && node.classList.contains('anchor') ? '' : node.textContent;
      }).join('').trim();
      li.appendChild(a);
      tocList.appendChild(li);
      return a;
    });

    if ('IntersectionObserver' in window && headings.length) {
      var visible = {};
      var mark = function () {
        var current = null;
        for (var i = 0; i < headings.length; i++) {
          if (visible[headings[i].id]) { current = i; break; }
        }
        if (current === null) {
          // Between two headings: the last one above the top of the screen.
          for (var j = headings.length - 1; j >= 0; j--) {
            if (headings[j].getBoundingClientRect().top < 120) { current = j; break; }
          }
        }
        tocLinks.forEach(function (a, k) { a.classList.toggle('current', k === current); });
      };
      var observer = new IntersectionObserver(function (entries) {
        entries.forEach(function (entry) { visible[entry.target.id] = entry.isIntersecting; });
        mark();
      }, { rootMargin: '-70px 0px -55% 0px' });
      headings.forEach(function (h) { observer.observe(h); });
    }
  }

  /* ---------- copy buttons ---------- */
  $$('.markdown div.highlighter-rouge, .markdown figure.highlight, .markdown > pre, .hero-code figure.highlight').forEach(function (block) {
    var pre = block.tagName === 'PRE' ? block : $('pre', block);
    if (!pre) { return; }
    var button = document.createElement('button');
    button.type = 'button';
    button.className = 'copy-btn';
    button.textContent = 'Copy';
    button.addEventListener('click', function () {
      var text = pre.innerText.replace(/\n$/, '');
      var done = function () {
        button.textContent = 'Copied';
        setTimeout(function () { button.textContent = 'Copy'; }, 1500);
      };
      if (navigator.clipboard && navigator.clipboard.writeText) {
        navigator.clipboard.writeText(text).then(done, function () { button.textContent = 'Press Ctrl+C'; });
      } else {
        var range = document.createRange();
        range.selectNodeContents(pre);
        var selection = window.getSelection();
        selection.removeAllRanges();
        selection.addRange(range);
        button.textContent = 'Press Ctrl+C';
      }
    });
    block.appendChild(button);
  });

  /* ---------- C# highlighting: VS Code's grammar and colours ---------- */
  // Rouge's colours show first (site.css gives its classes VS Code's colours). shiki-csharp.js, 68 KB
  // gzipped, then re-colours the C# blocks with VS Code's own grammar. It sits next to this file, and
  // takes this file's ?v= so a new build isn't served from the cache. It is an ES module; its source
  // is in tools/site-highlighting.
  if (scriptUrl && $('div.language-csharp, code.language-csharp')) {
    var shiki = document.createElement('script');
    shiki.type = 'module';
    shiki.src = scriptUrl.replace(/site\.js(?=\?|$)/, 'shiki-csharp.js');
    document.head.appendChild(shiki);
  }

  /* ---------- tables ---------- */
  $$('.markdown table').forEach(function (table, index) {
    var wrap = document.createElement('div');
    wrap.className = 'table-wrap';
    table.parentNode.insertBefore(wrap, table);
    wrap.appendChild(table);

    var rows = $$('tbody tr', table);
    if (rows.length < 15) { return; }
    wrap.classList.add('tall');

    var tools = document.createElement('div');
    tools.className = 'table-tools';
    var input = document.createElement('input');
    input.type = 'search';
    input.placeholder = 'Filter rows';
    input.setAttribute('aria-label', 'Filter the table');
    input.id = 'table-filter-' + index;
    var count = document.createElement('span');
    count.className = 'count';
    count.setAttribute('aria-live', 'polite');
    count.textContent = rows.length + ' rows';
    tools.appendChild(input);
    tools.appendChild(count);
    wrap.parentNode.insertBefore(tools, wrap);

    // Lower case, without accents: "curacao" finds Curaçao, "cote" Côte d'Ivoire.
    var fold = function (text) {
      text = text.toLowerCase();
      return text.normalize ? text.normalize('NFD').replace(/[̀-ͯ]/g, '') : text;
    };
    var texts = rows.map(function (tr) { return fold(tr.textContent); });
    input.addEventListener('input', function () {
      var terms = fold(input.value).split(/\s+/).filter(Boolean);
      var shown = 0;
      rows.forEach(function (tr, i) {
        var match = terms.every(function (t) { return texts[i].indexOf(t) >= 0; });
        tr.hidden = !match;
        if (match) { shown++; }
      });
      count.textContent = terms.length ? shown + ' of ' + rows.length + ' rows' : rows.length + ' rows';
    });
  });

  /* ---------- package versions and downloads (home page), from NuGet ---------- */
  // Read live, so a release needs no change to the docs. NuGet's search service allows calls from any
  // site; one query returns every Qowaiv package. If it fails, the cells stay empty.
  var packageRows = $$('tr[data-package]');
  if (packageRows.length && window.fetch) {
    fetch('https://api.nuget.org/v3/index.json')
      .then(function (response) { return response.json(); })
      .then(function (index) {
        var service = index.resources.filter(function (r) { return /^SearchQueryService/.test(r['@type']); })[0];
        return fetch(service['@id'] + '?q=owner:Qowaiv&take=100&semVerLevel=2.0.0');
      })
      .then(function (response) { return response.json(); })
      .then(function (result) {
        var byId = {};
        result.data.forEach(function (p) { byId[p.id.toLowerCase()] = p; });
        var compact = window.Intl ? new Intl.NumberFormat('en', { notation: 'compact' }) : null;
        packageRows.forEach(function (tr) {
          var p = byId[tr.dataset.package.toLowerCase()];
          if (!p) { return; }
          $('.version', tr).textContent = p.version;
          var downloads = $('.downloads', tr);
          downloads.textContent = compact ? compact.format(p.totalDownloads) : String(p.totalDownloads);
          downloads.title = p.totalDownloads.toLocaleString('en') + ' downloads';
        });
      })
      .catch(function () { });
  }

  /* ---------- search ---------- */
  var searchBox = $('.search');
  var searchInput = $('#search-input');
  var results = $('#search-results');
  var searchButton = $('.search-btn');
  var index = null;
  var loading = null;
  var selected = -1;

  function loadIndex() {
    if (index) { return Promise.resolve(index); }
    if (!loading) {
      loading = fetch(searchInput.dataset.index)
        .then(function (response) { return response.json(); })
        .then(function (data) {
          index = data.map(function (entry) {
            entry.titleLower = (entry.title || '').toLowerCase();
            entry.navLower = (entry.nav || '').toLowerCase();
            entry.textLower = (entry.text || '').toLowerCase();
            return entry;
          });
          return index;
        })
        .catch(function () { loading = null; return []; });
    }
    return loading;
  }

  // A page with only some of the words still shows (the index holds only the start of each page's
  // text). A word in the title counts three times a word in the text.
  function score(entry, terms, phrase) {
    var total = 0;
    for (var i = 0; i < terms.length; i++) {
      var t = terms[i];
      if (entry.titleLower.indexOf(t) >= 0 || entry.navLower.indexOf(t) >= 0) { total += 30; }
      else if (entry.textLower.indexOf(t) >= 0) { total += 10; }
    }
    if (!total) { return 0; }
    if (entry.navLower === phrase || entry.titleLower === phrase) { total += 50; }
    else if (entry.navLower.indexOf(phrase) === 0 || entry.titleLower.indexOf(phrase) === 0) { total += 20; }
    return total;
  }

  function snippet(entry, terms) {
    var text = entry.text || '';
    var at = -1;
    for (var i = 0; i < terms.length && at < 0; i++) { at = entry.textLower.indexOf(terms[i]); }
    var start = Math.max(0, at - 50);
    var piece = (start > 0 ? '…' : '') + text.substr(start, 160) + (start + 160 < text.length ? '…' : '');
    return highlight(piece, terms);
  }

  function highlight(text, terms) {
    var html = escapeHtml(text);
    if (!terms.length) { return html; }
    var pattern = new RegExp('(' + terms.map(function (t) { return escapeRegExp(escapeHtml(t)); }).join('|') + ')', 'gi');
    return html.replace(pattern, '<mark>$1</mark>');
  }

  function select(i) {
    var items = $$('li[role="option"]', results);
    if (!items.length) { selected = -1; return; }
    selected = (i + items.length) % items.length;
    items.forEach(function (li, k) { li.setAttribute('aria-selected', k === selected ? 'true' : 'false'); });
    items[selected].scrollIntoView({ block: 'nearest' });
    searchInput.setAttribute('aria-activedescendant', items[selected].id);
  }

  function closeResults() {
    results.hidden = true;
    selected = -1;
    searchInput.setAttribute('aria-expanded', 'false');
    searchInput.removeAttribute('aria-activedescendant');
  }

  function render() {
    var query = searchInput.value.trim().toLowerCase();
    if (!query) { closeResults(); results.innerHTML = ''; return; }
    loadIndex().then(function (entries) {
      if (searchInput.value.trim().toLowerCase() !== query) { return; }
      var terms = query.split(/\s+/).filter(Boolean);
      var hits = entries
        .map(function (entry) { return { entry: entry, score: score(entry, terms, query) }; })
        .filter(function (hit) { return hit.score > 0; })
        .sort(function (a, b) { return b.score - a.score || a.entry.title.localeCompare(b.entry.title); })
        .slice(0, 12);
      if (!hits.length) {
        results.innerHTML = '<li class="r-none">Nothing found for “' + escapeHtml(searchInput.value.trim()) + '”.</li>';
      } else {
        results.innerHTML = hits.map(function (hit, i) {
          var e = hit.entry;
          var title = e.nav && e.nav.toLowerCase() !== e.titleLower ? e.nav : e.title;
          return '<li role="option" id="search-hit-' + i + '" aria-selected="false"><a href="' + escapeHtml(e.url) + '">' +
            '<span class="r-title">' + highlight(title, terms) + '</span>' +
            (e.group ? '<span class="r-group">' + escapeHtml(e.group) + '</span>' : '') +
            '<span class="r-text">' + snippet(e, terms) + '</span></a></li>';
        }).join('');
      }
      results.hidden = false;
      searchInput.setAttribute('aria-expanded', 'true');
      selected = -1;
      if (hits.length) { select(0); }
    });
  }

  if (searchInput && results) {
    searchInput.addEventListener('focus', function () { loadIndex(); if (searchInput.value.trim()) { render(); } });
    searchInput.addEventListener('input', render);
    searchInput.addEventListener('keydown', function (e) {
      if (e.key === 'ArrowDown') { e.preventDefault(); select(selected + 1); }
      else if (e.key === 'ArrowUp') { e.preventDefault(); select(selected - 1); }
      else if (e.key === 'Enter') {
        var link = selected >= 0 ? $('#search-hit-' + selected + ' a', results) : null;
        if (link) { e.preventDefault(); window.location.href = link.href; }
      } else if (e.key === 'Escape') {
        if (!results.hidden) { closeResults(); }
        else { searchInput.value = ''; searchInput.blur(); if (searchBox) { searchBox.classList.remove('open'); } }
      }
    });
    document.addEventListener('click', function (e) {
      if (searchBox && !searchBox.contains(e.target) && e.target !== searchButton && !(searchButton && searchButton.contains(e.target))) {
        closeResults();
        searchBox.classList.remove('open');
      }
    });
  }

  if (searchButton && searchBox && searchInput) {
    searchButton.addEventListener('click', function () {
      var open = !searchBox.classList.contains('open');
      searchBox.classList.toggle('open', open);
      if (open) { setDrawer(false); searchInput.focus(); } else { closeResults(); }
    });
  }

  document.addEventListener('keydown', function (e) {
    var typing = /^(INPUT|TEXTAREA|SELECT)$/.test(e.target.tagName) || e.target.isContentEditable;
    if (searchInput && ((e.key === 'k' && (e.ctrlKey || e.metaKey)) || (e.key === '/' && !typing))) {
      e.preventDefault();
      if (searchBox && getComputedStyle(searchBox).display === 'none') { searchBox.classList.add('open'); }
      searchInput.focus();
      searchInput.select();
    } else if (e.key === 'Escape' && body.classList.contains('nav-open')) {
      setDrawer(false);
      if (menuButton) { menuButton.focus(); }
    }
  });
})();
