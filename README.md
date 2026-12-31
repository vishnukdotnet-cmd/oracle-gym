<a id="top"></a>

# Oracle Gym

**Oracle SQL performance, interview కి సిద్ధంగా.**  
సమస్యని ఈ laptop లోని Oracle లో సృష్టించి, fix చేసి, తేడాని numbers తో చూపిస్తుంది.

ASP.NET Core (.NET 10) · Oracle Free 26ai · Docker

## ఒక్క చూపులో Top 10

- ప్రతి number మన Oracle లో కొలిచింది.
- **Block** అంటే Oracle ఒకసారి చదివే 8 KB ముక్క.
- తక్కువ blocks అంటే తక్కువ పని.

| # | సమస్య | కొలిచింది | Issue | Fixed | Fix ఒక్క మాటలో |
|---|---|---|---:|---:|---|
| 1 | [IN list, hard parse](#challenge-1) | 7 calls కి తయారైన SQLs | 5 | **1** | List మొత్తం ఒకే bind లో |
| 2 | [Full table scan](#challenge-2) | blocks | 7,819 | **16** | Filter column కి index |
| 3 | [Function on column](#challenge-3) | blocks | 8,205 | **8** | `TRUNC` బదులు date range |
| 4 | [Implicit conversion](#challenge-4) | blocks | 8,207 | **5** | Parameter type = column type |
| 5 | [N+1 queries](#challenge-5) | ఒక API call కి SQLs | 101 | **1** | ఒకే join |
| 6 | [Deep OFFSET paging](#challenge-6) | page 20,000 కి blocks | 7,390 | **5** | Keyset paging |
| 7 | [Row-by-row DML](#challenge-7) | UPDATE executions | 50,000 | **1** | ఒకే UPDATE |
| 8 | [Foreign key కి index లేదు](#challenge-8) | delete సమయం | 2 s పైగా | **2-19 ms** | Foreign key కి index |
| 9 | [పాత statistics](#challenge-9) | blocks | 43,321 | **7,186** | Statistics మళ్లీ తీసుకోవడం |
| 10 | [Unstable bind plan](#challenge-10) | రెండో call కి blocks | 7,150 | **53** | Histogram, `BIND_AWARE` |

## ఏ performance ప్రశ్నకైనా ఈ నాలుగు మెట్లు

| మెట్టు | ఏం చేయాలి | ఏది చూడాలి |
|---|---|---|
| 1. కొలువు | ఏ SQL slow, ఎంత పని | `v$sqlstats`: `executions`, `buffer_gets` |
| 2. కారణం | Oracle ఏ దారిలో వెళ్తోంది | Execution plan, predicates, `E-Rows` vs `A-Rows` |
| 3. Fix | కారణానికి సరిపోయే చిన్న మార్పు | Query, index, statistics లేదా C# code |
| 4. రుజువు | అదే input తో మళ్లీ కొలవాలి | ముందు, తర్వాత blocks |

> "I start with evidence, not with a guess.  
> I find the SQL and measure how much work it does.  
> Then I read the execution plan to find the cause, make the smallest change that fixes it,  
> and measure again with the same input.  
> I compare buffer gets as well as time, because time changes with caching."

## ఒక్కో topic ని ఎలా practice చేయాలి

1. **అర్థం** poster చూడండి.
2. Issue link, తర్వాత fixed link తెరవండి.
3. Proof link లో plan, blocks పోల్చండి. Topic 10 కి అవి result లోనే వస్తాయి.
4. Interview answer ని చూడకుండా ఒక నిమిషంలో పైకి చెప్పండి.
5. Follow-up ప్రశ్నలకి జవాబు చెప్పి, తర్వాత **A:** తో సరిచూసుకోండి.

![ప్రశ్నలు మాత్రమే](posters/00-all-questions.png)

## తర్వాత చేసే topics

| # | Challenge | స్థితి |
|---|---|---|
| 11 | [Row lock wait, deadlock](#challenge-11) | ఇంకా చేయలేదు |
| 12 | [SELECT *](#challenge-12) | ఇంకా చేయలేదు |
| 13 | [Cartesian join](#challenge-13) | ఇంకా చేయలేదు |
| 14 | [Heavy DISTINCT](#challenge-14) | ఇంకా చేయలేదు |
| 15 | [LIKE '%abc', OR](#challenge-15) | ఇంకా చేయలేదు |
| 16 | [Huge CTE](#challenge-16) | ఇంకా చేయలేదు |
| 17 | [Slow GROUP BY](#challenge-17) | ఇంకా చేయలేదు |
| 18 | [App-side filtering](#challenge-18) | ఇంకా చేయలేదు |
| 19 | [Plan regression](#challenge-19) | ఇంకా చేయలేదు |
| 20 | [ORA-01555: snapshot too old](#challenge-20) | ఇంకా చేయలేదు |
| 21 | [NOT IN, NULL](#challenge-21) | ఇంకా చేయలేదు |

**గమనిక:**

- Topics 1 నుంచి 10 ఫలితాలు ఈ laptop లోని Oracle లో వచ్చినవి.
- 11 నుంచి 21 concept మాత్రమే, వాటి SQL ని ఇంకా నడపలేదు.
- Issue, fix కింద ఉన్న చిన్న SQL examples లోని table పేర్లు అర్థం కోసమే.
- నిజంగా నడిపిన tables ప్రతి demo లో ఉన్నాయి.

ఈ 21 ఎలా వచ్చాయో: [docs/question-lists.md](docs/question-lists.md)

## Project అమరిక

```text
OracleGym/
├─ README.md              అన్ని challenges, ఫలితాలు, interview answers
├─ CLAUDE.md              ఈ project కి common instructions
├─ OracleGym.slnx         Visual Studio లో తెరిచే file
├─ compose.yaml           Oracle, API ని Docker లో నడపడానికి
├─ src/OracleGym/         ASP.NET Core API
│  ├─ Program.cs          app మొదలయ్యే చోటు
│  ├─ OracleGym.http      అన్ని API requests
│  ├─ Data/               OracleDb: connection. ProofQueries: proof links వాడే query
│  └─ Challenges/         ఒక్కో challenge కి ఒక folder (01-InList నుంచి 10-UnstableBindPlan)
├─ db/                    ఒక్కో challenge కి table తయారు చేసే SQL script
├─ posters/               ఒక్కో challenge కి posters
└─ docs/                  మొదటి ప్రశ్నల lists (archive)
```

- ఒకే number అన్ని చోట్లా ఒకే challenge.
- ఉదాహరణకి 03: `Challenges/03-FunctionOnColumn`, `db/03-function-on-column.sql`,  
  `posters/03-function-on-column-1-concept.png`.
- Challenge 6 మాత్రం script 03 లోని table నే వాడుతుంది.

### Code చదివే వరుస

ప్రతి challenge folder లో రెండు files మాత్రమే:

1. `...Endpoints.cs`: API links. ఏ link ఏ method ని పిలుస్తుందో ఇక్కడ ఉంటుంది.
2. `...Queries.cs`: issue SQL, fixed SQL, వాటిని నడిపే C#. **ముఖ్యమైనది ఇదే.**

C# అన్ని topics లో ఒకే వరుస: connection తెరవడం, command, parameter, reader,  
`while` loop తో rows చదవడం. `Data/ProofQueries.cs` లోని పెద్ద query ని మొదట్లో వదిలేయవచ్చు.

## నడపడం

`.env.example` ని `.env` గా copy చేసి, `change_me` బదులు మీ సొంత passwords పెట్టాలి  
(మొదటిసారి మాత్రమే):

```powershell
docker compose up -d --build
```

తర్వాత `src/OracleGym/OracleGym.http` లోని requests వరుసగా పంపాలి,  
లేదా browser లో http://localhost:5290/api/sql-cache తెరవాలి.

### Visual Studio లో F5 తో

`src/OracleGym/appsettings.Development.example.json` ని `appsettings.Development.json` గా copy చేసి,  
`.env` లోని `DEMO_PASSWORD` పెట్టాలి (మొదటిసారి మాత్రమే).  
API container కూడా 5290 వాడుతుంది, కాబట్టి దాన్ని ఆపి Oracle ఒక్కటే నడపాలి:

```powershell
docker compose stop api
```

```powershell
docker compose up -d oracle
```

Cache ఖాళీ చేసి మళ్లీ మొదటి నుంచి చూడటానికి:

```powershell
docker compose restart oracle
```

ఆపడానికి (data ఉంటుంది):

```powershell
docker compose stop
```

### `/api/sql-cache` లో చూడాల్సినవి

- `sqlId`: SQL text మారితే ఇది మారుతుంది.
- `executions`: అదే SQL ఎన్నిసార్లు నడిచింది.
- `childCursors`: ఒకే SQL కి ఎన్ని plans compile అయ్యాయి. 1 ఉండాలి.
- `avgHardParseMs`: ఒకసారి compile కి పట్టిన సమయం.

---

<a id="challenge-1"></a>

## 1. IN list, hard parse

**ఒక్క మాటలో:** Values ఎన్ని ఉంటే అన్ని parameters పెడితే, ప్రతి కొత్త count Oracle కి కొత్త SQL.

![అర్థం](posters/01-in-list-1-concept.png)

### సమస్య, fix

**Issue:** SQL text కొంచెం మారినా Oracle దాన్ని కొత్త query గా చూస్తుంది,  
మళ్ళీ మొదటి నుంచి సిద్ధం చేస్తుంది.

**ముఖ్యమైన పదాలు:**

- **Hard parse:** syntax, tables, permissions check చేసి, కొత్త execution plan తయారు చేయడం.
- **Soft parse:** అదే SQL text ముందే memory లో ఉంటే, తయారైన plan నే మళ్ళీ వాడటం.
- **Costs CPU:** plan తయారు చేయడానికి ప్రతిసారీ CPU ఖర్చవుతుంది.
- **Fills the shared pool:** ప్రతి కొత్త SQL, దాని plan memory లో చేరతాయి.  
  Memory నిండితే Oracle పాతవాటిని తీసేస్తుంది.

వంటలా అనుకోండి:

- ప్రతి order కి recipe ని కొత్తగా రాయడం hard parse.
- రాసిన recipe నే మళ్ళీ వాడటం soft parse.

**1. Values నేరుగా SQL లో రాస్తే (literals):** value మారిన ప్రతిసారీ కొత్త SQL.

```sql
WHERE id IN (1,2,3)   -- hard parse
WHERE id IN (4,5,6)   -- text వేరు, మళ్ళీ hard parse
WHERE id = :id        -- text ఒకటే, plan మళ్ళీ వాడుతుంది
```

**2. ప్రతి id కి ఒక bind variable పెడితే (మన demo లోని issue):** values మారినా పర్వాలేదు,  
కానీ ids count మారిన ప్రతిసారీ కొత్త SQL.

```sql
WHERE o.id IN (:p0, :p1)             -- 2 ids: ఒక SQL
WHERE o.id IN (:p0, :p1, :p2)        -- 3 ids: ఇంకో SQL
```

**Fix:** ids అన్నీ **ఒకే bind variable** లో string గా పంపి, CTE లో rows గా విడగొట్టాలి.

```sql
WITH ids AS (
    SELECT DISTINCT TO_NUMBER(TRIM(REGEXP_SUBSTR(:ids, '[^,]+', 1, LEVEL))) AS id
    FROM dual
    CONNECT BY LEVEL <= REGEXP_COUNT(:ids, ',') + 1
)
SELECT o.id, o.customer, o.amount
FROM orders o
JOIN ids i ON i.id = o.id
ORDER BY o.id
```

```csharp
var value = string.Join(",", ids).PadRight(4000);
var parameter = new OracleParameter("ids", OracleDbType.Varchar2, 4000) { Value = value };
var command = new OracleCommand(sql, connection) { BindByName = true };
```

API కి వచ్చిన `ids=1,2,3` string ని numbers గా మార్చేది (`InListEndpoints.cs`):

```csharp
private static int[] ToNumbers(string ids) => ids.Split(',').Select(int.Parse).ToArray();
```

Number కాని value పంపితే ఇది error ఇస్తుంది (500). నిజమైన project లో ముందు check చేసి 400 ఇవ్వాలి.

- `REGEXP_SUBSTR`: comma ల మధ్య ఉన్న ఒక్కో id ని తీస్తుంది.
- `CONNECT BY LEVEL`: ఎన్ని ids ఉంటే అన్ని rows ఇస్తుంది.
- `BindByName`: SQL లో `:ids` రెండుసార్లు ఉంది, అందుకే పేరుతో bind చేయాలి.
- `PadRight(4000)`: string పొడవు మారితే Oracle అదే SQL కి అదనపు child cursors చేస్తుంది.
- పొడవు ఎప్పుడూ ఒకేలా ఉంటే ఒక్కటే ఉంటుంది.

### మనం చేసిన demo

**వచ్చిన ఫలితం** (2, 3, 5, 2, 3, 15, 300 ids తో ఒక్కో API కి 7 calls):

| API | SQLs |
|---|---|
| [`/api/orders/issue`](http://localhost:5290/api/orders/issue?ids=1,2,3) | 5 |
| [`/api/orders/fixed`](http://localhost:5290/api/orders/fixed?ids=1,2,3) | 1 |

**గుర్తుంచుకోండి:**

- Fix పేరు "bind variables వాడటం" కాదు.
- Issue query కూడా `:p0, :p1` అనే bind variables వాడుతుంది.
- Fix అంటే ids అన్నిటికీ **ఒకే** bind variable.

Cache లో ఏముందో: [`/api/sql-cache`](http://localhost:5290/api/sql-cache)

- Code: `src/OracleGym/Challenges/01-InList/OrderQueries.cs`, table: `db/01-in-list.sql`

### Interview answer (ఒక నిమిషం)

> "I look for this when an IN list is built dynamically.  
> The code already uses bind variables,  
> but one bind per value means every new list size creates a new SQL text.  
> Oracle hard parses each one, which costs CPU and fills the shared pool.  
> In my test, seven calls with different list sizes created five SQL statements.  
> I passed the whole list as one string bind and split it into rows in a CTE,  
> and the same seven calls used one statement.  
> The trade-off is that the optimizer doesn't know how many values are inside,  
> so for large lists I prefer a collection type or a temporary table."

**Follow-up ప్రశ్నలు**

**Q:** What is the difference between a hard parse and a soft parse?  
**A:** In a hard parse, Oracle checks the statement and builds a new execution plan.  
In a soft parse, it finds the same SQL in the shared pool and reuses the plan,  
so it costs much less CPU.

**Q:** You already use bind variables. Why is there still a hard parse?  
**A:** Oracle matches the SQL text.  
`IN (:p0, :p1)` and `IN (:p0, :p1, :p2)` are different texts, so they are different statements.

**Q:** How would you find this in production?  
**A:** I group `v$sqlarea` by the start of the SQL text and look for many similar statements.  
I also check whether the hard parse count is rising.

**Q:** What is the limit of your fix?  
**A:** In my code the string can't be longer than 4,000 bytes.  
Above that I use a collection type or a temporary table.

### Cache లో ఉందని, memory ఎంతో ఎలా చూశాం

Oracle ప్రతి SQL ని, దాని plan ని shared pool అనే memory లో ఉంచుతుంది.  
అందులో ఏముందో `v$sqlarea` చూపిస్తుంది: ఒక్కో SQL కి ఒక row.

1. `D:\Claude\OracleGym` లో Oracle లోకి వెళ్లాలి:

```powershell
docker compose exec oracle sqlplus / as sysdba
```

2. `SQL>` వచ్చాక ఇది నడపాలి:

```sql
SELECT CASE WHEN sql_text LIKE '%demo_issue%' THEN 'issue' ELSE 'fixed' END AS api,
       COUNT(*) AS sql_count,
       SUM(executions) AS executions,
       ROUND(SUM(sharable_mem)/1024) AS memory_kb
FROM v$sqlarea
WHERE (sql_text LIKE '%/* demo_issue */%' OR sql_text LIKE '%/* demo_fixed */%')
  AND sql_text NOT LIKE '%v$sql%'
GROUP BY CASE WHEN sql_text LIKE '%demo_issue%' THEN 'issue' ELSE 'fixed' END;
```

**వచ్చిన ఫలితం (2026-12-31), రెండింటికీ 7 calls:**

| API | sql_count | executions | memory_kb |
|---|---|---|---|
| issue | 3 | 7 | 93 |
| fixed | 1 | 7 | 53 |

- **Cache లో ఉందని ఎలా తెలుస్తుంది?** ఆ SQL కి row ఉంటే ఉన్నట్టే.  
  `executions` పెరిగితే అదే SQL ని మళ్లీ వాడుకుంది.
- **Memory ఎంత?** `sharable_mem` bytes లో ఉంటుంది. 1024 తో భాగిస్తే KB.
- **పెరిగిందని ఎలా తెలుస్తుంది?** కొత్త count తో issue API పిలిచి query మళ్లీ నడపాలి.  
  `sql_count`, `memory_kb` రెండూ పెరుగుతాయి. Fixed కి `sql_count` 1 గానే ఉంటుంది.
- Fixed SQL ఒక్కటి issue SQL ఒక్కదాని కంటే పెద్దది (53 KB, సగటున 31 KB).  
  లాభం counts పెరిగేకొద్దీ వస్తుంది.

### Cache ఎక్కువ load అయిందని ఎలా తెలుస్తుంది

- ఒక్క number తో చెప్పలేం.
- ఈ నాలుగూ కలిపి చూడాలి.
- ఇవన్నీ ఈ laptop లోని Oracle లో నడిపి చూశాం.

**1. ఒకేలాంటి SQLs చాలా ఉన్నాయా?**

- ఒకే `sql_start` కి వందల్లో ఉంటే సమస్య.
- మన demo కి 20 బదులు 2 పెట్టాలి.

```sql
SELECT SUBSTR(sql_text, 1, 60) AS sql_start,
       COUNT(*) AS sql_count,
       ROUND(SUM(sharable_mem)/1024) AS memory_kb
FROM v$sqlarea
GROUP BY SUBSTR(sql_text, 1, 60)
HAVING COUNT(*) > 20
ORDER BY sql_count DESC;
```

**2. Shared pool లో ఖాళీ ఎంత?**

- `free_mb` తక్కువగా ఉండటం ఒక్కటే సమస్య కాదు.
- Oracle ఖాళీని cache కి వాడుకోవడం మామూలే.

```sql
SELECT ROUND(SUM(bytes)/1024/1024) AS total_mb,
       ROUND(SUM(CASE WHEN name = 'free memory' THEN bytes END)/1024/1024) AS free_mb
FROM v$sgastat
WHERE pool = 'shared pool';
```

**3. Hard parses వేగంగా పెరుగుతున్నాయా?** 1 నిమిషం తేడాతో రెండుసార్లు నడిపి, పెరుగుదల పోల్చాలి.

```sql
SELECT name, value
FROM v$sysstat
WHERE name IN ('parse count (total)', 'parse count (hard)');
```

**4. పాత SQLs బయటకు పోతున్నాయా?**

- `reloads` వేగంగా పెరిగితే, బయటకు పోయిన SQL మళ్లీ load అవుతోంది.
- చివరికి `ORA-04031` (shared pool memory చాలలేదు) రావచ్చు.

```sql
SELECT reloads, invalidations
FROM v$librarycache
WHERE namespace = 'SQL AREA';
```

**Interview లో overload గురించి అడిగితే:**

> "I check `v$sqlarea` for many similar statements and their `sharable_mem`.  
> Then I check whether hard parses and library cache reloads are rising.  
> ORA-04031 is the late warning sign."

### Code posters

![Code](posters/01-in-list-2-code.png)
![Memory](posters/01-in-list-3-memory.png)
![Overload](posters/01-in-list-4-overload.png)

[↑ Top 10 కి](#top)

---

<a id="challenge-2"></a>

## 2. Full table scan

**ఒక్క మాటలో:** కొన్ని rows కోసం table మొత్తం చదవడం.

![అర్థం](posters/02-full-table-scan-1-concept.png)

### సమస్య, fix

**Issue:**

- కొన్ని rows మాత్రమే కావాలి, కానీ filter column కి index లేదు.
- ఆ rows ఎక్కడ ఉన్నాయో తెలియక Oracle table మొత్తం చదువుతుంది.

**ముఖ్యమైన పదాలు:**

- **Full table scan:** table లోని అన్ని blocks చదవడం. Plan లో `TABLE ACCESS FULL`.
- **B-tree index:** column values క్రమంలో ఉండే జాబితా.  
  ఒక్కో value దగ్గర, ఆ row ఎక్కడ ఉందో చెప్పే చిరునామా (rowid) ఉంటుంది.
- **Index range scan:** index లో కావాల్సిన భాగమే చదివి, ఆ rows దగ్గరికి నేరుగా వెళ్లడం.  
  Plan లో `INDEX RANGE SCAN`.
- **Table పెరిగేకొద్దీ:** full scan పని కూడా పెరుగుతుంది. Index తో పని దాదాపు అంతే ఉంటుంది.

పుస్తకంలో ఒక పదం వెతకడంలా అనుకోండి:

- ప్రతి పేజీ తిప్పడం full scan.
- చివరి index చూసి నేరుగా ఆ పేజీకి వెళ్లడం index scan.

```sql
SELECT id, customer, amount FROM orders
WHERE customer = :c                  -- customer కి index లేదు: table మొత్తం

CREATE INDEX ix_orders_customer ON orders (customer);
-- అదే query ఇప్పుడు index తో నేరుగా ఆ rows దగ్గరికి వెళ్తుంది
```

**Fix:** Filter column కి B-tree index.

**గుర్తుంచుకోండి:**

- Full scan ఎప్పుడూ తప్పు కాదు.
- చిన్న table కి, లేదా ఎక్కువ శాతం rows కావాల్సినప్పుడు అదే మంచిది.
- ప్రతి index వల్ల INSERT, UPDATE కొంచెం slow అవుతాయి.

### మనం చేసిన demo

ఒకే data ఉన్న రెండు tables: 500,000 orders, 50,000 customers, ఒక్కో customer కి 10 orders.  
Query ఒకటే, తేడా index మాత్రమే.

| API | Table |
|---|---|
| [`/api/scan/issue`](http://localhost:5290/api/scan/issue?customer=Customer%20123) | `orders_no_index` |
| [`/api/scan/fixed`](http://localhost:5290/api/scan/fixed?customer=Customer%20123) | `orders_with_index`, `customer` మీద index |
| [`/api/scan/proof`](http://localhost:5290/api/scan/proof) | రెండింటి plan, blocks, సమయం |

**వచ్చిన ఫలితం (2026-12-31), ఒక్కో API కి 5 calls:**

| | Issue | Fixed |
|---|---|---|
| Plan | `TABLE ACCESS FULL` | `INDEX RANGE SCAN` |
| ఒక్కో call కి చదివిన blocks | 7,819 | 16 |
| మొదటి call | 1,063 ms | 19 ms |
| తర్వాతి calls | 43 నుంచి 62 ms | 1 నుంచి 5 ms |
| వచ్చిన rows | 10 | 10 |

- **Block** అంటే Oracle ఒకసారి చదివే 8 KB ముక్క. 10 rows కోసం issue query దాదాపు 61 MB చదివింది.
- **సమయం కంటే blocks ముఖ్యం.**  
  మొదటి call తర్వాత data memory లో ఉంటుంది కాబట్టి issue కూడా fast గా కనిపిస్తుంది.  
  కానీ blocks తగ్గవు. చాలామంది ఒకేసారి పిలిస్తే అదే CPU భారం అవుతుంది.
- Code: `src/OracleGym/Challenges/02-FullTableScan/ScanQueries.cs`,  
  tables: `db/02-full-table-scan.sql`

### Interview answer (ఒక నిమిషం)

> "First I check how many rows the query needs.  
> If it needs only a few but the plan shows TABLE ACCESS FULL,  
> the filter column probably has no useful index.  
> I reproduced this with 500,000 rows.  
> To return 10 rows, Oracle read 7,819 blocks.  
> After I added a B-tree index on the filter column, the same query read 16 blocks.  
> I don't remove every full scan, though.  
> For a small table, or when most rows are needed, a full scan is the better plan,  
> and every index adds cost to inserts and updates."

**Follow-up ప్రశ్నలు**

**Q:** The index exists, but Oracle doesn't use it. Why?  
**A:** Common reasons are a function on the column, a data type mismatch, a leading wildcard,  
old statistics, or a query that needs too many rows.

**Q:** The second run was fast. Is the problem gone?  
**A:** No. The data was in memory, but Oracle still read the same number of blocks.  
Under load that becomes CPU cost.

**Q:** Would you index every filter column?  
**A:** No.  
I index columns that are selective and used often,  
because each index slows down writes and takes space.

### Code posters

![Code, check](posters/02-full-table-scan-2-code.png)

[↑ Top 10 కి](#top)

---

<a id="challenge-3"></a>

## 3. Function on column

**ఒక్క మాటలో:** Index ఉన్నా column ని function లో పెడితే ఆ index పనికిరాదు.

![అర్థం](posters/03-function-on-column-1-concept.png)

### సమస్య, fix

**Issue:**

- Index లో అసలు `order_date` values ఉంటాయి, `TRUNC(order_date)` values కాదు.
- అందుకే column ని function లో పెడితే Oracle ఆ మామూలు index లో range గా వెతకలేదు,  
  table మొత్తం చదవాల్సి రావచ్చు.

**ముఖ్యమైన పదాలు:**

- **TRUNC(date):** date లోని time ని తీసేసి రోజు మాత్రమే ఇస్తుంది.
- **Function on column:** ప్రతి row కి function నడిపి, తర్వాత పోల్చాలి.
- **Date range:** column ని ముట్టుకోకుండా, ఆ రోజు మొదలు నుంచి తర్వాతి రోజు మొదలు వరకు వెతకడం.
- **Function-based index:** `TRUNC(order_date)` ఫలితాన్నే index లో దాచడం.

Phone book లా అనుకోండి:

- అందులో పేర్లు మొదటి అక్షరంతో క్రమంలో ఉంటాయి.
- "పేరులో చివరి అక్షరం a ఉన్నవాళ్లు" అని అడిగితే ఆ క్రమం పనికిరాదు, book మొత్తం చూడాలి.

```sql
WHERE TRUNC(order_date) = :d         -- column మీద function: index పనికిరాదు

WHERE order_date >= :d               -- column అలాగే ఉంది: index పని చేస్తుంది
  AND order_date <  :d + 1           -- :d లో time ఉండకూడదు
```

**Fix:**

- Function తీసేసి date range వాడాలి.
- Query మార్చలేకపోతే function-based index:

```sql
CREATE INDEX ix_orders_day ON orders (TRUNC(order_date));
```

**ఎలా కనిపెట్టాలి:** Execution plan లో `INDEX RANGE SCAN` బదులు `TABLE ACCESS FULL` కనిపిస్తుంది.

### మనం చేసిన demo

500,000 orders, రోజుకి 250. `order_date` కి index ఉంది.  
Table, index రెండు APIs కీ ఒకటే, తేడా `WHERE` మాత్రమే.

| API | ఏం చేస్తుంది |
|---|---|
| [`/api/date/issue`](http://localhost:5290/api/date/issue?day=2026-03-15) | `TRUNC(order_date) = :day` |
| [`/api/date/fixed`](http://localhost:5290/api/date/fixed?day=2026-03-15) | `order_date >= :day AND order_date < :day + 1` |
| [`/api/date/proof`](http://localhost:5290/api/date/proof) | plan, blocks, సమయం |

**వచ్చిన ఫలితం** (2026-12-31, ఈ laptop లోని Oracle), ఒక్కో API కి 5 calls:

| | Issue | Fixed |
|---|---|---|
| Plan | `TABLE ACCESS FULL` | `INDEX RANGE SCAN` |
| ఒక్కో call కి చదివిన blocks | 8,205 | 8 |
| మొదటి call | 1,716 ms | 16 ms |
| తర్వాతి calls | 222 నుంచి 234 ms | సుమారు 2 ms |
| Oracle అంచనా వేసిన rows | 5,000 | 251 |
| వచ్చిన rows | 250 | 250 |

- Function పెడితే Oracle rows అంచనా కూడా తప్పుతుంది: 500,000 లో 1% అని ఊహించింది (5,000), నిజం 250.
- Function-based index ని మనం ఇంకా నడపలేదు.
- Code: `src/OracleGym/Challenges/03-FunctionOnColumn/DateQueries.cs`,  
  table: `db/03-function-on-column.sql`

### Interview answer (ఒక నిమిషం)

> "When a query is slow even though the column has an index,  
> I check whether the WHERE clause applies a function to that column.  
> TRUNC on a date is the classic case, because a normal index stores the original values,  
> not the truncated ones.  
> In my test with 500,000 orders, the TRUNC version read 8,205 blocks and a date range read 8,  
> for the same 250 rows.  
> The row estimate was also wrong, 5,000 instead of 250.  
> My first choice is to rewrite the condition as a range.  
> If I can't change the query, I create a function-based index."

**Follow-up ప్రశ్నలు**

**Q:** Why not use BETWEEN :d AND :d + 1?  
**A:** BETWEEN includes both ends, so it also returns rows from exactly midnight of the next day.  
I use `>=` and `<`.

**Q:** What if you can't change the SQL?  
**A:** I create a function-based index on the same expression, `TRUNC(order_date)`.  
It adds one more index to maintain.

**Q:** Why does the wrong row estimate matter?  
**A:** The optimizer uses it to choose join order and join method,  
so one bad estimate can spoil a larger plan.

### Code posters

![Code, check](posters/03-function-on-column-2-code.png)

[↑ Top 10 కి](#top)

---

<a id="challenge-4"></a>

## 4. Implicit conversion

**ఒక్క మాటలో:** SQL సరిగ్గానే కనిపిస్తుంది. తప్పు C# parameter type లో ఉంటుంది.

![అర్థం](posters/04-implicit-conversion-1-concept.png)

### సమస్య, fix

**Issue:**

- `phone` అనేది `VARCHAR2` column.
- దాన్ని number తో పోల్చితే Oracle మనం పంపిన value ని కాదు, column నే number గా మారుస్తుంది.
- అప్పుడు `phone` మీద ఉన్న index ఉపయోగపడదు.

**ముఖ్యమైన పదాలు:**

- **Implicit conversion:** మనం అడగకుండానే Oracle data type మార్చడం.
- **TO_NUMBER(phone):** ప్రతి row లోని phone ని number గా మార్చడం.  
  Topic 3 లాగే ఇది column మీద function.
- **Predicate:** plan లో `WHERE` ని Oracle నిజంగా ఎలా వాడిందో చూపే భాగం. తప్పు అక్కడే కనిపిస్తుంది.
- **ORA-01722:** phone లో number కాని text ఉంటే వచ్చే error (invalid number).

తాళాలలా అనుకోండి:

- సరైన తాళంచెవి తెస్తే ఒక్కసారిలో తెరుచుకుంటుంది.
- తప్పు ఆకారం తెచ్చి, ప్రతి తాళాన్నీ దానికి సరిపోయేలా మార్చి చూడటమే implicit conversion.

```csharp
// SQL రెండింటికీ ఒకటే: WHERE phone = :phone

// Slow: Oracle TO_NUMBER(phone) చేస్తుంది, index పోయింది
new OracleParameter("phone", OracleDbType.Int64) { Value = 9876543210 }

// Fast: type ఒకటే, index పని చేస్తుంది
new OracleParameter("phone", OracleDbType.Varchar2) { Value = "9876543210" }
```

**Fix:** Column type, parameter type ఒకటే ఉండాలి.

**ఎలా కనిపెట్టాలి:** Execution plan లోని Predicate Information లో `TO_NUMBER("PHONE")` కనిపిస్తుంది.

### మనం చేసిన demo

- 500,000 contacts, `phone` అనేది `VARCHAR2`, దానికి unique index ఉంది.
- Phone numbers కల్పితం.
- SQL text ఒకటే, తేడా C# parameter type మాత్రమే.

| API | ఏం చేస్తుంది |
|---|---|
| [`/api/phone/issue`](http://localhost:5290/api/phone/issue?phone=5000000123) | `OracleDbType.Int64` గా పంపుతుంది |
| [`/api/phone/fixed`](http://localhost:5290/api/phone/fixed?phone=5000000123) | `OracleDbType.Varchar2` గా పంపుతుంది |
| [`/api/phone/proof`](http://localhost:5290/api/phone/proof) | plan, predicates, blocks, సమయం |

**వచ్చిన ఫలితం** (2026-12-31, ఈ laptop లోని Oracle), ఒక్కో API కి 5 calls:

| | Issue | Fixed |
|---|---|---|
| Predicate | `TO_NUMBER("PHONE")=:PHONE` | `"PHONE"=:PHONE` |
| Plan | `TABLE ACCESS FULL` | `INDEX UNIQUE SCAN` |
| ఒక్కో call కి చదివిన blocks | 8,207 | 5 |
| మొదటి call | 2,318 ms | 11 ms |
| తర్వాతి calls | 100 నుంచి 109 ms | 1 నుంచి 4 ms |
| వచ్చిన rows | 1 | 1 |

- SQL చూస్తే తప్పు కనిపించదు. Plan లోని predicate లోనే `TO_NUMBER` కనిపిస్తుంది.
- Code: `src/OracleGym/Challenges/04-ImplicitConversion/PhoneQueries.cs`,  
  table: `db/04-implicit-conversion.sql`

### Interview answer (ఒక నిమిషం)

> "This one is easy to miss, because the SQL looks correct.  
> If a VARCHAR2 column is compared with a number, Oracle converts the column, not the value,  
> so the normal index can't be used.  
> I find it in the predicate section of the plan, where I see TO_NUMBER around the column.  
> In my test the SQL was the same and only the C# parameter type changed.  
> Binding a number read 8,207 blocks,  
> and binding a VARCHAR2 read 5. So I always bind with the same type as the column.  
> It also avoids ORA-01722 when the column contains non-numeric text."

**Follow-up ప్రశ్నలు**

**Q:** Where does this come from in a .NET application?  
**A:** Usually the model has `long` or `int` for a column that is VARCHAR2 in the database,  
such as a phone or account number.

**Q:** What about a NUMBER column compared with a string?  
**A:** Oracle converts the string value to a number, so the index can still be used.  
I still match the types.

**Q:** How do you prove it?  
**A:** I use `DBMS_XPLAN.DISPLAY_CURSOR` and read the Predicate Information section.

### Code posters

![Code, check](posters/04-implicit-conversion-2-code.png)

[↑ Top 10 కి](#top)

---

<a id="challenge-5"></a>

## 5. N+1 queries

**ఒక్క మాటలో:** ఒక్కో query fast. కానీ 101 సార్లు వెళ్లి రావడమే సమస్య.

![అర్థం](posters/05-n-plus-1-1-concept.png)

### సమస్య, fix

**Issue:**

- ముందు ఒక query తో 100 orders తెచ్చి, loop లో ఒక్కో order కి items కోసం ఇంకో query పంపడం.
- ఒక్కో query fast, కానీ మొత్తం 101 సార్లు database కి వెళ్లి రావాలి.

**ముఖ్యమైన పదాలు:**

- **N+1 పేరు:** list కి 1 query, ఒక్కో row కి ఒకటి చొప్పున N queries.
- **Round trip:** API నుంచి Oracle కి వెళ్లి, జవాబుతో తిరిగి రావడం.  
  Database వేరే server లో ఉంటే ప్రతి trip కి network సమయం కలుస్తుంది.
- **Lazy loading (EF Core):** loop లో `order.Items` చదివినప్పుడు, మనకి తెలియకుండానే query వెళ్లడం.
- **LEFT JOIN:** items లేని orders కూడా రావాలి కాబట్టి.

కిరాణా కొట్టులా అనుకోండి:

- 100 వస్తువులకి 100 సార్లు కొట్టుకి వెళ్లడం N+1.
- ఒకే list తో ఒక్కసారి వెళ్లడం join.

```csharp
// Slow: 1 + 100 queries
var orders = await GetOrders();
foreach (var o in orders)
    o.Items = await GetItems(o.Id);      // ఒక్కో order కి 1 query
```

```sql
-- Fast: ఒకే query
SELECT o.id, o.customer, i.product, i.qty
FROM orders o
LEFT JOIN order_items i ON i.order_id = o.id
WHERE o.customer = :c
```

**Fix:** ఒకే join query.

**ఎలా కనిపెట్టాలి:**

- ఒక API call కి ఎన్ని SQLs వెళ్లాయో log లో చూడాలి.
- `v$sqlarea` లో ఆ చిన్న query కి `executions` చాలా ఎక్కువగా ఉంటుంది.

### మనం చేసిన demo

ఒక customer కి 100 orders, ఒక్కో order కి 3 items.

| API | ఏం చేస్తుంది |
|---|---|
| [`/api/items/issue`](http://localhost:5290/api/items/issue?customer=Customer%20123) | loop లో ఒక్కో order కి ఒక query |
| [`/api/items/fixed`](http://localhost:5290/api/items/fixed?customer=Customer%20123) | ఒకే join query |
| [`/api/items/proof`](http://localhost:5290/api/items/proof) | ఏ SQL ఎన్నిసార్లు నడిచింది |

**వచ్చిన ఫలితం** (2026-12-31, ఈ laptop లోని Oracle), ఒక్కో API కి 5 calls:

| | Issue | Fixed |
|---|---|---|
| ఒక API call కి పంపిన SQLs | 101 | 1 |
| మొదటి call | 239 ms | 99 ms |
| తర్వాతి calls | 103 నుంచి 159 ms | 33 నుంచి 43 ms |
| వచ్చిన orders, items | 100, 300 | 100, 300 |

- ఇక్కడ API, Oracle ఒకే laptop లో ఉన్నాయి, కాబట్టి network ఆలస్యం దాదాపు లేదు.  
  Database వేరే server లో ఉండి ఒక్కో trip కి 5 ms పడితే,  
  101 trips కి 505 ms అదనం అవుతుంది (ఇది లెక్క, కొలిచింది కాదు).
- **Blocks తగ్గలేదు:** issue కి మొత్తం సుమారు 920 blocks (320 + 100 × 6), join కి 1,481.  
  ఇక్కడ లాభం trips తగ్గడం వల్ల, blocks వల్ల కాదు.
- Code: `src/OracleGym/Challenges/05-NPlusOne/ItemQueries.cs`, tables: `db/05-n-plus-1.sql`

### Interview answer (ఒక నిమిషం)

> "In an N+1 problem, no single query is slow, so a slow query log may not show it.  
> One query loads the list, and then one more query runs for each row.  
> I find it by counting the SQL statements per request.  
> In my test, loading 100 orders with their items sent 101 statements,  
> and one join replaced all of them.  
> The first gain is fewer round trips, so it matters more when the database is on another server.  
> The join didn't read fewer blocks, so I'm careful to explain the benefit correctly.  
> In EF Core I use Include or, better, a projection with only the columns I need."

**Follow-up ప్రశ్నలు**

**Q:** Is one join always better?  
**A:** No. The join repeats the parent columns for every child row.  
With several child collections the result can explode, so in EF Core I consider `AsSplitQuery`.

**Q:** How does it get into EF Core code?  
**A:** Often through lazy loading, when a navigation property is read inside a loop.

**Q:** How do you stop it from coming back?  
**A:** I log the SQL count per request and add a test that checks the count for important endpoints.

### Code posters

![Code, check](posters/05-n-plus-1-2-code.png)

[↑ Top 10 కి](#top)

---

<a id="challenge-6"></a>

## 6. Deep OFFSET paging

**ఒక్క మాటలో:** Page లోతుకి వెళ్లేకొద్దీ slow. వదిలేయడానికి కూడా rows చదవాలి.

![అర్థం](posters/06-deep-offset-paging-1-concept.png)

### సమస్య, fix

**Issue:**

- `OFFSET` ముందున్న rows అన్నీ చదివి, వదిలేసి, తర్వాత 20 rows ఇస్తుంది.
- అందుకే మొదటి pages fast, 5000వ page slow.

**ముఖ్యమైన పదాలు:**

- **OFFSET n:** మొదటి n rows ని వదిలేయమని చెప్పడం. వదిలేయడానికి కూడా Oracle వాటిని చదవాలి.
- **FETCH NEXT 20:** తర్వాతి 20 rows మాత్రమే ఇవ్వడం.
- **Keyset paging:** ముందు page లోని చివరి id ని పంపి, index తో నేరుగా అక్కడి నుంచే మొదలుపెట్టడం.
- **Unique క్రమం:** keyset కి `ORDER BY` column unique గా ఉండాలి, index ఉండాలి. అందుకే `id` వాడాం.

పుస్తకం చదవడంలా అనుకోండి:

- ప్రతిసారీ మొదటి పేజీ నుంచి లెక్కపెడుతూ 5000 కి రావడం OFFSET.
- Bookmark పెట్టిన చోటు నుంచి మొదలుపెట్టడం keyset.

```sql
-- Slow: 100,000 rows చదివి వదిలేస్తుంది
SELECT id, customer FROM orders
ORDER BY id
OFFSET 100000 ROWS FETCH NEXT 20 ROWS ONLY

-- Fast: చివరి id నుంచి నేరుగా
SELECT id, customer FROM orders
WHERE id > :last_id
ORDER BY id
FETCH FIRST 20 ROWS ONLY
```

**Fix:** Keyset paging.

**Limit:**

- Next page కి బాగుంటుంది.
- నేరుగా "page 500" కి వెళ్లడం కుదరదు.

### మనం చేసిన demo

500,000 orders, ఒక్కో page కి 20 rows, మొత్తం 25,000 pages.  
Page 20,000 అంటే చివరి id 399,980 తర్వాతి 20 rows.

| API | ఏం చేస్తుంది |
|---|---|
| [`/api/page/issue`](http://localhost:5290/api/page/issue?page=20000) | `OFFSET`. page=1 తో కూడా చూడండి |
| [`/api/page/fixed`](http://localhost:5290/api/page/fixed?lastId=399980) | keyset. అదే page, అవే rows |
| [`/api/page/proof`](http://localhost:5290/api/page/proof) | plans (blocks అన్ని pages కి సగటు) |

**వచ్చిన ఫలితం** (2026-12-31, ఈ laptop లోని Oracle), ఒక్కో page కి 3 calls:

| Page | OFFSET: blocks | OFFSET: సమయం (మొదటి call తర్వాత) | Keyset: blocks | Keyset: సమయం |
|---|---|---|---|---|
| 1 | 4 | సుమారు 2 ms | 4 | సుమారు 1 ms |
| 100 | 39 | 3 నుంచి 5 ms | 5 | సుమారు 1 ms |
| 5,000 | 1,847 | 62 నుంచి 104 ms | 4 | సుమారు 1 ms |
| 20,000 | 7,390 | 303 నుంచి 408 ms | 5 | సుమారు 1 ms |
| 25,000 | 9,237 | 316 నుంచి 364 ms | 4 | సుమారు 1 ms |

- Page లోతుకి వెళ్లేకొద్దీ OFFSET చదివే blocks పెరుగుతాయి. Keyset కి ఏ page అయినా ఒకటే.
- Issue query లో `FIRST_ROWS(20)` hint ఉంది.  
  అది లేకుండా `:skip` bind తో నడిపితే,  
  Oracle page 1 కి కూడా table మొత్తం చదివింది (సుమారు 8,200 blocks).
- Code: `src/OracleGym/Challenges/06-DeepOffsetPaging/PagingQueries.cs`,  
  table: `db/03-function-on-column.sql` లోని `orders_by_date`

### Interview answer (ఒక నిమిషం)

> "OFFSET looks fine in testing because everyone tests page one.  
> For a deep page, Oracle has to read all the skipped rows and throw them away.  
> In my test, page 1 read 4 blocks and page 20,000 read 7,390.  
> With keyset paging, the client sends the last ID it saw and the  
> query continues from there using the index.  
> The same page then read only 5 blocks.  
> The trade-off is that users can go to the next page but can't jump to any page number,  
> so I agree on that with the business first."

**Follow-up ప్రశ్నలు**

**Q:** What if you sort by a column that isn't unique?  
**A:** I add the primary key as a tie-breaker and index both, for example `(order_date, id)`.  
The next page starts after the last pair.

**Q:** The business wants page numbers. What do you do?  
**A:** I keep OFFSET for the first pages, limit how deep users can go, and offer search filters.

**Q:** Is there another benefit of keyset?  
**A:** Yes. If new rows are inserted before the current page, OFFSET can repeat rows.  
Keyset continues from the last row seen.

### Code posters

![Code, check](posters/06-deep-offset-paging-2-code.png)

[↑ Top 10 కి](#top)

---

<a id="challenge-7"></a>

## 7. Row-by-row DML

**ఒక్క మాటలో:** 50,000 చిన్న UPDATEs బదులు ఒక్క UPDATE.

![అర్థం](posters/07-row-by-row-dml-1-concept.png)

### సమస్య, fix

**Issue:**

- Loop లో ఒక్కో row ని update చేస్తే, ప్రతి row కి PL/SQL నుంచి SQL engine కి ఒకసారి వెళ్లి రావాలి.
- 50,000 rows అంటే 50,000 సార్లు.

**ముఖ్యమైన పదాలు:**

- **DML:** data మార్చే SQL: `INSERT`, `UPDATE`, `DELETE`.
- **Context switch:** PL/SQL నుంచి SQL engine కి మారడం.  
  C# loop నుంచి చేస్తే దీనికి బదులు ప్రతి row కి ఒక network trip.
- **Set-based SQL:** అన్ని rows ని ఒకే statement తో మార్చడం.
- **BULK COLLECT:** ఒక్కో row కాకుండా, 1000 rows ఒకేసారి memory లోకి తేవడం.
- **FORALL:** ఆ 1000 updates ని ఒకేసారి SQL engine కి పంపడం.

ఇల్లు మారడంలా అనుకోండి:

- ఒక్కో వస్తువుని విడిగా తీసుకెళ్లడం loop.
- అన్నీ ఒకే lorry లో పంపడం ఒకే `UPDATE`.
- పెట్టెల్లో సర్ది పంపడం `FORALL`.

```sql
-- Slow: ఒక్కో row కి ఒక UPDATE
FOR r IN (SELECT id FROM orders WHERE amount < 100) LOOP
    UPDATE orders SET status = 'SMALL' WHERE id = r.id;
END LOOP;

-- Fast: ఒకే UPDATE
UPDATE orders SET status = 'SMALL' WHERE amount < 100;
```

**Fix:**

- కుదిరితే ఒకే SQL.
- Row కి ప్రత్యేక logic ఉండి అది కుదరకపోతే `BULK COLLECT` + `FORALL`:

```sql
FETCH c BULK COLLECT INTO l_ids LIMIT 1000;
FORALL i IN 1 .. l_ids.COUNT
    UPDATE orders SET status = 'SMALL' WHERE id = l_ids(i);
```

### మనం చేసిన demo

100,000 orders లో 50,000 update చేస్తాం. చివర rollback, కాబట్టి ఎన్నిసార్లు నడిపినా data మారదు.

| API | ఏం చేస్తుంది |
|---|---|
| [`/api/dml/issue`](http://localhost:5290/api/dml/issue) | PL/SQL loop లో ఒక్కో row కి ఒక `UPDATE` |
| [`/api/dml/fixed`](http://localhost:5290/api/dml/fixed) | ఒకే `UPDATE` |
| [`/api/dml/bulk`](http://localhost:5290/api/dml/bulk) | `BULK COLLECT` + `FORALL`, 1000 చొప్పున |
| [`/api/dml/proof`](http://localhost:5290/api/dml/proof) | ఏ UPDATE ఎన్నిసార్లు నడిచింది |

**వచ్చిన ఫలితం** (2026-12-31, ఈ laptop లోని Oracle), ఒక్కో API కి 3 calls:

| | Row by row | ఒకే UPDATE | FORALL |
|---|---|---|---|
| ఒక API call కి UPDATE executions | 50,000 | 1 | 50 |
| ఒక API call కి UPDATE చదివిన blocks | సుమారు 150,000 | 52,004 | సుమారు 103,000 |
| సమయం | 1,798 నుంచి 3,430 ms | 906 నుంచి 1,291 ms | 1,365 నుంచి 1,924 ms |
| Update అయిన rows | 50,000 | 50,000 | 50,000 |

- ఇక్కడ loop కూడా Oracle లోపలే (PL/SQL) నడిచింది, అందుకే తేడా సుమారు 2 రెట్లే.  
  C# loop నుంచి పంపితే ప్రతి row కి network trip కూడా కలుస్తుంది. అది మనం కొలవలేదు.
- Code: `src/OracleGym/Challenges/07-RowByRowDml/DmlQueries.cs`, table: `db/07-row-by-row-dml.sql`

### Interview answer (ఒక నిమిషం)

> "I first ask whether the loop is needed at all.  
> Row-by-row work switches between PL/SQL and the SQL engine for every row,  
> and from C# it would be a network round trip per row.  
> I updated 50,000 rows in three ways.  
> The loop took 1.8 to 3.4 seconds, one UPDATE took 0.9 to 1.3 seconds,  
> and BULK COLLECT with FORALL was in between.  
> So my order is: one set-based statement first,  
> and FORALL in batches only when the logic doesn't fit in one statement.  
> I also think about undo size and lock time,  
> because one large UPDATE holds its locks until commit."

**Follow-up ప్రశ్నలు**

**Q:** Why LIMIT 1000 in BULK COLLECT?  
**A:** Without a limit, all rows are loaded into session memory (PGA).  
A limit keeps the memory steady.

**Q:** One row fails in FORALL. What happens?  
**A:** By default it stops at the error.  
With `SAVE EXCEPTIONS` it continues, and I read the failed rows from `SQL%BULK_EXCEPTIONS`.

**Q:** The data comes from C#. How do you avoid a loop?  
**A:** I use array binding in ODP.NET with `ArrayBindCount`, or `OracleBulkCopy` for large inserts.

### Code posters

![Code, check](posters/07-row-by-row-dml-2-code.png)

[↑ Top 10 కి](#top)

---

<a id="challenge-8"></a>

## 8. Foreign key, join column కి index లేదు

**ఒక్క మాటలో:** Parent లో ఒక row delete, కానీ child table మొత్తం వెతకాలి, వేరే session కోసం ఆగాలి.

![అర్థం](posters/08-foreign-key-index-1-concept.png)

### సమస్య, fix

**Issue:**

- `orders` లో ఒక row delete చేస్తే, దానికి `order_items` లో rows ఉన్నాయా అని Oracle చూడాలి.
- `order_id` కి index లేకపోతే child table మొత్తం చదవాలి.
- అక్కడ commit కాని మార్పు ఉన్న వేరే session కోసం ఆగాల్సి కూడా వస్తుంది.

**ముఖ్యమైన పదాలు:**

- **Parent, child:** `orders` parent. `order_items` child, `order_id` తో parent కి కలుస్తుంది.
- **Foreign key:** లేని order కి item ఉండకుండా చూసే నియమం.  
  Parent delete చేసినప్పుడు, దాని primary key మార్చినప్పుడు Oracle ఈ నియమాన్ని check చేస్తుంది.
- **Blocking:** ఒక session పని ఇంకో session commit లేదా rollback చేసేదాకా ఆగడం.  
  ఇద్దరూ ఒకరి కోసం ఒకరు ఆగితే deadlock.
- **Table lock:** పాత Oracle versions లో ఈ ఆగడం child table మీద  
  table lock వల్ల వస్తుంది (`enq: TM`). మన 26ai లో చూసింది కింద demo లో ఉంది.

Hotel లా అనుకోండి:

- ఒక room ఖాళీ చేసే ముందు, ఆ room పేరుతో bills ఉన్నాయా చూడాలి.
- Bills room number తో సర్ది ఉంటే వెంటనే తెలుస్తుంది.
- లేకపోతే bills అన్నీ తిరగేయాలి, ఎవరైనా ఒక bill రాస్తుంటే అది పూర్తయ్యేదాకా ఆగాలి.

```sql
FOREIGN KEY (order_id) REFERENCES orders (id)      -- index రాదు
DELETE FROM orders WHERE id = 50001;               -- order_items మొత్తం చదువుతుంది

CREATE INDEX ix_order_items_order_id ON order_items (order_id);
DELETE FROM orders WHERE id = 50001;               -- index లో చూస్తే చాలు
```

**Fix:**

- Foreign key column కి index.
- అదే column తో చేసే joins కి కూడా ఇది ఉపయోగపడవచ్చు.

**గుర్తుంచుకోండి:** Oracle primary key కి index ఇస్తుంది, foreign key కి తనంతట తాను index చేయదు.

### మనం చేసిన demo

- ఒకే data ఉన్న రెండు జతలు: 50,100 orders, 300,000 items.
- రెండో జతలో మాత్రమే `order_id` కి index ఉంది.
- ఒక API call లోనే రెండు sessions:

1. Session A: order 1 లోని ఒక item ని update చేసి, 2 seconds commit చేయకుండా ఉంచుతుంది.
2. Session B: సంబంధం లేని order 50001 (items లేవు) ని delete చేస్తుంది.

చివర రెండూ rollback, data మారదు.

| API | ఏం చేస్తుంది |
|---|---|
| [`/api/fk/issue`](http://localhost:5290/api/fk/issue) | foreign key కి index లేదు |
| [`/api/fk/fixed`](http://localhost:5290/api/fk/fixed) | foreign key కి index ఉంది |
| [`/api/fk/proof`](http://localhost:5290/api/fk/proof) | delete చదివిన blocks, సమయం |

**వచ్చిన ఫలితం** (2026-12-31, ఈ laptop లోని Oracle), ఒక్కో API కి 3 calls:

| | Issue | Fixed |
|---|---|---|
| Delete ఆగిందా | 3 సార్లూ ఆగింది | ఆగలేదు |
| Delete కి పట్టిన సమయం | 2,082 నుంచి 2,460 ms | 2 నుంచి 19 ms |
| ఒక delete కి చదివిన blocks | 4,123 | 15 |

- Issue లో సమయం ఎక్కువగా Session A కోసం ఆగిన 2 seconds.  
  నిజమైన app లో A ఎంతసేపు commit చేయకపోతే అంతసేపు ఆగుతుంది.
- **ఏ lock కోసం ఆగింది?** `v$session`, `v$lock` లో చూశాం: `enq: TX - row lock contention`.  
  Child table మీద table lock కోసం అడగలేదు.  
  పుస్తకాల్లో, పాత versions లో చెప్పేది `enq: TM - contention` (table lock).  
  మన Oracle 26ai (23.26.4) లో అది కనిపించలేదు, కానీ ఆగడం మాత్రం అదే.  
  ఈ మార్పు గురించి Oracle document మనకి దొరకలేదు, ఇది మన test లో చూసింది.
- `DELETE` plan లో child table కనిపించదు. కానీ blocks లో కనిపిస్తుంది: ఒక row delete కి 4,123.
- Join వేగం తేడాని ఇక్కడ కొలవలేదు.
- Code: `src/OracleGym/Challenges/08-ForeignKeyIndex/ForeignKeyQueries.cs`,  
  tables: `db/08-foreign-key-index.sql`

### Interview answer (ఒక నిమిషం)

> "Oracle creates an index for a primary key but not for a foreign key.  
> Without that index, deleting a parent row makes Oracle scan the whole child table,  
> and the delete can wait for uncommitted changes there.  
> I reproduced it with two sessions.  
> The delete had no child rows of its own, but it waited until the other session finished,  
> about two seconds, and read 4,123 blocks.  
> With an index on the foreign key it didn't wait and read 15 blocks.  
> Older versions show this as enq: TM contention.  
> On my 26ai database I saw a row lock wait instead, so I always check the actual wait event."

**Follow-up ప్రశ్నలు**

**Q:** Do you index every foreign key?  
**A:** Most of them.  
I may skip one if parent keys are never deleted or updated and the column isn't used in joins.

**Q:** How do you find who is blocking?  
**A:** I check `blocking_session` and `event` in `v$session`.

**Q:** How do you find foreign keys without an index?  
**A:** I compare `user_constraints` and `user_cons_columns` with `user_ind_columns`.

### Code posters

![Code, check](posters/08-foreign-key-index-2-code.png)

[↑ Top 10 కి](#top)

---

<a id="challenge-9"></a>

## 9. పాత statistics, తప్పు cardinality

**ఒక్క మాటలో:** Oracle దగ్గర ఉన్న లెక్కలు పాతవి, అందుకే తప్పు దారి ఎంచుకుంటుంది.

![అర్థం](posters/09-stale-statistics-1-concept.png)

### సమస్య, fix

**Issue:**

- Oracle plan ని నిజమైన data చూసి కాదు, దాచుకున్న లెక్కలు చూసి ఎంచుకుంటుంది.
- ఎక్కువ data మారాక ఆ లెక్కలు update కాకపోతే, తప్పు అంచనా వేసి తప్పు plan ఎంచుకుంటుంది.

**ముఖ్యమైన పదాలు:**

- **Statistics:** table లో ఎన్ని rows, column లో ఎలాంటి values ఉన్నాయో Oracle దాచుకున్న లెక్కలు.
- **Optimizer:** ఆ లెక్కలతో ఏ దారి తక్కువ పనో అంచనా వేసి plan ఎంచుకునే భాగం.
- **Cardinality:** ఒక మెట్టులో ఎన్ని rows వస్తాయనే అంచనా. Plan లో `E-Rows`.  
  నిజంగా వచ్చినవి `A-Rows`.
- **Stale:** statistics తీసుకున్నాక table చాలా మారిందని గుర్తు.  
  `user_tab_statistics` లో `stale_stats` = YES.

పాత map లా అనుకోండి:

- కొత్త రోడ్లు వచ్చినా పాత map తో వెళ్తే తప్పు దారి పడతాం.
- Statistics మళ్లీ తీసుకోవడం అంటే map ని update చేయడం.

```sql
-- 100,000 కొత్త orders load అయ్యాయి, statistics పాతవే
SELECT COUNT(*), SUM(amount) FROM orders
WHERE order_date >= :d;              -- కొన్ని rows అనుకుని index వాడుతుంది

BEGIN
    DBMS_STATS.GATHER_TABLE_STATS(USER, 'ORDERS');
END;
/
-- అదే query: ఎక్కువ rows అని తెలిసి full scan ఎంచుకుంటుంది
```

**Fix:**

- Statistics మళ్లీ తీసుకోవాలి.
- పెద్ద data load తర్వాత ఇది ముఖ్యం.

**ఎలా కనిపెట్టాలి:** `E-Rows`, `A-Rows` మధ్య పెద్ద తేడా ఉంటుంది.

### మనం చేసిన demo

- ఒకే data ఉన్న రెండు tables: 2025 లోని 400,000 orders.
- తర్వాత 2026 డిసెంబర్ లో 100,000 కొత్త orders load చేశాం.
- Load తర్వాత ఒక table కి మాత్రమే statistics మళ్లీ తీసుకున్నాం.
- Query: 2026-12-01 తర్వాతి orders మొత్తం.

| API | ఏం చేస్తుంది |
|---|---|
| [`/api/stats/issue`](http://localhost:5290/api/stats/issue) | load కి ముందు తీసిన statistics |
| [`/api/stats/fixed`](http://localhost:5290/api/stats/fixed) | load తర్వాత తీసిన statistics |
| [`/api/stats/proof`](http://localhost:5290/api/stats/proof) | `stale`, అంచనా rows, plan, blocks |

**వచ్చిన ఫలితం** (2026-12-31, ఈ laptop లోని Oracle), ఒక్కో API కి 5 calls:

| | Issue | Fixed |
|---|---|---|
| Statistics లో rows | 400,000 (`stale` = YES) | 500,000 (`stale` = NO) |
| Oracle అంచనా వేసిన rows | 87 | 21,183 |
| నిజంగా ఉన్న rows | 100,000 | 100,000 |
| Plan | `INDEX RANGE SCAN` | `TABLE ACCESS FULL` |
| ఒక్కో call కి చదివిన blocks | 43,321 | 7,186 |
| మొదటి call తర్వాత సమయం | 134 నుంచి 207 ms | 89 నుంచి 128 ms |

- Challenge 2 కి ఇది తిరగబడిన కథ: ఇక్కడ index తప్పు, full scan సరైనది. ఎక్కువ rows కావాలి కాబట్టి.
- కొత్త statistics తో కూడా అంచనా సరిగ్గా లేదు (21,183), కానీ సరైన plan ఎంచుకోవడానికి అది సరిపోయింది.
- Data అంతా memory లో ఉంది కాబట్టి సమయంలో తేడా తక్కువ. Blocks లో 6 రెట్లు.  
  మొదటి call లో (disk నుంచి) fixed కే ఎక్కువ పట్టింది: 965 ms, issue 522 ms.
- Demo కోసం పాత statistics ని lock చేశాం, లేకపోతే Oracle రాత్రి job వాటిని సరిచేసేస్తుంది.
- Code: `src/OracleGym/Challenges/09-StaleStatistics/StatsQueries.cs`,  
  tables: `db/09-stale-statistics.sql`

### Interview answer (ఒక నిమిషం)

> "When a query becomes slow after a large data load,  
> I compare the estimated rows with the actual rows in the plan.  
> In my test I loaded 100,000 new rows without gathering statistics.  
> Oracle expected 87 rows, chose an index, and read 43,321 blocks.  
> After I gathered statistics, it chose a full scan and read 7,186.  
> This is a good example that an index isn't always faster.  
> The new estimate still wasn't exact, but it was close enough to get the right plan.  
> For large loads, I gather statistics as the last step of the load job."

**Follow-up ప్రశ్నలు**

**Q:** Oracle gathers statistics automatically. Why do it yourself?  
**A:** The automatic job runs in a maintenance window.  
Queries that run between the load and that window use old statistics.

**Q:** How do you see estimated and actual rows?  
**A:** I run the query with the `GATHER_PLAN_STATISTICS` hint and  
read `E-Rows` and `A-Rows` with `DBMS_XPLAN.DISPLAY_CURSOR`.

**Q:** Can new statistics make things worse?  
**A:** Yes, a plan can change.  
For critical queries I compare plans before and after, and I can restore the old statistics.

### Code posters

![Code, check](posters/09-stale-statistics-2-code.png)

[↑ Top 10 కి](#top)

---

<a id="challenge-10"></a>

## 10. Unstable bind plan

**ఒక్క మాటలో:** అదే query, ఒక value కి fast, ఇంకో value కి slow.

![అర్థం](posters/10-unstable-bind-plan-1-concept.png)

### సమస్య, fix

**Issue:**

- Oracle మొదటిసారి వచ్చిన bind value చూసి plan ఎంచుకుని,  
  అదే plan ని తర్వాతి values కి కూడా వాడుతుంది.
- ఒక value కి మంచి plan ఇంకో value కి slow కావచ్చు.

**ముఖ్యమైన పదాలు:**

- **Data skew:** values సమానంగా లేకపోవడం. ఉదాహరణకి `status` లో దాదాపు అన్నీ `CLOSED`, కొన్నే `OPEN`.
- **Bind peeking:** మొదటి parse లో వచ్చిన value ని చూసి plan ఎంచుకోవడం.
- **Histogram:** ఒక్కో value కి ఎన్ని rows ఉన్నాయో చెప్పే statistics.  
  ఇది ఉంటేనే skew Oracle కి తెలుస్తుంది.
- **Adaptive cursor sharing:** ఒక slow call తర్వాత,  
  వేరే value కి వేరే plan కావాలని Oracle తనే తెలుసుకోవడం.
- **Child cursor:** ఒకే SQL కి ఉన్న ఒక్కో plan.

Shop కి వెళ్లడంలా అనుకోండి:

- మొదటి customer 1000 వస్తువులు అడిగాడని lorry తెచ్చాం.
- తర్వాతి customer ఒక్క వస్తువు అడిగినా అదే lorry పంపడమే ఈ సమస్య.

```sql
SELECT COUNT(*), SUM(amount) FROM orders WHERE status = :s
-- మొదట :s = 'CLOSED'   full scan ఎంచుకుంటుంది, సరైనదే
-- తర్వాత :s = 'OPEN'     అదే full scan, కానీ index అయితే చాలు

SELECT /*+ BIND_AWARE */ COUNT(*), SUM(amount) FROM orders WHERE status = :s
-- ప్రతి value కి తగిన plan
```

**Fix:**
1. ఏ plans వాడుతోందో పోల్చాలి (`v$sql` లో `plan_hash_value`).
2. Skew ఉన్న column కి histogram తీసుకోవాలి.  
   దానితో Oracle వేర్వేరు values కి వేర్వేరు plans వాడగలదు.
3. మొదటి slow call కూడా వద్దనుకుంటే query లో `/*+ BIND_AWARE */` hint.
4. ఒకే మంచి plan అందరికీ సరిపోతే, దాన్ని SQL Plan Baseline తో స్థిరంగా ఉంచాలి.

```sql
BEGIN
    DBMS_STATS.GATHER_TABLE_STATS(USER, 'ORDERS',
        method_opt => 'FOR COLUMNS status SIZE 254');
END;
/
```

### మనం చేసిన demo

- 500,000 orders లో `OPEN` 50 మాత్రమే, మిగతావి `CLOSED`.
- `status` కి index, histogram రెండూ ఉన్నాయి.
- ఒక API call లోనే ఒకే SQL ని మూడుసార్లు నడుపుతుంది: మొదటి status ఒకసారి, రెండోది రెండుసార్లు.
- ఒక్కో దాని plan, blocks result లోనే వస్తాయి.

| API | ఏం చేస్తుంది |
|---|---|
| [`/api/bind/issue`](http://localhost:5290/api/bind/issue?first=CLOSED) | మామూలు bind. `first=OPEN` తో కూడా చూడండి |
| [`/api/bind/fixed`](http://localhost:5290/api/bind/fixed?first=CLOSED) | `/*+ BIND_AWARE */` hint తో |

**వచ్చిన ఫలితం** (2026-12-31, ఈ laptop లోని Oracle):

| Call | Issue: plan, blocks | Fixed: plan, blocks |
|---|---|---|
| 1. `CLOSED` | `TABLE ACCESS FULL`, 7,150 | `TABLE ACCESS FULL`, 7,150 |
| 2. `OPEN` | **`TABLE ACCESS FULL`, 7,150** | `INDEX RANGE SCAN`, 53 |
| 3. `OPEN` | `INDEX RANGE SCAN`, 53 | `INDEX RANGE SCAN`, 53 |

ముందు `OPEN` పంపితే:

| Call | Issue: plan, blocks | Fixed: plan, blocks |
|---|---|---|
| 1. `OPEN` | `INDEX RANGE SCAN`, 53 | `INDEX RANGE SCAN`, 53 |
| 2. `CLOSED` | **`INDEX RANGE SCAN`, 8,400** | `TABLE ACCESS FULL`, 7,150 |
| 3. `CLOSED` | `TABLE ACCESS FULL`, 7,150 | `TABLE ACCESS FULL`, 7,150 |

- Issue లో రెండో call కి మొదటి value plan నే వాడింది.  
  మూడో call కి Oracle తనే సరిచేసుకుంది (adaptive cursor sharing), ఎందుకంటే histogram ఉంది.
- **.NET లో ఒక మెలిక:** ODP.NET తన statement cache నుంచి అదే SQL ని నేరుగా నడిపినప్పుడు,  
  మన test లో Oracle మూడో call కి కూడా plan ని సరిచేసుకోలేదు.  
  `command.AddToStatementCache = false` పెట్టాక సరిచేసుకుంది, అందుకే demo code లో అది ఉంది.  
  `BIND_AWARE` కి ఈ setting లేకుండా కూడా సరైన plan వచ్చింది.
- `BIND_AWARE` తో ఆ ఒక్క slow call కూడా రాలేదు.
- ప్రతి plan కి ఒక child cursor: result లో `childCursor` 0, 1.
- SQL Plan Baseline ని మనం ఇంకా నడపలేదు.
- Code: `src/OracleGym/Challenges/10-UnstableBindPlan/BindPlanQueries.cs`,  
  table: `db/10-unstable-bind-plan.sql`

### Interview answer (ఒక నిమిషం)

> "When the same query is sometimes fast and sometimes slow,  
> I check whether the plan suits the bind value.  
> Oracle looks at the first bind value, chooses a plan, and may reuse it for other values.  
> In my test only 50 of 500,000 rows were OPEN.  
> After a call for CLOSED, the call for OPEN reused the full scan and read 7,150 blocks.  
> The index plan needed only 53. A histogram tells the optimizer about the skew,  
> and adaptive cursor sharing corrected the plan on the next call.  
> With the BIND_AWARE hint, even that one slow call didn't happen."

**Follow-up ప్రశ్నలు**

**Q:** Oracle corrects itself. Why use the hint?  
**A:** It corrects itself only after a bad execution.  
In my .NET test it didn't correct itself at all while ODP.NET reused the cached statement.  
The hint gave the right plan from the first call.

**Q:** Would you use literals instead of binds?  
**A:** Only for a column with a few fixed values, such as status.  
For IDs, literals bring back the hard parse problem.

**Q:** When do you use a SQL Plan Baseline?  
**A:** When one plan is good for all values and I want to keep it stable.  
It is not the right tool when different values need different plans.

**19 తో తేడా:**

- ఇక్కడ bind value మారితే speed మారుతుంది.
- 19 లో అదే query కి కాలంతో పాటు plan మారుతుంది.

### Code posters

![Code, check](posters/10-unstable-bind-plan-2-code.png)

[↑ Top 10 కి](#top)

---

<a id="challenge-11"></a>

## 11. Row lock wait, deadlock

**Issue:**

- **Blocking:** Session A ఒక row ని update చేసి commit చేయలేదు. Session B అదే row కోసం ఆగుతుంది.
- **Deadlock:** A దగ్గర row 1 ఉంది, row 2 కావాలి. B దగ్గర row 2 ఉంది, row 1 కావాలి.  
  Oracle దీన్ని గుర్తించి ఒక session లోని statement కి `ORA-00060` ఇస్తుంది.

**Fix:**
1. అందరూ rows ని ఒకే order లో update చేయాలి, ఉదాహరణకి చిన్న id నుంచి పెద్ద id కి.
2. Transactions చిన్నగా ఉంచాలి. మధ్యలో API call లాంటి slow పని చేయకూడదు.
3. `ORA-00060` వస్తే rollback చేసి, transaction ని మళ్లీ ప్రయత్నించాలి.

**ఎలా కనిపెట్టాలి:**

- `v$session` లో `blocking_session` చూడాలి.
- Deadlock వివరాలు Oracle trace file లో ఉంటాయి.

**Interview లో:**

> "Blocking is when one session waits for another to release a lock.  
> A deadlock is when two sessions wait for each other,  
> and Oracle ends one of the statements with ORA-00060.  
> I prevent it by updating rows in the same order everywhere and keeping transactions short.  
> The application should also roll back and retry when it gets this error."

---

<a id="challenge-12"></a>

## 12. SELECT *

**Issue:**

- రెండు columns కావాలి, కానీ అన్నీ తెస్తున్నాం.
- Disk, network, C# memory మూడూ వృథా.
- పెద్ద `CLOB` column ఉంటే ఇంకా ఎక్కువ.
- కావాల్సినవి index లోనే ఉన్నా table కి వెళ్లాల్సి వస్తుంది.

```sql
SELECT * FROM orders WHERE customer = :c
```

**Fix:** కావాల్సిన columns మాత్రమే.

```sql
SELECT id, amount FROM orders WHERE customer = :c
```

**Interview లో:**

> "SELECT * reads and sends columns nobody uses,  
> and it can stop Oracle from answering from the index alone.  
> It can also break code when a column is added.  
> I select only the columns I need."

---

<a id="challenge-13"></a>

## 13. Cartesian join

**Issue:**

- Join condition మర్చిపోతే ఒక table లోని ప్రతి row ఇంకో table లోని ప్రతి row తో కలుస్తుంది.
- 1000 orders, 100 customers అయితే 100,000 rows.

```sql
SELECT o.id, c.name FROM orders o, customers c
```

**Fix:**

- సరైన join condition.
- `JOIN ... ON` రాస్తే మర్చిపోవడం కష్టం.

```sql
SELECT o.id, c.name
FROM orders o
JOIN customers c ON c.id = o.customer_id
```

**ఎలా కనిపెట్టాలి:**

- Plan లో `MERGE JOIN CARTESIAN`.
- చిన్న tables కి optimizer తనే అలా ఎంచుకోవచ్చు, కాబట్టి ముందు join condition ఉందో చూడాలి.

**Interview లో:**

> "A Cartesian join happens when the join condition is missing,  
> so every row matches every other row and the row count explodes.  
> In the plan I see MERGE JOIN CARTESIAN.  
> I add the correct join condition and use ANSI join syntax so it is hard to miss."

---

<a id="challenge-14"></a>

## 14. Heavy DISTINCT

**Issue:**

- Orders ఉన్న customers కావాలి.
- Join చేస్తే 50 orders ఉన్న customer 50 సార్లు వస్తాడు.
- తర్వాత `DISTINCT` తో duplicates తీసేయడానికి పెద్ద sort లేదా hash కావాలి.

```sql
SELECT DISTINCT c.id, c.name
FROM customers c JOIN orders o ON o.customer_id = c.id
```

**Fix:**

- `EXISTS`.
- Duplicates అసలు తయారవ్వవు.

```sql
SELECT c.id, c.name
FROM customers c
WHERE EXISTS (SELECT 1 FROM orders o WHERE o.customer_id = c.id)
```

**ఎలా కనిపెట్టాలి:** Plan లో `HASH UNIQUE` లేదా `SORT UNIQUE`.

**Interview లో:**

> "Often DISTINCT only hides duplicates that a join created.  
> If I only need to know that a matching row exists, I use EXISTS.  
> It avoids creating the duplicates, so there is no large sort to remove them."

---

<a id="challenge-15"></a>

## 15. LIKE '%abc', OR

**Issue:**

- Index పదం మొదటి అక్షరాలతో క్రమంలో ఉంటుంది.
- `'%abc'` లో మొదలు తెలియదు కాబట్టి index range scan కుదరదు.
- `OR` లో ఒక column కి index లేకపోతే table మొత్తం చదవాల్సి రావచ్చు.

```sql
WHERE customer LIKE '%kumar'
WHERE customer = :c OR phone = :p
```

**Fix:**

- కుదిరితే `'abc%'` వాడాలి.
- మధ్యలో పదాలు వెతకాలంటే Oracle Text.
- `OR` కి రెండు columns కీ index పెట్టాలి, లేదా రెండు queries గా విడగొట్టాలి.

```sql
SELECT id, customer FROM orders WHERE customer = :c
UNION
SELECT id, customer FROM orders WHERE phone = :p
```

**Interview లో:**

> "A B-tree index is ordered by the first characters, so a leading wildcard can't use a range scan.  
> I use a trailing wildcard if the business allows it, or Oracle Text for word search.  
> For OR on different columns, I index both columns or rewrite the query as a UNION."

---

<a id="challenge-16"></a>

## 16. Huge CTE

**Issue:**

- CTE ని ఒకటి కంటే ఎక్కువసార్లు వాడితే Oracle దాని result ని temp లో రాయవచ్చు (materialize).
- Filter బయట ఉంటే, అవసరం లేని rows కూడా temp లోకి వెళ్తాయి.

```sql
WITH t AS (
    SELECT customer, order_date, amount FROM orders     -- అన్ని rows
)
SELECT a.customer, a.amount
FROM t a
WHERE a.order_date >= :d
  AND a.amount > (SELECT AVG(amount) FROM t WHERE order_date >= :d)
```

**Fix:** Filter ని CTE లోపల పెట్టాలి.

```sql
WITH t AS (
    SELECT customer, amount FROM orders
    WHERE order_date >= :d                              -- ముందే filter
)
SELECT customer, amount
FROM t
WHERE amount > (SELECT AVG(amount) FROM t)
```

**ఎలా కనిపెట్టాలి:** Plan లో `TEMP TABLE TRANSFORMATION`, `LOAD AS SELECT`.

**Interview లో:**

> "When a CTE is used more than once, Oracle may write its result to temporary space.  
> If the filter is outside, it stores rows that are thrown away later.  
> I move the filter inside the CTE and keep only the columns I need,  
> so the temporary result stays small."

---

<a id="challenge-17"></a>

## 17. Slow GROUP BY

**Issue:**

- Group చేయడానికి Oracle చాలా rows ని చదివి, sort లేదా hash చేయాలి.
- Memory (PGA) చాలకపోతే temp disk వాడుతుంది, ఇంకా slow.

```sql
SELECT customer, SUM(amount)
FROM orders
WHERE status = :s
GROUP BY customer
```

**Fix:**

- Filter column ముందు, group column తర్వాత, sum చేసే column చివర ఉండే composite index.
- Table కి వెళ్లకుండా index నుంచే జవాబు రావచ్చు.

```sql
CREATE INDEX ix_orders_status_cust ON orders (status, customer, amount);
```

**ఎలా కనిపెట్టాలి:**

- Plan లో `HASH GROUP BY`, `SORT GROUP BY`.
- Temp వాడిందో `v$sql_workarea` లో చూడొచ్చు.

**Interview లో:**

> "A slow GROUP BY usually reads and sorts too many rows.  
> First I filter as early as possible.  
> Then a composite index with the filter column,  
> the grouping column and the summed column can let Oracle answer from the index alone.  
> For reports that run often, a materialized view is another option."

---

<a id="challenge-18"></a>

## 18. App-side filtering

**Issue:**

- Rows అన్నీ C# లోకి తెచ్చి అక్కడ filter చేయడం.
- 10 rows కోసం లక్ష rows network మీద వస్తాయి.

```csharp
var all = await db.Orders.ToListAsync();
var open = all.Where(o => o.Status == "OPEN");
```

**Fix:**

- SQL `WHERE` లో filter చేయాలి.
- EF Core లో `Where` ని `ToListAsync` కి ముందు రాయాలి.

```sql
SELECT id, customer, amount FROM orders WHERE status = :s
```

**ఎలా కనిపెట్టాలి:** API తెచ్చిన rows, చివరికి user కి ఇచ్చిన rows మధ్య పెద్ద తేడా.

**Interview లో:**

> "If the application loads all rows and filters in memory, it wastes database,  
> network and application memory, and the index is never used.  
> I put the filter in the SQL WHERE clause.  
> In EF Core that means calling Where before ToListAsync."

---

<a id="challenge-19"></a>

## 19. Plan regression

**Issue:**

- నిన్న fast గా ఉన్న query ఈరోజు slow.
- Code మారలేదు, plan మారింది.
- Statistics మారడం, Oracle upgrade, index మార్పు కారణం కావచ్చు.

```sql
SELECT sql_id, plan_hash_value, executions,
       ROUND(elapsed_time / NULLIF(executions, 0) / 1000) AS avg_ms
FROM v$sql
WHERE sql_id = :id
```

**Fix:**

- పాత plan, కొత్త plan పోల్చి, ఏం మారిందో కనిపెట్టాలి.
- మంచి plan ని SQL Plan Baseline తో స్థిరంగా ఉంచాలి.

```sql
DECLARE
    n PLS_INTEGER;
BEGIN
    n := DBMS_SPM.LOAD_PLANS_FROM_CURSOR_CACHE(
             sql_id => 'SQL_ID', plan_hash_value => 1234567890);
END;
/
```

**ఎలా కనిపెట్టాలి:** `plan_hash_value` మారిందా, దానితో సగటు సమయం పెరిగిందా చూడాలి.

**Interview లో:**

> "Plan regression means the query didn't change but its execution plan did,  
> for example after new statistics or an upgrade.  
> I compare the old and new plan hash values and their average time, find what changed,  
> and fix the cause.  
> To protect a critical query, I keep the good plan with a SQL Plan Baseline."

---

<a id="challenge-20"></a>

## 20. ORA-01555: snapshot too old

**Issue:**

- Query మొదలైనప్పటి data నే Oracle చివరి దాకా చూపించాలి.
- దానికి పాత values ని undo నుంచి చదువుతుంది.
- Query చాలాసేపు నడిచేలోపు ఆ undo ని కొత్త transactions వాడేసుకుంటే `ORA-01555` వస్తుంది.

**Fix:**
1. Query ని వేగంగా చేయాలి, లేదా పనిని చిన్న భాగాలుగా విడగొట్టాలి.
2. Cursor loop లోపల commit చేయకూడదు. ఆ commits వల్ల మన cursor కి కావాల్సిన undo నే పోవచ్చు.
3. అవసరమైతే DBA తో undo tablespace, `undo_retention` పెంచాలి.

**Interview లో:**

> "Oracle gives a query a consistent view of the data from the time it started, using undo.  
> If the query runs long and that undo is overwritten, you get ORA-01555.  
> I first make the query faster and remove commits inside the cursor loop.  
> If it is still needed, I ask the DBA to increase undo size and retention."

---

<a id="challenge-21"></a>

## 21. NOT IN, NULL

**Issue:**

- Orders లేని customers కావాలి.
- కానీ `orders.customer_id` లో ఒక్క `NULL` ఉన్నా result 0 rows.
- ఎందుకంటే `id <> NULL` అనేది true కాదు, unknown.

```sql
SELECT * FROM customers
WHERE id NOT IN (SELECT customer_id FROM orders)
```

**Fix:** `NOT EXISTS`.

```sql
SELECT * FROM customers c
WHERE NOT EXISTS (SELECT 1 FROM orders o WHERE o.customer_id = c.id)
```

**గుర్తుంచుకోండి:**

- ఇది performance సమస్య కాదు, తప్పు result.
- Error కూడా రాదు, అందుకే కనిపెట్టడం కష్టం.

**Interview లో:**

> "If the subquery in NOT IN returns even one NULL,  
> the condition is never true and the query returns no rows, without any error.  
> I use NOT EXISTS, which handles NULLs correctly, or make sure the column can't be NULL."

---

## తర్వాత చూసేవి

- **AWR, SQL Monitor (19, Plan regression):** ఇప్పుడు చేయట్లేదు.  
  కారణం: production లో వీటికి అదనపు Oracle licence (Diagnostics Pack, Tuning Pack) కావాలి.  
  అప్పటిదాకా `v$sql` తో plans పోల్చడం నేర్చుకుందాం.
- **ఏ query అని ముందే తెలియకపోతే, DBA ఈ సమస్యని ఎలా కనిపెడతాడు?**  
  చూడాల్సినవి: hard parse count, library cache waits, shared pool లో ఖాళీ, `ORA-04031`.  
  ఇది ఇంకా పరీక్షించలేదు.
  - ఒకటి మాత్రం చూశాం: `force_matching_signature` తో group చేస్తే IN list సమస్య దొరకదు.  
    2, 3, 4, 5 binds ఉన్న నాలుగు SQLs కి నాలుగు వేర్వేరు signatures వచ్చాయి.  
    అది literals తేడాని మాత్రమే కలుపుతుంది. అందుకే పైన `SUBSTR(sql_text, 1, 60)` తో group చేశాం.
