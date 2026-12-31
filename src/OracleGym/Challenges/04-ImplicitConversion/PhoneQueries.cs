using System.Diagnostics;
using Oracle.ManagedDataAccess.Client;

namespace OracleGym;

public record Contact(int Id, string Customer, string Phone);
public record PhoneResult(string SqlSentToOracle, string ParameterType, double Milliseconds, List<Contact> Contacts);

// Challenge 4: Implicit conversion. phone అనేది VARCHAR2 column.
public class PhoneQueries(OracleDb db)
{
    private const string IssueSql = "SELECT /* phone_issue */ id, customer, phone FROM contacts WHERE phone = :phone";
    private const string FixedSql = "SELECT /* phone_fixed */ id, customer, phone FROM contacts WHERE phone = :phone";

    // సమస్య: parameter ని number గా పంపాం. Oracle ప్రతి row లోని phone ని TO_NUMBER చేస్తుంది.
    public Task<PhoneResult> GetWithNumberAsync(long phone) =>
        RunAsync(IssueSql, new OracleParameter("phone", OracleDbType.Int64) { Value = phone });

    // Fix: parameter type, column type ఒకటే (VARCHAR2).
    public Task<PhoneResult> GetWithStringAsync(string phone) =>
        RunAsync(FixedSql, new OracleParameter("phone", OracleDbType.Varchar2, 15) { Value = phone });

    private async Task<PhoneResult> RunAsync(string sql, OracleParameter parameter)
    {
        await using var connection = await db.OpenAsync();
        await using var command = new OracleCommand(sql, connection) { BindByName = true };
        command.Parameters.Add(parameter);

        var timer = Stopwatch.StartNew();
        await using var reader = await command.ExecuteReaderAsync();
        var contacts = new List<Contact>();
        while (await reader.ReadAsync())
            contacts.Add(new Contact(reader.GetInt32(0), reader.GetString(1), reader.GetString(2)));

        var ms = Math.Round(timer.Elapsed.TotalMilliseconds, 1);
        return new PhoneResult(sql, parameter.OracleDbType.ToString(), ms, contacts);
    }
}
