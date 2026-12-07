using ApiDot.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net.Http.Json;

namespace ApiDot.Tests;

[TestClass]
public sealed class OperationControllerTest
{
    private WebApplicationFactory<Program> _factory;
    private HttpClient _client;
    private Dictionary<string, string> _credentials;

    [TestInitialize]
    public void Initialize()
    {
        _credentials = new Dictionary<string, string>
        {
            { "USERNAME", "OMAR" },
            { "PASSWORD", "1234" }
        };
        _factory = new WebApplicationFactory<Program>();
        _client = _factory.WithWebHostBuilder(builder =>
        {
            // Incluir la configuración de credenciales en memoria para las pruebas
            builder.ConfigureAppConfiguration((context, config) =>
            {
                config.AddInMemoryCollection(_credentials);
            });
        }).CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("http://localhost")
        });
    }

    [TestMethod]
    public async Task StartNewSession_Valid()
    {
        // Preparar
        UserCredentialDto userCredentials = new UserCredentialDto
        {
            UserName = _credentials["USERNAME"],
            Password = _credentials["PASSWORD"]
        };
        // Ejecutar llamada a endpoint de inicio de sesión
        var response = await _client.PostAsJsonAsync("/api/operations/session", userCredentials);
        // Verificar
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<DateTime>();
        Assert.IsInstanceOfType<DateTime>(result);
    }

    [TestMethod]
    public async Task GetSession_Valid()
    {
        // Ejecutar llamada a endpoint para obtener datos de la sesión
        var response = await _client.GetAsync("/api/operations/session");
        // Verificar
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<DateTime>();
        Assert.IsInstanceOfType<DateTime>(result);
    }

    [TestMethod]
    public async Task EndSession_Valid()
    {
        // Ejecutar llamada a endpoint para finalizar la sesión
        var response = await _client.DeleteAsync("/api/operations/session");
        // Verificar
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<DateTime>();
        Assert.IsInstanceOfType<DateTime>(result);
    }
}
