# Site highlighting

The source of `docs/assets/js/shiki-csharp.js`, which colours the C# blocks on qowaiv.org with
VS Code's C# grammar and its Dark+ and Light+ colours ([Shiki](https://shiki.style)).

Jekyll first colours the blocks with Rouge; `site.css` gives Rouge's classes VS Code's colours, so
the page reads well before the script runs. `site.js` then loads `shiki-csharp.js`, an ES module,
on pages with C#. It re-colours each block with both themes' colours as CSS variables, so switching
themes needs no second pass. The text itself stays the same, so the copy buttons still work.

## Rebuilding the bundle

The bundle is committed, so the site needs no build step. Rebuild it only after changing
`site-shiki.mjs` or updating Shiki:

```
cd tools/site-highlighting
npm ci
npm run bundle
```

This writes `docs/assets/js/shiki-csharp.js`. After updating Shiki, also update the version in the
banner in `package.json`.
