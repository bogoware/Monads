// The reader's hand on the home. What the page says without scripts is the state each part starts from.
import { all, one, onScroll } from '@mrbogomips/components/line/dom';
import { travel } from '@mrbogomips/components/line/travel';
import { initOperations } from './play-operations';

/** The way of a value: `ok`, or `f0` when the first step fails. */
type Way = 'ok' | `f${number}`;

const HERO_MS = 2600;
const HERO_EVERY_MS = 4600;
const HERO_WAYS: readonly Way[] = ['ok', 'f1', 'ok', 'f0', 'ok', 'f2'];
const PRESSED_MS = 2000;
const WHY_MS = 2400;
const MAYBE_MS = 1700;
const RESULT_MS = 2200;
/** The answer comes when the value has reached the end of the track. */
const ANSWER_MS = 1900;
const MIN_PASSWORD = 8;

const isShown = (element: Element): boolean => element.getBoundingClientRect().width > 0;

function whenSeen(element: Element, threshold: number, run: () => void): void {
  const observer = new IntersectionObserver(([entry]) => {
    if (!entry?.isIntersecting) return;
    observer.disconnect();
    run();
  }, { threshold });
  observer.observe(element);
}

/** Waits for the reader to stop writing. */
function settled(run: () => void, ms: number): () => void {
  let timer: ReturnType<typeof setTimeout>;
  return () => { clearTimeout(timer); timer = setTimeout(run, ms); };
}

function runAlong(svg: SVGSVGElement, name: string, ms: number): void {
  const track = one<SVGPathElement>(`[data-run="${name}"]`, svg);
  const dot = one<SVGCircleElement>('[data-dot]', svg);
  if (track && dot) travel(dot, track, 0, track.getTotalLength(), ms);
}

/* ---------- the two tracks: a value runs, a step fails ---------- */

function runRail(svg: SVGSVGElement, way: Way, ms: number): void {
  const failed = way === 'ok' ? -1 : Number(way.slice(1));
  const skipped = (index: string | undefined): boolean => failed >= 0 && Number(index) > failed;
  svg.dataset.state = way === 'ok' ? 'ok' : 'fail';
  for (const stop of all<SVGElement>('[data-st]', svg)) {
    stop.classList.toggle('is-fail', Number(stop.dataset.st) === failed);
    stop.classList.toggle('is-skip', skipped(stop.dataset.st));
  }
  for (const label of all<SVGElement>('[data-lbl]', svg)) label.classList.toggle('is-skip', skipped(label.dataset.lbl));
  for (const points of all<SVGElement>('[data-sw]', svg)) points.classList.toggle('is-on', Number(points.dataset.sw) === failed);
  runAlong(svg, way, ms);
}

function setRail(host: Element, way: Way, ms: number): void {
  for (const button of all('button[data-fail]', host)) button.setAttribute('aria-pressed', String(button.dataset.fail === way));
  for (const svg of all<SVGSVGElement>('svg.fig--rail', host).filter(isShown)) runRail(svg, way, ms);
}

/** The opening plays by itself until someone touches it. */
function initHero(host: HTMLElement): void {
  let turn = 0;
  let visible = true;
  const next = (): void => { if (visible) setRail(host, HERO_WAYS[turn++ % HERO_WAYS.length]!, HERO_MS); };
  const first = setTimeout(next, 500);
  const timer = setInterval(next, HERO_EVERY_MS);
  const stop = (): void => { clearTimeout(first); clearInterval(timer); };
  new IntersectionObserver(([entry]) => { visible = entry!.isIntersecting; }, { threshold: 0.3 }).observe(host);
  host.addEventListener('pointerdown', stop);
  host.addEventListener('keydown', stop);
  host.addEventListener('click', (event) => {
    const target = event.target as Element;
    const button = target.closest<HTMLElement>('button[data-fail]');
    const station = target.closest<SVGElement>('[data-st]');
    if (!button && !station) return;
    stop();
    const pressed = button ? (button.dataset.fail as Way) : station!.classList.contains('is-fail') ? 'ok' : (`f${Number(station!.dataset.st)}` as Way);
    setRail(host, pressed, PRESSED_MS);
  });
}

/* ---------- why: the scene changes as each paragraph reaches the middle ---------- */

function initWhy(host: HTMLElement): void {
  const steps = all('[data-why-step]', host);
  const scene = one<SVGSVGElement>('.why__fig', host)!;
  let current = 0;
  const show = (step: number): void => {
    if (step === current) return;
    current = step;
    host.dataset.step = String(step);
    for (const text of steps) text.classList.toggle('is-on', Number(text.dataset.whyStep) === step);
    if (step === steps.length) setTimeout(() => { if (current === step) runAlong(scene, 'f2', WHY_MS); }, 500);
  };
  onScroll(() => {
    const middle = innerHeight * (innerWidth < 900 ? 0.68 : 0.55);
    show(Math.max(1, steps.filter((text) => text.getBoundingClientRect().top < middle).length));
  });
}

/* ---------- quick start: the samples, running ---------- */

const fill = (text: string, values: Readonly<Record<string, string>>): string => text.replace(/\{(\w+)\}/g, (_, name: string) => values[name] ?? '');

function initMaybe(host: HTMLElement): void {
  const [firstName, lastName] = [one<HTMLInputElement>('[data-first]', host)!, one<HTMLInputElement>('[data-last]', host)!];
  const out = one('[data-out]', host)!;
  const play = (): void => {
    const [first, last] = [firstName.value.trim(), lastName.value.trim()];
    out.textContent = fill(last ? host.dataset.both! : host.dataset.one!, { first, last });
    for (const svg of all<SVGSVGElement>('svg', host)) {
      svg.dataset.state = last ? 'some' : 'none';
      if (isShown(svg)) runAlong(svg, svg.dataset.state, MAYBE_MS);
    }
  };
  const soon = settled(play, 320);
  firstName.addEventListener('input', soon);
  lastName.addEventListener('input', soon);
  whenSeen(host, 0.5, play);
}

function initResult(host: HTMLElement): void {
  const [email, password] = [one<HTMLInputElement>('[data-email]', host)!, one<HTMLInputElement>('[data-password]', host)!];
  const out = one('[data-out]', host)!;
  let answer: ReturnType<typeof setTimeout>;
  const outcome = (): readonly [Way, string] => {
    const address = email.value.trim();
    if (!address.includes('@')) return ['f0', host.dataset.badEmail!];
    if (password.value.length < MIN_PASSWORD) return ['f1', host.dataset.badPassword!];
    return ['ok', fill(host.dataset.created!, { email: address })];
  };
  const play = (): void => {
    const [way, text] = outcome();
    setRail(host, way, RESULT_MS);
    out.textContent = '…';
    clearTimeout(answer);
    answer = setTimeout(() => { out.textContent = text; }, ANSWER_MS);
  };
  const soon = settled(play, 380);
  email.addEventListener('input', soon);
  password.addEventListener('input', soon);
  whenSeen(host, 0.5, play);
}

export function initHome(): void {
  all('[data-rail-hero]').forEach(initHero);
  all('[data-why]').forEach(initWhy);
  all('[data-maybe]').forEach(initMaybe);
  all('[data-result]').forEach(initResult);
  all('[data-ops]').forEach((host) => initOperations(host, whenSeen));
}
