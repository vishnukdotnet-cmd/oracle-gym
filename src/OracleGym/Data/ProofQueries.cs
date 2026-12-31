using Oracle.ManagedDataAccess.Client;

namespace OracleGym;

public record SqlProof(string Api, string Sql, string Plan, string? Predicates, long Executions,
    decimal RowsPerCall, decimal? EstimatedRows, decimal BlocksPerCall, decimal AvgMs);

// రుజువు (challenges 3 నుంచి 9): ఈ tag ఉన్న SQLs కి Oracle వాడిన plan, ఒక్కో call కి చదివిన blocks, సగటు సమయం.
// నేర్చుకునేటప్పుడు దీన్ని వదిలేయవచ్చు. ముందు Challenges folder లోని code చదవండి.
public class ProofQueries(OracleDb db)
{
    public async Task<List<SqlProof>> GetProofAsync(string tag)
    {
        const string sql = """
            SELECT /* sql_proof */
                   CASE WHEN s.sql_text LIKE '%' || :tag || '_issue%' THEN 'issue'
                        WHEN s.sql_text LIKE '%' || :tag || '_bulk%' THEN 'bulk' ELSE 'fixed' END AS api,
                   SUBSTR(s.sql_text, 1, 120) AS sql_text,
                   (SELECT LISTAGG(TRIM(p.operation || ' ' || p.options) || ' ' || p.object_name, ', ')
                               WITHIN GROUP (ORDER BY p.id)
                    FROM v$sql_plan p
                    WHERE p.sql_id = s.sql_id AND p.plan_hash_value = s.plan_hash_value AND p.object_name IS NOT NULL
                      AND p.child_number = (SELECT MIN(x.child_number) FROM v$sql_plan x
                                            WHERE x.sql_id = s.sql_id AND x.plan_hash_value = s.plan_hash_value)) AS plan,
                   (SELECT LISTAGG(COALESCE(p.access_predicates, p.filter_predicates), ' ; ')
                               WITHIN GROUP (ORDER BY p.id)
                    FROM v$sql_plan p
                    WHERE p.sql_id = s.sql_id AND p.plan_hash_value = s.plan_hash_value AND p.object_name IS NOT NULL
                      AND p.child_number = (SELECT MIN(x.child_number) FROM v$sql_plan x
                                            WHERE x.sql_id = s.sql_id AND x.plan_hash_value = s.plan_hash_value)) AS predicates,
                   s.executions,
                   ROUND(s.rows_processed / s.executions, 1) AS rows_per_call,
                   (SELECT MAX(p.cardinality) FROM v$sql_plan p
                    WHERE p.sql_id = s.sql_id AND p.plan_hash_value = s.plan_hash_value AND p.object_name IS NOT NULL) AS estimated_rows,
                   ROUND(s.buffer_gets / s.executions, 1) AS blocks_per_call,
                   ROUND(s.elapsed_time / s.executions / 1000, 2) AS avg_ms
            FROM v$sqlstats s
            WHERE (s.sql_text LIKE '%' || :tag || '_issue%' OR s.sql_text LIKE '%' || :tag || '_fixed%'
                   OR s.sql_text LIKE '%' || :tag || '_bulk%')
              AND s.sql_text NOT LIKE 'DECLARE%'
              AND s.executions > 0
            ORDER BY DECODE(api, 'issue', 1, 'fixed', 2, 3), s.executions
            """;

        await using var connection = await db.OpenAsync();
        await using var command = new OracleCommand(sql, connection) { BindByName = true };
        command.Parameters.Add(new OracleParameter("tag", OracleDbType.Varchar2) { Value = tag });

        var rows = new List<SqlProof>();
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            rows.Add(new SqlProof(
                reader.GetString(0),
                reader.GetString(1),
                reader.IsDBNull(2) ? "" : reader.GetString(2),
                reader.IsDBNull(3) ? null : reader.GetString(3),
                reader.GetInt64(4),
                reader.GetDecimal(5),
                reader.IsDBNull(6) ? null : reader.GetDecimal(6),
                reader.GetDecimal(7),
                reader.GetDecimal(8)));
        return rows;
    }
}
