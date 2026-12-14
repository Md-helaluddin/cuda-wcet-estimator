using System;
using System.Collections.Generic;
using System.IO;
using CudaWcetApp.Models;

namespace CudaWcetApp.Algorithms
{
    /// <summary>Table 1 of the paper: opcode -> (pipeline, delay). Loaded from Data/instructions.csv.</summary>
    public class InstructionTable
    {
        private readonly Dictionary<string, (string Pipeline, int Delay)> _map = new();

        public static InstructionTable LoadCsv(string path)
        {
            var t = new InstructionTable();
            foreach (var line in File.ReadLines(path))
            {
                var p = line.Split(',');
                if (p.Length < 3 || p[0].Trim() == "Pipeline") continue;
                t._map[p[1].Trim().ToUpperInvariant()] = (p[0].Trim().ToUpperInvariant(), int.Parse(p[2].Trim()));
            }
            return t;
        }

        public bool TryGet(string baseOpcode, out string pipeline, out int delay)
        {
            if (_map.TryGetValue(baseOpcode, out var e)) { pipeline = e.Pipeline; delay = e.Delay; return true; }
            pipeline = ""; delay = 0; return false;
        }
    }
}
