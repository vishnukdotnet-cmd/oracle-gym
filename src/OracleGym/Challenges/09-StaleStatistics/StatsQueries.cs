using System.Diagnostics;
using Oracle.ManagedDataAccess.Client;

namespace OracleGym;

public record StatsResult(string SqlSentToOracle, double Milliseconds, int ActualRows, decimal TotalAmount);
public record TableStats(string Table, long RowsInStatistics, string? Stale, DateTime LastAnalyzed);

// Challenge 9: పాత statistics. రెండు tables లో data ఒకటే.
public class StatsQueries(OracleDb db)
{
    // సమస్య: statistics తీసుకున్నాక 100,000 కొత్త orders వచ్చాయి. Oracle కి వాటి గురించి తెలియదు.
    private const string IssueSql =
        "SELECT /* stats_issue */ COUNT(*), SUM(amount) FROM orders_old_stats WHERE order_date >= :from_date";

    // Fix: load తర్వాత DBMS_STATS తో statistics మళ్లీ తీసుకున్నాం. Query మారలేదు.
    private const string FixedSql =
        "SELECT /* stats_fixed */ COUNT(*), SUM(amount) FROM orders_new_stats WHERE order_date >= :from_date";

    public Task<StatsResult> GetWithOldStatsAsync() => RunAsync(IssueSql);
    public Task<StatsResult> GetWithNewStatsAsync() => RunAsync(FixedSql);

    private async Task<StatsResult> RunAsync(string sql)
    {
        await using var connection = await db.OpenAsync();
        await using var command = new OracleCommand(sql, connection) { BindByName = true };
        command.Parameters.Add(new OracleParameter("from_date", OracleDbType.Date) { Value = new DateTime(2026, 12, 1) });

        var timer = Stopwatch.StartNew();
        await using var reader = await command.ExecuteReaderAsync();
        await reader.ReadAsync();                    // COUNT, SUM కాబట్టి ఒక్క row మాత్రమే వస్తుంది
        var ms = Math.Round(timer.Elapsed.TotalMilliseconds, 1);
        return new StatsResult(sql, ms, reader.GetInt32(0), reader.GetDecimal(1));
    }

    // Oracle తన statistics లో ఎన్ని rows ఉన్నాయనుకుంటోంది, అవి పాతబడ్డాయా.
    public async Task<List<TableStats>> GetTableStatsAsync()
    {
        const string sql = """
            SELECT table_name, num_rows, stale_stats, last_analyzed FROM user_tab_statistics
            WHERE table_name IN ('ORDERS_OLD_STATS', 'ORDERS_NEW_STATS') ORDER BY table_name DESC
            """;

        await using var connection = await db.OpenAsync();
        await using var command = new OracleCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync();
        var tables = new List<TableStats>();
        while (await reader.ReadAsync())
            tables.Add(new TableStats(reader.GetString(0), reader.GetInt64(1),
                reader.IsDBNull(2) ? null : reader.GetString(2), reader.GetDateTime(3)));
        return tables;
    }
}
