// site-shiki.mjs: the source of docs/assets/js/shiki-csharp.js.
// Bundle: npm run bundle (esbuild, see package.json). The bundle is an ES module; site.js loads it, as
// a module, on pages with C#.
// It re-colours every C# block with VS Code's C# grammar and its Dark+ / Light+ colours. Each token
// gets both colours as CSS variables (--shiki-dark, --shiki-light); site.css picks one per theme, so
// switching themes needs no second pass. The text stays exactly the same, so copy buttons still work.
import { createHighlighterCore } from 'shiki/core';
import { createJavaScriptRegexEngine } from 'shiki/engine/javascript';
import csharp from 'shiki/langs/csharp.mjs';
import darkPlus from 'shiki/themes/dark-plus.mjs';
import lightPlus from 'shiki/themes/light-plus.mjs';

function colour(highlighter, code) {
  const text = code.textContent;
  const trailing = text.endsWith('\n');
  const lines = highlighter.codeToTokens(trailing ? text.slice(0, -1) : text, {
    lang: 'csharp', themes: { dark: 'dark-plus', light: 'light-plus' }, defaultColor: false,
  }).tokens;
  const fragment = document.createDocumentFragment();
  lines.forEach((line, i) => {
    if (i) { fragment.appendChild(document.createTextNode('\n')); }
    line.forEach(token => {
      const span = document.createElement('span');
      span.textContent = token.content;
      for (const [name, value] of Object.entries(token.htmlStyle || {})) { span.style.setProperty(name, value); }
      fragment.appendChild(span);
    });
  });
  if (trailing) { fragment.appendChild(document.createTextNode('\n')); }
  code.textContent = '';
  code.appendChild(fragment);
}

const blocks = document.querySelectorAll('div.language-csharp pre code, code.language-csharp');
if (blocks.length) {
  const highlighter = await createHighlighterCore({
    themes: [darkPlus, lightPlus], langs: [csharp], engine: createJavaScriptRegexEngine(),
  });
  blocks.forEach(code => colour(highlighter, code));
}
