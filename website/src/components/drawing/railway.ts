// The two tracks: the steps of a pipeline on the success track, and the switches of those that can fail down to the
// failure track. Drawn across the page, or down it on a phone.
//
// The marks a script or a style looks for: data-st a stop, data-lbl its label, data-sw its switch, data-fail and
// data-merge the failure track, data-run the way of the value ("ok", or "f0" when the first step fails).
import { frame, label, path, ring, route, track, traveller, type Point } from './svg';

export interface Step {
  readonly label: string;
  readonly sub?: string;
  /** `Map` transforms the value and cannot fail: it has no switch. */
  readonly canFail?: boolean;
}

interface Common {
  readonly steps: readonly Step[];
  readonly weight: number;
  readonly cls?: string;
  readonly description?: string;
  /** The step where the two tracks meet again. */
  readonly match?: string;
  /** Marks the parts each choice of a shared diagram brings forward: "ok", or "f0" when the first step fails. */
  readonly choices?: boolean;
}

interface Across extends Common {
  readonly width: number;
  readonly height: number;
  /** The height of the success track, and how far below it the failure track runs. */
  readonly top: number;
  readonly gap: number;
  readonly from: number;
  readonly to: number;
  readonly first: number;
  readonly tail: number;
  readonly matchGap?: number;
  /** Where the value stops, when before the end of the track. */
  readonly halt?: number;
  readonly tracks?: { readonly ok: string; readonly fail: string; readonly x: number };
}

interface Down extends Common {
  readonly width: number;
  /** From one stop to the next. */
  readonly pace: number;
  readonly left: number;
  readonly gap: number;
  readonly tracks?: { readonly ok: string; readonly fail: string };
}

const STOP = 1.35;
const DOT = 1.5;
const switches = (steps: readonly Step[]): number[] => steps.flatMap(({ canFail = true }, i) => (canFail ? [i] : []));

/** What a choice brings forward: a switch its own step, a stop every way that reaches it. The first is the one a press chooses. */
function choicesOf({ choices, steps }: Common): { readonly cls: string; readonly sw: (i: number) => string; readonly st: (i: number) => string; readonly fail: string } {
  if (!choices) return { cls: '', sw: () => '', st: () => '', fail: '' };
  const ways = (from: number): string[] => steps.flatMap((_, i) => (i >= from ? [`f${i}`] : []));
  const mark = (names: readonly string[]): string => ` data-seg="${names.join(' ')}"`;
  return { cls: ' seg', sw: (i) => mark([`f${i}`]), st: (i) => mark([...ways(i), 'ok']), fail: mark(ways(0)) };
}

/** The name of a track that runs down the page, written along it. */
const upright = (x: number, y: number, text: string, anchor: 'start' | 'end'): string => label(x, y, text, { anchor, extra: `transform="rotate(-90 ${x} ${y})"` });

export function railwayAcross(o: Across): string {
  const { steps, weight: w, top: y1 } = o;
  const seg = choicesOf(o);
  const y2 = y1 + o.gap;
  const r = o.gap / 2;
  const span = (o.to - o.first - o.tail) / steps.length;
  const x = steps.map((_, i) => o.first + i * span);
  const at = (i: number): number => x[i]! + Math.max(span * 0.52, 2 * r + w);
  const failing = switches(steps);
  const start = at(failing[0]!);
  const meet = o.match ? x.at(-1)! + span + (o.matchGap ?? 20) : 0;
  const above = steps[0]!.sub ? 50 : 30;

  let body = path(route(o.match ? [[start, y2], [meet - r * 0.8, y2]] : [[start, y2], [o.to, y2]]), `ln ln--alt${seg.cls}`, `data-fail${seg.fail}`);
  for (const i of failing) body += path(route([[x[i]!, y1], [at(i) - r, y1], [at(i) - r, y2], [at(i) + r * 0.05, y2]], r), `ln ln--alt sw${seg.cls}`, `data-sw="${i}"${seg.sw(i)}`);
  if (o.match) body += path(route([[meet - r, y2], [meet, y2], [meet, y1]], r * 0.8), 'ln ln--alt', 'data-merge');
  body += path(`M${o.from} ${y1} H${o.to}`);
  steps.forEach((step, i) => {
    body += ring(x[i]!, y1, w * STOP, `st${seg.cls}`, `data-st="${i}"${step.canFail === false ? ' data-sure' : ''}${seg.st(i)}`);
    body += label(x[i]!, y1 - above, step.label, { strong: true, extra: `data-lbl="${i}"${seg.st(i)}`, cls: seg.cls });
    if (step.sub) body += label(x[i]!, y1 - 30, step.sub, { extra: `data-lbl="${i}"` });
  });
  if (o.match) body += ring(meet, y1, w * STOP) + label(meet, y1 - above, o.match, { strong: true });
  if (o.tracks) body += label(o.tracks.x, y1 + 32, o.tracks.ok, { anchor: 'start' }) + label(start + 14, y2 + 34, o.tracks.fail, { anchor: 'start' });

  const halt = o.halt ?? o.to;
  const after: Point[] = o.match ? [[meet, y2], [meet, y1], [halt, y1]] : [[halt, y2]];
  body += track('ok', `M${o.from} ${y1} H${halt}`);
  for (const i of failing) body += track(`f${i}`, route([[o.from, y1], [at(i) - r, y1], [at(i) - r, y2], ...after], r));
  body += traveller(o.from, y1, w * DOT);
  return frame(body, { width: o.width, height: o.height, weight: w, cls: `fig--dia fig--rail fig--wide ${o.cls ?? ''}`.trim(), description: o.description });
}

export function railwayDown(o: Down): string {
  const { steps, weight: w, left: x1 } = o;
  const seg = choicesOf(o);
  const [x2, r, top] = [x1 + o.gap, o.gap / 2, 54];
  const y = steps.map((_, i) => top + 46 + i * o.pace);
  const at = (i: number): number => y[i]! + o.pace * 0.5;
  const failing = switches(steps);
  const end = y.at(-1)! + o.pace * 0.95;
  const last = o.match ? end + 70 : end;

  let body = path(route([[x2, at(failing[0]!)], [x2, end]]), `ln ln--alt${seg.cls}`, `data-fail${seg.fail}`);
  for (const i of failing) body += path(route([[x1, y[i]!], [x1, at(i) - r], [x2, at(i) - r], [x2, at(i) + r * 0.2]], r), `ln ln--alt sw${seg.cls}`, `data-sw="${i}"${seg.sw(i)}`);
  if (o.match) body += path(route([[x2, end], [x2, end + 30], [x1, end + 30]], r * 0.8), 'ln ln--alt', 'data-merge');
  body += path(route([[x1, top - 30], [x1, last]]));
  steps.forEach((step, i) => {
    body += ring(x1, y[i]!, w * STOP, `st${seg.cls}`, `data-st="${i}"${step.canFail === false ? ' data-sure' : ''}${seg.st(i)}`);
    body += label(x2 + 34, y[i]! - (step.sub ? 4 : -5), step.label, { strong: true, anchor: 'start', extra: `data-lbl="${i}"${seg.st(i)}`, cls: seg.cls });
    if (step.sub) body += label(x2 + 34, y[i]! + 16, step.sub, { anchor: 'start', extra: `data-lbl="${i}"` });
  });
  if (o.match) body += ring(x1, end + 30, w * STOP) + label(x2 + 34, end + 35, o.match, { strong: true, anchor: 'start' });

  if (o.tracks) body += upright(x1 - 22, top - 12, o.tracks.ok, 'end') + upright(x2 + 22, end - 4, o.tracks.fail, 'start');

  const after: Point[] = o.match ? [[x2, end + 30], [x1, end + 30], [x1, last]] : [];
  body += track('ok', route([[x1, top - 30], [x1, last]]));
  for (const i of failing) body += track(`f${i}`, route([[x1, top - 30], [x1, at(i) - r], [x2, at(i) - r], [x2, end], ...after], r));
  body += traveller(x1, top - 30, w * DOT);
  return frame(body, { width: o.width, height: end + (o.match ? 92 : 40), weight: w, cls: `fig--dia fig--rail fig--tall ${o.cls ?? ''}`.trim(), description: o.description });
}
