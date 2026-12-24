// The Monads docs site on the MrBogomips site harness. The URL, base path, languages, mark and inks
// come from the site's entry ("monads") in the governed-site registry of @mrbogomips/seo; the site
// adds its title, sidebar and edit link.
import { defineSiteConfig } from '@mrbogomips/theme';

export default defineSiteConfig('monads', {
  zoomImages: true,
  valueProposition: {
    en: 'Maybe and Result monads for C#',
    it: 'Le monadi Maybe e Result per C#',
  },
  navigation: {
    en: [{ label: 'API reference', path: 'api/' }, { label: 'Changelog', path: 'changelog/' }],
    it: [{ label: 'Riferimento API', path: 'api/' }, { label: 'Changelog', path: 'changelog/' }],
  },
  starlight: {
    title: 'Monads',
    sidebar: [
      { label: 'Introduction', translations: { it: 'Introduzione' }, slug: '' },
      {
        label: 'Getting Started',
        translations: { it: 'Per iniziare' },
        items: [{ autogenerate: { directory: 'getting-started' } }],
      },
      {
        label: 'Concepts',
        translations: { it: 'Concetti (in inglese)' },
        items: [{ autogenerate: { directory: 'concepts' } }],
      },
      {
        label: 'Guides',
        translations: { it: 'Guide (in inglese)' },
        items: [{ autogenerate: { directory: 'guides' } }],
      },
      {
        label: 'API Reference',
        translations: { it: 'Riferimento API (in inglese)' },
        items: [{ autogenerate: { directory: 'api' } }],
      },
      { label: 'Changelog', translations: { it: 'Changelog (in inglese)' }, slug: 'changelog' },
    ],
  },
});
