// The Monads docs site on the MrBogomips site harness. The URL, base path, languages, mark and inks
// come from the site's entry ("monads") in the governed-site registry of @mrbogomips/seo; the site
// adds its title, sidebar and edit link.
import { defineSiteConfig } from '@mrbogomips/theme';

export default defineSiteConfig('monads', {
  valueProposition: {
    en: 'Maybe and Result monads for C#',
    it: 'Le monadi Maybe e Result per C#',
  },
  starlight: {
    title: 'Monads',
    customCss: ['./src/styles/tables.css'],
    social: [{ icon: 'github', label: 'GitHub', href: 'https://github.com/bogoware/Monads' }],
    editLink: {
      baseUrl: 'https://github.com/bogoware/Monads/edit/rel/prod/website/',
    },
    sidebar: [
      { label: 'Introduction', translations: { it: 'Introduzione' }, slug: '' },
      { label: 'Changelog', translations: { it: 'Changelog (in inglese)' }, slug: 'changelog' },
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
    ],
  },
});
