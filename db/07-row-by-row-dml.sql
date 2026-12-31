-- Challenge 7: 100,000 rows. వాటిలో amount < 500 ఉన్నవి 50,000.
ALTER SESSION SET CONTAINER = FREEPDB1;

CREATE TABLE demo.dml_orders AS
SELECT n AS id, MOD(n, 1000) AS amount, CAST('NEW' AS VARCHAR2(10)) AS status
FROM (SELECT (a.l - 1) * 1000 + b.l AS n
      FROM (SELECT LEVEL AS l FROM dual CONNECT BY LEVEL <= 100) a
      CROSS JOIN (SELECT LEVEL AS l FROM dual CONNECT BY LEVEL <= 1000) b);

ALTER TABLE demo.dml_orders ADD CONSTRAINT pk_dml_orders PRIMARY KEY (id);
