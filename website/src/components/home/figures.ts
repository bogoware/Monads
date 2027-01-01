// The drawings of the home, all on the shared line.
import { frame, label, path, ring, route, track, traveller, type Point } from '../drawing/svg';
import { railwayAcross, railwayDown, type Step } from '../drawing/railway';
import type { HomeText } from './text';

const ALT = 'ln ln--alt';
const GHOST = 'ln ln--ghost';

/* ---------- the opening: three steps, at three widths ---------- */

/** Each of the three can fail: the reader chooses which. */
export const HERO_STEPS: readonly Step[] = [{ label: 'Validate' }, { label: 'Bind' }, { label: 'Ensure' }];

export function heroRail({ tracks, tracksShort, scene }: HomeText['opening']): string {
  const shared = { steps: HERO_STEPS, description: scene };
  return (
    railwayAcross({ ...shared, width: 1320, height: 300, top: 110, gap: 120, from: -700, to: 2020, first: 250, tail: 830, weight: 10, tracks: { ...tracks, x: 0 }, cls: 'only-l' }) +
    railwayAcross({ ...shared, width: 780, height: 270, top: 100, gap: 104, from: -60, to: 840, first: 130, tail: 150, weight: 9, tracks: { ...tracks, x: 0 }, cls: 'only-m' }) +
    railwayAcross({ ...shared, width: 390, height: 216, top: 84, gap: 62, from: -30, to: 420, first: 58, tail: 62, weight: 7, tracks: { ...tracksShort, x: 20 }, cls: 'only-s' })
  );
}

/* ---------- why: one scene, four states ---------- */

const CAUGHT = [0, 1, 3];

/** `data-show` lists the states a part belongs to, `--i` its turn to appear. */
export function whyScene(description: string): string {
  const [width, height, top, low, weight] = [640, 400, 120, 286, 8];
  const exits = [96, 204, 312, 420, 528];
  const shows = (states: string, i: number): string => `data-show="${states}" style="--i:${i}"`;
  let body = '';
  exits.forEach((x, i) => {
    const caught = CAUGHT.includes(i);
    body += path(route([[x, top], [x + 34, top], [x + 34, 300]], 22), GHOST, shows('1 2', i));
    body += path(`M${x + 34} 318 V${height - 8}`, GHOST, shows(caught ? '1' : '1 2', i));
    if (caught) body += path(route([[x + 12, 296], [x + 12, 322], [x + 56, 322], [x + 56, 296]], 12), 'ln ln--thin', shows('2', i));
    body += path(route([[x, top], [x + 34, top], [x + 34, low], [x + 70, low]], 22), `${ALT} ln--mid`, shows('3 4', i));
  });
  body += path(`M${exits[0]! + 60} ${low} H${width - 8}`, ALT, 'data-show="3 4"');
  body += path(`M-1400 ${top} H${width - 8}`);
  exits.forEach((x, i) => { body += ring(x, top, weight * 1.3, 'st', shows('3 4', i)); });
  body += track('f2', route([[-30, top], [exits[2]! + 34, top], [exits[2]! + 34, low], [width - 8, low]], 22));
  body += `<circle class="dot" data-dot data-show="4" cx="-30" cy="${top}" r="12"/>`;
  return frame(body, { width, height, weight, cls: 'why__fig', description });
}

/* ---------- Maybe: a value that may not be there ---------- */

function maybeFigure(width: number, cls: string, { noneRuns, maybeScene }: HomeText['start']): string {
  const small = width < 450;
  const [height, y1, gap, weight] = small ? [190, 76, 64, 7] : [210, 84, 76, 8];
  const [y2, r] = [y1 + gap, gap / 2];
  const [from, map, get, start, end] = [small ? 52 : 80, width * 0.5, width - (small ? 78 : 120), -20, width + 20];
  const under: Point[] = [[from + r, y1], [from + r, y2], [get - r, y2], [get - r, y1]];
  const above = y1 - 28;
  const body =
    path(route([[from, y1], ...under, [get, y1]], r), ALT, 'data-none') +
    path(`M${from} ${y1} H${get}`, 'ln', 'data-some') +
    path(`M${start} ${y1} H${from} M${get} ${y1} H${end}`) +
    ring(from, y1, weight * 1.35) + ring(map, y1, weight * 1.35, 'st', 'data-some') + ring(get, y1, weight * 1.35) +
    label(small ? 6 : from, above, 'LastName', { strong: true, anchor: small ? 'start' : 'middle' }) +
    label(map, above, 'Map', { strong: true, extra: 'data-some' }) + label(get, above, 'GetValue', { strong: true }) +
    label(map, y2 + 30, noneRuns, { extra: 'data-none' }) +
    track('some', `M${start} ${y1} H${width - 18}`) + track('none', route([[start, y1], ...under, [width - 18, y1]], r)) +
    traveller(0, y1, weight * 1.5);
  return frame(body, { width, height, weight, cls: `fig--dia fig--maybe ${cls}`, description: maybeScene });
}

export const maybeFigures = (text: HomeText['start']): string => maybeFigure(560, 'only-ml', text) + maybeFigure(350, 'only-s', text);

/* ---------- Result: the pipeline of the sample ---------- */

const CREATE_USER: readonly Step[] = [{ label: 'Validate', sub: 'email' }, { label: 'Bind', sub: 'password' }, { label: 'Map', sub: 'new User', canFail: false }];

export function resultFigures({ resultScene }: HomeText['start']): string {
  const shared = { steps: CREATE_USER, match: 'switch', description: resultScene };
  return (
    railwayAcross({ ...shared, width: 560, height: 280, top: 104, gap: 92, from: -20, to: 580, first: 64, tail: 176, matchGap: 30, halt: 542, weight: 8, cls: 'only-ml' }) +
    railwayDown({ ...shared, width: 340, pace: 96, left: 60, gap: 84, weight: 7, cls: 'only-s' })
  );
}

/* ---------- six capabilities on one continuous line ---------- */

const [LEFT, RIGHT, ROW, COLUMN] = [70, 150, 210, 220];
const END = ROW + 10;
const failureThrough = path(`M${RIGHT} -10 V${END}`, ALT);

const SIX: readonly string[] = [
  // Result: the second track begins.
  path(route([[LEFT, 56], [LEFT, 96], [RIGHT, 96], [RIGHT, END]], 40), ALT) + path(`M${LEFT} 8 V${END}`) + ring(LEFT, 56, 10.5),
  // Maybe: a stop that may not be there.
  failureThrough + path(`M${LEFT} -10 V52 M${LEFT} 158 V${END}`) + path(`M${LEFT} 72 V140`, `${GHOST} ln--dots`) + ring(LEFT, 105, 10.5, 'st st--ghost'),
  // Railway: every step has its switch.
  failureThrough +
    [34, 100, 166].map((y) => path(route([[LEFT, y], [LEFT, y + 22], [RIGHT, y + 22], [RIGHT, y + 44]], 20), `${ALT} ln--thin`)).join('') +
    path(`M${LEFT} -10 V${END}`) + [34, 100, 166].map((y) => ring(LEFT, y, 9.5)).join(''),
  // Errors: the failure track has branches.
  path(`M${LEFT} -10 V${END}`) +
    path(route([[RIGHT, -10], [RIGHT, 30], [RIGHT - 30, 30], [RIGHT - 30, 180], [RIGHT, 180], [RIGHT, END]], 15), ALT) +
    path(route([[RIGHT, 30], [RIGHT + 30, 30], [RIGHT + 30, 180], [RIGHT, 180]], 15), ALT) +
    ring(RIGHT - 30, 105, 8.5, 'st st--alt') + ring(RIGHT + 30, 105, 8.5, 'st st--alt'),
  // Collections: many values side by side, then one.
  failureThrough +
    [-30, 30].map((dx) => path(route([[LEFT, 26], [LEFT + dx, 26], [LEFT + dx, 184], [LEFT, 184]], 15), 'ln ln--thin')).join('') +
    path(`M${LEFT} -10 V26 M${LEFT} 184 V${END}`) + path(`M${LEFT} 26 V184`, 'ln ln--thin') +
    [-30, 0, 30].map((dx, i) => ring(LEFT + dx, 78 + i * 26, 6.5, 'st st--thin')).join(''),
  // Async: a wait, then the tracks meet.
  path(route([[RIGHT, -10], [RIGHT, 150], [LEFT, 150]], 34), ALT) + path(`M${LEFT} -10 V26 M${LEFT} 104 V${END}`) +
    path(`M${LEFT} 44 V90`, `${GHOST} ln--dots`) + ring(LEFT, 26, 9.5) + ring(LEFT, 104, 9.5) + ring(LEFT, 150, 10.5),
];

/** The drawings run on past their row, which cuts them: that is how a taller row keeps the line whole. */
export const sixFigures: readonly string[] = SIX.map((body, i) => {
  const on = i < SIX.length - 1 ? path(`M${LEFT} ${ROW} V6000`) + path(`M${RIGHT} ${ROW} V6000`, ALT) : path(`M${LEFT} ${ROW} V${ROW + 44}`);
  return `<svg viewBox="0 0 ${COLUMN} ${ROW}" style="--fw:8">${on}${body}</svg>`;
});

/* ---------- operations: what each one does to the tracks ---------- */

export const STAGE_WIDTH = 560;

/** One stage holds the drawing of every operation: `data-fig` on it says which one shows. */
export function operationsStage(description: string, tracks: readonly [string, string]): string {
  const [width, height, y1, y2, a, b, weight] = [STAGE_WIDTH, 280, 92, 196, 200, 360, 8];
  const mid = (a + b) / 2;
  const turn = mid - (y2 - y1) / 2 + 26;
  const [start, end] = [-20, width + 20];
  const alt = 'st st--alt';
  const drawing = (name: string, inner: string): string => `<g data-opfig="${name}">${inner}</g>`;
  const spur = (y: number, by: number, cls: string): string =>
    path(route([[mid, y], [mid, y + by], [mid + 70, y + by]], 22), cls) + path(`M${mid + 70} ${y + by - 12} v24`, cls);
  const branch = (by: number, from: number, to: number): string => route([[from, y2], [a, y2], [a, y2 + by], [b, y2 + by], [b, y2], [to, y2]], 17);
  const wipe = (x: number, w: number): string => `<rect class="wipe" x="${x}" y="${y2 - 20}" width="${w}" height="40"/>`;
  const down = path(route([[a, y1], [turn, y1], [turn, y2], [b, y2]], 40), `${ALT} ln--mid`) + ring(a, y1, 13);

  const body =
    path(`M${start} ${y1} H${end}`) + path(`M${start} ${y2} H${end}`, ALT) +
    drawing('map', ring(mid, y1, 13)) +
    drawing('maperror', ring(mid, y2, 13, alt)) +
    drawing('bind', down) +
    drawing('ensure', down + path(`M${a - 9} ${y1} h18`, 'ln ln--hairline')) +
    drawing('recover', path(route([[a, y2], [turn, y2], [turn, y1], [b, y1]], 40), 'ln ln--mid') + ring(a, y2, 13, alt)) +
    drawing('match', wipe(b + 4, width) + path(route([[a, y2], [b, y2], [b, y1]], 40), ALT) + ring(b, y1, 13)) +
    drawing('ifsuccess', spur(y1, -50, 'ln ln--thin') + ring(mid, y1, 13)) +
    drawing('iffailure', spur(y2, 50, `${ALT} ln--thin`) + ring(mid, y2, 13, alt)) +
    drawing('errors', wipe(a - 4, b - a + 8) +
      path(branch(-34, a - 30, b + 30), ALT, 'data-e="logic"') + path(branch(34, a - 30, b + 30), ALT, 'data-e="runtime"') +
      ring(mid, y2 - 34, 10, alt, 'data-e="logic"') + ring(mid, y2 + 34, 10, alt, 'data-e="runtime"')) +
    drawing('toresult', ring(mid, y1, 13) + ring(mid, y2, 13, alt)) +
    drawing('unit', ring(mid, y1, 13)) +
    track('top', route([[start, y1], [end, y1]])) + track('low', route([[start, y2], [end, y2]])) +
    track('down', route([[start, y1], [turn, y1], [turn, y2], [end, y2]], 40)) +
    track('up', route([[start, y2], [turn, y2], [turn, y1], [end, y1]], 40)) +
    track('merge', route([[start, y2], [b, y2], [b, y1], [end, y1]], 40)) +
    track('spur-success', route([[start, y1], [mid, y1], [mid, y1 - 50], [mid + 70, y1 - 50]], 22)) +
    track('spur-failure', route([[start, y2], [mid, y2], [mid, y2 + 50], [mid + 70, y2 + 50]], 22)) +
    track('logic', branch(-34, start, end)) + track('runtime', branch(34, start, end)) +
    label(0, y1 - 24, tracks[0], { anchor: 'start', extra: 'data-track-top' }) + label(0, y2 + 38, tracks[1], { anchor: 'start', extra: 'data-track-low' }) +
    traveller(-40, y1, 12);
  // The stage opens on Bind, as the text beside it does.
  return frame(body, { width, height, weight, cls: 'ops__fig', description }).replace('<svg ', '<svg data-ops-fig data-fig="bind" ');
}
