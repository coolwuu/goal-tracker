using System.Data;
using Dapper;

namespace GoalTracker.Api.Data;

/// <summary>
/// Dapper + Microsoft.Data.SqlClient don't reliably round-trip the BCL
/// <see cref="DateOnly"/> type against SQL Server DATE columns out of the box,
/// so we teach Dapper how via this minimal handler. Registering it for
/// <see cref="DateOnly"/> also covers nullable <c>DateOnly?</c> reads/writes -
/// Dapper's <c>AddTypeHandler</c> wires up both, and short-circuits null values
/// to DBNull before this handler ever sees them.
/// </summary>
public sealed class DateOnlyTypeHandler : SqlMapper.TypeHandler<DateOnly>
{
    public override DateOnly Parse(object value) => DateOnly.FromDateTime((DateTime)value);

    public override void SetValue(IDbDataParameter parameter, DateOnly value)
    {
        parameter.DbType = DbType.Date;
        parameter.Value = value.ToDateTime(TimeOnly.MinValue);
    }
}
