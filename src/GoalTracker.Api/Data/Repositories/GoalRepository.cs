using System.Data;
using Dapper;
using GoalTracker.Api.Domain.Entities;
using GoalTracker.Api.Domain.Enums;

namespace GoalTracker.Api.Data.Repositories;

public class GoalRepository(IDbConnectionFactory connectionFactory)
{
    public async Task<Goal> CreateAsync(
        Guid memberId, DateOnly goalDate, string title, string? description, CancellationToken cancellationToken)
    {
        using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        var command = new CommandDefinition(
            StoredProcedureNames.GoalCreate,
            new { Id = Guid.NewGuid(), MemberId = memberId, GoalDate = goalDate, Title = title, Description = description },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);

        return await connection.QuerySingleAsync<Goal>(command);
    }

    public async Task<IReadOnlyList<Goal>> GetByMemberAsync(Guid memberId, DateOnly? goalDate, CancellationToken cancellationToken)
    {
        using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        var command = new CommandDefinition(
            StoredProcedureNames.GoalGetByMember,
            new { MemberId = memberId, GoalDate = goalDate },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);

        var goals = await connection.QueryAsync<Goal>(command);
        return goals.ToList();
    }

    public async Task<Goal?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        var command = new CommandDefinition(
            StoredProcedureNames.GoalGetById,
            new { Id = id },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);

        return await connection.QuerySingleOrDefaultAsync<Goal>(command);
    }

    public async Task<Goal?> UpdateAsync(Guid id, string title, string? description, CancellationToken cancellationToken)
    {
        using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        var command = new CommandDefinition(
            StoredProcedureNames.GoalUpdate,
            new { Id = id, Title = title, Description = description },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);

        return await connection.QuerySingleOrDefaultAsync<Goal>(command);
    }

    public async Task<Goal> UpdateStatusAsync(Guid id, GoalStatus expectedFrom, GoalStatus status, CancellationToken cancellationToken)
    {
        using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        var command = new CommandDefinition(
            StoredProcedureNames.GoalUpdateStatus,
            // Passed as a string, not the enum, so Dapper writes the VARCHAR(20)
            // parameter as 'Planned'/'InProgress'/etc rather than the enum's
            // underlying int (its default parameter-binding behavior for enums).
            new { Id = id, Status = status.ToString(), ExpectedFrom = expectedFrom.ToString() },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);

        return await connection.QuerySingleAsync<Goal>(command);
    }
}
