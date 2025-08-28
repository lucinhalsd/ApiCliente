using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace ApiClientes.Services
{
    // Classe que representa a resposta da API externa
    public class ValidacaoCpfResponse
    {
        public bool Valido { get; set; }
        public string? Mensagem { get; set; }
    }

    // Serviço que faz a chamada à API externa para validar CPF
    public class ClienteService
    {
        private readonly HttpClient _httpClient;

        // Construtor com injeção de dependência do HttpClient
        public ClienteService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // Método assíncrono que valida o CPF usando a API externa
        public async Task<bool> ValidarCpfAsync(string cpf)
        {
            try {
                var url = $"https://scpa-backend.saude.gov.br/public/scpa-usuario/validacao-cpf/{cpf}";
                //var response = await _httpClient.GetAsync(url);
                var response = await _httpClient.GetFromJsonAsync<ValidacaoCpfResponse>(url);
                return response?.Valido == true;
            }
            catch {

                return false;
            
            }
                       

            

            
        }
    }
}