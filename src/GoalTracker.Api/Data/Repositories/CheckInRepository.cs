using System.Data;
using Dapper;
using GoalTracker.Api.Domain.Entities;

namespace GoalTracker.Api.Data.Repositories;

public class CheckInRepository(IDbConnectionFactory connectionFactory)
{
    public async Task<CheckIn> CreateAsync(Guid goalId, string note, int progressPercent, CancellationToken cancellationToken)
    {
        using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        var command = new CommandDefinition(
            StoredProcedureNames.CheckInCreate,
            new { Id = Guid.NewGuid(), GoalId = goalId, Note = note, ProgressPercent = progressPercent },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);

        return await connection.QuerySingleAsync<CheckIn>(command);
    }

    public async Task<IReadOnlyList<CheckIn>> GetByGoalAsync(Guid goalId, CancellationToken cancellationToken)
    {
        using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        var command = new CommandDefinition(
            StoredProcedureNames.CheckInGetByGoal,
            new { GoalId = goalId },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);

        var checkIns = await connection.QueryAsync<CheckIn>(command);
        return checkIns.ToList();
    }
}
