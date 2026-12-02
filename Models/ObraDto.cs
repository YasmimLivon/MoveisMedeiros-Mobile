using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace MoveisMedeirosMobile.Models
{
    public class ObraDto
    {
        public int Id { get; set; }
        public int Codigo { get; set; }
        public int ClienteId { get; set; }
        public int MontadorId { get; set; }
        public int ArquitetoId { get; set; }
        public string? DataInspecao { get; set; }
        public string? Prazo { get; set; }
        public string? Pdf { get; set; }
        public string Status { get; set; } = "Em Andamento";

        public ClienteDto? Cliente { get; set; }
        public UsuarioDto? Montador { get; set; }

        [JsonIgnore]
        public string NomeClienteExibicao => Cliente?.Nome ?? $"Obra #{Codigo}";

        [JsonIgnore]
        public bool TemOcorrencia => (Status ?? "").Contains("ocorr", StringComparison.OrdinalIgnoreCase);
    }
}
