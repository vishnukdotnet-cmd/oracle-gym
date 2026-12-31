-- Challenge 10: 500,000 orders. 50 మాత్రమే OPEN, మిగతావన్నీ CLOSED. status కి index, histogram ఉన్నాయి.
ALTER SESSION SET CONTAINER = FREEPDB1;

CREATE TABLE demo.orders_skewed AS
SELECT n AS id, CAST(CASE WHEN MOD(n, 10000) = 0 THEN 'OPEN' ELSE 'CLOSED' END AS VARCHAR2(10)) AS status,
       CAST(MOD(n, 900) + 100 AS NUMBER(10, 2)) AS amount,
       CAST(RPAD('note ', 80, 'x') AS VARCHAR2(80)) AS note
FROM (SELECT (a.l - 1) * 1000 + b.l AS n
      FROM (SELECT LEVEL AS l FROM dual CONNECT BY LEVEL <= 500) a
      CROSS JOIN (SELECT LEVEL AS l FROM dual CONNECT BY LEVEL <= 1000) b);
CREATE INDEX demo.ix_orders_skewed_status ON demo.orders_skewed (status);

EXEC DBMS_STATS.GATHER_TABLE_STATS('DEMO', 'ORDERS_SKEWED', method_opt => 'FOR ALL COLUMNS SIZE 1 FOR COLUMNS status SIZE 254');

-- ఒక్కో child cursor plan, blocks చూడటానికి. Demo కోసం మాత్రమే.
GRANT SELECT ON v_$sql TO demo;
