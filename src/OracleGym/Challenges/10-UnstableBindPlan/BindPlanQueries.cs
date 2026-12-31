using System.Diagnostics;
using Oracle.ManagedDataAccess.Client;

namespace OracleGym;

public record BindStep(int Call, string Status, int Rows, double Milliseconds, int ChildCursor, string Plan, long BlocksRead);
public record BindResult(string Sql, List<BindStep> Calls);
public record ChildCursor(int Number, long Executions, long Blocks, string Plan);

// Challenge 10: Unstable bind plan. 500,000 orders లో OPEN 50 మాత్రమే.
// ఒక API call లోనే ఒకే SQL ని మూడుసార్లు నడుపుతాం: మొదటి status ఒకసారి, రెండో status రెండుసార్లు.
public class BindPlanQueries(OracleDb db)
{
    // సమస్య: మొదటి value కి ఎంచుకున్న plan నే రెండో value కి కూడా వాడుతుంది.
    public Task<BindResult> RunSharedPlanAsync(string first)
    {
        var run = NewRunNumber();
        return RunAsync($"SELECT /* bind_issue run_{run} */ COUNT(*), SUM(amount) FROM orders_skewed WHERE status = :status", run, first);
    }

    // Fix: ప్రతి value కి దానికి తగిన plan చూడమని BIND_AWARE చెప్తుంది. దీనికి status మీద histogram ఉండాలి.
    public Task<BindResult> RunBindAwareAsync(string first)
    {
        var run = NewRunNumber();
        return RunAsync($"SELECT /*+ BIND_AWARE */ /* bind_fixed run_{run} */ COUNT(*), SUM(amount) FROM orders_skewed WHERE status = :status", run, first);
    }

    // SQL లో కొత్త number ఉంటే Oracle కి అది కొత్త SQL. అందుకే ప్రతి API call కొత్తగా plan ఎంచుకోవడంతో మొదలవుతుంది.
    private static string NewRunNumber() => Guid.NewGuid().ToString("N").Substring(0, 8);

    private async Task<BindResult> RunAsync(string sql, string run, string first)
    {
        var second = first == "OPEN" ? "CLOSED" : "OPEN";
        string[] statuses = [first, second, second];

        var steps = new List<BindStep>();
        var before = new List<ChildCursor>();        // మొదటి call కి ముందు ఈ SQL కి plans ఏమీ లేవు
        foreach (var status in statuses)
        {
            var timer = Stopwatch.StartNew();
            var rows = await CountRowsAsync(sql, status);
            var ms = Math.Round(timer.Elapsed.TotalMilliseconds, 1);

            // Executions పెరిగిన child cursor నే ఈ call వాడింది.
            var after = await GetChildCursorsAsync(run);
            foreach (var cursor in after)
            {
                var old = before.Find(c => c.Number == cursor.Number) ?? new ChildCursor(cursor.Number, 0, 0, "");
                if (cursor.Executions > old.Executions)
                    steps.Add(new BindStep(steps.Count + 1, status, rows, ms, cursor.Number, cursor.Plan, cursor.Blocks - old.Blocks));
            }
            before = after;
        }
        return new BindResult(sql, steps);
    }

    private async Task<int> CountRowsAsync(string sql, string status)
    {
        await using var connection = await db.OpenAsync();
        await using var command = new OracleCommand(sql, connection) { BindByName = true };
        // ODP.NET పాత statement ని దాచుకుని నేరుగా నడిపితే, Oracle plan ని మళ్లీ చూసుకోదు. అందుకే దాచవద్దని చెప్తున్నాం.
        command.AddToStatementCache = false;
        command.Parameters.Add(new OracleParameter("status", OracleDbType.Varchar2, 10) { Value = status });

        await using var reader = await command.ExecuteReaderAsync();
        var count = 0;
        while (await reader.ReadAsync()) count = reader.GetInt32(0);     // మొదటి column: COUNT(*)
        return count;
    }

    // ఈ SQL కి ఉన్న child cursors. ఒక్కో plan కి ఒక child cursor ఉంటుంది.
    private async Task<List<ChildCursor>> GetChildCursorsAsync(string run)
    {
        const string sql = """
            SELECT /* bind_check */ s.child_number, s.executions, s.buffer_gets,
                   (SELECT MAX(p.operation || ' ' || p.options) KEEP (DENSE_RANK LAST ORDER BY p.id) FROM v$sql_plan p
                    WHERE p.sql_id = s.sql_id AND p.child_number = s.child_number) AS plan
            FROM v$sql s WHERE s.sql_text LIKE '%run_' || :run || '%'
            """;

        await using var connection = await db.OpenAsync();
        await using var command = new OracleCommand(sql, connection) { BindByName = true };
        command.Parameters.Add(new OracleParameter("run", OracleDbType.Varchar2, 8) { Value = run });
        await using var reader = await command.ExecuteReaderAsync();
        var cursors = new List<ChildCursor>();
        while (await reader.ReadAsync())
            cursors.Add(new ChildCursor(reader.GetInt32(0), reader.GetInt64(1), reader.GetInt64(2), reader.GetString(3)));
        return cursors;
    }
}
