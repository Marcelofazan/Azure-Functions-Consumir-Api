using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Net.Http.Json;

namespace FunctionApp1
{
    public class Function1
    {
        private readonly ILogger _logger;
        private readonly HttpClient _httpClient;
        private const string BaseUrl = "https://[SUA_api].tryasp.net/api/Pessoa";

        // O HttpClient e o LoggerFactory são injetados automaticamente aqui pelo ASP.NET Core
        public Function1(ILoggerFactory loggerFactory, HttpClient httpClient)
        {
            _logger = loggerFactory.CreateLogger<Function1>();
            _httpClient = httpClient;
            _httpClient.Timeout = TimeSpan.FromSeconds(10); // Evita que a função trave se a API externa demorar
        }

        // 1. POST - INSERIR REGISTRO (Rota: /api/Pessoa)
        [Function("CriarPessoa")]
        public async Task<HttpResponseData> Criar(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "Pessoa")] HttpRequestData req)
        {
            _logger.LogInformation("Azure Function: Executando POST para cadastrar uma nova Pessoa...");

            var novaPessoa = await req.ReadFromJsonAsync<PessoaModel>();
            if (novaPessoa == null)
            {
                var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                await badResponse.WriteStringAsync("JSON inválido ou vazio.");
                return badResponse;
            }

            try
            {
                var apiResponse = await _httpClient.PostAsJsonAsync(BaseUrl, novaPessoa);
                if (!apiResponse.IsSuccessStatusCode) return await GerarErroResponse(req, apiResponse);

                var resultadoApi = await apiResponse.Content.ReadFromJsonAsync<PessoaModel>();
                var response = req.CreateResponse(HttpStatusCode.OK);
                await response.WriteAsJsonAsync(resultadoApi);
                return response;
            }
            catch (Exception ex)
            {
                return await GerarExceptionResponse(req, ex);
            }
        }

        // 2. GET - BUSCAR POR ID (Rota: /api/Pessoa/{idPessoa})
        [Function("BuscarPessoa")]
        public async Task<HttpResponseData> Buscar(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = "Pessoa/{idPessoa:int}")] HttpRequestData req, int idPessoa)
        {
            _logger.LogInformation($"Azure Function: Executando GET para buscar a Pessoa com ID: {idPessoa}...");
            try
            {
                var apiResponse = await _httpClient.GetAsync($"{BaseUrl}/{idPessoa}");
                if (!apiResponse.IsSuccessStatusCode) return await GerarErroResponse(req, apiResponse);

                // Configuração vital para o C# aceitar letras maiúsculas/minúsculas vindas da API externa
                var options = new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true };

                // Lê o ApiResponseModel usando as configurações de tolerância de case
                var envelope = await apiResponse.Content.ReadFromJsonAsync<ApiResponseModel>(options);

                if (envelope?.Data == null)
                {
                    var naoEncontrado = req.CreateResponse(HttpStatusCode.NotFound);
                    await naoEncontrado.WriteStringAsync("Pessoa não localizada na API externa.");
                    return naoEncontrado;
                }

                var response = req.CreateResponse(HttpStatusCode.OK);
                await response.WriteAsJsonAsync(envelope.Data);
                return response;
            }
            catch (Exception ex) { return await GerarExceptionResponse(req, ex); }
        }

        // 2.5 GET ALL - BUSCAR TODOS OS REGISTROS (Rota: /api/Pessoa/Todos)
        [Function("BuscarTodasPessoas")]
        public async Task<HttpResponseData> BuscarTodos(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = "Pessoa/Todos")] HttpRequestData req)
        {
            _logger.LogInformation("Azure Function: Executando GET para buscar todas as Pessoas...");
            try
            {
                var apiResponse = await _httpClient.GetAsync(BaseUrl);
                if (!apiResponse.IsSuccessStatusCode) return await GerarErroResponse(req, apiResponse);

                // Configuração vital para o C# aceitar letras maiúsculas/minúsculas vindas da API externa
                var options = new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true };

                // Altera para ler o formato de Lista envelopada ignorando case sensitive
                var envelopeLista = await apiResponse.Content.ReadFromJsonAsync<ApiListResponseModel>(options);

                var response = req.CreateResponse(HttpStatusCode.OK);
                await response.WriteAsJsonAsync(envelopeLista?.Data ?? new List<PessoaModel>());
                return response;
            }
            catch (Exception ex) { return await GerarExceptionResponse(req, ex); }
        }

        // 3. PUT - ATUALIZAR REGISTRO (Rota: /api/Pessoa)
        [Function("AtualizarPessoa")]
        public async Task<HttpResponseData> Atualizar(
            [HttpTrigger(AuthorizationLevel.Function, "put", Route = "Pessoa")] HttpRequestData req)
        {
            _logger.LogInformation("Azure Function: Executando PUT para atualizar dados da Pessoa...");

            var pessoaEditar = await req.ReadFromJsonAsync<PessoaModel>();
            if (pessoaEditar == null)
            {
                var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                await badResponse.WriteStringAsync("JSON inválido ou vazio.");
                return badResponse;
            }

            try
            {
                var apiResponse = await _httpClient.PutAsJsonAsync(BaseUrl, pessoaEditar);
                if (!apiResponse.IsSuccessStatusCode) return await GerarErroResponse(req, apiResponse);

                var response = req.CreateResponse(HttpStatusCode.OK);
                await response.WriteStringAsync("Registro atualizado com sucesso na API externa!");
                return response;
            }
            catch (Exception ex)
            {
                return await GerarExceptionResponse(req, ex);
            }
        }

        // 4. DELETE - REMOVER POR ID (Rota: /api/Pessoa/{idPessoa})
        [Function("DeletarPessoa")]
        public async Task<HttpResponseData> Deletar(
            [HttpTrigger(AuthorizationLevel.Function, "delete", Route = "Pessoa/{idPessoa:int}")] HttpRequestData req, int idPessoa)
        {
            _logger.LogInformation($"Azure Function: Executando DELETE para remover a Pessoa com ID: {idPessoa}...");

            try
            {
                var apiResponse = await _httpClient.DeleteAsync($"{BaseUrl}/{idPessoa}");
                if (!apiResponse.IsSuccessStatusCode) return await GerarErroResponse(req, apiResponse);

                var response = req.CreateResponse(HttpStatusCode.OK);
                await response.WriteStringAsync("Registro deletado com sucesso na API externa!");
                return response;
            }
            catch (Exception ex)
            {
                return await GerarExceptionResponse(req, ex);
            }
        }

        // Métodos auxiliares privados para reutilização de respostas de erro
        private async Task<HttpResponseData> GerarErroResponse(HttpRequestData req, HttpResponseMessage apiResponse)
        {
            var errorResponse = req.CreateResponse(HttpStatusCode.BadGateway);
            var erroMsg = await apiResponse.Content.ReadAsStringAsync();
            await errorResponse.WriteStringAsync($"Erro na API Externa ({apiResponse.StatusCode}): {erroMsg}");
            return errorResponse;
        }

        private async Task<HttpResponseData> GerarExceptionResponse(HttpRequestData req, Exception ex)
        {
            _logger.LogError($"Erro interno na execução do fluxo: {ex.Message}");
            var exceptionResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
            await exceptionResponse.WriteStringAsync($"Erro interno: {ex.Message}");
            return exceptionResponse;
        }
    }

    // Estrutura idêntica ao Schema do seu Swagger para serializar o JSON corretamente
    public class PessoaModel
    {
        public int IdPessoa { get; set; }
        public string RazaoSocial { get; set; } = string.Empty;
        public string CnpjCpf { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;
        public string Usuario { get; set; } = string.Empty;
        public string Senha { get; set; } = string.Empty;
    }

    // Envelope para quando a API externa retornar apenas uma única Pessoa (Criar, Buscar por ID)
    public class ApiResponseModel
    {
        public PessoaModel? Data { get; set; }
        public string Messages { get; set; } = string.Empty;
        public bool Status { get; set; }
    }

    // Envelope para quando a API externa retornar uma lista de Pessoas (Buscar Todos)
    public class ApiListResponseModel
    {
        public List<PessoaModel>? Data { get; set; }
        public string Messages { get; set; } = string.Empty;
        public bool Status { get; set; }
    }
}