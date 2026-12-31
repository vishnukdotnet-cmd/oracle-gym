namespace OracleGym;

public static class FunctionOnColumnEndpoints
{
    public static void MapFunctionOnColumn(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/date/issue", async (DateOnly day, DateQueries db) => Results.Ok(await db.GetWithTruncAsync(day)));
        app.MapGet("/api/date/fixed", async (DateOnly day, DateQueries db) => Results.Ok(await db.GetWithRangeAsync(day)));
        app.MapGet("/api/date/proof", async (ProofQueries proof) => Results.Ok(await proof.GetProofAsync("date")));
    }
}
