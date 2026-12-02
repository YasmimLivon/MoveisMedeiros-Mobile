using System;
using System.Collections.Generic;
using System.Text;

namespace MoveisMedeirosMobile.Models
{
    public class CriarMontadorDto
    {
        public int UsuarioId { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;
        public string? Email { get; set; }
    }
}
