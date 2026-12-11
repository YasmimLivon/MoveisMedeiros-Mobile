using MoveisMedeirosMobile.Models;
using System.Net.Http.Json;
using System.Text.Json;

namespace MoveisMedeirosMobile.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;
        private readonly SessaoService _sessao;
        private readonly JsonSerializerOptions _jsonOptions;

        private const string PortaApi = "5174";
        public string UltimoErro { get; private set; } = string.Empty;

        public ApiService(SessaoService sessao)
        {
            _sessao = sessao;

            var baseUrl = DeviceInfo.Platform == DevicePlatform.Android
            ? $"https://medeirosapi-a8esasd5fuaqg5bj.brazilsouth-01.azurewebsites.net/api/"
            : $"http://localhost:{PortaApi}/api/";

            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(baseUrl),
                Timeout = TimeSpan.FromSeconds(30)
            };

            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
        }

        public Task<bool> CriarItemObraAsync(object itemDto)
            => EnviarPostAsync("ItensObra", itemDto);

        private async Task<bool> EnviarPostAsync<T>(string endpoint, T dto)
        {
            UltimoErro = string.Empty;
            try
            {
                var response = await _httpClient.PostAsJsonAsync(endpoint, dto, _jsonOptions);
                if (response.IsSuccessStatusCode)
                    return true;

                var detalhe = await response.Content.ReadAsStringAsync();
                UltimoErro = $"Erro {(int)response.StatusCode}: {detalhe}";
                return false;
            }
            catch (Exception ex)
            {
                UltimoErro = $"Falha de conexão: {ex.Message}";
                return false;
            }
        }

        public async Task<UsuarioDto?> LoginAsync(LoginRequestDto credenciais)
        {
            UltimoErro = string.Empty;
            try
            {
                var response = await _httpClient.PostAsJsonAsync("Auth/login", credenciais, _jsonOptions);
                if (!response.IsSuccessStatusCode)
                {
                    var detalhe = await response.Content.ReadAsStringAsync();
                    UltimoErro = $"Erro {(int)response.StatusCode}: {detalhe}";
                    return null;
                }

                var jsonBruto = await response.Content.ReadAsStringAsync();
                var usuario = JsonSerializer.Deserialize<UsuarioDto>(jsonBruto, _jsonOptions);

                if (usuario != null)
                {
                    using var doc = JsonDocument.Parse(jsonBruto);
                    var root = doc.RootElement;

                    if (string.IsNullOrWhiteSpace(usuario.Perfil))
                    {
                        foreach (var prop in root.EnumerateObject())
                        {
                            if ((prop.Name.Equals("perfil", StringComparison.OrdinalIgnoreCase) ||
                                 prop.Name.Equals("role", StringComparison.OrdinalIgnoreCase) ||
                                 prop.Name.Equals("tipo", StringComparison.OrdinalIgnoreCase) ||
                                 prop.Name.Equals("tipoUsuario", StringComparison.OrdinalIgnoreCase)) &&
                                prop.Value.ValueKind == JsonValueKind.String)
                            {
                                usuario.Perfil = prop.Value.GetString() ?? string.Empty;
                            }
                            else if ((prop.Name.Equals("escritorio", StringComparison.OrdinalIgnoreCase) ||
                                      prop.Name.Equals("ehEscritorio", StringComparison.OrdinalIgnoreCase)) &&
                                     prop.Value.ValueKind == JsonValueKind.True)
                            {
                                usuario.Perfil = "Escritório";
                            }
                        }
                    }

                    if (string.IsNullOrWhiteSpace(usuario.Perfil) && !usuario.Montador)
                    {
                        usuario.Perfil = "Escritório";
                    }
                }

                return usuario;
            }
            catch (Exception ex)
            {
                UltimoErro = $"Falha de conexão: {ex.Message}";
                return null;
            }
        }

        public async Task<List<ObraDto>> ObterObrasAsync()
        {
            var resultado = await _httpClient.GetFromJsonAsync<List<ObraDto>>(
                $"Obra?usuarioId={_sessao.UsuarioId}", _jsonOptions);
            return resultado ?? new List<ObraDto>();
        }

        public async Task<ObraDto?> ObterObraPorIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<ObraDto>(
                $"Obra/{id}?usuarioId={_sessao.UsuarioId}", _jsonOptions);
        }

        public Task<bool> CriarObraAsync(CriarObraDto dto)
            => EnviarPostAsync($"Obra?usuarioId={_sessao.UsuarioId}", dto);

        public async Task<bool> ConcluirObraAsync(int obraId)
        {
            var response = await _httpClient.PatchAsync(
                $"Obra/{obraId}/concluir?usuarioId={_sessao.UsuarioId}", null);
            return response.IsSuccessStatusCode;
        }

        public async Task<JsonElement?> ObterDetalhesItensPorObraAsync(int obraId)
        {
            return await _httpClient.GetFromJsonAsync<JsonElement>(
                $"ItensObra/obra/{obraId}", _jsonOptions);
        }

        public Task<bool> CriarItemObraAsync(CriarItemObraDto dto)
            => EnviarPostAsync("ItensObra", dto);

        public Task<bool> CriarChecklistAsync(CriarCheckboxDto dto)
            => EnviarPostAsync("Checklist", dto);

        public async Task<bool> AtualizarChecklistAsync(int checklistId, CriarCheckboxDto dto)
        {
            var response = await _httpClient.PutAsJsonAsync($"Checklist/{checklistId}", dto, _jsonOptions);
            return response.IsSuccessStatusCode;
        }

        public async Task<List<JsonElement>> ObterOcorrenciasAsync()
        {
            var response = await _httpClient.GetAsync($"Ocorrencia?usuarioId={_sessao.UsuarioId}");
            if (!response.IsSuccessStatusCode)
                return new List<JsonElement>();

            var resultado = await response.Content.ReadFromJsonAsync<List<JsonElement>>(_jsonOptions);
            return resultado ?? new List<JsonElement>();
        }

        public Task<bool> CriarOcorrenciaAsync(CriarOcorrenciaDto dto)
            => EnviarPostAsync($"Ocorrencia?usuarioId={_sessao.UsuarioId}", dto);

        public async Task<bool> SolucionarOcorrenciaAsync(int ocorrenciaId)
        {
            var response = await _httpClient.PatchAsync(
                $"Ocorrencia/{ocorrenciaId}/solucionar?usuarioId={_sessao.UsuarioId}", null);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeletarOcorrenciaAsync(int ocorrenciaId)
        {
            var response = await _httpClient.DeleteAsync(
                $"Ocorrencia/{ocorrenciaId}?usuarioId={_sessao.UsuarioId}");
            return response.IsSuccessStatusCode;
        }

        public Task<bool> ResolverOcorrenciaAsync(ResolucaoOcorrenciaDto dto)
            => EnviarPostAsync("ResolucaoOcorrencia", dto);

        public async Task<List<ClienteDto>> ObterClientesAsync()
            => await _httpClient.GetFromJsonAsync<List<ClienteDto>>($"Cliente?usuarioId={_sessao.UsuarioId}", _jsonOptions) ?? new();

        public Task<bool> CriarClienteAsync(CriarClienteDto dto)
        {
            dto.UsuarioId = _sessao.UsuarioId;
            return EnviarPostAsync("Cliente", dto);
        }

        public async Task<List<MontadorDto>> ObterMontadoresAsync()
            => await _httpClient.GetFromJsonAsync<List<MontadorDto>>($"Montador?usuarioId={_sessao.UsuarioId}", _jsonOptions) ?? new();

        public Task<bool> CriarMontadorAsync(CriarMontadorDto dto)
        {
            dto.UsuarioId = _sessao.UsuarioId;
            return EnviarPostAsync("Montador", dto);
        }

        public async Task<List<ArquitetoDto>> ObterArquitetosAsync()
            => await _httpClient.GetFromJsonAsync<List<ArquitetoDto>>($"Arquiteto?usuarioId={_sessao.UsuarioId}", _jsonOptions) ?? new();

        public Task<bool> CriarArquitetoAsync(CriarArquitetoDto dto)
        {
            dto.UsuarioId = _sessao.UsuarioId;
            return EnviarPostAsync("Arquiteto", dto);
        }
    }
}