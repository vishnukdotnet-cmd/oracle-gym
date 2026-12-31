namespace OracleGym;

public static class InListEndpoints
{
    public static void MapInList(this IEndpointRouteBuilder app)
    {
        // సమస్య. ids count మారితే SQL text మారుతుంది.
        app.MapGet("/api/orders/issue", async (string ids, OrderQueries db) =>
            Results.Ok(await db.GetWithInListAsync(ToNumbers(ids))));

        // Fix. ఎన్ని ids వచ్చినా SQL text ఒక్కటే.
        app.MapGet("/api/orders/fixed", async (string ids, OrderQueries db) =>
            Results.Ok(await db.GetWithSplitCteAsync(ToNumbers(ids))));

        // రుజువు: పై రెండు APIs వల్ల Oracle shared pool లో ఉన్న SQLs.
        app.MapGet("/api/sql-cache", async (OrderQueries db) => Results.Ok(await db.GetSqlCacheAsync()));
    }

    // "1,2,3" అనే string ని 1, 2, 3 అనే numbers గా మారుస్తుంది.
    private static int[] ToNumbers(string ids) => ids.Split(',').Select(int.Parse).ToArray();
}
