using System.Data;
using System.Diagnostics;
using Oracle.ManagedDataAccess.Client;

namespace OracleGym;

public record DmlResult(string Method, double Milliseconds, int RowsUpdated, string Note);

// Challenge 7: Row-by-row DML. మూడు పద్ధతులూ అవే 50,000 rows ని update చేస్తాయి.
// చివర rollback చేస్తాం, కాబట్టి ఎన్నిసార్లు నడిపినా data అదే.
// PL/SQL మామూలు comments ని తీసేస్తుంది, అందుకే tag ని /*+ */ లో పెట్టాం. అది నిజమైన hint కాదు.
public class DmlQueries(OracleDb db)
{
    // సమస్య: ఒక్కో row కి ఒక UPDATE. 50,000 సార్లు PL/SQL నుంచి SQL engine కి వెళ్లి రావాలి.
    public Task<DmlResult> UpdateRowByRowAsync() => RunBlockAsync("FOR loop, ఒక్కో row కి ఒక UPDATE", """
        DECLARE
            l_count PLS_INTEGER := 0;
        BEGIN
            FOR r IN (SELECT id FROM dml_orders WHERE amount < 500) LOOP
                UPDATE /*+ dml_issue */ dml_orders SET status = 'SMALL' WHERE id = r.id;
                l_count := l_count + SQL%ROWCOUNT;
            END LOOP;
            :updated := l_count;
        END;
        """);

    // Fix 1: ఒకే UPDATE.
    public async Task<DmlResult> UpdateWithOneSqlAsync()
    {
        await using var connection = await db.OpenAsync();
        await using var transaction = connection.BeginTransaction();
        await using var command = new OracleCommand(
            "UPDATE /*+ dml_fixed */ dml_orders SET status = 'SMALL' WHERE amount < 500", connection);

        var timer = Stopwatch.StartNew();
        var updated = await command.ExecuteNonQueryAsync();
        var ms = Math.Round(timer.Elapsed.TotalMilliseconds, 1);

        await transaction.RollbackAsync();
        return new DmlResult("ఒకే UPDATE", ms, updated, "Rollback చేశాం, data మారలేదు");
    }

    // Fix 2: ఒకే SQL తో కుదరని logic ఉంటే BULK COLLECT + FORALL, 1000 చొప్పున.
    public Task<DmlResult> UpdateWithForallAsync() => RunBlockAsync("BULK COLLECT + FORALL, 1000 చొప్పున", """
        DECLARE
            CURSOR c IS SELECT id FROM dml_orders WHERE amount < 500;
            TYPE t_ids IS TABLE OF dml_orders.id%TYPE;
            l_ids   t_ids;
            l_count PLS_INTEGER := 0;
        BEGIN
            OPEN c;
            LOOP
                FETCH c BULK COLLECT INTO l_ids LIMIT 1000;
                EXIT WHEN l_ids.COUNT = 0;
                FORALL i IN 1 .. l_ids.COUNT
                    UPDATE /*+ dml_bulk */ dml_orders SET status = 'SMALL' WHERE id = l_ids(i);
                l_count := l_count + SQL%ROWCOUNT;
            END LOOP;
            CLOSE c;
            :updated := l_count;
        END;
        """);

    // PL/SQL block ని నడిపి, అది :updated లో ఇచ్చిన count ని చదువుతుంది.
    private async Task<DmlResult> RunBlockAsync(string method, string block)
    {
        await using var connection = await db.OpenAsync();
        await using var transaction = connection.BeginTransaction();
        await using var command = new OracleCommand(block, connection) { BindByName = true };
        var updated = new OracleParameter("updated", OracleDbType.Int32, ParameterDirection.Output);
        command.Parameters.Add(updated);

        var timer = Stopwatch.StartNew();
        await command.ExecuteNonQueryAsync();
        var ms = Math.Round(timer.Elapsed.TotalMilliseconds, 1);

        await transaction.RollbackAsync();
        return new DmlResult(method, ms, int.Parse(updated.Value.ToString()!), "Rollback చేశాం, data మారలేదు");
    }
}
