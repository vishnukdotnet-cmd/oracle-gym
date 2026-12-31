-- Challenge 5: 100,000 orders (1000 customers, ఒక్కొక్కరికి 100), ఒక్కో order కి 3 items.
ALTER SESSION SET CONTAINER = FREEPDB1;

CREATE TABLE demo.shop_orders AS
SELECT n AS id, CAST('Customer ' || (MOD(n, 1000) + 1) AS VARCHAR2(50)) AS customer
FROM (SELECT (a.l - 1) * 1000 + b.l AS n
      FROM (SELECT LEVEL AS l FROM dual CONNECT BY LEVEL <= 100) a
      CROSS JOIN (SELECT LEVEL AS l FROM dual CONNECT BY LEVEL <= 1000) b);

ALTER TABLE demo.shop_orders ADD CONSTRAINT pk_shop_orders PRIMARY KEY (id);
CREATE INDEX demo.ix_shop_orders_customer ON demo.shop_orders (customer);

CREATE TABLE demo.shop_order_items AS
SELECT (o.id - 1) * 3 + l.n AS id, o.id AS order_id,
       CAST('Product ' || l.n AS VARCHAR2(50)) AS product, l.n AS qty
FROM demo.shop_orders o
CROSS JOIN (SELECT LEVEL AS n FROM dual CONNECT BY LEVEL <= 3) l;

CREATE INDEX demo.ix_shop_items_order ON demo.shop_order_items (order_id);
