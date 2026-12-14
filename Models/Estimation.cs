using System.Collections.Generic;

namespace CudaWcetApp.Models
{
    public class EstimationResult
    {
        public long AccumulatedInstructionDelay { get; set; }   // sum of dInst * W (ALU/FMA/XU)
        public long MemoryDelay { get; set; }                   // Algorithm 2
        public Dictionary<string, long> ComputePipelineContention { get; set; } = new();  // C_p per pipeline
        public long TotalEstimatedCycles { get; set; }

        public int ActiveWarps { get; set; }
        public Dictionary<string, int> InstructionsPerPipeline { get; set; } = new();
        /// <summary>Opcodes excluded from instruction-delay and pipeline counts because they are missing from the instruction table.</summary>
        public SortedSet<string> UnmappedOpcodes { get; set; } = new();
    }
}
