-- Challenge 9: ఒకే data ఉన్న రెండు tables. మొదటిదానికి పాత statistics, రెండోదానికి కొత్తవి.
ALTER SESSION SET CONTAINER = FREEPDB1;

-- పాత data: 400,000 orders, అన్నీ 2025 లోవి.
CREATE TABLE demo.orders_old_stats AS
SELECT n AS id, DATE '2025-01-01' + MOD(n * 7919, 365) AS order_date,
       CAST(MOD(n, 900) + 100 AS NUMBER(10, 2)) AS amount,
       CAST(RPAD('note ', 80, 'x') AS VARCHAR2(80)) AS note
FROM (SELECT (a.l - 1) * 1000 + b.l AS n
      FROM (SELECT LEVEL AS l FROM dual CONNECT BY LEVEL <= 400) a
      CROSS JOIN (SELECT LEVEL AS l FROM dual CONNECT BY LEVEL <= 1000) b);
CREATE INDEX demo.ix_orders_old_stats ON demo.orders_old_stats (order_date);
CREATE TABLE demo.orders_new_stats AS SELECT * FROM demo.orders_old_stats;
CREATE INDEX demo.ix_orders_new_stats ON demo.orders_new_stats (order_date);

EXEC DBMS_STATS.GATHER_TABLE_STATS('DEMO', 'ORDERS_OLD_STATS');
-- రాత్రి auto job వచ్చి statistics సరిచేయకుండా lock. Demo కోసం మాత్రమే.
EXEC DBMS_STATS.LOCK_TABLE_STATS('DEMO', 'ORDERS_OLD_STATS');

-- తర్వాత పెద్ద load: 2026 డిసెంబర్ లో 100,000 కొత్త orders.
INSERT INTO demo.orders_old_stats
SELECT 400000 + n, DATE '2026-12-01' + MOD(n * 7919, 30), MOD(n, 900) + 100, RPAD('note ', 80, 'x')
FROM (SELECT (a.l - 1) * 1000 + b.l AS n
      FROM (SELECT LEVEL AS l FROM dual CONNECT BY LEVEL <= 100) a
      CROSS JOIN (SELECT LEVEL AS l FROM dual CONNECT BY LEVEL <= 1000) b);
INSERT INTO demo.orders_new_stats SELECT * FROM demo.orders_old_stats WHERE id > 400000;
COMMIT;

-- Fix: load అయ్యాక statistics మళ్లీ తీసుకోవడం.
EXEC DBMS_STATS.GATHER_TABLE_STATS('DEMO', 'ORDERS_NEW_STATS');
EXEC DBMS_STATS.FLUSH_DATABASE_MONITORING_INFO;
