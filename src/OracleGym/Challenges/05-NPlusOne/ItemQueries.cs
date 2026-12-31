using System.Diagnostics;
using Oracle.ManagedDataAccess.Client;

namespace OracleGym;

public record ItemResult(int SqlCallsSent, double Milliseconds, int Orders, int Items);

// Challenge 5: N+1 queries.
public class ItemQueries(OracleDb db)
{
    private const string OrdersSql =
        "SELECT /* items_issue */ id FROM shop_orders WHERE customer = :customer";

    private const string ItemsSql =
        "SELECT /* items_issue */ product, qty FROM shop_order_items WHERE order_id = :order_id";

    // LEFT JOIN కాబట్టి items లేని orders కూడా వస్తాయి.
    private const string JoinSql = """
        SELECT /* items_fixed */ o.id, i.product, i.qty
        FROM shop_orders o LEFT JOIN shop_order_items i ON i.order_id = o.id
        WHERE o.customer = :customer
        """;

    // సమస్య: orders కి 1 query, తర్వాత ఒక్కో order కి ఇంకో query.
    public async Task<ItemResult> GetWithLoopAsync(string customer)
    {
        await using var connection = await db.OpenAsync();
        var timer = Stopwatch.StartNew();

        var orderIds = await GetOrderIdsAsync(connection, customer);     // 1 query
        var sqlCalls = 1;
        var items = 0;
        foreach (var orderId in orderIds)
        {
            items += await CountItemsAsync(connection, orderId);         // ఒక్కో order కి ఇంకో query
            sqlCalls++;
        }

        var ms = Math.Round(timer.Elapsed.TotalMilliseconds, 1);
        return new ItemResult(sqlCalls, ms, orderIds.Count, items);
    }

    // Fix: ఒకే join query.
    public async Task<ItemResult> GetWithJoinAsync(string customer)
    {
        await using var connection = await db.OpenAsync();
        await using var command = new OracleCommand(JoinSql, connection) { BindByName = true };
        command.Parameters.Add(new OracleParameter("customer", OracleDbType.Varchar2, 50) { Value = customer });

        var timer = Stopwatch.StartNew();
        await using var reader = await command.ExecuteReaderAsync();
        var orderIds = new HashSet<int>();       // ఒక order కి 3 items ఉంటే id 3 సార్లు వస్తుంది. HashSet ఒక్కసారే లెక్కిస్తుంది.
        var items = 0;
        while (await reader.ReadAsync())
        {
            orderIds.Add(reader.GetInt32(0));
            if (!reader.IsDBNull(1)) items++;
        }

        var ms = Math.Round(timer.Elapsed.TotalMilliseconds, 1);
        return new ItemResult(1, ms, orderIds.Count, items);
    }

    private static async Task<List<int>> GetOrderIdsAsync(OracleConnection connection, string customer)
    {
        await using var command = new OracleCommand(OrdersSql, connection) { BindByName = true };
        command.Parameters.Add(new OracleParameter("customer", OracleDbType.Varchar2, 50) { Value = customer });
        await using var reader = await command.ExecuteReaderAsync();
        var ids = new List<int>();
        while (await reader.ReadAsync()) ids.Add(reader.GetInt32(0));
        return ids;
    }

    private static async Task<int> CountItemsAsync(OracleConnection connection, int orderId)
    {
        await using var command = new OracleCommand(ItemsSql, connection) { BindByName = true };
        command.Parameters.Add(new OracleParameter("order_id", OracleDbType.Int32) { Value = orderId });
        await using var reader = await command.ExecuteReaderAsync();
        var count = 0;
        while (await reader.ReadAsync()) count++;
        return count;
    }
}
