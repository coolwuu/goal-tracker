using System.Net;
using System.Net.Http.Json;
using System.Text;
using FluentAssertions;
using GoalTracker.Api.Domain.Enums;
using GoalTracker.Api.Dtos.Goals;
using Microsoft.AspNetCore.Mvc;

namespace GoalTracker.Tests.Api;

[Collection(DatabaseCollection.Name)]
public class GoalsControllerTests(CustomWebApplicationFactory factory)
    : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    private async Task<Guid> CreateMemberIdAsync()
    {
        var team = await TestDataFactory.CreateTeamAsync(_client);
        var member = await TestDataFactory.CreateMemberAsync(_client, team.Id);
        return member.Id;
    }

    [Fact]
    public async Task CreateGoal_WithValidRequest_ReturnsCreatedWithLocationAndBody()
    {
        var memberId = await CreateMemberIdAsync();
        var request = new CreateGoalRequest(DateOnly.FromDateTime(DateTime.UtcNow), "Ship feature", "details");

        var response = await _client.PostAsJsonAsync($"/api/members/{memberId}/goals", request);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        response.Headers.Location.Should().NotBeNull();

        var body = await response.Content.ReadFromJsonAsync<GoalResponse>(TestJsonOptions.Default);
        body!.MemberId.Should().Be(memberId);
        body.Status.Should().Be(GoalStatus.Planned);
    }

    [Fact]
    public async Task CreateGoal_WhenMemberMissing_ReturnsNotFoundProblem()
    {
        var request = new CreateGoalRequest(DateOnly.FromDateTime(DateTime.UtcNow), "Ship feature", null);

        var response = await _client.PostAsJsonAsync($"/api/members/{Guid.NewGuid()}/goals", request);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task CreateGoal_WithEmptyTitle_ReturnsValidationProblem()
    {
        var memberId = await CreateMemberIdAsync();
        var request = new CreateGoalRequest(DateOnly.FromDateTime(DateTime.UtcNow), string.Empty, null);

        var response = await _client.PostAsJsonAsync($"/api/members/{memberId}/goals", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        problem!.Errors.Should().ContainKey("Title");
    }

    [Fact]
    public async Task GetGoalsForMember_FiltersByDate()
    {
        var memberId = await CreateMemberIdAsync();
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var yesterday = today.AddDays(-1);

        var todayGoal = await TestDataFactory.CreateGoalAsync(_client, memberId, today, "Today goal");
        await TestDataFactory.CreateGoalAsync(_client, memberId, yesterday, "Yesterday goal");

        var response = await _client.GetAsync($"/api/members/{memberId}/goals?date={today:yyyy-MM-dd}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var goals = await response.Content.ReadFromJsonAsync<List<GoalResponse>>(TestJsonOptions.Default);
        goals.Should().OnlyContain(g => g.GoalDate == today);
        goals.Should().Contain(g => g.Id == todayGoal.Id);
    }

    [Fact]
    public async Task GetGoalsForMember_WithoutDate_ReturnsAllGoals()
    {
        var memberId = await CreateMemberIdAsync();
        await TestDataFactory.CreateGoalAsync(_client, memberId);
        await TestDataFactory.CreateGoalAsync(_client, memberId, DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-1));

        var response = await _client.GetAsync($"/api/members/{memberId}/goals");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var goals = await response.Content.ReadFromJsonAsync<List<GoalResponse>>(TestJsonOptions.Default);
        goals.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetGoalsForMember_WhenMemberMissing_ReturnsNotFoundProblem()
    {
        var response = await _client.GetAsync($"/api/members/{Guid.NewGuid()}/goals");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetGoal_WhenExists_ReturnsGoal()
    {
        var memberId = await CreateMemberIdAsync();
        var goal = await TestDataFactory.CreateGoalAsync(_client, memberId);

        var response = await _client.GetAsync($"/api/goals/{goal.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<GoalResponse>(TestJsonOptions.Default);
        body!.Id.Should().Be(goal.Id);
    }

    [Fact]
    public async Task GetGoal_ReturnsStatusAsStringInRawJson()
    {
        var memberId = await CreateMemberIdAsync();
        var goal = await TestDataFactory.CreateGoalAsync(_client, memberId);

        var response = await _client.GetAsync($"/api/goals/{goal.Id}");
        var rawJson = await response.Content.ReadAsStringAsync();

        // Assert against the raw wire format, not the typed DTO, so a regression
        // to numeric enum serialization would fail this test even if a
        // permissive deserializer on the read side would otherwise hide it.
        rawJson.Should().Contain("\"status\":\"Planned\"");
    }

    [Fact]
    public async Task GetGoal_WhenMissing_ReturnsNotFoundProblem()
    {
        var response = await _client.GetAsync($"/api/goals/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        response.Content.Headers.ContentType!.MediaType.Should().Be("application/problem+json");
    }

    [Fact]
    public async Task UpdateGoal_WithValidRequest_UpdatesTitleAndDescription()
    {
        var memberId = await CreateMemberIdAsync();
        var goal = await TestDataFactory.CreateGoalAsync(_client, memberId);
        var request = new UpdateGoalRequest("Updated title", "Updated description");

        var response = await _client.PutAsJsonAsync($"/api/goals/{goal.Id}", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<GoalResponse>(TestJsonOptions.Default);
        body!.Title.Should().Be(request.Title);
        body.Description.Should().Be(request.Description);
        body.ModifiedOn.Should().NotBeNull();
    }

    [Fact]
    public async Task UpdateGoal_WhenMissing_ReturnsNotFoundProblem()
    {
        var request = new UpdateGoalRequest("Title", null);

        var response = await _client.PutAsJsonAsync($"/api/goals/{Guid.NewGuid()}", request);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task UpdateGoal_WithEmptyTitle_ReturnsValidationProblem()
    {
        var memberId = await CreateMemberIdAsync();
        var goal = await TestDataFactory.CreateGoalAsync(_client, memberId);
        var request = new UpdateGoalRequest(string.Empty, null);

        var response = await _client.PutAsJsonAsync($"/api/goals/{goal.Id}", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task UpdateGoalStatus_WithAllowedTransition_UpdatesStatus()
    {
        var memberId = await CreateMemberIdAsync();
        var goal = await TestDataFactory.CreateGoalAsync(_client, memberId);

        var response = await _client.PatchAsJsonAsync(
            $"/api/goals/{goal.Id}/status", new UpdateGoalStatusRequest(GoalStatus.InProgress));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<GoalResponse>(TestJsonOptions.Default);
        body!.Status.Should().Be(GoalStatus.InProgress);
    }

    [Fact]
    public async Task PatchStatus_InProgressToDone_MarksGoalDone()
    {
        var memberId = await CreateMemberIdAsync();
        var goal = await TestDataFactory.CreateGoalAsync(_client, memberId);

        await _client.PatchAsJsonAsync(
            $"/api/goals/{goal.Id}/status", new UpdateGoalStatusRequest(GoalStatus.InProgress));
        var response = await _client.PatchAsJsonAsync(
            $"/api/goals/{goal.Id}/status", new UpdateGoalStatusRequest(GoalStatus.Done));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<GoalResponse>(TestJsonOptions.Default);
        body!.Status.Should().Be(GoalStatus.Done);
    }

    [Fact]
    public async Task UpdateGoalStatus_WithStringStatusBody_BindsAndReturnsStringStatus()
    {
        var memberId = await CreateMemberIdAsync();
        var goal = await TestDataFactory.CreateGoalAsync(_client, memberId);

        using var requestContent = new StringContent("{\"status\":\"Done\"}", Encoding.UTF8, "application/json");
        var response = await _client.PatchAsync($"/api/goals/{goal.Id}/status", requestContent);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var rawJson = await response.Content.ReadAsStringAsync();
        rawJson.Should().Contain("\"status\":\"Done\"");
    }

    [Fact]
    public async Task UpdateGoalStatus_WithDisallowedTransition_ReturnsUnprocessableEntityProblem()
    {
        var memberId = await CreateMemberIdAsync();
        var goal = await TestDataFactory.CreateGoalAsync(_client, memberId);

        // Planned -> Done is allowed; Done -> InProgress is not.
        await _client.PatchAsJsonAsync($"/api/goals/{goal.Id}/status", new UpdateGoalStatusRequest(GoalStatus.Done));
        var response = await _client.PatchAsJsonAsync(
            $"/api/goals/{goal.Id}/status", new UpdateGoalStatusRequest(GoalStatus.InProgress));

        response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        response.Content.Headers.ContentType!.MediaType.Should().Be("application/problem+json");
    }

    [Fact]
    public async Task UpdateGoalStatus_WhenGoalMissing_ReturnsNotFoundProblem()
    {
        var response = await _client.PatchAsJsonAsync(
            $"/api/goals/{Guid.NewGuid()}/status", new UpdateGoalStatusRequest(GoalStatus.InProgress));

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
