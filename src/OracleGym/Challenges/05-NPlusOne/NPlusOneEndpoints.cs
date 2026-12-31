namespace OracleGym;

public static class NPlusOneEndpoints
{
    public static void MapNPlusOne(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/items/issue", async (string customer, ItemQueries db) => Results.Ok(await db.GetWithLoopAsync(customer)));
        app.MapGet("/api/items/fixed", async (string customer, ItemQueries db) => Results.Ok(await db.GetWithJoinAsync(customer)));
        app.MapGet("/api/items/proof", async (ProofQueries proof) => Results.Ok(await proof.GetProofAsync("items")));
    }
}
