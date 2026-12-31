namespace OracleGym;

public static class StaleStatisticsEndpoints
{
    public static void MapStaleStatistics(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/stats/issue", async (StatsQueries db) => Results.Ok(await db.GetWithOldStatsAsync()));
        app.MapGet("/api/stats/fixed", async (StatsQueries db) => Results.Ok(await db.GetWithNewStatsAsync()));
        app.MapGet("/api/stats/proof", async (ProofQueries proof, StatsQueries stats) =>
            Results.Ok(new { Tables = await stats.GetTableStatsAsync(), Sqls = await proof.GetProofAsync("stats") }));
    }
}
