namespace OracleGym;

public static class ForeignKeyIndexEndpoints
{
    public static void MapForeignKeyIndex(this IEndpointRouteBuilder app)
    {
        // చివర rollback, data మారదు.
        app.MapGet("/api/fk/issue", async (ForeignKeyQueries db) => Results.Ok(await db.DeleteWithoutIndexAsync()));
        app.MapGet("/api/fk/fixed", async (ForeignKeyQueries db) => Results.Ok(await db.DeleteWithIndexAsync()));
        app.MapGet("/api/fk/proof", async (ProofQueries proof) => Results.Ok(await proof.GetProofAsync("fk")));
    }
}
