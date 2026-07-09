using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using GoalTracker.Api.Domain.Enums;
using GoalTracker.Api.Dtos.Overview;

namespace GoalTracker.Tests.Api;

[Collection(DatabaseCollection.Name)]
public class OverviewControllerTests(CustomWebApplicationFactory factory)
    : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task GetOverview_ForDate_ReturnsNestedTeamMembersAndGoals()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var team = await TestDataFactory.CreateTeamAsync(_client);
        var memberWithGoal = await TestDataFactory.CreateMemberAsync(_client, team.Id, displayName: "Alice Chen");
        var memberWithoutGoal = await TestDataFactory.CreateMemberAsync(_client, team.Id, displayName: "Bob Nguyen");
        var goal = await TestDataFactory.CreateGoalAsync(_client, memberWithGoal.Id, today, "Ship checkout redesign");

        var response = await _client.GetAsync($"/api/overview?date={today:yyyy-MM-dd}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var overview = await response.Content.ReadFromJsonAsync<List<OverviewTeamResponse>>(TestJsonOptions.Default);

        var teamEntry = overview.Should().ContainSingle(t => t.TeamId == team.Id).Subject;
        teamEntry.TeamName.Should().Be(team.Name);
        teamEntry.Members.Should().HaveCount(2);

        var aliceEntry = teamEntry.Members.Single(m => m.MemberId == memberWithGoal.Id);
        aliceEntry.Goals.Should().ContainSingle();
        aliceEntry.Goals[0].GoalId.Should().Be(goal.Id);
        aliceEntry.Goals[0].Title.Should().Be("Ship checkout redesign");
        aliceEntry.Goals[0].Status.Should().Be(GoalStatus.Planned);

        var bobEntry = teamEntry.Members.Single(m => m.MemberId == memberWithoutGoal.Id);
        bobEntry.Goals.Should().BeEmpty();
    }

    [Fact]
    public async Task GetOverview_ReturnsStatusAsStringInRawJson()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var team = await TestDataFactory.CreateTeamAsync(_client);
        var member = await TestDataFactory.CreateMemberAsync(_client, team.Id);
        await TestDataFactory.CreateGoalAsync(_client, member.Id, today, "Some goal");

        var response = await _client.GetAsync($"/api/overview?date={today:yyyy-MM-dd}");
        var rawJson = await response.Content.ReadAsStringAsync();

        rawJson.Should().Contain("\"status\":\"Planned\"");
    }

    [Fact]
    public async Task GetOverview_ForDateWithNoGoals_ReturnsTeamAndMemberWithEmptyGoalsArray()
    {
        var farFutureDate = DateOnly.FromDateTime(DateTime.UtcNow).AddYears(5);
        var team = await TestDataFactory.CreateTeamAsync(_client);
        var member = await TestDataFactory.CreateMemberAsync(_client, team.Id);

        var response = await _client.GetAsync($"/api/overview?date={farFutureDate:yyyy-MM-dd}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var overview = await response.Content.ReadFromJsonAsync<List<OverviewTeamResponse>>(TestJsonOptions.Default);

        var teamEntry = overview.Should().ContainSingle(t => t.TeamId == team.Id).Subject;
        var memberEntry = teamEntry.Members.Should().ContainSingle(m => m.MemberId == member.Id).Subject;
        memberEntry.Goals.Should().BeEmpty();
    }

    [Fact]
    public async Task GetOverview_WithoutDateQueryParameter_DefaultsToToday()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var team = await TestDataFactory.CreateTeamAsync(_client);
        var member = await TestDataFactory.CreateMemberAsync(_client, team.Id);
        var goal = await TestDataFactory.CreateGoalAsync(_client, member.Id, today, "Today's goal");

        var response = await _client.GetAsync("/api/overview");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var overview = await response.Content.ReadFromJsonAsync<List<OverviewTeamResponse>>(TestJsonOptions.Default);

        var teamEntry = overview.Should().ContainSingle(t => t.TeamId == team.Id).Subject;
        var memberEntry = teamEntry.Members.Single(m => m.MemberId == member.Id);
        memberEntry.Goals.Should().ContainSingle(g => g.GoalId == goal.Id);
    }

    [Fact]
    public async Task GetOverview_OrdersTeamsByNameThenMembersByDisplayName()
    {
        var suffix = Guid.NewGuid();
        var teamA = await TestDataFactory.CreateTeamAsync(_client, $"A-Team-{suffix}");
        var teamB = await TestDataFactory.CreateTeamAsync(_client, $"B-Team-{suffix}");

        await TestDataFactory.CreateMemberAsync(_client, teamA.Id, displayName: "Zed");
        await TestDataFactory.CreateMemberAsync(_client, teamA.Id, displayName: "Amy");

        var response = await _client.GetAsync("/api/overview");
        var overview = await response.Content.ReadFromJsonAsync<List<OverviewTeamResponse>>(TestJsonOptions.Default);

        var indexA = overview!.FindIndex(t => t.TeamId == teamA.Id);
        var indexB = overview.FindIndex(t => t.TeamId == teamB.Id);
        indexA.Should().BeLessThan(indexB);

        var teamAEntry = overview[indexA];
        teamAEntry.Members.Select(m => m.DisplayName).Should().ContainInOrder("Amy", "Zed");
    }
}
