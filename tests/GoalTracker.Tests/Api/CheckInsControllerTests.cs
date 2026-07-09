using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using GoalTracker.Api.Dtos.CheckIns;
using Microsoft.AspNetCore.Mvc;

namespace GoalTracker.Tests.Api;

[Collection(DatabaseCollection.Name)]
public class CheckInsControllerTests(CustomWebApplicationFactory factory)
    : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    private async Task<Guid> CreateGoalIdAsync()
    {
        var team = await TestDataFactory.CreateTeamAsync(_client);
        var member = await TestDataFactory.CreateMemberAsync(_client, team.Id);
        var goal = await TestDataFactory.CreateGoalAsync(_client, member.Id);
        return goal.Id;
    }

    [Fact]
    public async Task CreateCheckIn_WithValidRequest_ReturnsCreatedWithLocationAndBody()
    {
        var goalId = await CreateGoalIdAsync();
        var request = new CreateCheckInRequest("Implemented cart summary", 60);

        var response = await _client.PostAsJsonAsync($"/api/goals/{goalId}/checkins", request);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        response.Headers.Location.Should().NotBeNull();

        var body = await response.Content.ReadFromJsonAsync<CheckInResponse>();
        body!.GoalId.Should().Be(goalId);
        body.ProgressPercent.Should().Be(60);
    }

    [Fact]
    public async Task CreateCheckIn_WhenGoalMissing_ReturnsNotFoundProblem()
    {
        var request = new CreateCheckInRequest("Note", 50);

        var response = await _client.PostAsJsonAsync($"/api/goals/{Guid.NewGuid()}/checkins", request);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task CreateCheckIn_WithProgressOutOfRange_ReturnsValidationProblem()
    {
        var goalId = await CreateGoalIdAsync();
        var request = new CreateCheckInRequest("Note", 150);

        var response = await _client.PostAsJsonAsync($"/api/goals/{goalId}/checkins", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        problem!.Errors.Should().ContainKey("ProgressPercent");
    }

    [Fact]
    public async Task GetCheckIns_ReturnsCreatedCheckIn()
    {
        var goalId = await CreateGoalIdAsync();
        var createResponse = await _client.PostAsJsonAsync(
            $"/api/goals/{goalId}/checkins", new CreateCheckInRequest("First check-in", 20));
        var created = await createResponse.Content.ReadFromJsonAsync<CheckInResponse>();

        var response = await _client.GetAsync($"/api/goals/{goalId}/checkins");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var checkIns = await response.Content.ReadFromJsonAsync<List<CheckInResponse>>();
        checkIns.Should().Contain(c => c.Id == created!.Id);
    }

    [Fact]
    public async Task GetCheckIns_WhenGoalMissing_ReturnsNotFoundProblem()
    {
        var response = await _client.GetAsync($"/api/goals/{Guid.NewGuid()}/checkins");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        response.Content.Headers.ContentType!.MediaType.Should().Be("application/problem+json");
    }
}
