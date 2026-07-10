using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Text.Json;

var host = new HostBuilder()
    .ConfigureFunctionsWorkerDefaults() // Mantém a inicialização padrão limpa
    .ConfigureServices(services =>
    {
        services.AddApplicationInsightsTelemetryWorkerService();
        services.ConfigureFunctionsApplicationInsights();

        services.AddHttpClient();

        // MANEIRA CORRETA: Injeta a configuração de desserialização global nos serviços
        services.Configure<JsonSerializerOptions>(options =>
        {
            options.PropertyNameCaseInsensitive = true; // Ignora maiúsculas/minúsculas
            options.PropertyNamingPolicy = JsonNamingPolicy.CamelCase; // Trata camelCase <-> PascalCase
        });
    })
    .Build();

host.Run();