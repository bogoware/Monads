#!/usr/bin/env node

/**
 * Prepares the XML documentation for xmldoc2md.
 *
 * Copies the documentation of the members of C# extension blocks to the methods that callers see.
 *
 * The compiler documents a member of an extension block on a hidden marker type, and gives the public static method
 * an <inheritdoc> that points to it. xmldoc2md does not follow that reference, and the page has no description.
 *
 * Writes as code the names of parameters and type parameters, which xmldoc2md leaves out.
 *
 * Usage: resolve-extension-docs.js <path of the XML documentation file>
 */

const fs = require('fs');

const [file] = process.argv.slice(2);
if (!file) {
    console.error('Usage: resolve-extension-docs.js <path of the XML documentation file>');
    process.exit(1);
}

const MARKER = '&lt;G&gt;$';
const xml = fs.readFileSync(file, 'utf8');

const documentation = new Map();
for (const [, name, body] of xml.matchAll(/<member name="([^"]+)">([\s\S]*?)<\/member>/g)) {
    documentation.set(name, body.trim());
}

const missing = [];
let resolved = 0;
const output = xml.replace(/<inheritdoc cref="([^"]+)"\s*\/>/g, (reference, target) => {
    if (!target.includes(MARKER)) return reference;
    const body = documentation.get(target);
    if (!body || body.startsWith('<inheritdoc')) {
        missing.push(target);
        return reference;
    }
    resolved++;
    return body;
});

if (missing.length > 0) {
    console.error(`No documentation for:\n  ${missing.join('\n  ')}`);
    process.exit(1);
}

fs.writeFileSync(file, output.replace(/<(?:type)?paramref name="([^"]+)"\s*\/>/g, '<c>$1</c>'));
console.log(`Resolved the documentation of ${resolved} extension members`);
