using OracleGym;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<OracleDb>();
builder.Services.AddSingleton<ProofQueries>();
builder.Services.AddSingleton<OrderQueries>();
builder.Services.AddSingleton<ScanQueries>();
builder.Services.AddSingleton<DateQueries>();
builder.Services.AddSingleton<PhoneQueries>();
builder.Services.AddSingleton<ItemQueries>();
builder.Services.AddSingleton<PagingQueries>();
builder.Services.AddSingleton<DmlQueries>();
builder.Services.AddSingleton<ForeignKeyQueries>();
builder.Services.AddSingleton<StatsQueries>();
builder.Services.AddSingleton<BindPlanQueries>();
var app = builder.Build();

// ఒక్కో challenge కి ఒక folder: Challenges/<number>-<name>. Issue, fixed, proof APIs అక్కడే ఉంటాయి.
app.MapInList();
app.MapFullTableScan();
app.MapFunctionOnColumn();
app.MapImplicitConversion();
app.MapNPlusOne();
app.MapDeepOffsetPaging();
app.MapRowByRowDml();
app.MapForeignKeyIndex();
app.MapStaleStatistics();
app.MapUnstableBindPlan();

app.Run();
