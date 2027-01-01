# Measures of increment 3

2027-01-01, Apple M3 Max, .NET 10.0.16 and .NET 11.0.1, `dotnet run -c Release -f net10.0 --project benchmarks/Monads.Benchmarks -- --filter "*"`.
The operations on a sequence work on 100 elements; `MaybeEquality*` is 100 comparisons. `ResultMatch` is `Match` in 11 and a `switch` in 12.

| Type               | Method                     | Job          | Mean          | Ratio | Allocated |
|------------------- |--------------------------- |------------- |--------------:|------:|----------:|
| SequenceBenchmarks | MaybesSelectValues         | 11.5.2-net10 | 1,366.0167 ns |  1.00 |    6496 B |
| SequenceBenchmarks | MaybesSelectValues         | 12-net10     |   209.0181 ns |  0.15 |     112 B |
| SequenceBenchmarks | MaybesSelectValues         | 12-net11     |   213.8761 ns |  0.16 |     112 B |
| TaskBenchmarks     | ResultTaskMap              | 11.5.2-net10 |    21.7534 ns |  1.00 |     176 B |
| TaskBenchmarks     | ResultTaskMap              | 12-net10     |     9.6013 ns |  0.44 |      80 B |
| TaskBenchmarks     | ResultTaskMap              | 12-net11     |     9.4923 ns |  0.44 |      80 B |
| ValueBenchmarks    | ResultMatch                | 11.5.2-net10 |     1.5518 ns |  1.00 |         - |
| ValueBenchmarks    | ResultMatch                | 12-net10     |     0.3754 ns |  0.24 |         - |
| ValueBenchmarks    | ResultMatch                | 12-net11     |     0.4955 ns |  0.32 |         - |
| SequenceBenchmarks | ResultsSelectValues        | 11.5.2-net10 | 1,682.6228 ns |  1.00 |    9696 B |
| SequenceBenchmarks | ResultsSelectValues        | 12-net10     |   212.0408 ns |  0.13 |     112 B |
| SequenceBenchmarks | ResultsSelectValues        | 12-net11     |   209.0402 ns |  0.12 |     112 B |
| TaskBenchmarks     | MaybeTaskMap               | 11.5.2-net10 |    18.2398 ns |  1.00 |     144 B |
| TaskBenchmarks     | MaybeTaskMap               | 12-net10     |     8.5475 ns |  0.47 |      80 B |
| TaskBenchmarks     | MaybeTaskMap               | 12-net11     |     8.7224 ns |  0.48 |      80 B |
| ValueBenchmarks    | ResultChain                | 11.5.2-net10 |     3.8188 ns |  1.00 |         - |
| ValueBenchmarks    | ResultChain                | 12-net10     |     2.5137 ns |  0.66 |         - |
| ValueBenchmarks    | ResultChain                | 12-net11     |     1.3320 ns |  0.35 |         - |
| SequenceBenchmarks | MaybesWhereMapEach         | 11.5.2-net10 | 3,680.0923 ns |  1.00 |   15568 B |
| SequenceBenchmarks | MaybesWhereMapEach         | 12-net10     |   898.1699 ns |  0.24 |    3304 B |
| SequenceBenchmarks | MaybesWhereMapEach         | 12-net11     |   866.8728 ns |  0.24 |    3288 B |
| TaskBenchmarks     | MaybeTaskBindOfNone        | 11.5.2-net10 |    13.7038 ns |  1.00 |     144 B |
| TaskBenchmarks     | MaybeTaskBindOfNone        | 12-net10     |     7.8250 ns |  0.57 |      80 B |
| TaskBenchmarks     | MaybeTaskBindOfNone        | 12-net11     |     7.8721 ns |  0.57 |      80 B |
| ValueBenchmarks    | MaybeEqualityOfNumbers     | 11.5.2-net10 |   256.0940 ns |  1.00 |    2400 B |
| ValueBenchmarks    | MaybeEqualityOfNumbers     | 12-net10     |    39.8048 ns |  0.16 |         - |
| ValueBenchmarks    | MaybeEqualityOfNumbers     | 12-net11     |    43.7190 ns |  0.17 |         - |
| SequenceBenchmarks | ResultsAggregate           | 11.5.2-net10 |   683.0735 ns |  1.00 |    2544 B |
| SequenceBenchmarks | ResultsAggregate           | 12-net10     |   441.8411 ns |  0.65 |     920 B |
| SequenceBenchmarks | ResultsAggregate           | 12-net11     |   404.9224 ns |  0.59 |     920 B |
| TaskBenchmarks     | ResultTaskChain            | 11.5.2-net10 |    30.2445 ns |  1.00 |     200 B |
| TaskBenchmarks     | ResultTaskChain            | 12-net10     |    29.6227 ns |  0.98 |     192 B |
| TaskBenchmarks     | ResultTaskChain            | 12-net11     |    28.4492 ns |  0.94 |     192 B |
| ValueBenchmarks    | MaybeEqualityOfTexts       | 11.5.2-net10 |   159.2697 ns |  1.00 |         - |
| ValueBenchmarks    | MaybeEqualityOfTexts       | 12-net10     |   163.9975 ns |  1.03 |         - |
| ValueBenchmarks    | MaybeEqualityOfTexts       | 12-net11     |   178.1294 ns |  1.12 |         - |
| SequenceBenchmarks | ResultsAggregateOfFailures | 11.5.2-net10 |   233.1542 ns |  1.00 |    2864 B |
| SequenceBenchmarks | ResultsAggregateOfFailures | 12-net10     |   172.2405 ns |  0.74 |    1376 B |
| SequenceBenchmarks | ResultsAggregateOfFailures | 12-net11     |   159.3083 ns |  0.68 |    1344 B |
