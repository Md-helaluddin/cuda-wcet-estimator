namespace CudaWcetApp.Models
{
    public class SASSInstruction
    {
        /// <summary>Full opcode as written, e.g. "IMAD.WIDE.U32".</summary>
        public required string Opcode { get; set; }
        public long Address { get; set; }
        public required string RawInstruction { get; set; }

        /// <summary>How often this instruction runs (loop bound). 1 = not in a loop.</summary>
        public int Loops { get; set; } = 1;

        /// <summary>Opcode without modifiers: "IMAD.WIDE.U32" -> "IMAD". This is what Table 1 is keyed on.</summary>
        public string BaseOpcode => Opcode.Split('.')[0].ToUpperInvariant();
    }
}
