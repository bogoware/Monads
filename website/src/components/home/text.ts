// The words of the home, in both languages. A string whose name ends in "Html" holds markup.
import type { Lang } from './operations';

interface Titled {
  readonly title: string;
  readonly text: string;
}

export interface HomeText {
  readonly opening: {
    readonly tagline: string;
    readonly leadHtml: string;
    readonly nuget: string;
    readonly platforms: string;
    readonly changelog: string;
    readonly tracks: { readonly ok: string; readonly fail: string };
    /** Where the drawing is narrow. */
    readonly tracksShort: { readonly ok: string; readonly fail: string };
    readonly scene: string;
    readonly makeFail: string;
    readonly press: string;
    readonly choose: string;
    readonly nothingFails: string;
  };
  readonly why: {
    readonly title: string;
    readonly scene: string;
    readonly steps: readonly { readonly title: string; readonly html: string }[];
  };
  readonly start: {
    readonly title: string;
    readonly lead: string;
    readonly install: string;
    readonly maybeHtml: string;
    readonly resultHtml: string;
    readonly emptyForNone: string;
    readonly noneRuns: string;
    readonly maybeScene: string;
    readonly resultScene: string;
    readonly validators: string;
    readonly maybeCode: string;
    readonly resultCode: string;
    /** What the samples print: {first}, {last} and {email} are what the reader writes. */
    readonly greeting: string;
    readonly greetingFull: string;
    readonly created: string;
    readonly badEmail: string;
    readonly badPassword: string;
  };
  readonly six: Titled & { readonly items: readonly Titled[] };
  readonly operations: { readonly title: string; readonly scene: string; readonly again: string };
  readonly next: Titled & { readonly open: string; readonly stops: readonly (Titled & { readonly path: string })[] };
}

const maybeCode = (hello: string): string => `using Bogoware.Monads;

var person = new Person("Jane", Maybe.None<string>());

string greeting = person.LastName
    .Map(last => $"${hello}, {person.FirstName} {last}!")
    .GetValue($"${hello}, {person.FirstName}!");
// → "${hello}, Jane!"

public record Person(string FirstName, Maybe<string> LastName);`;

const resultCode = (comment: string, created: string, failed: string): string => `public Result<User> CreateUser(string email, string password)
    => ValidateEmail(email)
        .Bind(_ => ValidatePassword(password))
        .Map(_ => new User(email, password));

// ${comment}
var result = CreateUser("bad-email", "short");
result.Match(
    user => $"${created}: {user.Email}",
    error => $"${failed}: {error.Message}"
);`;

const en: HomeText = {
  opening: {
    tagline: 'Bring the elegance of functional error handling to your C# codebase.',
    leadHtml: 'Composable <code>Result&lt;T&gt;</code> and <code>Maybe&lt;T&gt;</code> monads that replace exceptions with explicit, chainable pipelines — so your code reads like intent, not accident.',
    nuget: 'NuGet package',
    platforms: '.NET Standard 2.1, .NET 8, 9 and 10',
    changelog: 'Changelog',
    tracks: { ok: 'success track', fail: 'failure track' },
    tracksShort: { ok: 'success', fail: 'failure' },
    scene: 'Two parallel tracks. The steps Validate, Bind and Ensure sit on the success track. After each step a switch leads down to the failure track, which passes under the remaining steps.',
    makeFail: 'Make a step fail: ',
    press: 'Press a stop to make it fail.',
    choose: 'Where the pipeline fails',
    nothingFails: 'Nothing fails',
  },
  why: {
    title: 'Why',
    scene: 'A single track. First, five dotted exits fall away from it unannounced. Then three of them are caught and two slip through. Then every exit becomes a switch onto one solid second track. Finally a value runs along the first track, takes a switch, and finishes on the second.',
    steps: [
      { title: 'Exceptions are invisible control flow.', html: 'A method signature that returns <code>User</code> might throw five different exceptions — but the compiler won’t tell you, and the caller won’t know until production.' },
      { title: 'So you guess.', html: 'You’re left guessing which <code>try</code>/<code>catch</code> blocks to write, wrapping everything defensively, and hoping nothing slips through.' },
      { title: 'Monads make failure explicit.', html: 'A method that returns <code>Result&lt;User&gt;</code> declares — right in its signature — that it can fail. The compiler won’t take it for a <code>User</code>. No hidden jumps, no forgotten catch blocks, no surprises.' },
      { title: 'Two tracks, both in plain sight.', html: 'This is <em>railway-oriented programming</em>: your code flows along a success track until something fails, then it switches to the failure track. Every step is visible, composable, and testable.' },
    ],
  },
  start: {
    title: 'Start in three stops',
    lead: 'An idea from functional programming — applied to real-world C#, with full async support and zero ceremony. The code is the real quick start; the figures beside it run it for you.',
    install: 'Install from NuGet',
    maybeHtml: 'Handle optional values with <code>Maybe</code>',
    resultHtml: 'Build explicit error pipelines with <code>Result</code>',
    emptyForNone: 'leave empty for None',
    noneRuns: 'None passes underneath',
    maybeScene: 'A track from LastName through Map to GetValue. Without a last name the value takes a second track, which passes under Map and comes back up at GetValue.',
    resultScene: 'Two tracks. Validate, for the email, and Bind, for the password, can each send the value down to the failure track; Map, which makes the new User, cannot. Both tracks meet at Match.',
    validators: 'The two validators are stand-ins for this page: an email needs an @, a password eight characters.',
    maybeCode: maybeCode('Hello'),
    resultCode: resultCode('Errors short-circuit — no try/catch needed', 'Created', 'Failed'),
    greeting: '"Hello, {first}!"',
    greetingFull: '"Hello, {first} {last}!"',
    created: '"Created: {email}"',
    badEmail: '"Failed: an email needs an @"',
    badPassword: '"Failed: a password needs eight characters"',
  },
  six: {
    title: 'One line, and the six things it learns to do',
    text: 'Follow it down. It starts as an ordinary call and ends as a pipeline you can read.',
    items: [
      { title: 'Result Monad', text: 'Model operations that can fail with explicit, composable error handling — no more hidden exceptions.' },
      { title: 'Maybe Monad', text: 'Handle optional values safely with chainable operations — a superior alternative to null checks.' },
      { title: 'Railway-Oriented Programming', text: 'Chain operations fluently along success and failure tracks for clean, readable pipelines.' },
      { title: 'Typed Error Hierarchy', text: 'Distinguish between logic errors and runtime errors with a structured, extensible error model.' },
      { title: 'Collection Extensions', text: 'Work with sequences of monadic values using MapEach, BindEach, MatchEach, and AggregateResults.' },
      { title: 'Full Async Support', text: 'Map, Bind, Match and the other core operations have async overloads that work seamlessly with Task-based patterns.' },
    ],
  },
  operations: {
    title: 'Four types. Press an operation to see what it does to the tracks.',
    scene: 'Two tracks, success above and failure below. The selected operation is drawn on them and a value runs through it.',
    again: 'Run it again',
  },
  next: {
    title: 'Where the line goes next',
    text: 'The documentation keeps the same line and drops the scenery. Six stops, in a sensible order.',
    open: 'Open the documentation',
    stops: [
      { title: 'Installation Guide', text: 'Supported platforms, package setup, and first steps', path: 'getting-started/installation/' },
      { title: 'Result<T> Monad', text: 'Deep dive into explicit error handling and pipelines', path: 'concepts/result-monad/' },
      { title: 'Maybe<T> Monad', text: 'Safe optional value handling without null', path: 'concepts/maybe-monad/' },
      { title: 'Railway-Oriented Programming', text: 'The pattern behind composable success/failure pipelines', path: 'guides/railway-oriented-programming/' },
      { title: 'Async Programming', text: 'Full async/await support for all major operations', path: 'concepts/async-programming/' },
      { title: 'API Reference', text: 'Complete type and method documentation', path: 'api/' },
    ],
  },
};

const it: HomeText = {
  opening: {
    tagline: 'La gestione funzionale degli errori, con tutta la sua eleganza, nel tuo codice C#.',
    leadHtml: 'Le monadi <code>Result&lt;T&gt;</code> e <code>Maybe&lt;T&gt;</code> sostituiscono le eccezioni con pipeline esplicite e concatenabili: il codice dice che cosa vuoi fare, non che cosa può andare storto per caso.',
    nuget: 'Pacchetto NuGet',
    platforms: '.NET Standard 2.1, .NET 8, 9 e 10',
    changelog: 'Changelog (in inglese)',
    tracks: { ok: 'binario del successo', fail: 'binario dell’errore' },
    tracksShort: { ok: 'successo', fail: 'errore' },
    scene: 'Due binari paralleli. I passi Validate, Bind ed Ensure stanno sul binario del successo. Dopo ogni passo uno scambio porta al binario dell’errore, che corre sotto i passi rimanenti.',
    makeFail: 'Fai fallire un passo: ',
    press: 'Premi una fermata per farla fallire.',
    choose: 'Dove fallisce la pipeline',
    nothingFails: 'Nessun errore',
  },
  why: {
    title: 'Perché',
    scene: 'Un solo binario. Prima, cinque uscite punteggiate se ne staccano senza preavviso. Poi tre vengono intercettate e due sfuggono. Poi ogni uscita diventa uno scambio verso un secondo binario continuo. Infine un valore percorre il primo binario, prende uno scambio e arriva in fondo al secondo.',
    steps: [
      { title: 'Le eccezioni sono un flusso di controllo invisibile.', html: 'Un metodo che restituisce <code>User</code> può lanciare cinque eccezioni diverse, ma il compilatore non lo dice e chi lo chiama lo scopre solo in produzione.' },
      { title: 'Resta da indovinare.', html: 'Non si sa quali blocchi <code>try</code>/<code>catch</code> scrivere: si avvolge tutto per prudenza e si spera che non sfugga niente.' },
      { title: 'Con le monadi il fallimento diventa esplicito.', html: 'Un metodo che restituisce <code>Result&lt;User&gt;</code> dichiara nella firma stessa che può fallire, e il compilatore non lo accetta al posto di uno <code>User</code>. Niente salti nascosti, niente <code>catch</code> dimenticati, niente sorprese.' },
      { title: 'Due binari, entrambi in vista.', html: 'È la <em>railway-oriented programming</em>: il codice corre sul binario del successo finché qualcosa non fallisce, poi passa sul binario dell’errore. Ogni passo è visibile, componibile e verificabile.' },
    ],
  },
  start: {
    title: 'Si parte in tre fermate',
    lead: 'L’idea viene dalla programmazione funzionale, applicata al C# di tutti i giorni, con il supporto completo ad async e senza cerimonie. Il codice è quello vero dei primi passi; le figure accanto lo eseguono.',
    install: 'Installa il pacchetto da NuGet',
    maybeHtml: 'Gestisci i valori facoltativi con <code>Maybe</code>',
    resultHtml: 'Costruisci pipeline di errori esplicite con <code>Result</code>',
    emptyForNone: 'vuoto per None',
    noneRuns: 'None passa sotto',
    maybeScene: 'Un binario va da LastName a GetValue passando per Map. Senza cognome il valore prende un secondo binario, che passa sotto Map e risale a GetValue.',
    resultScene: 'Due binari. Validate, per l’email, e Bind, per la password, possono portare il valore sul binario dell’errore; Map, che crea il nuovo User, no. I due binari si riuniscono in Match.',
    validators: 'I due controlli sono semplificati per questa pagina: l’email deve contenere una @, la password almeno otto caratteri.',
    maybeCode: maybeCode('Ciao'),
    resultCode: resultCode('Al primo errore la pipeline si ferma: nessun try/catch', 'Creato', 'Errore'),
    greeting: '"Ciao, {first}!"',
    greetingFull: '"Ciao, {first} {last}!"',
    created: '"Creato: {email}"',
    badEmail: '"Errore: nell’email manca la @"',
    badPassword: '"Errore: la password ha meno di otto caratteri"',
  },
  six: {
    title: 'Una linea, e le sei cose che impara a fare',
    text: 'Segui la linea verso il basso: comincia come una chiamata qualsiasi e finisce come una pipeline che si legge.',
    items: [
      { title: 'La monade Result', text: 'Modella le operazioni che possono fallire con una gestione degli errori esplicita e componibile, senza eccezioni nascoste.' },
      { title: 'La monade Maybe', text: 'Gestisce i valori facoltativi in sicurezza con operazioni concatenabili: un’alternativa migliore ai controlli su null.' },
      { title: 'Railway-oriented programming', text: 'Concatena le operazioni sui binari del successo e dell’errore, in pipeline pulite e leggibili.' },
      { title: 'Gerarchia di errori tipizzata', text: 'Distingue gli errori di logica da quelli di runtime con un modello degli errori strutturato ed estendibile.' },
      { title: 'Estensioni per le collezioni', text: 'Lavora su sequenze di valori monadici con MapEach, BindEach, MatchEach e AggregateResults.' },
      { title: 'Supporto completo ad async', text: 'Map, Bind, Match e le altre operazioni principali hanno varianti asincrone, che si integrano senza attriti con i pattern basati su Task.' },
    ],
  },
  operations: {
    title: 'Quattro tipi. Premi un’operazione per vedere che cosa fa ai binari.',
    scene: 'Due binari, il successo sopra e l’errore sotto. L’operazione scelta è disegnata sui binari e un valore la attraversa.',
    again: 'Ripeti',
  },
  next: {
    title: 'Dove prosegue la linea',
    text: 'La documentazione segue la stessa linea, senza scenografia. Sei fermate, nell’ordine consigliato; tranne l’installazione, le pagine sono in inglese.',
    open: 'Apri la documentazione',
    stops: [
      { title: 'Installazione', text: 'Piattaforme supportate, configurazione del pacchetto e primi passi', path: 'it/getting-started/installation/' },
      { title: 'La monade Result<T>', text: 'La gestione esplicita degli errori e le pipeline, nel dettaglio', path: 'it/concepts/result-monad/' },
      { title: 'La monade Maybe<T>', text: 'I valori facoltativi gestiti in sicurezza, senza null', path: 'it/concepts/maybe-monad/' },
      { title: 'Railway-oriented programming', text: 'Il pattern dietro le pipeline componibili di successo ed errore', path: 'it/guides/railway-oriented-programming/' },
      { title: 'Programmazione asincrona', text: 'Il supporto ad async/await per tutte le operazioni principali', path: 'it/concepts/async-programming/' },
      { title: 'Riferimento API', text: 'La documentazione completa di tipi e metodi', path: 'api/' },
    ],
  },
};

export const HOME: Readonly<Record<Lang, HomeText>> = { en, it };
