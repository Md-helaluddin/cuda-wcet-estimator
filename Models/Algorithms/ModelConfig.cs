using System.Collections.Generic;

namespace CudaWcetApp.Algorithms
{
    /// <summary>Pipeline capacities, contention factors, and memory latencies used by the estimator.</summary>
    public class ModelConfig
    {
        public int ThreadsPerWarp { get; set; } = 32;

        /// <summary>R[p]: thread-operations per cycle each compute pipeline can execute in one SM.</summary>
        public Dictionary<string, int> PipelineCapacity { get; set; } = new()
        {
            ["FMA"] = 128, ["ALU"] = 64, ["XU"] = 16
        };

        /// <summary>The per-iteration contention cost. The ALU factor follows the vector-add example in Section 5.2.</summary>
        public Dictionary<string, int> ContentionFactor { get; set; } = new()
        {
            ["FMA"] = 4, ["ALU"] = 7, ["XU"] = 2
        };

        // Algorithm 2 latencies (cycles)
        public int GlobalLatency { get; set; } = 290;   // LDG, STG, S2R, ULDC, constant-bank operands
        public int SharedLoadLatency { get; set; } = 23; // LDS
        public int SharedStoreLatency { get; set; } = 19; // STS
    }
}
