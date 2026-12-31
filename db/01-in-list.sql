-- Container మొదటిసారి start అయినప్పుడు SYS గా నడుస్తుంది.
ALTER SESSION SET CONTAINER = FREEPDB1;

CREATE TABLE demo.orders (
    id       NUMBER(10)    PRIMARY KEY,
    customer VARCHAR2(50)  NOT NULL,
    amount   NUMBER(10, 2) NOT NULL
);

INSERT INTO demo.orders
SELECT LEVEL, 'Customer ' || LEVEL, LEVEL * 100 FROM dual CONNECT BY LEVEL <= 1000;
COMMIT;

-- /api/sql-cache ఈ view చదవడానికి. Demo కోసం మాత్రమే.
GRANT SELECT ON v_$sqlstats TO demo;
