using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using GoalTracker.Api.Dtos.Teams;
using Microsoft.AspNetCore.Mvc;

namespace GoalTracker.Tests.Api;

[Collection(DatabaseCollection.Name)]
public class TeamsControllerTests(CustomWebApplicationFactory factory)
    : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task CreateTeam_WithValidRequest_ReturnsCreatedWithLocationAndBody()
    {
        var request = new CreateTeamRequest($"Team-{Guid.NewGuid()}");

        var response = await _client.PostAsJsonAsync("/api/teams", request);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        response.Headers.Location.Should().NotBeNull();

        var body = await response.Content.ReadFromJsonAsync<TeamResponse>();
        body.Should().NotBeNull();
        body!.Name.Should().Be(request.Name);
        body.Id.Should().NotBeEmpty();
    }

    [Fact]
    public async Task CreateTeam_WithEmptyName_ReturnsValidationProblem()
    {
        var response = await _client.PostAsJsonAsync("/api/teams", new CreateTeamRequest(string.Empty));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        problem!.Errors.Should().ContainKey("Name");
    }

    [Fact]
    public async Task GetTeams_ReturnsCreatedTeam()
    {
        var created = await TestDataFactory.CreateTeamAsync(_client);

        var response = await _client.GetAsync("/api/teams");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var teams = await response.Content.ReadFromJsonAsync<List<TeamResponse>>();
        teams.Should().Contain(t => t.Id == created.Id);
    }

    [Fact]
    public async Task GetTeam_WhenExists_ReturnsTeam()
    {
        var created = await TestDataFactory.CreateTeamAsync(_client);

        var response = await _client.GetAsync($"/api/teams/{created.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var team = await response.Content.ReadFromJsonAsync<TeamResponse>();
        team!.Id.Should().Be(created.Id);
    }

    [Fact]
    public async Task GetTeam_WhenMissing_ReturnsNotFoundProblem()
    {
        var response = await _client.GetAsync($"/api/teams/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        response.Content.Headers.ContentType!.MediaType.Should().Be("application/problem+json");
    }
}
