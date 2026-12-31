using System.Diagnostics;
using Oracle.ManagedDataAccess.Client;

namespace OracleGym;

public record DatedOrder(int Id, string Customer, DateTime OrderDate);
public record DateResult(string SqlSentToOracle, double Milliseconds, int RowCount, List<DatedOrder> First3);

// Challenge 3: Function on column.
public class DateQueries(OracleDb db)
{
    // సమస్య: order_date ని TRUNC లో పెట్టాం. Index ఉన్నా ఆ రోజు దగ్గరికి నేరుగా వెళ్లలేదు.
    private const string IssueSql =
        "SELECT /* date_issue */ id, customer, order_date FROM orders_by_date WHERE TRUNC(order_date) = :day ORDER BY id";

    // Fix: column ని ముట్టుకోకుండా ఆ రోజు మొదలు నుంచి తర్వాతి రోజు మొదలు వరకు.
    private const string FixedSql =
        "SELECT /* date_fixed */ id, customer, order_date FROM orders_by_date WHERE order_date >= :day AND order_date < :day + 1 ORDER BY id";

    public Task<DateResult> GetWithTruncAsync(DateOnly day) => RunAsync(IssueSql, day);
    public Task<DateResult> GetWithRangeAsync(DateOnly day) => RunAsync(FixedSql, day);

    private async Task<DateResult> RunAsync(string sql, DateOnly day)
    {
        await using var connection = await db.OpenAsync();
        await using var command = new OracleCommand(sql, connection) { BindByName = true };
        command.Parameters.Add(new OracleParameter("day", OracleDbType.Date) { Value = day.ToDateTime(TimeOnly.MinValue) });

        var timer = Stopwatch.StartNew();
        await using var reader = await command.ExecuteReaderAsync();
        var orders = new List<DatedOrder>();
        while (await reader.ReadAsync())
            orders.Add(new DatedOrder(reader.GetInt32(0), reader.GetString(1), reader.GetDateTime(2)));

        var ms = Math.Round(timer.Elapsed.TotalMilliseconds, 1);
        return new DateResult(sql, ms, orders.Count, orders.Take(3).ToList());
    }
}
