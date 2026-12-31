namespace OracleGym;

public static class RowByRowDmlEndpoints
{
    public static void MapRowByRowDml(this IEndpointRouteBuilder app)
    {
        // చివర rollback, data మారదు.
        app.MapGet("/api/dml/issue", async (DmlQueries db) => Results.Ok(await db.UpdateRowByRowAsync()));
        app.MapGet("/api/dml/fixed", async (DmlQueries db) => Results.Ok(await db.UpdateWithOneSqlAsync()));
        app.MapGet("/api/dml/bulk", async (DmlQueries db) => Results.Ok(await db.UpdateWithForallAsync()));
        app.MapGet("/api/dml/proof", async (ProofQueries proof) => Results.Ok(await proof.GetProofAsync("dml")));
    }
}
