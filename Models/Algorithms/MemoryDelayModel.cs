using CudaWcetApp.Models;

namespace CudaWcetApp.Algorithms
{
    /// <summary>Algorithm 2 (memory access delay). Charged once per instruction (multiplier 1, NOT x W).</summary>
    public static class MemoryDelayModel
    {
        public static long Delay(SASSInstruction i, ModelConfig cfg)
        {
            switch (i.BaseOpcode)
            {
                case "LDS": return cfg.SharedLoadLatency;
                case "STS": return cfg.SharedStoreLatency;
                case "LDG":
                case "STG":
                case "S2R":
                case "ULDC":
                case "LDC":
                    return cfg.GlobalLatency;   // no static L1-hit proof available -> pessimistic miss
            }
            // any other instruction reading a constant bank, e.g. IMAD R6, R6, c[0x0][0x0], R3
            if (i.RawInstruction.Contains("c[0x"))
                return cfg.GlobalLatency;
            return 0;
        }
    }
}
