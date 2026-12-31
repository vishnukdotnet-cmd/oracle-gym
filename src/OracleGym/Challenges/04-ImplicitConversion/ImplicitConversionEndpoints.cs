namespace OracleGym;

public static class ImplicitConversionEndpoints
{
    public static void MapImplicitConversion(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/phone/issue", async (long phone, PhoneQueries db) => Results.Ok(await db.GetWithNumberAsync(phone)));
        app.MapGet("/api/phone/fixed", async (string phone, PhoneQueries db) => Results.Ok(await db.GetWithStringAsync(phone)));
        app.MapGet("/api/phone/proof", async (ProofQueries proof) => Results.Ok(await proof.GetProofAsync("phone")));
    }
}
