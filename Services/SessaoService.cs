
namespace MoveisMedeirosMobile.Services
{
    public class SessaoService
    {
        public int UsuarioId { get; private set; }
        public string Identificador { get; private set; } = string.Empty;
        public string Perfil { get; private set; } = string.Empty; // "Escritorio" ou "Montador"
        public int? MontadorId { get; private set; }

        public bool EhEscritorio => Perfil.Equals("Escritorio", StringComparison.OrdinalIgnoreCase);
        public bool EhMontador => Perfil.Equals("Montador", StringComparison.OrdinalIgnoreCase);
        public bool EstaLogado => UsuarioId > 0;

        public void IniciarSessao(int id, string identificador, string perfil, int? montadorId)
        {
            UsuarioId = id;
            Identificador = identificador;
            Perfil = perfil;
            MontadorId = montadorId;
        }

        public void EncerrarSessao()
        {
            UsuarioId = 0;
            Identificador = string.Empty;
            Perfil = string.Empty;
            MontadorId = null;
        }
    }
}