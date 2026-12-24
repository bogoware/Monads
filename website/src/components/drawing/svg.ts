// What the drawings of this site add to the shared line: named strokes, stops and labels, as SVG text.
import { path, round, route, type Point } from '@mrbogomips/components/line/drawing';

export { path, round, route, type Point };

const extraOf = (extra: string): string => (extra ? ` ${extra}` : '');

const escape = (text: string): string => text.replaceAll('&', '&amp;').replaceAll('<', '&lt;').replaceAll('>', '&gt;').replaceAll('"', '&quot;');

export const ring = (x: number, y: number, r: number, cls = 'st', extra = ''): string =>
  `<circle class="${cls}" cx="${round(x)}" cy="${round(y)}" r="${round(r)}"${extraOf(extra)}/>`;

/** The dot a script sends along a track. */
export const traveller = (x: number, y: number, r: number): string =>
  `<circle class="dot" data-dot cx="${round(x)}" cy="${round(y)}" r="${round(r)}"/>`;

/** An invisible path the dot can follow, by the name a script asks for. */
export const track = (name: string, d: string): string => `<path class="run" data-run="${name}" d="${d}"/>`;

interface LabelOptions {
  readonly strong?: boolean;
  readonly anchor?: 'start' | 'middle' | 'end';
  readonly extra?: string;
  readonly cls?: string;
}

export const label = (x: number, y: number, text: string, { strong = false, anchor = 'middle', extra = '', cls = '' }: LabelOptions = {}): string =>
  `<text class="fig__t${strong ? ' fig__t--strong' : ''}${cls}" x="${round(x)}" y="${round(y)}" text-anchor="${anchor}"${extraOf(extra)}>${escape(text)}</text>`;

interface FrameOptions {
  readonly width: number;
  readonly height: number;
  /** The weight of the line. */
  readonly weight: number;
  readonly cls: string;
  /** What the drawing shows, for those who do not see it. Without it the drawing is hidden from them. */
  readonly description?: string | undefined;
}

export const frame = (body: string, { width, height, weight, cls, description }: FrameOptions): string => {
  const named = description ? `role="img" aria-label="${escape(description)}"` : 'aria-hidden="true"';
  return `<svg class="fig ${cls}" viewBox="0 0 ${round(width)} ${round(height)}" style="--fw:${weight}" ${named}>${body}</svg>`;
};
