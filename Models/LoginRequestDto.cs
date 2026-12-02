using System;
using System.Collections.Generic;
using System.Text;

namespace MoveisMedeirosMobile.Models
{
    public class LoginRequestDto
    {
        public string Login { get; set; } = string.Empty;
        public string Senha { get; set; } = string.Empty;
    }
}
