namespace OracleGym;

public static class FullTableScanEndpoints
{
    public static void MapFullTableScan(this IEndpointRouteBuilder app)
    {
        // సమస్య: customer కి index లేని table.
        app.MapGet("/api/scan/issue", async (string customer, ScanQueries db) =>
            Results.Ok(await db.GetWithoutIndexAsync(customer)));

        // Fix: అదే data, customer కి index ఉన్న table.
        app.MapGet("/api/scan/fixed", async (string customer, ScanQueries db) =>
            Results.Ok(await db.GetWithIndexAsync(customer)));

        // రుజువు: రెండింటి plan, ఒక్కో call కి చదివిన blocks, సగటు సమయం.
        app.MapGet("/api/scan/proof", async (ScanQueries db) => Results.Ok(await db.GetProofAsync()));
    }
}
