using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace MoveisMedeirosMobile.Models
{
    public partial class ItemObraDto : ObservableObject
    {
        public int Id { get; set; }
        public int ObraId { get; set; }
        public string NomeItem { get; set; } = string.Empty;
        public decimal Largura { get; set; }
        public decimal Altura { get; set; }
        public string Cor { get; set; } = string.Empty;
        public string Local { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string? Descricao { get; set; }
        public string? Foto { get; set; }


        [JsonIgnore]
        public string DimensoesFormatadas => $"{Largura:0.##} x {Altura:0.##}";

        [JsonIgnore]
        public bool Concluido => (Status ?? "").Equals("Concluído", StringComparison.OrdinalIgnoreCase);
    }
}
