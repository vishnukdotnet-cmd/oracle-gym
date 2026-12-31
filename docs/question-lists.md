# అసలు question lists (reference మాత్రమే)

ఇది పాత record. Practice కి వాడేది [README.md](../README.md) లోని 21 unique challenges. రెండు lists లో మొత్తం 31 ఉన్నాయి, duplicates కలిపాక 21 వచ్చాయి.

## List A: మన మొదటి 11

| A | Challenge | README లో |
|---|---|---|
| 1 | IN list, hard parse | 1 |
| 2 | Index ఉన్నా వాడకపోవడం (`TRUNC(order_date)`) | 3 |
| 3 | Implicit conversion | 4 |
| 4 | పాత statistics | 9 |
| 5 | ఒకే query, ఒకసారి fast, ఒకసారి slow | 10 |
| 6 | Slow deep paging | 6 |
| 7 | Row-by-row processing | 7 |
| 8 | Blocking, deadlock (ORA-00060) | 11 |
| 9 | Foreign key కి index లేకపోవడం | 8 |
| 10 | ORA-01555: snapshot too old | 20 |
| 11 | NOT IN + NULL | 21 |

## List B: Top 20 Oracle Challenges (photo లోని poster నుంచి)

| B | Issue | Fix concept | README లో |
|---|---|---|---|
| 1 | Full Table Scan | B-tree Index | 2 |
| 2 | Missing Join Index | FK Indexing | 8 |
| 3 | Function on Column | Function-Based Index | 3 |
| 4 | Implicit Conversion | Datatype Match | 4 |
| 5 | SELECT * Wide Rows | Projection Pruning | 12 |
| 6 | N+1 Queries | Set-Based SQL | 5 |
| 7 | Cartesian Join | Join Predicates | 13 |
| 8 | Bad Cardinality | Fresh Stats / CBO | 9 |
| 9 | Unstable Bind Plan | Adaptive Cursors | 10 |
| 10 | Deep OFFSET Pages | Keyset Pagination | 6 |
| 11 | Heavy DISTINCT | EXISTS Semi-Join | 14 |
| 12 | Hot Row Lock Wait | Short Transactions | 11 |
| 13 | Deadlock | Consistent Lock Order | 11 |
| 14 | Leading LIKE / OR | Rewrite / Text | 15 |
| 15 | Huge CTE Materialize | Predicate Pushdown | 16 |
| 16 | Slow GROUP BY | Composite Index | 17 |
| 17 | Hard Parse Storm | Bind Variables | 1 |
| 18 | App-Side Filtering | Filter in SQL | 18 |
| 19 | Plan Regression | AWR / SQL Monitor | 19 |
| 20 | Row-by-Row DML | FORALL Bulk Bind | 7 |

## ఏవి, ఎందుకు కలిపాం

| A | B | ఎందుకు |
|---|---|---|
| 1 | 17 | రెండూ hard parse సమస్యలే. పూర్తిగా ఒకటి కాదు: B17 fix bind variables వాడటం, మనది ids అన్నిటికీ **ఒకే** bind variable వాడటం |
| 2 | 3 | Column మీద function వల్ల index వాడలేకపోవడం |
| 3 | 4 | అదే సమస్య |
| 4 | 8 | పాత statistics వల్లే తరచుగా rows అంచనా (cardinality) తప్పుతుంది |
| 5 | 9 | Bind value ని బట్టి plan సరిపోకపోవడం |
| 6 | 10 | అదే సమస్య |
| 7 | 20 | అదే సమస్య |
| 8 | 12, 13 | Lock కోసం ఆగడం, deadlock రెండూ ఒకే challenge లో |
| 9 | 2 | Foreign key నే సాధారణంగా join column |

- A లో మాత్రమే ఉన్నవి: 10, 11
- B లో మాత్రమే ఉన్నవి: 1, 5, 6, 7, 11, 14, 15, 16, 18, 19
