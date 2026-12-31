using System.Diagnostics;
using Oracle.ManagedDataAccess.Client;

namespace OracleGym;

public record ScanResult(string SqlSentToOracle, double Milliseconds, List<Order> Orders);
public record ScanProof(string Api, string Plan, long Executions, decimal BlocksReadPerCall, decimal AvgMs);

// Challenge 2: Full table scan.
public class ScanQueries(OracleDb db)
{
    // సమస్య: customer కి index లేదు. 10 rows కోసం Oracle 500,000 rows చదువుతుంది.
    private const string IssueSql =
        "SELECT /* scan_issue */ id, customer, amount FROM orders_no_index WHERE customer = :customer ORDER BY id";

    // Fix: query అదే. Table లో customer కి index ఉంది, కాబట్టి ఆ 10 rows దగ్గరికే నేరుగా వెళ్తుంది.
    private const string FixedSql =
        "SELECT /* scan_fixed */ id, customer, amount FROM orders_with_index WHERE customer = :customer ORDER BY id";

    public Task<ScanResult> GetWithoutIndexAsync(string customer) => RunAsync(IssueSql, customer);
    public Task<ScanResult> GetWithIndexAsync(string customer) => RunAsync(FixedSql, customer);

    // రుజువు: Oracle ఏ plan వాడింది, ఒక్కో call కి ఎన్ని blocks (8 KB ముక్కలు) చదివింది.
    public async Task<List<ScanProof>> GetProofAsync()
    {
        const string sql = """
            SELECT /* scan_proof */
                   CASE WHEN s.sql_text LIKE '%scan_issue%' THEN 'issue' ELSE 'fixed' END AS api,
                   (SELECT LISTAGG(p.operation || ' ' || p.options || ' ' || p.object_name, ' <- ')
                               WITHIN GROUP (ORDER BY p.id)
                    FROM v$sql_plan p
                    WHERE p.sql_id = s.sql_id AND p.plan_hash_value = s.plan_hash_value
                      AND p.child_number = (SELECT MIN(x.child_number) FROM v$sql_plan x
                                            WHERE x.sql_id = s.sql_id AND x.plan_hash_value = s.plan_hash_value)
                      AND p.object_name IS NOT NULL) AS plan,
                   s.executions,
                   ROUND(s.buffer_gets / NULLIF(s.executions, 0), 1) AS blocks_per_call,
                   ROUND(s.elapsed_time / NULLIF(s.executions, 0) / 1000, 2) AS avg_ms
            FROM v$sqlstats s
            WHERE (s.sql_text LIKE 'SELECT /* scan_issue */%' OR s.sql_text LIKE 'SELECT /* scan_fixed */%')
              AND s.executions > 0
            ORDER BY 1 DESC
            """;

        await using var connection = await db.OpenAsync();
        await using var command = new OracleCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync();
        var rows = new List<ScanProof>();
        while (await reader.ReadAsync())
            rows.Add(new ScanProof(reader.GetString(0), reader.IsDBNull(1) ? "" : reader.GetString(1),
                reader.GetInt64(2), reader.GetDecimal(3), reader.GetDecimal(4)));
        return rows;
    }

    private async Task<ScanResult> RunAsync(string sql, string customer)
    {
        await using var connection = await db.OpenAsync();
        await using var command = new OracleCommand(sql, connection) { BindByName = true };
        command.Parameters.Add(new OracleParameter("customer", OracleDbType.Varchar2, 50) { Value = customer });

        var timer = Stopwatch.StartNew();
        await using var reader = await command.ExecuteReaderAsync();
        var orders = new List<Order>();
        while (await reader.ReadAsync())
            orders.Add(new Order(reader.GetInt32(0), reader.GetString(1), reader.GetDecimal(2)));
        return new ScanResult(sql, Math.Round(timer.Elapsed.TotalMilliseconds, 1), orders);
    }
}
