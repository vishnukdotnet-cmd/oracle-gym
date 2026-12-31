namespace OracleGym;

public static class DeepOffsetPagingEndpoints
{
    public static void MapDeepOffsetPaging(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/page/issue", async (int page, PagingQueries db) => Results.Ok(await db.GetWithOffsetAsync(page)));
        app.MapGet("/api/page/fixed", async (int lastId, PagingQueries db) => Results.Ok(await db.GetWithKeysetAsync(lastId)));
        app.MapGet("/api/page/proof", async (ProofQueries proof) => Results.Ok(await proof.GetProofAsync("page")));
    }
}
