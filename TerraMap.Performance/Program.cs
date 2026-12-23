// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------
using BenchmarkDotNet.Columns;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Diagnosers;
using BenchmarkDotNet.Environments;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Running;
using BenchmarkDotNet.Toolchains.InProcess.Emit;

namespace TerraMap.Performance
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // BenchmarkDotNet doesn't know .NET 11 by itself yet.
            Runtime runtime = CoreRuntime.CreateForNewVersion("net11.0", ".NET 11.0");

            Job job = Job.ShortRun.WithRuntime(runtime)
                .WithToolchain(InProcessEmitToolchain.Instance);

            IConfig config = DefaultConfig.Instance
                .AddJob(job)
                    .AddDiagnoser(MemoryDiagnoser.Default)
                        .HideColumns(Column.Error, Column.Job, Column.RatioSD, Column.StdDev);

            BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(args, config);
        }
    }
}
