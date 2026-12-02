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
    public async Task DeleteValuable_ShouldDeleteEntity()
    {
        var entity = await DbContext.Valuables.FirstAsync(x => x.Name.Equals("DeleteValuable"));
        var uri = $"/valuables/{entity.Id}";
        
        var response = await HttpClient.DeleteAsync(uri);

        Assert.Equivalent(response.StatusCode, HttpStatusCode.OK);
    }
}