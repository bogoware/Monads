#!/usr/bin/env node

/**
 * Prepares the API pages written by xmldoc2md (scripts/generate-api-docs.sh) for the site's build
 * checks. Run it after the generator; running it again on prepared pages changes nothing.
 *
 * For each page under website/src/content/docs/api/:
 * - front matter: a descriptive title (30 to 60 characters with the site name), the type name as the
 *   sidebar label and a description taken from the type's summary;
 * - links between API pages point to the pages' URLs: root-relative, with a trailing slash, and with
 *   the dots of the file name dropped as Starlight does (bogoware.monads.unit.md is served at
 *   /Monads/api/bogowaremonadsunit/); a link to a page that does not exist becomes plain text, and a line of
 *   the index that only had that link goes;
 * - the headings that come before the first section ("#### Type Parameters") become h2, so no
 *   heading level is skipped after the page title.
 */

const fs = require('fs');
const path = require('path');

const ROOT_DIR = path.join(__dirname, '..');
const API_DIR = path.join(ROOT_DIR, 'website', 'src', 'content', 'docs', 'api');
const BASE_PATH = '/Monads/';
const LIBRARY = 'Bogoware.Monads';
const DESCRIPTION_MIN = 70;
const DESCRIPTION_MAX = 160;

const INDEX_FRONT_MATTER = {
    title: `${LIBRARY} API reference`,
    description: `Reference of every public type of ${LIBRARY}: Result, Maybe, errors and their extension methods, generated from the XML documentation.`,
    sidebar: { label: 'API Reference', order: 1 },
};

function splitFrontMatter(text) {
    const m = /^---\n([\s\S]*?)\n---\n/.exec(text);
    if (!m) return { data: '', body: text };
    return { data: m[1], body: text.slice(m[0].length) };
}

function readTitle(data, fallback) {
    const m = /^title:\s*(.*)$/m.exec(data);
    if (!m) return fallback;
    const raw = m[1].trim();
    return raw.startsWith('"') ? JSON.parse(raw) : raw.replace(/^'(.*)'$/, '$1');
}

function decodeEntities(text) {
    return text.replace(/&lt;/g, '<').replace(/&gt;/g, '>').replace(/&amp;/g, '&');
}

/** The kind of type the page documents, from its C# declaration. */
function kindOf(body) {
    const declaration = /```csharp\n([^\n]*)/.exec(body);
    const m = declaration && /\b(class|struct|interface|enum|record|delegate)\b/.exec(declaration[1]);
    return m ? m[1] : 'type';
}

/** The type's summary: the text between the namespace line and the declaration, as plain text. */
function summaryOf(body) {
    const m = /Namespace: [^\n]*\n+([\s\S]*?)\n*```/.exec(body);
    if (!m) return '';
    const text = m[1]
        .replace(/\[([^\]]*)\]\([^)]*\)/g, '$1')
        .replace(/<br>/g, ' ')
        .replace(/[`*]/g, '')
        .replace(/\s+/g, ' ')
        .trim();
    return decodeEntities(text);
}

function clip(text, max) {
    if (text.length <= max) return text;
    const cut = text.slice(0, max - 1);
    return `${cut.slice(0, cut.lastIndexOf(' '))}…`;
}

function describe(name, kind, summary) {
    const lead = `API reference for the ${name} ${kind} of ${LIBRARY}`;
    const sentence = summary ? `${lead}: ${summary.replace(/\.?$/, '.')}` : `${lead}.`;
    const filled = sentence.length >= DESCRIPTION_MIN ? sentence : `${sentence} Members, signatures and parameters.`;
    return clip(filled, DESCRIPTION_MAX);
}

function yaml(obj, indent = '') {
    return Object.entries(obj)
        .map(([key, value]) =>
            typeof value === 'object'
                ? `${indent}${key}:\n${yaml(value, `${indent}  `)}`
                : `${indent}${key}: ${typeof value === 'string' ? JSON.stringify(value) : value}`)
        .join('\n');
}

function rewriteLinks(body) {
    const exists = (page) => fs.existsSync(path.join(API_DIR, `${page}.md`));
    return body
        .replace(/^\[[^\]]*\]\(\.\/([^)#]+)\)\n\n?/gm, (line, page) => (exists(page) ? line : ''))
        .replace(/\[([^\]]*)\]\(\.\/([^)#]+)(#[^)]*)?\)/g, (link, text, page) => (exists(page) ? link : text))
        .replace(/\]\(\.\/(bogoware\.monads\.[a-z0-9-]+)(#[^)]*)?\)/g, (_, page, hash = '') => `](${BASE_PATH}api/${page.replace(/\./g, '')}/${hash})`);
}

function raiseLeadingHeadings(body) {
    const firstSection = body.search(/^## /m);
    const head = firstSection === -1 ? body : body.slice(0, firstSection);
    const tail = firstSection === -1 ? '' : body.slice(firstSection);
    return head.replace(/^#{3,6} /gm, '## ') + tail;
}

function prepare(file) {
    const name = path.basename(file, '.md');
    const text = fs.readFileSync(file, 'utf8');
    const { data, body } = splitFrontMatter(text);
    let frontMatter;
    if (/^description:/m.test(data)) {
        frontMatter = data;
    } else if (name === 'index') {
        frontMatter = yaml(INDEX_FRONT_MATTER);
    } else {
        const type = readTitle(data, name.replace(/^bogoware\.monads\./, ''));
        const kind = kindOf(body);
        frontMatter = yaml({
            title: `${type} ${kind} API reference`,
            description: describe(type, kind, summaryOf(body)),
            sidebar: { label: type, order: 99 },
        });
    }
    const prepared = `---\n${frontMatter}\n---\n${raiseLeadingHeadings(rewriteLinks(body))}`;
    if (prepared !== text) fs.writeFileSync(file, prepared, 'utf8');
    return prepared !== text;
}

function main() {
    if (!fs.existsSync(API_DIR)) {
        console.error(`Error: no API pages in ${path.relative(ROOT_DIR, API_DIR)}: run scripts/generate-api-docs.sh first`);
        process.exit(1);
    }
    const files = fs.readdirSync(API_DIR).filter((f) => f.endsWith('.md')).map((f) => path.join(API_DIR, f));
    let changed = 0;
    for (const file of files) {
        try {
            if (prepare(file)) changed += 1;
        } catch (error) {
            console.error(`Error preparing ${path.relative(ROOT_DIR, file)}: ${error.message}`);
            process.exit(1);
        }
    }
    console.log(`Prepared ${files.length} API pages (${changed} changed)`);
}

main();
