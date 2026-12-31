using Oracle.ManagedDataAccess.Client;

namespace OracleGym;

public record Order(int Id, string Customer, decimal Amount);
public record QueryResult(string SqlSentToOracle, List<Order> Orders);
public record CachedSql(string Api, string SqlId, long ChildCursors, long Executions, decimal AvgHardParseMs, string SqlText);

public class OrderQueries(OracleDb db)
{
    // సమస్య: ప్రతి id కి ఒక parameter.
    // 2 ids: IN (:p0, :p1)      5 ids: IN (:p0, :p1, :p2, :p3, :p4)
    // Text వేరు కాబట్టి Oracle కి ఇవి వేర్వేరు SQLs, ప్రతిదానికీ hard parse.
    public async Task<QueryResult> GetWithInListAsync(int[] ids)
    {
        var names = string.Join(", ", ids.Select((_, i) => $":p{i}"));
        var sql = $"SELECT /* demo_issue */ o.id, o.customer, o.amount FROM orders o WHERE o.id IN ({names}) ORDER BY o.id";

        var parameters = ids.Select((id, i) => new OracleParameter($"p{i}", OracleDbType.Int32) { Value = id });
        return await RunAsync(sql, parameters);
    }

    // Fix: అన్ని ids ఒకే string parameter లో. Oracle లోపల CTE దాన్ని rows గా విడగొడుతుంది.
    private const int MaxLength = 4000;

    private const string FixedSql = """
        WITH ids AS (
            SELECT DISTINCT TO_NUMBER(TRIM(REGEXP_SUBSTR(:ids, '[^,]+', 1, LEVEL))) AS id
            FROM dual
            CONNECT BY LEVEL <= REGEXP_COUNT(:ids, ',') + 1
        )
        SELECT /* demo_fixed */ o.id, o.customer, o.amount
        FROM orders o
        JOIN ids i ON i.id = o.id
        ORDER BY o.id
        """;

    public async Task<QueryResult> GetWithSplitCteAsync(int[] ids)
    {
        // Oracle string bind ని పొడవు బట్టి 32, 128, 2000, 4000 bytes గుంపులుగా చూస్తుంది.
        // గుంపు మారితే SQL text అదే అయినా కొత్త child cursor (మళ్లీ hard parse) వస్తుంది.
        // అందుకే spaces తో ఎప్పుడూ 4000 పొడవు చేస్తున్నాం. 4000 దాటే list కి ఈ పద్ధతి సరిపోదు.
        var value = string.Join(",", ids).PadRight(MaxLength);
        var parameter = new OracleParameter("ids", OracleDbType.Varchar2, MaxLength) { Value = value };
        return await RunAsync(FixedSql, [parameter]);
    }

    public async Task<List<CachedSql>> GetSqlCacheAsync()
    {
        const string sql = """
            SELECT /* cache_reader */
                   CASE WHEN s.sql_text LIKE '%demo_issue%' THEN 'issue' ELSE 'fixed' END AS api,
                   s.sql_id,
                   s.version_count,
                   s.executions,
                   ROUND(s.avg_hard_parse_time / 1000, 2) AS avg_hard_parse_ms,
                   s.sql_text
            FROM v$sqlstats s
            WHERE (s.sql_text LIKE '%demo_issue%' OR s.sql_text LIKE '%demo_fixed%')
              AND s.sql_text NOT LIKE '%cache_reader%'
            ORDER BY 1 DESC, LENGTH(s.sql_text)
            """;

        await using var connection = await db.OpenAsync();
        await using var command = new OracleCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync();
        var rows = new List<CachedSql>();
        while (await reader.ReadAsync())
            rows.Add(new CachedSql(reader.GetString(0), reader.GetString(1), reader.GetInt64(2),
                reader.GetInt64(3), reader.GetDecimal(4), reader.GetString(5)));
        return rows;
    }

    private async Task<QueryResult> RunAsync(string sql, IEnumerable<OracleParameter> parameters)
    {
        await using var connection = await db.OpenAsync();
        // BindByName: ODP.NET default గా వరుస క్రమంలో bind చేస్తుంది; :ids రెండుసార్లు ఉంది కాబట్టి పేరుతో కావాలి.
        await using var command = new OracleCommand(sql, connection) { BindByName = true };
        command.Parameters.AddRange(parameters.ToArray());
        await using var reader = await command.ExecuteReaderAsync();
        var orders = new List<Order>();
        while (await reader.ReadAsync())
            orders.Add(new Order(reader.GetInt32(0), reader.GetString(1), reader.GetDecimal(2)));
        return new QueryResult(sql, orders);
    }
}
