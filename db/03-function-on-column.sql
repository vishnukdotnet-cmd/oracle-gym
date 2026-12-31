-- Challenge 3, 6: 500,000 orders, రోజుకి 250. id కి primary key, order_date కి index.
ALTER SESSION SET CONTAINER = FREEPDB1;

CREATE TABLE demo.orders_by_date AS
SELECT n AS id,
       CAST('Customer ' || (MOD(n, 50000) + 1) AS VARCHAR2(50)) AS customer,
       DATE '2021-07-01' + (n - 1) / 250 AS order_date,
       CAST(MOD(n, 900) + 100 AS NUMBER(10, 2)) AS amount,
       CAST(RPAD('note ', 80, 'x') AS VARCHAR2(80)) AS note
FROM (SELECT (a.l - 1) * 1000 + b.l AS n
      FROM (SELECT LEVEL AS l FROM dual CONNECT BY LEVEL <= 500) a
      CROSS JOIN (SELECT LEVEL AS l FROM dual CONNECT BY LEVEL <= 1000) b);

ALTER TABLE demo.orders_by_date ADD CONSTRAINT pk_orders_by_date PRIMARY KEY (id);
CREATE INDEX demo.ix_orders_by_date ON demo.orders_by_date (order_date);
