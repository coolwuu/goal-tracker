using System.Data;
using Dapper;
using GoalTracker.Api.Domain.Entities;

namespace GoalTracker.Api.Data.Repositories;

/// <summary>
/// Backs the read-only manager overview: every team, its members, and each
/// member's goals for a given date. Populates the existing entity navigation
/// collections (Team.Members, Member.Goals) from the SP's three flat result
/// sets so the controller can keep reusing <c>OverviewMappings.ToOverviewResponse</c>
/// unchanged.
/// </summary>
public class OverviewRepository(IDbConnectionFactory connectionFactory)
{
    public async Task<IReadOnlyList<Team>> GetByDateAsync(DateOnly date, CancellationToken cancellationToken)
    {
        using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        var command = new CommandDefinition(
            StoredProcedureNames.OverviewGetByDate,
            new { Date = date },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);

        using var multi = await connection.QueryMultipleAsync(command);

        var teams = (await multi.ReadAsync<Team>()).ToList();
        var members = (await multi.ReadAsync<Member>()).ToList();
        var goals = (await multi.ReadAsync<Goal>()).ToList();

        var membersByTeam = members.ToLookup(m => m.TeamId);
        var goalsByMember = goals.ToLookup(g => g.MemberId);

        foreach (var team in teams)
        {
            foreach (var member in membersByTeam[team.Id])
            {
                foreach (var goal in goalsByMember[member.Id])
                {
                    member.Goals.Add(goal);
                }

                team.Members.Add(member);
            }
        }

        return teams;
    }
}
