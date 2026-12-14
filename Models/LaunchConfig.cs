using System;

namespace CudaWcetApp.Models
{
    /// <summary>Kernel launch configuration + GPU limits (RTX 3090 / GA10x defaults from the paper).</summary>
    public class LaunchConfig
    {
        public int Blocks { get; set; }
        public int ThreadsPerBlock { get; set; }

        public int ThreadsPerWarp { get; set; } = 32;
        public int NumSMs { get; set; } = 82;
        public int MaxWarpsPerSM { get; set; } = 48;
        public int MaxThreadsPerSM { get; set; } = 1536;
        public int MaxBlocksPerSM { get; set; } = 16;

        /// <summary>ActiveWarpsPerSM(Size) from Algorithm 1, line 4.</summary>
        public int ActiveWarpsPerSM()
        {
            int warpsPerBlock = (int)Math.Ceiling(ThreadsPerBlock / (double)ThreadsPerWarp);
            int blocksFitting = Math.Min(MaxBlocksPerSM,
                                Math.Min(MaxWarpsPerSM / warpsPerBlock, MaxThreadsPerSM / ThreadsPerBlock));
            int blocksPerSM = (int)Math.Ceiling(Blocks / (double)NumSMs);   // blocks this SM must run
            int resident = Math.Max(1, Math.Min(blocksFitting, blocksPerSM));
            return Math.Min(MaxWarpsPerSM, resident * warpsPerBlock);
        }
    }
}
