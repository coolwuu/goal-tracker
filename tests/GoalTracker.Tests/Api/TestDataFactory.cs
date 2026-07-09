using System.Net.Http.Json;
using GoalTracker.Api.Dtos.Goals;
using GoalTracker.Api.Dtos.Members;
using GoalTracker.Api.Dtos.Teams;

namespace GoalTracker.Tests.Api;

/// <summary>
/// Creates prerequisite resources over HTTP so integration tests exercise the
/// same code path a real client would, instead of writing to the database directly.
/// </summary>
internal static class TestDataFactory
{
    public static async Task<TeamResponse> CreateTeamAsync(HttpClient client, string? name = null)
    {
        var response = await client.PostAsJsonAsync("/api/teams", new CreateTeamRequest(name ?? $"Team-{Guid.NewGuid()}"));
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<TeamResponse>())!;
    }

    public static async Task<MemberResponse> CreateMemberAsync(
        HttpClient client, Guid teamId, string? displayName = null, string? email = null)
    {
        var request = new CreateMemberRequest(displayName ?? "Member", email ?? $"{Guid.NewGuid()}@example.com");
        var response = await client.PostAsJsonAsync($"/api/teams/{teamId}/members", request);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<MemberResponse>())!;
    }

    public static async Task<GoalResponse> CreateGoalAsync(
        HttpClient client, Guid memberId, DateOnly? goalDate = null, string? title = null)
    {
        var request = new CreateGoalRequest(goalDate ?? DateOnly.FromDateTime(DateTime.UtcNow), title ?? "Goal", null);
        var response = await client.PostAsJsonAsync($"/api/members/{memberId}/goals", request);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<GoalResponse>(TestJsonOptions.Default))!;
    }
}
