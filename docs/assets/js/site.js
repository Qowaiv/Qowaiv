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
  // Every table gets a wrapper, so a wide one scrolls on its own. A table with data-flags (a kramdown
  // attribute line under it, such as {: data-flags="ISO2"}) gets a column of flags, from the first
  // two letters of the column it names; data-flags-unless names a column that, when filled in, means
  // no flag (a country that no longer exists). A table of 15 rows or more also gets "Filter rows", a
  // filter per column and headings that sort.

  function each(list, fn) { Array.prototype.forEach.call(list, fn); }
  function cellTexts(tr) { return Array.prototype.map.call(tr.cells, function (cell) { return cell.textContent.trim(); }); }
  // Lower case, without accents: "curacao" finds Curaçao, "cote" Côte d'Ivoire.
  function fold(text) {
    text = text.toLowerCase();
    return text.normalize ? text.normalize('NFD').replace(/[̀-ͯ]/g, '') : text;
  }
  function isEmpty(text) { return text === '' || text === '-'; }
  // Numbers as numbers; other text with its digits as numbers ("QW9" before "QW10")
  var collator = window.Intl ? new Intl.Collator('en', { numeric: true, sensitivity: 'base' }) : null;
  function compare(a, b) {
    var x = Number(a);
    var y = Number(b);
    if (!isNaN(x) && !isNaN(y)) { return x - y; }
    if (collator) { return collator.compare(a, b); }
    if (a === b) { return 0; }
    return a < b ? -1 : 1;
  }
  // "NL" (or "NL20 INGB ...") as a flag: two regional indicator symbols. They show in the Twemoji
  // Country Flags font (site.css), as Windows has no flags of its own.
  function flag(code) {
    code = code.slice(0, 2).toUpperCase();
    if (!/^[A-Z]{2}$/.test(code) || !String.fromCodePoint) { return ''; }
    return String.fromCodePoint(0x1F1E6 + code.charCodeAt(0) - 65, 0x1F1E6 + code.charCodeAt(1) - 65);
  }

  function addFlags(table, head, rows, wrap) {
    var names = cellTexts(head);
    var from = names.indexOf(table.getAttribute('data-flags'));
    if (from < 0) { return; }
    var unless = names.indexOf(table.getAttribute('data-flags-unless'));
    var th = document.createElement('th');
    th.className = 'flag';
    th.innerHTML = '<span class="sr-only">Flag</span>';
    head.insertBefore(th, head.firstChild);
    rows.forEach(function (tr) {
      var td = document.createElement('td');
      td.className = 'flag';
      var gone = unless >= 0 && !isEmpty(tr.cells[unless].textContent.trim());
      // aria-hidden: a screen reader would read "flag: Netherlands" next to the name
      if (!gone) { td.innerHTML = '<span aria-hidden="true">' + flag(tr.cells[from].textContent.trim()) + '</span>'; }
      tr.insertBefore(td, tr.firstChild);
    });
    // The flags' license (CC BY 4.0) asks for credit, and for saying they were changed (a subset)
    var note = document.createElement('p');
    note.className = 'table-note';
    note.innerHTML = 'Flags: <a href="https://twitter.github.io/twemoji/">Twemoji</a>, ' +
      '<a href="https://creativecommons.org/licenses/by/4.0/">CC BY 4.0</a>, in a font with only the flags.';
    wrap.parentNode.insertBefore(note, wrap.nextSibling);
  }

  // A column of short single words (codes, numbers, dates) stays on one line
  function keepShortColumnsTogether(head, rows) {
    each(head.cells, function (th, c) {
      var short = rows.length > 0 && rows.every(function (tr) {
        var text = tr.cells[c] ? tr.cells[c].textContent.trim() : '';
        return text.length <= 12 && !/\s/.test(text);
      });
      if (short) { rows.forEach(function (tr) { tr.cells[c].classList.add('nowrap'); }); }
    });
  }

  function addTools(table, head, rows, wrap, index) {
    var data = rows.map(function (tr, i) {
      var values = cellTexts(tr);
      return { tr: tr, index: i, values: values, folded: values.map(fold), all: fold(tr.textContent) };
    });

    // "Filter rows", the count and "Clear filters"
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
    var clear = document.createElement('button');
    clear.type = 'button';
    clear.className = 'clear';
    clear.textContent = 'Clear filters';
    clear.hidden = true;
    tools.appendChild(input);
    tools.appendChild(count);
    tools.appendChild(clear);
    wrap.parentNode.insertBefore(tools, wrap);

    // A filter per column, in a row under the headings: a list for 8 values or fewer, else a text box
    var filters = [];
    var filterRow = document.createElement('tr');
    filterRow.className = 'col-filters';
    each(head.cells, function (th, c) {
      var cell = document.createElement('th');
      filterRow.appendChild(cell);
      if (th.classList.contains('flag')) { return; }
      var choices = [];
      data.forEach(function (d) {
        var value = isEmpty(d.values[c]) ? '' : d.values[c];
        if (choices.indexOf(value) < 0) { choices.push(value); }
      });
      var control;
      if (choices.length <= 8) {
        choices.sort(function (a, b) { return (a === '') - (b === '') || compare(a, b); });
        control = document.createElement('select');
        control.add(new Option('All', ''));
        choices.forEach(function (value, i) { control.add(new Option(value === '' ? '(empty)' : value, String(i))); });
      } else {
        control = document.createElement('input');
        control.type = 'search';
        control.placeholder = 'Filter';
        choices = null;
      }
      control.setAttribute('aria-label', 'Filter ' + th.textContent.trim());
      control.addEventListener(choices ? 'change' : 'input', apply);
      cell.appendChild(control);
      filters.push({ col: c, control: control, choices: choices });
    });
    table.tHead.appendChild(filterRow);

    function apply() {
      var terms = fold(input.value).split(/\s+/).filter(Boolean);
      var active = filters.map(function (f) {
        if (f.choices) { return f.control.value === '' ? null : { col: f.col, exact: f.choices[Number(f.control.value)] }; }
        var text = fold(f.control.value.trim());
        return text ? { col: f.col, text: text } : null;
      }).filter(Boolean);
      var shown = 0;
      data.forEach(function (d) {
        var match = terms.every(function (t) { return d.all.indexOf(t) >= 0; }) &&
          active.every(function (f) {
            if (f.text) { return d.folded[f.col].indexOf(f.text) >= 0; }
            return f.exact === '' ? isEmpty(d.values[f.col]) : d.values[f.col] === f.exact;
          });
        d.tr.hidden = !match;
        if (match) { shown++; }
      });
      var filtering = terms.length > 0 || active.length > 0;
      count.textContent = filtering ? shown + ' of ' + data.length + ' rows' : data.length + ' rows';
      clear.hidden = !filtering;
    }
    input.addEventListener('input', apply);
    clear.addEventListener('click', function () {
      input.value = '';
      filters.forEach(function (f) { f.control.value = ''; });
      apply();
      input.focus();
    });

    // Headings that sort: up, down, back to the page's order. Empty cells always go last.
    var tbody = table.tBodies[0];
    var sorted = { col: -1, dir: 0 };
    var nextDirection = { '1': -1, '-1': 0, '0': 1 };
    each(head.cells, function (th, c) {
      if (th.classList.contains('flag')) { return; }
      var button = document.createElement('button');
      button.type = 'button';
      button.className = 'sort';
      while (th.firstChild) { button.appendChild(th.firstChild); }
      th.appendChild(button);
      button.addEventListener('click', function () {
        var dir = sorted.col === c ? nextDirection[sorted.dir] : 1;
        sorted = { col: c, dir: dir };
        each(head.cells, function (other) { other.removeAttribute('aria-sort'); });
        if (dir) { th.setAttribute('aria-sort', dir === 1 ? 'ascending' : 'descending'); }
        var order = data.slice();
        if (dir) {
          order.sort(function (a, b) {
            var x = a.values[c];
            var y = b.values[c];
            if (isEmpty(x) || isEmpty(y)) { return (isEmpty(x) - isEmpty(y)) || a.index - b.index; }
            return compare(x, y) * dir || a.index - b.index;
          });
        }
        order.forEach(function (d) { tbody.appendChild(d.tr); });
      });
    });

    // The filter row sticks under the headings
    function stick() {
      var height = head.getBoundingClientRect().height;
      each(filterRow.cells, function (cell) { cell.style.top = height + 'px'; });
    }
    stick();
    window.addEventListener('resize', stick);
    if (document.fonts) { document.fonts.ready.then(stick); }
  }

  $$('.markdown table').forEach(function (table, index) {
    var wrap = document.createElement('div');
    wrap.className = 'table-wrap';
    table.parentNode.insertBefore(wrap, table);
    wrap.appendChild(table);

    var head = table.tHead && table.tHead.rows[0];
    if (!head) { return; }
    var rows = $$('tbody tr', table);
    addFlags(table, head, rows, wrap);
    keepShortColumnsTogether(head, rows);
    if (rows.length < 15) { return; }
    wrap.classList.add('tall');
    addTools(table, head, rows, wrap, index);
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
