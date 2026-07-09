using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using GoalTracker.Api.Dtos.Members;
using Microsoft.AspNetCore.Mvc;

namespace GoalTracker.Tests.Api;

[Collection(DatabaseCollection.Name)]
public class MembersControllerTests(CustomWebApplicationFactory factory)
    : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task CreateMember_WithValidRequest_ReturnsCreatedWithLocationAndBody()
    {
        var team = await TestDataFactory.CreateTeamAsync(_client);
        var request = new CreateMemberRequest("Alice Chen", $"{Guid.NewGuid()}@example.com");

        var response = await _client.PostAsJsonAsync($"/api/teams/{team.Id}/members", request);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        response.Headers.Location.Should().NotBeNull();

        var body = await response.Content.ReadFromJsonAsync<MemberResponse>();
        body!.TeamId.Should().Be(team.Id);
        body.DisplayName.Should().Be(request.DisplayName);
    }

    [Fact]
    public async Task CreateMember_WhenTeamMissing_ReturnsNotFoundProblem()
    {
        var request = new CreateMemberRequest("Alice Chen", $"{Guid.NewGuid()}@example.com");

        var response = await _client.PostAsJsonAsync($"/api/teams/{Guid.NewGuid()}/members", request);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task CreateMember_WithInvalidEmail_ReturnsValidationProblem()
    {
        var team = await TestDataFactory.CreateTeamAsync(_client);
        var request = new CreateMemberRequest("Alice Chen", "not-an-email");

        var response = await _client.PostAsJsonAsync($"/api/teams/{team.Id}/members", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        problem!.Errors.Should().ContainKey("Email");
    }

    [Fact]
    public async Task GetMembersForTeam_ReturnsCreatedMember()
    {
        var team = await TestDataFactory.CreateTeamAsync(_client);
        var member = await TestDataFactory.CreateMemberAsync(_client, team.Id);

        var response = await _client.GetAsync($"/api/teams/{team.Id}/members");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var members = await response.Content.ReadFromJsonAsync<List<MemberResponse>>();
        members.Should().Contain(m => m.Id == member.Id);
    }

    [Fact]
    public async Task GetMembersForTeam_WhenTeamMissing_ReturnsNotFoundProblem()
    {
        var response = await _client.GetAsync($"/api/teams/{Guid.NewGuid()}/members");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetMember_WhenExists_ReturnsMember()
    {
        var team = await TestDataFactory.CreateTeamAsync(_client);
        var member = await TestDataFactory.CreateMemberAsync(_client, team.Id);

        var response = await _client.GetAsync($"/api/members/{member.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<MemberResponse>();
        body!.Id.Should().Be(member.Id);
    }

    [Fact]
    public async Task GetMember_WhenMissing_ReturnsNotFoundProblem()
    {
        var response = await _client.GetAsync($"/api/members/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        response.Content.Headers.ContentType!.MediaType.Should().Be("application/problem+json");
    }
}
