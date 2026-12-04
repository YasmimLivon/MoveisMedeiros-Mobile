namespace MoveisMedeirosMobile.Services
{
    public class SessaoService
    {
        public int UsuarioId { get; private set; }
        public string Identificador { get; private set; } = string.Empty;
        public string Perfil { get; private set; } = string.Empty;
        public int? MontadorId { get; private set; }

        public HashSet<int> ObrasConcluidasLocalmente { get; } = new();
        public HashSet<int> OcorrenciasResolvidasLocalmente { get; } = new();

        public bool EhEscritorio =>
            string.Equals(Perfil?.Trim(), "Escritorio", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(Perfil?.Trim(), "Escritório", StringComparison.OrdinalIgnoreCase);

        public bool EhMontador =>
            string.Equals(Perfil?.Trim(), "Montador", StringComparison.OrdinalIgnoreCase);

        public bool EstaLogado => UsuarioId > 0;

        public void IniciarSessao(int id, string identificador, string perfil, int? montadorId)
        {
            UsuarioId = id;
            Identificador = identificador;
            Perfil = perfil ?? string.Empty;
            MontadorId = montadorId;
            ObrasConcluidasLocalmente.Clear();
            OcorrenciasResolvidasLocalmente.Clear();
        }

        public void EncerrarSessao()
        {
            UsuarioId = 0;
            Identificador = string.Empty;
            Perfil = string.Empty;
            MontadorId = null;
            ObrasConcluidasLocalmente.Clear();
            OcorrenciasResolvidasLocalmente.Clear();
        }
    }
}