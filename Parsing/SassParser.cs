using System.Collections.Generic;
using System.Text.RegularExpressions;
using CudaWcetApp.Models;

namespace CudaWcetApp.Parsing
{
    /// <summary>
    /// Reads SASS text (Nsight Compute "SASS" view, cuobjdump -sass, nvdisasm) into SASSInstruction objects.
    /// Optional loop annotation at the end of a line:   FADD R1, R2, R3   #x25
    /// </summary>
    public static class SassParser
    {
        private static readonly Regex Addr  = new(@"^\s*/\*\s*([0-9a-fA-F]+)\s*\*/\s*");
        private static readonly Regex Loops = new(@"#\s*x(\d+)\s*$");
        private static readonly Regex Pred  = new(@"^@!?U?P\w+\s+");

        public static List<SASSInstruction> Parse(IEnumerable<string> lines)
        {
            var result = new List<SASSInstruction>();
            long index = 0;
            foreach (var original in lines)
            {
                string line = original.Trim();
                if (line.Length == 0 || line.StartsWith("//") || line.StartsWith(".") || line.EndsWith(":"))
                    continue;

                long address = index * 16;                                  // SASS instructions are 16 bytes
                var am = Addr.Match(line);
                if (am.Success) { address = System.Convert.ToInt64(am.Groups[1].Value, 16); line = line[am.Length..]; }

                int loops = 1;
                var lm = Loops.Match(line);
                if (lm.Success) { loops = int.Parse(lm.Groups[1].Value); line = line[..lm.Index].Trim(); }

                int semi = line.IndexOf(';');
                if (semi >= 0) line = line[..semi];                         // drops "; /* 0x... */"
                line = Pred.Replace(line.Trim(), "");                       // drops "@P0", "@!P1"
                if (line.Length == 0) continue;

                string opcode = line.Split(new[] { ' ', '\t' }, 2)[0];
                result.Add(new SASSInstruction { Opcode = opcode, Address = address, RawInstruction = line, Loops = loops });
                index++;
            }
            return result;
        }
    }
}
