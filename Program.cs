using System;
using System.IO;
using CudaWcetApp.Algorithms;
using CudaWcetApp.Models;
using CudaWcetApp.Parsing;

namespace CudaWcetApp
{
    class Program
    {
        // usage:  dotnet run -- <sass file> <blocks> <threads per block>
        static void Main(string[] args)
        {
            string sassFile = args.Length > 0 ? args[0] : Path.Combine(AppContext.BaseDirectory, "samples", "vecadd.sass");
            var launch = new LaunchConfig
            {
                Blocks = args.Length > 1 ? int.Parse(args[1]) : 492,
                ThreadsPerBlock = args.Length > 2 ? int.Parse(args[2]) : 256
            };

            var kernel = SassParser.Parse(File.ReadLines(sassFile));
            int W = launch.ActiveWarpsPerSM();

            var cfg = new ModelConfig();
            var result = CudaWcetModel.Estimate(kernel, W, CudaWcetModel.DefaultTable, cfg);

            Console.WriteLine($"Kernel file          : {sassFile}  ({kernel.Count} instructions)");
            Console.WriteLine($"Launch               : {launch.Blocks} blocks x {launch.ThreadsPerBlock} threads -> W = {W} warps/SM");
            Console.WriteLine($"Instruction delay    : {result.AccumulatedInstructionDelay}");
            Console.WriteLine($"Memory delay         : {result.MemoryDelay}");
            foreach (var kv in result.ComputePipelineContention)
                Console.WriteLine($"Contention C[{kv.Key,-3}]    : {kv.Value}   ({result.InstructionsPerPipeline[kv.Key]} instr)");
            Console.WriteLine($"TOTAL ESTIMATED CYCLES: {result.TotalEstimatedCycles}");

            if (result.UnmappedOpcodes.Count > 0)
                Console.WriteLine($"WARNING - not in Table 1 (ignored): {string.Join(", ", result.UnmappedOpcodes)}");
        }
    }
}
