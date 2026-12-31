using System.Diagnostics;
using Oracle.ManagedDataAccess.Client;

namespace OracleGym;

public record ForeignKeyResult(string Delete, bool Blocked, double DeleteMilliseconds, string Note);

// Challenge 8: Foreign key కి index లేదు.
// Session A: order 1 లోని ఒక item ని update చేసి, 2 seconds commit చేయకుండా ఉంచుతుంది.
// Session B: సంబంధం లేని order 50001 (items లేవు) ని delete చేస్తుంది. అది ఆగుతుందా?
// చివర రెండూ rollback, కాబట్టి data మారదు.
public class ForeignKeyQueries(OracleDb db)
{
    public Task<ForeignKeyResult> DeleteWithoutIndexAsync() => RunAsync(
        "UPDATE fk_items_no_index SET qty = qty WHERE id = 1",
        "DELETE /* fk_issue */ FROM fk_orders_no_index WHERE id = 50001");

    public Task<ForeignKeyResult> DeleteWithIndexAsync() => RunAsync(
        "UPDATE fk_items_with_index SET qty = qty WHERE id = 1",
        "DELETE /* fk_fixed */ FROM fk_orders_with_index WHERE id = 50001");

    private async Task<ForeignKeyResult> RunAsync(string childUpdate, string parentDelete)
    {
        // Session A: child row ని update చేసి, commit చేయకుండా ఉంచుతుంది.
        await using var sessionA = await db.OpenAsync();
        await using var transactionA = sessionA.BeginTransaction();
        await using var update = new OracleCommand(childUpdate, sessionA);
        await update.ExecuteNonQueryAsync();

        // Session B: delete ని వేరే thread లో మొదలుపెడతాం, ఎందుకంటే అది ఆగిపోవచ్చు.
        await using var sessionB = await db.OpenAsync();
        await using var transactionB = sessionB.BeginTransaction();
        await using var delete = new OracleCommand(parentDelete, sessionB);
        var timer = Stopwatch.StartNew();
        var deleting = Task.Run(() =>
        {
            delete.ExecuteNonQuery();
            timer.Stop();
        });

        // Delete పూర్తయ్యేదాకా లేదా 2 seconds, ఏది ముందైతే అది. అప్పటికీ పూర్తి కాకపోతే ఆగినట్టే.
        await Task.WhenAny(deleting, Task.Delay(2000));
        var blocked = !deleting.IsCompleted;

        await transactionA.RollbackAsync();          // Session A వదిలేశాకే ఆగిన delete ముందుకు వెళ్తుంది
        await deleting;
        await transactionB.RollbackAsync();

        var ms = Math.Round(timer.Elapsed.TotalMilliseconds, 1);
        var note = blocked ? "Session A వదిలేదాకా delete ఆగింది" : "Session A తో సంబంధం లేకుండా delete అయింది";
        return new ForeignKeyResult(parentDelete, blocked, ms, note);
    }
}
