# Measures of increment 3

2027-01-01, Apple M3 Max, .NET 10.0.16 and .NET 11.0.1, `dotnet run -c Release -f net10.0 --project benchmarks/Monads.Benchmarks -- --filter "*"`.
The operations on a sequence work on 100 elements; `MaybeEquality*` is 100 comparisons. `ResultSwitch` is `Match` in 11 and a `switch` in 12.
`ResultMatch` and `ResultSwitch` run the same code in 11, and differ by 0.6 ns: times this short cannot be compared.
The tasks are already completed. `12-net11` is compared with 11.5.2 on .NET 10.

| Type               | Method                     | Job          | Mean          | Ratio | Allocated |
|------------------- |--------------------------- |------------- |--------------:|------:|----------:|
| SequenceBenchmarks | MaybesSelectValues         | 11.5.2-net10 | 1,382.1855 ns |  1.00 |    6496 B |
| SequenceBenchmarks | MaybesSelectValues         | 12-net10     |   220.6531 ns |  0.16 |     112 B |
| SequenceBenchmarks | MaybesSelectValues         | 12-net11     |   219.7339 ns |  0.16 |     112 B |
| TaskBenchmarks     | ResultTaskMap              | 11.5.2-net10 |    22.3233 ns |  1.00 |     176 B |
| TaskBenchmarks     | ResultTaskMap              | 12-net10     |     9.6132 ns |  0.43 |      80 B |
| TaskBenchmarks     | ResultTaskMap              | 12-net11     |     9.6696 ns |  0.43 |      80 B |
| ValueBenchmarks    | ResultMatch                | 11.5.2-net10 |     0.8333 ns |  1.00 |         - |
| ValueBenchmarks    | ResultMatch                | 12-net10     |     1.1207 ns |  1.35 |         - |
| ValueBenchmarks    | ResultMatch                | 12-net11     |     1.0756 ns |  1.29 |         - |
| SequenceBenchmarks | ResultsSelectValues        | 11.5.2-net10 | 1,668.7775 ns |  1.00 |    9696 B |
| SequenceBenchmarks | ResultsSelectValues        | 12-net10     |   207.5572 ns |  0.12 |     112 B |
| SequenceBenchmarks | ResultsSelectValues        | 12-net11     |   218.1029 ns |  0.13 |     112 B |
| TaskBenchmarks     | MaybeTaskMap               | 11.5.2-net10 |    18.3801 ns |  1.00 |     144 B |
| TaskBenchmarks     | MaybeTaskMap               | 12-net10     |     8.6336 ns |  0.47 |      80 B |
| TaskBenchmarks     | MaybeTaskMap               | 12-net11     |     8.5837 ns |  0.47 |      80 B |
| ValueBenchmarks    | ResultSwitch               | 11.5.2-net10 |     1.4714 ns |  1.00 |         - |
| ValueBenchmarks    | ResultSwitch               | 12-net10     |     0.3432 ns |  0.23 |         - |
| ValueBenchmarks    | ResultSwitch               | 12-net11     |     0.5589 ns |  0.38 |         - |
| SequenceBenchmarks | MaybesWhereMapEach         | 11.5.2-net10 | 3,630.0261 ns |  1.00 |   15568 B |
| SequenceBenchmarks | MaybesWhereMapEach         | 12-net10     |   918.3713 ns |  0.25 |    3304 B |
| SequenceBenchmarks | MaybesWhereMapEach         | 12-net11     |   908.5265 ns |  0.25 |    3288 B |
| TaskBenchmarks     | MaybeTaskBindOfNone        | 11.5.2-net10 |    13.7992 ns |  1.00 |     144 B |
| TaskBenchmarks     | MaybeTaskBindOfNone        | 12-net10     |     7.7499 ns |  0.56 |      80 B |
| TaskBenchmarks     | MaybeTaskBindOfNone        | 12-net11     |     7.5372 ns |  0.55 |      80 B |
| ValueBenchmarks    | ResultChain                | 11.5.2-net10 |     4.2048 ns |  1.00 |         - |
| ValueBenchmarks    | ResultChain                | 12-net10     |     2.4762 ns |  0.59 |         - |
| ValueBenchmarks    | ResultChain                | 12-net11     |     1.3463 ns |  0.32 |         - |
| SequenceBenchmarks | ResultsAggregate           | 11.5.2-net10 |   682.7623 ns |  1.00 |    2544 B |
| SequenceBenchmarks | ResultsAggregate           | 12-net10     |   439.0150 ns |  0.64 |     920 B |
| SequenceBenchmarks | ResultsAggregate           | 12-net11     |   454.5150 ns |  0.67 |     920 B |
| TaskBenchmarks     | ResultTaskChain            | 11.5.2-net10 |    29.8272 ns |  1.00 |     200 B |
| TaskBenchmarks     | ResultTaskChain            | 12-net10     |    29.7604 ns |  1.00 |     192 B |
| TaskBenchmarks     | ResultTaskChain            | 12-net11     |    28.9304 ns |  0.97 |     192 B |
| ValueBenchmarks    | ResultHashCode             | 11.5.2-net10 |     2.6290 ns |  1.00 |         - |
| ValueBenchmarks    | ResultHashCode             | 12-net10     |     2.3609 ns |  0.90 |         - |
| ValueBenchmarks    | ResultHashCode             | 12-net11     |     2.9245 ns |  1.11 |         - |
| SequenceBenchmarks | ResultsAggregateOfFailures | 11.5.2-net10 |   235.6343 ns |  1.00 |    2864 B |
| SequenceBenchmarks | ResultsAggregateOfFailures | 12-net10     |   143.4507 ns |  0.61 |     520 B |
| SequenceBenchmarks | ResultsAggregateOfFailures | 12-net11     |   143.9282 ns |  0.61 |     488 B |
| ValueBenchmarks    | MaybeEqualityOfNumbers     | 11.5.2-net10 |   255.0104 ns |  1.00 |    2400 B |
| ValueBenchmarks    | MaybeEqualityOfNumbers     | 12-net10     |    40.8556 ns |  0.16 |         - |
| ValueBenchmarks    | MaybeEqualityOfNumbers     | 12-net11     |    44.5891 ns |  0.17 |         - |
| ValueBenchmarks    | MaybeEqualityOfTexts       | 11.5.2-net10 |   165.2299 ns |  1.00 |         - |
| ValueBenchmarks    | MaybeEqualityOfTexts       | 12-net10     |   164.5752 ns |  1.00 |         - |
| ValueBenchmarks    | MaybeEqualityOfTexts       | 12-net11     |   174.7155 ns |  1.06 |         - |
