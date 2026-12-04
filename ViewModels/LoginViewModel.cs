using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using MoveisMedeirosMobile.Models;
using MoveisMedeirosMobile.Services;

namespace MoveisMedeirosMobile.ViewModels
{
    public class LoginViewModel : INotifyPropertyChanged
    {
        private readonly ApiService _api;
        private readonly SessaoService _sessao;

        public event PropertyChangedEventHandler? PropertyChanged;

        private string _login = string.Empty;
        public string Login
        {
            get => _login;
            set { _login = value; OnPropertyChanged(); }
        }

        private string _senha = string.Empty;
        public string Senha
        {
            get => _senha;
            set { _senha = value; OnPropertyChanged(); }
        }

        private bool _ocultarSenha = true;
        public bool OcultarSenha
        {
            get => _ocultarSenha;
            set { _ocultarSenha = value; OnPropertyChanged(); }
        }

        private bool _carregando;
        public bool Carregando
        {
            get => _carregando;
            set { _carregando = value; OnPropertyChanged(); }
        }

        public ICommand AlternarVisibilidadeSenhaCommand { get; }
        public ICommand EntrarCommand { get; }
        public ICommand EsqueceuSenhaCommand { get; }

        public LoginViewModel(ApiService api, SessaoService sessao)
        {
            _api = api;
            _sessao = sessao;

            AlternarVisibilidadeSenhaCommand = new Command(() => OcultarSenha = !OcultarSenha);
            EntrarCommand = new Command(async () => await EntrarAsync());
            EsqueceuSenhaCommand = new Command(async () => await EsqueceuSenhaAsync());
        }

        private async Task EntrarAsync()
        {
            if (Carregando) return;

            if (string.IsNullOrWhiteSpace(this.Login) || string.IsNullOrWhiteSpace(this.Senha))
            {
                await Shell.Current.DisplayAlertAsync("Atenção", "Informe seu E-mail/CPF/CNPJ e sua senha.", "OK");
                return;
            }

            Carregando = true;
            try
            {
                var usuario = await _api.LoginAsync(new LoginRequestDto
                {
                    Login = this.Login.Trim(),
                    Senha = this.Senha
                });

                if (usuario == null)
                {
                    await Shell.Current.DisplayAlertAsync("Erro de Acesso", _api.UltimoErro, "OK");
                    return;
                }

                var identificador = !string.IsNullOrWhiteSpace(usuario.Nome) ? usuario.Nome : (usuario.Email ?? string.Empty);
                _sessao.IniciarSessao(usuario.Id, identificador, usuario.Perfil, usuario.Montador ? usuario.Id : null);

                this.Senha = string.Empty;

                var novoShell = new AppShell(_sessao);
                if (Application.Current?.Windows.Count > 0)
                    Application.Current.Windows[0].Page = novoShell;

                await novoShell.GoToAsync("//inicio");
            }
            finally
            {
                Carregando = false;
            }
        }

        private async Task EsqueceuSenhaAsync()
        {
            await Shell.Current.DisplayAlertAsync("Recuperação", "Entre em contato com o escritório da Móveis Medeiros para redefinir sua senha.", "OK");
        }

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}