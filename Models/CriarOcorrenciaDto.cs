using System;
using System.Collections.Generic;
using System.Text;

namespace MoveisMedeirosMobile.Models
{
    public class CriarOcorrenciaDto
    {
        public int ObraId { get; set; }
        public int MontadorId { get; set; }
        public string Foto { get; set; } = string.Empty;
        public string Local { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public string Prazo { get; set; } = string.Empty;
        public bool Resolvida { get; set; }
    }
}

