using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace MoveisMedeirosMobile.Models
{
    public class UsuarioDto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? CPF { get; set; }
        public string? CNPJ { get; set; }
        public string Perfil { get; set; } = string.Empty; 
        public string? Token { get; set; }

        [JsonIgnore]
        public bool Escritorio => Perfil.Equals("Escritorio", StringComparison.OrdinalIgnoreCase)
                                 || Perfil.Equals("Admin", StringComparison.OrdinalIgnoreCase);

        [JsonIgnore]
        public bool Montador => Perfil.Equals("Montador", StringComparison.OrdinalIgnoreCase);
    }
}
