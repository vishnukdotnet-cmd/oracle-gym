using System.Diagnostics;
using Oracle.ManagedDataAccess.Client;

namespace OracleGym;

public record PageRow(int Id, string Customer);
public record PageResult(string SqlSentToOracle, double Milliseconds, long BlocksRead, List<PageRow> Rows);

// Challenge 6: Deep OFFSET paging. ఒక్కో page కి 20 rows.
public class PagingQueries(OracleDb db)
{
    // సమస్య: OFFSET ముందున్న rows అన్నీ చదివి వదిలేస్తుంది.
    // FIRST_ROWS(20): "మొదటి 20 rows త్వరగా కావాలి". అది లేకపోతే మన Oracle page 1 కి కూడా table మొత్తం చదివింది.
    private const string IssueSql =
        "SELECT /*+ FIRST_ROWS(20) */ /* page_issue */ id, customer FROM orders_by_date ORDER BY id OFFSET :skip ROWS FETCH NEXT 20 ROWS ONLY";

    // Fix (keyset): ముందు page లోని చివరి id తర్వాత నుంచి మొదలు.
    private const string FixedSql =
        "SELECT /* page_fixed */ id, customer FROM orders_by_date WHERE id > :last_id ORDER BY id FETCH FIRST 20 ROWS ONLY";

    public Task<PageResult> GetWithOffsetAsync(int page) => RunAsync(IssueSql, "skip", (page - 1) * 20);
    public Task<PageResult> GetWithKeysetAsync(int lastId) => RunAsync(FixedSql, "last_id", lastId);

    private async Task<PageResult> RunAsync(string sql, string name, int value)
    {
        await using var connection = await db.OpenAsync();
        await using var command = new OracleCommand(sql, connection) { BindByName = true };
        command.Parameters.Add(new OracleParameter(name, OracleDbType.Int32) { Value = value });

        var blocksBefore = await BlocksSoFarAsync(connection, sql);

        var timer = Stopwatch.StartNew();
        await using var reader = await command.ExecuteReaderAsync();
        var rows = new List<PageRow>();
        while (await reader.ReadAsync())
            rows.Add(new PageRow(reader.GetInt32(0), reader.GetString(1)));
        var ms = Math.Round(timer.Elapsed.TotalMilliseconds, 1);

        var blocksAfter = await BlocksSoFarAsync(connection, sql);
        return new PageResult(sql, ms, blocksAfter - blocksBefore, rows);
    }

    // ఈ SQL ఇప్పటిదాకా చదివిన blocks. Query ముందు, తర్వాత చూస్తే ఆ ఒక్క call వి తెలుస్తాయి.
    private static async Task<long> BlocksSoFarAsync(OracleConnection connection, string sql)
    {
        await using var command = new OracleCommand(
            "SELECT /* page_check */ NVL(SUM(buffer_gets), 0) FROM v$sql WHERE sql_text = :sql", connection);
        command.Parameters.Add(new OracleParameter("sql", OracleDbType.Varchar2) { Value = sql });
        return Convert.ToInt64(await command.ExecuteScalarAsync());
    }
}
