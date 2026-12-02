using System;
using System.Collections.Generic;
using System.Text;

namespace MoveisMedeirosMobile.Models
{
    public class CriarObraDto
    {
        public int Codigo { get; set; }
        public int ClienteId { get; set; }
        public int MontadorId { get; set; }
        public int ArquitetoId { get; set; }
        public DateOnly DataInspecao { get; set; }
        public DateOnly Prazo { get; set; }
        public string PDF { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}
