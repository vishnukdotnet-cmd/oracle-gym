namespace OracleGym;

public static class UnstableBindPlanEndpoints
{
    public static void MapUnstableBindPlan(this IEndpointRouteBuilder app)
    {
        // ఒక్కో call కి plan, blocks result లోనే వస్తాయి.
        app.MapGet("/api/bind/issue", async (string? first, BindPlanQueries db) => Results.Ok(await db.RunSharedPlanAsync(Status(first))));
        app.MapGet("/api/bind/fixed", async (string? first, BindPlanQueries db) => Results.Ok(await db.RunBindAwareAsync(Status(first))));
    }

    private static string Status(string? first) => first == "OPEN" ? "OPEN" : "CLOSED";
}
