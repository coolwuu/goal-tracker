using System.Data;
using Dapper;
using GoalTracker.Api.Domain.Entities;

namespace GoalTracker.Api.Data.Repositories;

public class MemberRepository(IDbConnectionFactory connectionFactory)
{
    public async Task<Member> CreateAsync(Guid teamId, string displayName, string email, CancellationToken cancellationToken)
    {
        using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        var command = new CommandDefinition(
            StoredProcedureNames.MemberCreate,
            new { Id = Guid.NewGuid(), TeamId = teamId, DisplayName = displayName, Email = email },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);

        return await connection.QuerySingleAsync<Member>(command);
    }

    public async Task<IReadOnlyList<Member>> GetByTeamAsync(Guid teamId, CancellationToken cancellationToken)
    {
        using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        var command = new CommandDefinition(
            StoredProcedureNames.MemberGetByTeam,
            new { TeamId = teamId },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);

        var members = await connection.QueryAsync<Member>(command);
        return members.ToList();
    }

    public async Task<Member?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        var command = new CommandDefinition(
            StoredProcedureNames.MemberGetById,
            new { Id = id },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);

        return await connection.QuerySingleOrDefaultAsync<Member>(command);
    }
}
