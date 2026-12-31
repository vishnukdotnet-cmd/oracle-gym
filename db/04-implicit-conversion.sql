-- Challenge 4: phone అనేది VARCHAR2, దానికి index ఉంది. Numbers అన్నీ కల్పితం.
ALTER SESSION SET CONTAINER = FREEPDB1;

CREATE TABLE demo.contacts AS
SELECT n AS id,
       CAST('Customer ' || n AS VARCHAR2(50)) AS customer,
       CAST(TO_CHAR(5000000000 + n) AS VARCHAR2(15)) AS phone,
       CAST(RPAD('note ', 80, 'x') AS VARCHAR2(80)) AS note
FROM (SELECT (a.l - 1) * 1000 + b.l AS n
      FROM (SELECT LEVEL AS l FROM dual CONNECT BY LEVEL <= 500) a
      CROSS JOIN (SELECT LEVEL AS l FROM dual CONNECT BY LEVEL <= 1000) b);

CREATE UNIQUE INDEX demo.ix_contacts_phone ON demo.contacts (phone);
