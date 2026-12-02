using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Infrastructure.Database.Models;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Kvitta.Integration.Tests;

public class ValuablesTests : BaseIntegrationTest
{
    private readonly IntegrationTestFactory _testFactory;

    public ValuablesTests(IntegrationTestFactory testFactory) : base(testFactory)
    {
        _testFactory = testFactory;
    }

    [Fact]
    public async Task Create_ShouldCreateValuable()
    {
        //Arrange
        Valuable valuable = new()
        {
            Name = "Test",
            Value = 100,
            PurchaseDate = DateTimeOffset.UtcNow,
            Description = "Test Description"
        };
        
        //Act
        var response = await HttpClient.PostAsJsonAsync("/valuables", valuable);
        
        //Assert
        Assert.Equivalent(response.StatusCode, HttpStatusCode.Created);
        var locationHeader = response.Headers.Location;
        Assert.NotNull(locationHeader);
    }

    [Fact]
    public async Task Create_ShouldRejectNameExceedingMaximumLength()
    {
        Valuable valuable = new()
        {
            Name = new string('N', 26),
            Value = 100,
            PurchaseDate = DateTimeOffset.UtcNow,
            Description = "Test Description"
        };

        var response = await HttpClient.PostAsJsonAsync("/valuables", valuable);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Create_ShouldRejectDescriptionExceedingMaximumLength()
    {
        Valuable valuable = new()
        {
            Name = "Test",
            Value = 100,
            PurchaseDate = DateTimeOffset.UtcNow,
            Description = new string('D', 256)
        };

        var response = await HttpClient.PostAsJsonAsync("/valuables", valuable);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task ExceptionHandler_ShouldNotReturnExceptionDetails()
    {
        var exceptionHandler = Assert.Single(_testFactory.Services.GetServices<IExceptionHandler>());
        var httpContext = new DefaultHttpContext();
        httpContext.Response.Body = new MemoryStream();

        var handled = await exceptionHandler.TryHandleAsync(
            httpContext,
            new InvalidOperationException("Sensitive exception details"),
            CancellationToken.None);

        httpContext.Response.Body.Position = 0;
        var problemDetails = await JsonSerializer.DeserializeAsync<ProblemDetails>(httpContext.Response.Body);

        Assert.True(handled);
        Assert.Equal(StatusCodes.Status500InternalServerError, httpContext.Response.StatusCode);
        Assert.Equal("An unexpected error occurred.", problemDetails?.Detail);
    }

    [Fact]
    public async Task GetAllValuables_ShouldReturnCollectionWithValues()
    {
        const string uri = "/valuables";

        var response = await HttpClient.GetFromJsonAsync<List<Valuable>>(uri);

        Assert.True(response!.Count > 0);
    }

    [Fact]
    public async Task HealthCheck_ShouldReportDatabaseAsHealthy()
    {
        var response = await HttpClient.GetAsync("/_health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        using var healthReport = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var postgresHealth = healthReport.RootElement.GetProperty("entries").GetProperty("Postgres Database");

        Assert.Equal("Healthy", healthReport.RootElement.GetProperty("status").GetString());
        Assert.Equal("Healthy", postgresHealth.GetProperty("status").GetString());
    }

    [Fact]
    public async Task HomePage_ShouldRenderHealthDashboard()
    {
        var response = await HttpClient.GetAsync("/");
        var html = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/html", response.Content.Headers.ContentType?.MediaType);
        Assert.Contains("Kvitta · Service health", html);
        Assert.Contains("/_health", html);
        Assert.Contains("href=\"/swagger\"", html);
        Assert.Contains("href=\"/swagger/v1/swagger.json\"", html);
        Assert.Contains("setInterval(checkHealth, 30_000)", html);
    }

    [Fact]
    public async Task SwaggerRoutes_ShouldServeUiAndOpenApiDocument()
    {
        var swaggerResponse = await HttpClient.GetAsync("/swagger/index.html");
        var openApiResponse = await HttpClient.GetAsync("/swagger/v1/swagger.json");
        var openApiJson = await openApiResponse.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, swaggerResponse.StatusCode);
        Assert.Equal("text/html", swaggerResponse.Content.Headers.ContentType?.MediaType);
        Assert.Equal(HttpStatusCode.OK, openApiResponse.StatusCode);
        Assert.Equal("application/json", openApiResponse.Content.Headers.ContentType?.MediaType);
        using var openApiDocument = JsonDocument.Parse(openApiJson);
        Assert.StartsWith("3.", openApiDocument.RootElement.GetProperty("openapi").GetString());
    }

    [Fact]
    public async Task HealthPageShortcut_ShouldRedirectToDashboard()
    {
        var response = await HttpClient.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/html", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task DeleteValuable_ShouldDeleteEntity()
    {
        var entity = await DbContext.Valuables.FirstAsync(x => x.Name.Equals("DeleteValuable"));
        var uri = $"/valuables/{entity.Id}";
        
        var response = await HttpClient.DeleteAsync(uri);

        Assert.Equivalent(response.StatusCode, HttpStatusCode.OK);
    }
}