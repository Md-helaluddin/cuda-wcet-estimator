using System;
using System.Collections.Generic;
using System.IO;
using CudaWcetApp.Models;

namespace CudaWcetApp.Algorithms
{
    /// <summary>Algorithm 1 of the paper: static pessimistic execution time estimation.</summary>
    public static class CudaWcetModel
    {
        private static readonly string[] ComputePipelines = { "ALU", "FMA", "XU" };
        private static InstructionTable? _defaultTable;

        public static InstructionTable DefaultTable =>
            _defaultTable ??= InstructionTable.LoadCsv(Path.Combine(AppContext.BaseDirectory, "Data", "instructions.csv"));

        // Keeps your original call:  EstimateKernelExecutionTime(kernel, 48)
        public static EstimationResult EstimateKernelExecutionTime(List<SASSInstruction> kernel, int activeWarps)
            => Estimate(kernel, activeWarps, DefaultTable, new ModelConfig());

        public static EstimationResult Estimate(
            List<SASSInstruction> kernel, int W, InstructionTable table, ModelConfig cfg)
        {
            var r = new EstimationResult { ActiveWarps = W };
            var count = new Dictionary<string, int> { ["ALU"] = 0, ["FMA"] = 0, ["XU"] = 0, ["LSU"] = 0 };

            foreach (var inst in kernel)                                   // Alg.1 lines 5-9
            {
                if (table.TryGet(inst.BaseOpcode, out var pipeline, out var delay))
                {
                    r.AccumulatedInstructionDelay += (long)delay * W * inst.Loops;   // Cycles += GetDelay(Inst) x W
                    count[pipeline]++;                                               // Count[p]++
                }
                else r.UnmappedOpcodes.Add(inst.BaseOpcode);

                r.MemoryDelay += MemoryDelayModel.Delay(inst, cfg);                  // Alg.1 line 10 (Algorithm 2)
            }

            long contentionTotal = 0;
            foreach (var p in ComputePipelines)                            // Alg.1 lines 11-15
            {
                long threadOps = (long)count[p] * cfg.ThreadsPerWarp * W;
                long iterations = (long)Math.Ceiling(threadOps / (double)cfg.PipelineCapacity[p]);
                long Cp = iterations * cfg.ContentionFactor[p];
                r.ComputePipelineContention[p] = Cp;
                contentionTotal += Cp;
            }
            r.InstructionsPerPipeline = count;

            r.TotalEstimatedCycles = r.AccumulatedInstructionDelay + r.MemoryDelay + contentionTotal;
            return r;
        }
    }
}
