// The operations: each one is drawn on the two tracks, with a value sent through it once for every case.
import { all, one } from '@mrbogomips/components/line/dom';
import { travel } from '@mrbogomips/components/line/travel';
import type { Fate, Play } from './operations';

const RUN_MS = 1650;
/** When the value is at the middle of the drawing, and what the operation does has happened. */
const MIDDLE_MS = 800;
const PAUSE_MS = 350;
/** How far before the end of a track that leaves the stage the value stops, to stay in view. */
const MARGIN = 48;

/** How the dot looks before and after the middle; yellow, whole, when nothing is said. */
const LOOKS: Readonly<Record<Fate, readonly [before: string, after: string]>> = {
  ok: ['', ''],
  changes: ['', 'is-changed'],
  fails: ['', 'is-error'],
  empties: ['', 'is-empty'],
  error: ['is-error', 'is-error'],
  'error-changes': ['is-error', 'is-error is-changed'],
  heals: ['is-error', ''],
  empty: ['is-empty', 'is-empty'],
  'empty-fails': ['is-empty', 'is-error'],
  fills: ['is-empty', ''],
};

export function initOperations(host: HTMLElement, whenSeen: (element: Element, threshold: number, run: () => void) => void): void {
  const stage = one<SVGSVGElement>('[data-ops-fig]', host)!;
  const dot = one<SVGCircleElement>('[data-dot]', stage)!;
  const [top, low] = [one<SVGElement>('[data-track-top]', stage)!, one<SVGElement>('[data-track-low]', stage)!];
  const buttons = all<HTMLButtonElement>('[data-op]', host);
  const panels = all('[data-panel]', host);
  const width = stage.viewBox.baseVal.width;
  let current = buttons.find((button) => button.getAttribute('aria-pressed') === 'true')!;
  let playing = 0;

  const look = (fate: Fate, moment: 0 | 1): void => dot.setAttribute('class', `dot ${LOOKS[fate][moment]}`.trim());

  const run = (runs: Play['runs'], turn: number): void => {
    const [next, ...others] = runs;
    if (!next || turn !== playing) return;
    const [name, fate] = next;
    const track = one<SVGPathElement>(`[data-run="${name}"]`, stage)!;
    const length = track.getTotalLength();
    const leaves = track.getPointAtLength(length).x > width;
    look(fate, 0);
    const middle = setTimeout(() => { if (turn === playing) look(fate, 1); }, MIDDLE_MS);
    travel(dot, track, 0, leaves ? length - MARGIN : length, RUN_MS, () => {
      clearTimeout(middle);
      setTimeout(() => run(others, turn), PAUSE_MS);
    });
  };

  const play = (button: HTMLButtonElement): void => {
    current = button;
    playing += 1;
    const { figure, runs, branch } = JSON.parse(button.dataset.play!) as Play;
    const [above, below] = JSON.parse(button.dataset.tracks!) as [string, string];
    stage.dataset.fig = figure;
    if (branch) stage.dataset.branch = branch;
    else delete stage.dataset.branch;
    top.textContent = above;
    low.textContent = below;
    for (const other of buttons) other.setAttribute('aria-pressed', String(other === button));
    for (const panel of panels) panel.classList.toggle('is-on', panel.dataset.panel === button.dataset.op);
    run(runs, playing);
  };

  for (const button of buttons) button.addEventListener('click', () => play(button));
  one('[data-ops-again]', host)!.addEventListener('click', () => play(current));
  whenSeen(stage, 0.4, () => play(current));
}
