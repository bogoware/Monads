// The operations the home shows on the two tracks: their drawing, the ways a value takes through it and the words for it.
export type Lang = 'en' | 'it';

/** What happens to the value on its way: it changes at the middle of the drawing, except when it carries straight on. */
export type Fate = 'ok' | 'changes' | 'fails' | 'empties' | 'error' | 'error-changes' | 'heals' | 'empty' | 'empty-fails' | 'fills';

export interface Play {
  readonly figure: string;
  readonly runs: readonly (readonly [track: string, fate: Fate])[];
  /** The branch of the errors to bring forward. */
  readonly branch?: 'logic' | 'runtime';
}

type Tracks = 'result' | 'maybe' | 'conversion';

export interface Operation extends Play {
  readonly id: string;
  /** On its button. */
  readonly name: string;
  /** Beside the drawing. */
  readonly title: Readonly<Record<Lang, string>>;
  readonly tracks: Tracks;
  readonly text: Readonly<Record<Lang, string>>;
}

export interface TypeEntry {
  readonly id: string;
  readonly name: string;
  readonly purpose: Readonly<Record<Lang, string>>;
  readonly operations: readonly Operation[];
}

export const TRACKS: Readonly<Record<Lang, Readonly<Record<Tracks, readonly [string, string]>>>> = {
  en: { result: ['success', 'failure'], maybe: ['Some', 'None'], conversion: ['Some becomes success', 'None becomes failure'] },
  it: { result: ['successo', 'errore'], maybe: ['Some', 'None'], conversion: ['Some diventa un successo', 'None diventa un errore'] },
};

const same = (text: string): Readonly<Record<Lang, string>> => ({ en: text, it: text });
const result = (name: string, play: Play, en: string, it: string): Operation =>
  ({ id: `result-${name.toLowerCase()}`, name, title: same(`Result<T>.${name}`), tracks: 'result', text: { en, it }, ...play });
const maybe = (name: string, play: Play, en: string, it: string, tracks: Tracks = 'maybe'): Operation =>
  ({ id: `maybe-${name.toLowerCase()}`, name, title: same(`Maybe<T>.${name}`), tracks, text: { en, it }, ...play });
const error = (name: string, play: Play, en: string, it: string): Operation =>
  ({ id: `error-${name.toLowerCase()}`, name, title: { en: `Error: ${name}`, it: `Errore: ${name}` }, tracks: 'result', text: { en, it }, ...play });

export const TYPES: readonly TypeEntry[] = [
  {
    id: 'result', name: 'Result<T>', purpose: { en: 'Operations that can fail', it: 'Operazioni che possono fallire' },
    operations: [
      result('Map', { figure: 'map', runs: [['top', 'changes'], ['low', 'error']] },
        'Transform the value (happy flow). A failure passes underneath, untouched.',
        'Trasforma il valore in caso di successo. Un errore passa sotto, intatto.'),
      result('Bind', { figure: 'bind', runs: [['top', 'ok'], ['down', 'fails']] },
        'Chain operations returning Result<T>. The step itself may switch the value to the failure track.',
        'Concatena un’operazione che restituisce Result<T>. Il passo stesso può portare il valore sul binario dell’errore.'),
      result('Match', { figure: 'match', runs: [['top', 'ok'], ['merge', 'error']] },
        'Handle both success and failure paths. Two tracks go in, one value comes out. In C# 15 a switch does the same.',
        'Gestisce sia il successo sia l’errore. Entrano due binari, esce un solo valore. In C# 15 uno switch fa lo stesso.'),
      result('Ensure', { figure: 'ensure', runs: [['top', 'ok'], ['down', 'fails']] },
        'Assert a condition on the value. If it does not hold, the value leaves for the failure track.',
        'Verifica una condizione sul valore. Se non è soddisfatta, si passa al binario dell’errore.'),
      result('RecoverWith', { figure: 'recover', runs: [['up', 'heals'], ['top', 'ok']] },
        'Recover from an error: a failure is brought back to the success track.',
        'Recupera da un errore: riporta sul binario del successo un’operazione fallita.'),
      result('MapError', { figure: 'maperror', runs: [['low', 'error-changes'], ['top', 'ok']] },
        'Transform the error (unhappy flow). A success passes overhead, untouched.',
        'Trasforma l’errore. Un successo passa sopra, intatto.'),
      result('OnSuccess', { figure: 'ifsuccess', runs: [['spur-success', 'ok'], ['top', 'ok']] },
        'Execute side effects on success. The value itself carries straight on.',
        'Esegue un effetto collaterale in caso di successo. Il valore prosegue invariato.'),
      result('OnFailure', { figure: 'iffailure', runs: [['spur-failure', 'error'], ['low', 'error']] },
        'Execute side effects on failure. The error itself carries straight on.',
        'Esegue un effetto collaterale in caso di errore. L’errore prosegue invariato.'),
    ],
  },
  {
    id: 'maybe', name: 'Maybe<T>', purpose: { en: 'Optional values without null', it: 'Valori facoltativi senza null' },
    operations: [
      maybe('Map', { figure: 'map', runs: [['top', 'changes'], ['low', 'empty']] },
        'Transform the value when there is one. None passes underneath.',
        'Trasforma il valore quando c’è. None passa sotto.'),
      maybe('Bind', { figure: 'bind', runs: [['top', 'ok'], ['down', 'empties']] },
        'Chain an operation that returns a Maybe<T> of its own, and may come back with None.',
        'Concatena un’operazione che restituisce a sua volta un Maybe<T> e può dare None.'),
      maybe('Match', { figure: 'match', runs: [['top', 'ok'], ['merge', 'empty']] },
        'Handle both cases, a value or none, and come out with one answer.',
        'Gestisce entrambi i casi, valore presente o assente, e restituisce un solo risultato.'),
      maybe('GetValue', { figure: 'match', runs: [['top', 'ok'], ['merge', 'fills']] },
        'Take the value, or the fallback you pass in. In the quick start, that is how “Hello, Jane!” gets written.',
        'Restituisce il valore, oppure quello di fallback passato come argomento. È così che nell’esempio qui sopra si ottiene “Ciao, Jane!”.'),
      maybe('MapToResult', { figure: 'toresult', runs: [['top', 'ok'], ['low', 'empty-fails']] },
        'Turn a Maybe<T> into a Result<T>: for None you say which error it is, or take the default MaybeNoneError.',
        'Converte un Maybe<T> in un Result<T>: per None si può indicare un errore oppure usare quello predefinito, MaybeNoneError.', 'conversion'),
    ],
  },
  {
    id: 'error', name: 'Error', purpose: { en: 'Structured error hierarchy', it: 'Gerarchia strutturata degli errori' },
    operations: [
      error('LogicError', { figure: 'errors', runs: [['logic', 'error']], branch: 'logic' },
        'One of the three kinds: the application says no. Your own errors extend it.',
        'Uno dei tre tipi: è l’applicazione a dire di no. I tuoi errori lo estendono.'),
      error('RuntimeError', { figure: 'errors', runs: [['runtime', 'error']], branch: 'runtime' },
        'Something broke: it holds the exception that Result.Try caught.',
        'Qualcosa si è rotto: contiene l’eccezione intercettata da Result.Try.'),
      error('AggregateError', { figure: 'errors', runs: [['logic', 'error'], ['runtime', 'error']] },
        'Several errors at once. It is the third kind and the last one, so a switch on the three is complete.',
        'Più errori insieme. È il terzo tipo e l’ultimo, quindi uno switch sui tre è completo.'),
    ],
  },
  {
    id: 'unit', name: 'Unit', purpose: { en: 'Void-equivalent for monadic returns', it: 'L’equivalente di void nei valori monadici' },
    operations: [
      {
        id: 'unit-result', name: 'Result<Unit>', title: { en: 'Unit, as Result<Unit>', it: 'Unit, come Result<Unit>' }, tracks: 'result', figure: 'unit', runs: [['top', 'empty']],
        text: {
          en: 'Void-equivalent for monadic returns. Used with Result<Unit> for side-effect operations: nothing to carry, still on the track.',
          it: 'Unit è l’equivalente di void. Con Result<Unit> si descrivono le operazioni con soli effetti collaterali: nessun valore da trasportare, ma sempre sul binario.',
        },
      },
    ],
  },
];

/** The operation the page opens on. */
export const FIRST = 'result-bind';
