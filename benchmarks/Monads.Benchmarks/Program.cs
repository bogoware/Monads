using BenchmarkDotNet.Columns;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Diagnosers;
using BenchmarkDotNet.Environments;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Running;
using BenchmarkDotNet.Toolchains.CsProj;
using BenchmarkDotNet.Toolchains.DotNetCli;
using Perfolizer.Horology;

// dotnet run -c Release -f net10.0 --project benchmarks/Monads.Benchmarks -- --filter "*"
// Add --quick for a shorter and less precise run.

const string PUBLISHED = "11.5.2";

var quick = args.Contains("--quick");
// The warm-up lasts more than a second also in a quick run: before that, the runtime may not have optimized the code yet
var job = quick
    ? Job.Default.WithWarmupCount(25).WithIterationCount(6).WithIterationTime(TimeInterval.FromMilliseconds(50))
    : Job.Default.WithWarmupCount(20).WithIterationCount(15).WithIterationTime(TimeInterval.FromMilliseconds(100));

var config = DefaultConfig.Instance
    .AddJob(job.WithRuntime(CoreRuntime.Core10_0).WithId($"{PUBLISHED}-net10")
        .WithArguments([new MsBuildArgument($"/p:PublishedLibrary={PUBLISHED}")]).AsBaseline())
    .AddJob(job.WithRuntime(CoreRuntime.Core10_0).WithId("12-net10"))
    .AddJob(job.WithToolchain(CsProjCoreToolchain.From(new NetCoreAppSettings("net11.0", null!, ".NET 11.0"))).WithId("12-net11"))
    .AddDiagnoser(new MemoryDiagnoser(new MemoryDiagnoserConfig(displayGenColumns: false)))
    .HideColumns(Column.Arguments, Column.Runtime, Column.Toolchain, Column.Error, Column.StdDev, Column.RatioSD, Column.AllocRatio)
    .WithOptions(ConfigOptions.JoinSummary | ConfigOptions.DisableLogFile);

BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run([.. args.Where(a => a != "--quick")], config);
