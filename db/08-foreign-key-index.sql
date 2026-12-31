-- Challenge 8: ఒకే data ఉన్న రెండు parent, child జతలు. రెండో జతలో foreign key కి index ఉంది.
-- 50,100 orders. చివరి 100 orders కి items లేవు, కాబట్టి వాటిని delete చేయొచ్చు.
ALTER SESSION SET CONTAINER = FREEPDB1;

CREATE TABLE demo.fk_orders_no_index AS
SELECT LEVEL AS id, CAST('Customer ' || LEVEL AS VARCHAR2(50)) AS customer
FROM dual CONNECT BY LEVEL <= 50100;
ALTER TABLE demo.fk_orders_no_index ADD CONSTRAINT pk_fk_orders_no_index PRIMARY KEY (id);

CREATE TABLE demo.fk_items_no_index AS
SELECT (o.id - 1) * 6 + l.n AS id, o.id AS order_id, l.n AS qty,
       CAST(RPAD('item ', 80, 'x') AS VARCHAR2(80)) AS note
FROM demo.fk_orders_no_index o
CROSS JOIN (SELECT LEVEL AS n FROM dual CONNECT BY LEVEL <= 6) l
WHERE o.id <= 50000;
ALTER TABLE demo.fk_items_no_index ADD CONSTRAINT pk_fk_items_no_index PRIMARY KEY (id);
ALTER TABLE demo.fk_items_no_index ADD CONSTRAINT fk_items_no_index_order
    FOREIGN KEY (order_id) REFERENCES demo.fk_orders_no_index (id);

CREATE TABLE demo.fk_orders_with_index AS SELECT * FROM demo.fk_orders_no_index;
ALTER TABLE demo.fk_orders_with_index ADD CONSTRAINT pk_fk_orders_with_index PRIMARY KEY (id);
CREATE TABLE demo.fk_items_with_index AS SELECT * FROM demo.fk_items_no_index;
ALTER TABLE demo.fk_items_with_index ADD CONSTRAINT pk_fk_items_with_index PRIMARY KEY (id);
ALTER TABLE demo.fk_items_with_index ADD CONSTRAINT fk_items_with_index_order
    FOREIGN KEY (order_id) REFERENCES demo.fk_orders_with_index (id);

-- Fix: foreign key column కి index.
CREATE INDEX demo.ix_fk_items_order ON demo.fk_items_with_index (order_id);
