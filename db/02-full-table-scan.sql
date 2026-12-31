-- Challenge 2: ఒకే data ఉన్న రెండు tables. తేడా ఒక్కటే: రెండోదానికి customer మీద index ఉంది.
-- 500,000 rows, 50,000 customers, ఒక్కో customer కి 10 orders.
ALTER SESSION SET CONTAINER = FREEPDB1;

CREATE TABLE demo.orders_no_index AS
SELECT n AS id,
       CAST('Customer ' || (MOD(n, 50000) + 1) AS VARCHAR2(50)) AS customer,
       CAST(MOD(n, 900) + 100 AS NUMBER(10, 2)) AS amount,
       CAST(RPAD('note ', 80, 'x') AS VARCHAR2(80)) AS note
FROM (SELECT (a.l - 1) * 1000 + b.l AS n
      FROM (SELECT LEVEL AS l FROM dual CONNECT BY LEVEL <= 500) a
      CROSS JOIN (SELECT LEVEL AS l FROM dual CONNECT BY LEVEL <= 1000) b);

CREATE TABLE demo.orders_with_index AS SELECT * FROM demo.orders_no_index;

-- Fix: filter column కి B-tree index.
CREATE INDEX demo.ix_orders_customer ON demo.orders_with_index (customer);

-- /api/scan/proof లో execution plan చూపించడానికి. Demo కోసం మాత్రమే.
GRANT SELECT ON v_$sql_plan TO demo;
