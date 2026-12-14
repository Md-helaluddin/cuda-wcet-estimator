using System.Collections.Generic;

namespace CudaWcetApp.Models
{
    public class EstimationResult
    {
        public long AccumulatedInstructionDelay { get; set; }   // sum of dInst * W (ALU/FMA/XU)
        public long MemoryDelay { get; set; }                   // Algorithm 2
        public Dictionary<string, long> ComputePipelineContention { get; set; } = new();  // C_p per pipeline
        public long TotalEstimatedCycles { get; set; }

        // Extra info so you can see what the model did:
        public int ActiveWarps { get; set; }
        public Dictionary<string, int> InstructionsPerPipeline { get; set; } = new();
        /// <summary>Opcodes that were not found in Table 1. They are NOT counted - add them to Data/instructions.csv.</summary>
        public SortedSet<string> UnmappedOpcodes { get; set; } = new();
    }
}
