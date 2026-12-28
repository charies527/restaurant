-- =====================================================================
-- 음식점 통합 운영 및 매출 분석 시스템 - DB 구축 스크립트
-- 기준: 기획서 3차 "14. DataBase 구축 자료" (Oracle 11g XE)
-- 실행: SQL Developer 에서 hong1 계정으로 "스크립트 실행(F5)"
-- 주의: 기존 MENU/INGREDIENT/... 테이블과 시퀀스를 삭제하고 새로 만듭니다.
--       (옛 스키마: ING_ID, CUSTOMER_NAME 등이 있던 버전과 호환되지 않음)
-- =====================================================================

SET SERVEROUTPUT ON;

PROMPT ==========================================
PROMPT 0. 기존 뷰 / 테이블 / 시퀀스 정리
PROMPT ==========================================

DECLARE
    TYPE t_names IS TABLE OF VARCHAR2(30);
    v_views  t_names := t_names('V_DAILY_SALES', 'V_MONTHLY_SALES', 'V_MENU_SALES', 'V_LOW_STOCK');
    v_tables t_names := t_names('PAYMENT', 'ORDER_DETAIL', 'ORDERS', 'RECEIPT',
                                'STOCK', 'MENU_INGREDIENT', 'INGREDIENT', 'MENU');
    v_seqs   t_names := t_names('SQ_MENU', 'SQ_INGREDIENT', 'SQ_ORDER', 'SQ_DETAIL',
                                'SQ_PAYMENT', 'SQ_STOCK', 'SQ_RECEIPT');
    v_count  NUMBER;
BEGIN
    FOR i IN 1 .. v_views.COUNT LOOP
        SELECT COUNT(*) INTO v_count FROM USER_VIEWS WHERE VIEW_NAME = v_views(i);
        IF v_count > 0 THEN
            EXECUTE IMMEDIATE 'DROP VIEW ' || v_views(i);
            DBMS_OUTPUT.PUT_LINE(v_views(i) || ' 삭제');
        END IF;
    END LOOP;
    FOR i IN 1 .. v_tables.COUNT LOOP
        SELECT COUNT(*) INTO v_count FROM USER_TABLES WHERE TABLE_NAME = v_tables(i);
        IF v_count > 0 THEN
            EXECUTE IMMEDIATE 'DROP TABLE ' || v_tables(i) || ' CASCADE CONSTRAINTS PURGE';
            DBMS_OUTPUT.PUT_LINE(v_tables(i) || ' 삭제');
        END IF;
    END LOOP;
    FOR i IN 1 .. v_seqs.COUNT LOOP
        SELECT COUNT(*) INTO v_count FROM USER_SEQUENCES WHERE SEQUENCE_NAME = v_seqs(i);
        IF v_count > 0 THEN
            EXECUTE IMMEDIATE 'DROP SEQUENCE ' || v_seqs(i);
        END IF;
    END LOOP;
END;
/

PROMPT ==========================================
PROMPT 1. 기본 테이블 (정의서 p.23)
PROMPT ==========================================

CREATE TABLE MENU (
 MENU_ID NUMBER(10) PRIMARY KEY,
 MENU_NAME VARCHAR2(50 CHAR) NOT NULL,
 PRICE NUMBER(12) NOT NULL CHECK (PRICE>=0),
 SALE_STATUS VARCHAR2(10 CHAR) DEFAULT '판매중' NOT NULL
  CHECK (SALE_STATUS IN ('판매중','판매중지'))
);

CREATE TABLE INGREDIENT (
 INGREDIENT_ID NUMBER(10) PRIMARY KEY,
 INGREDIENT_NAME VARCHAR2(50 CHAR) NOT NULL,
 UNIT_NAME VARCHAR2(10 CHAR) NOT NULL,
 MIN_QTY NUMBER(12,3) DEFAULT 0 NOT NULL CHECK (MIN_QTY>=0)
);

-- 메뉴식자재(레시피): 메뉴 1개를 만들 때 필요한 식자재와 사용량
CREATE TABLE MENU_INGREDIENT (
 MENU_ID NUMBER(10) REFERENCES MENU(MENU_ID),
 INGREDIENT_ID NUMBER(10) REFERENCES INGREDIENT(INGREDIENT_ID),
 USE_QTY NUMBER(12,3) NOT NULL CHECK (USE_QTY>0),
 PRIMARY KEY (MENU_ID,INGREDIENT_ID)
);

CREATE TABLE ORDERS (
 ORDER_ID NUMBER(10) PRIMARY KEY,
 ORDER_AT DATE DEFAULT SYSDATE NOT NULL,
 ORDER_STATUS VARCHAR2(10 CHAR) DEFAULT '접수' NOT NULL
  CHECK (ORDER_STATUS IN ('접수','완료','취소')),
 TOTAL_AMOUNT NUMBER(12) NOT NULL CHECK (TOTAL_AMOUNT>=0)
);

CREATE TABLE ORDER_DETAIL (
 DETAIL_ID NUMBER(10) PRIMARY KEY,
 ORDER_ID NUMBER(10) NOT NULL REFERENCES ORDERS(ORDER_ID),
 MENU_ID NUMBER(10) NOT NULL REFERENCES MENU(MENU_ID),
 QTY NUMBER(8) NOT NULL CHECK (QTY>0),
 SALE_AMOUNT NUMBER(12) NOT NULL CHECK (SALE_AMOUNT>=0)
);

PROMPT ==========================================
PROMPT 2. 관계 테이블 (정의서 p.24)
PROMPT ==========================================

CREATE TABLE PAYMENT (
 PAYMENT_ID NUMBER(10) PRIMARY KEY,
 ORDER_ID NUMBER(10) NOT NULL UNIQUE REFERENCES ORDERS(ORDER_ID),
 AMOUNT NUMBER(12) NOT NULL CHECK (AMOUNT>=0),
 PAID_AT DATE DEFAULT SYSDATE NOT NULL,
 METHOD VARCHAR2(10 CHAR) NOT NULL CHECK (METHOD IN ('현금','카드'))
);

-- CURRENT_QTY >= 0 CHECK 제약으로 음수 재고가 DB 차원에서 차단됨
CREATE TABLE STOCK (
 STOCK_ID NUMBER(10) NOT NULL,
 INGREDIENT_ID NUMBER(10) NOT NULL UNIQUE
  REFERENCES INGREDIENT(INGREDIENT_ID),
 CURRENT_QTY NUMBER(12,3) DEFAULT 0 NOT NULL CHECK (CURRENT_QTY>=0),
 PRIMARY KEY (STOCK_ID,INGREDIENT_ID)
);

CREATE TABLE RECEIPT (
 RECEIPT_ID NUMBER(10) PRIMARY KEY,
 INGREDIENT_ID NUMBER(10) NOT NULL REFERENCES INGREDIENT(INGREDIENT_ID),
 RECEIVED_QTY NUMBER(12,3) NOT NULL CHECK (RECEIVED_QTY>0),
 RECEIVED_AT DATE DEFAULT SYSDATE NOT NULL
);

PROMPT ==========================================
PROMPT 3. 시퀀스 / 인덱스
PROMPT ==========================================

CREATE SEQUENCE SQ_MENU START WITH 1;
CREATE SEQUENCE SQ_INGREDIENT START WITH 1;
CREATE SEQUENCE SQ_ORDER START WITH 1;
CREATE SEQUENCE SQ_DETAIL START WITH 1;
CREATE SEQUENCE SQ_PAYMENT START WITH 1;
CREATE SEQUENCE SQ_STOCK START WITH 1;
CREATE SEQUENCE SQ_RECEIPT START WITH 1;

CREATE INDEX IX_DETAIL_ORDER ON ORDER_DETAIL(ORDER_ID);
CREATE INDEX IX_DETAIL_MENU ON ORDER_DETAIL(MENU_ID);
CREATE INDEX IX_MI_INGREDIENT ON MENU_INGREDIENT(INGREDIENT_ID);
CREATE INDEX IX_RECEIPT_INGREDIENT ON RECEIPT(INGREDIENT_ID);
CREATE INDEX IX_PAYMENT_DATE ON PAYMENT(PAID_AT);

PROMPT ==========================================
PROMPT 3-1. 매출 분석 뷰 (완료 주문만, 취소는 결제 이력이 있어도 제외)
PROMPT ==========================================

-- 일별 매출: 결제일 기준 TRUNC(PAID_AT)
CREATE OR REPLACE VIEW V_DAILY_SALES AS
SELECT TRUNC(P.PAID_AT) AS SALE_DATE,
       SUM(P.AMOUNT) AS SALES
  FROM PAYMENT P
  JOIN ORDERS O ON O.ORDER_ID = P.ORDER_ID
 WHERE O.ORDER_STATUS = '완료'
 GROUP BY TRUNC(P.PAID_AT);

-- 월별 매출: TRUNC(PAID_AT, 'MM')
CREATE OR REPLACE VIEW V_MONTHLY_SALES AS
SELECT TRUNC(P.PAID_AT, 'MM') AS SALE_MONTH,
       SUM(P.AMOUNT) AS SALES
  FROM PAYMENT P
  JOIN ORDERS O ON O.ORDER_ID = P.ORDER_ID
 WHERE O.ORDER_STATUS = '완료'
 GROUP BY TRUNC(P.PAID_AT, 'MM');

-- 메뉴별 판매량·매출 (인기/비인기 정렬용)
CREATE OR REPLACE VIEW V_MENU_SALES AS
SELECT M.MENU_ID,
       M.MENU_NAME,
       NVL(SUM(X.QTY), 0) AS QTY,
       NVL(SUM(X.SALE_AMOUNT), 0) AS SALES
  FROM MENU M
  LEFT JOIN (
        SELECT D.MENU_ID, D.QTY, D.SALE_AMOUNT
          FROM ORDER_DETAIL D
          JOIN ORDERS O ON O.ORDER_ID = D.ORDER_ID
          JOIN PAYMENT P ON P.ORDER_ID = O.ORDER_ID
         WHERE O.ORDER_STATUS = '완료'
      ) X ON X.MENU_ID = M.MENU_ID
 GROUP BY M.MENU_ID, M.MENU_NAME;

-- 부족 식자재: 현재수량 <= 최소재고량
CREATE OR REPLACE VIEW V_LOW_STOCK AS
SELECT I.INGREDIENT_ID,
       I.INGREDIENT_NAME,
       I.UNIT_NAME,
       S.CURRENT_QTY,
       I.MIN_QTY
  FROM INGREDIENT I
  JOIN STOCK S ON S.INGREDIENT_ID = I.INGREDIENT_ID
 WHERE S.CURRENT_QTY <= I.MIN_QTY;

PROMPT ==========================================
PROMPT 4. 기본 데이터 (메뉴 / 식자재 / 레시피 / 재고)
PROMPT ==========================================

DECLARE
    -- 식자재 번호
    i_pork NUMBER; i_beef NUMBER; i_kimchi NUMBER; i_rice NUMBER;
    i_veg  NUMBER; i_egg  NUMBER; i_noodle NUMBER; i_tofu NUMBER;
    -- 메뉴 번호
    m_kimchi NUMBER; m_bulgogi NUMBER; m_bibim NUMBER; m_naeng NUMBER; m_yukhoe NUMBER;

    -- 식자재 + 재고 + 최초 입고를 한 번에 등록
    FUNCTION add_ing(p_name VARCHAR2, p_unit VARCHAR2, p_min NUMBER, p_qty NUMBER) RETURN NUMBER IS
        v_id NUMBER := SQ_INGREDIENT.NEXTVAL;
    BEGIN
        INSERT INTO INGREDIENT VALUES (v_id, p_name, p_unit, p_min);
        INSERT INTO STOCK VALUES (SQ_STOCK.NEXTVAL, v_id, p_qty);
        INSERT INTO RECEIPT VALUES (SQ_RECEIPT.NEXTVAL, v_id, p_qty, SYSDATE);
        RETURN v_id;
    END;

    FUNCTION add_menu(p_name VARCHAR2, p_price NUMBER) RETURN NUMBER IS
        v_id NUMBER := SQ_MENU.NEXTVAL;
    BEGIN
        INSERT INTO MENU VALUES (v_id, p_name, p_price, '판매중');
        RETURN v_id;
    END;

    PROCEDURE add_recipe(p_menu NUMBER, p_ing NUMBER, p_qty NUMBER) IS
    BEGIN
        INSERT INTO MENU_INGREDIENT VALUES (p_menu, p_ing, p_qty);
    END;
BEGIN
    --               식자재명    단위  최소재고  현재재고
    i_pork   := add_ing('돼지고기', 'g',  1000,  5000);
    i_beef   := add_ing('소고기',   'g',  1000,  4000);
    i_kimchi := add_ing('김치',     'g',  2000,  8000);
    i_rice   := add_ing('쌀',       'g',  5000, 20000);
    i_veg    := add_ing('야채',     'g',  1500,  6000);
    i_egg    := add_ing('계란',     '개',   30,   100);
    i_noodle := add_ing('냉면사리', 'g',  1000,  4000);
    i_tofu   := add_ing('두부',     'g',   500,  2000);

    m_kimchi  := add_menu('김치찌개',    9000);
    m_bulgogi := add_menu('불고기덮밥', 10000);
    m_bibim   := add_menu('비빔밥',      9000);
    m_naeng   := add_menu('냉면',       10000);
    m_yukhoe  := add_menu('육회',       15000);

    -- 레시피 (메뉴 1인분 기준 사용량)
    add_recipe(m_kimchi,  i_kimchi, 200);   -- 김치찌개: 김치 200g
    add_recipe(m_kimchi,  i_pork,   100);   --           돼지고기 100g
    add_recipe(m_kimchi,  i_tofu,   100);   --           두부 100g
    add_recipe(m_kimchi,  i_rice,   210);   --           공깃밥(쌀) 210g

    add_recipe(m_bulgogi, i_beef,   150);   -- 불고기덮밥: 소고기 150g
    add_recipe(m_bulgogi, i_veg,     50);   --             야채 50g
    add_recipe(m_bulgogi, i_rice,   210);   --             쌀 210g

    add_recipe(m_bibim,   i_rice,   210);   -- 비빔밥: 쌀 210g
    add_recipe(m_bibim,   i_veg,    150);   --         야채 150g
    add_recipe(m_bibim,   i_egg,      1);   --         계란 1개

    add_recipe(m_naeng,   i_noodle, 200);   -- 냉면: 냉면사리 200g
    add_recipe(m_naeng,   i_beef,    30);   --       소고기(편육) 30g
    add_recipe(m_naeng,   i_egg,      1);   --       계란 1개
    add_recipe(m_naeng,   i_veg,     30);   --       야채 30g

    add_recipe(m_yukhoe,  i_beef,   200);   -- 육회: 소고기 200g (기획서 예제)
    add_recipe(m_yukhoe,  i_egg,      1);   --       계란 1개

    COMMIT;
    DBMS_OUTPUT.PUT_LINE('기본 데이터 입력 완료');
END;
/

PROMPT ==========================================
PROMPT 5. 확인 - 메뉴별 레시피
PROMPT ==========================================

SELECT M.MENU_ID, M.MENU_NAME, I.INGREDIENT_NAME, MI.USE_QTY, I.UNIT_NAME
  FROM MENU M
  JOIN MENU_INGREDIENT MI ON MI.MENU_ID = M.MENU_ID
  JOIN INGREDIENT I ON I.INGREDIENT_ID = MI.INGREDIENT_ID
 ORDER BY M.MENU_ID, I.INGREDIENT_ID;

SELECT I.INGREDIENT_ID, I.INGREDIENT_NAME, S.CURRENT_QTY, I.MIN_QTY, I.UNIT_NAME
  FROM INGREDIENT I JOIN STOCK S ON S.INGREDIENT_ID = I.INGREDIENT_ID
 ORDER BY I.INGREDIENT_ID;

-- =====================================================================
-- 참고: 프로그램(DbHelper.cs)이 사용하는 핵심 SQL (정의서 p.26 / 매출 분석)
-- ---------------------------------------------------------------------
-- 주문 1건의 식자재별 필요량
--   SELECT MI.INGREDIENT_ID, SUM(MI.USE_QTY*D.QTY) AS NEED_QTY
--     FROM ORDER_DETAIL D JOIN MENU_INGREDIENT MI ON MI.MENU_ID=D.MENU_ID
--    WHERE D.ORDER_ID=:orderId
--    GROUP BY MI.INGREDIENT_ID ORDER BY MI.INGREDIENT_ID;
-- 조건부 재고 차감 (정확히 1행이 갱신되어야 성공, 아니면 전체 ROLLBACK)
--   UPDATE STOCK SET CURRENT_QTY=CURRENT_QTY-:needQty
--    WHERE INGREDIENT_ID=:ingredientId AND CURRENT_QTY>=:needQty;
-- 일별 매출 (완료 주문만, 결제일 기준, 종료일은 미포함)
--   SELECT TRUNC(P.PAID_AT) AS SALE_DATE, SUM(P.AMOUNT) AS SALES
--     FROM PAYMENT P JOIN ORDERS O ON O.ORDER_ID = P.ORDER_ID
--    WHERE O.ORDER_STATUS = '완료'
--      AND P.PAID_AT >= :startDate AND P.PAID_AT < :endExclusive
--    GROUP BY TRUNC(P.PAID_AT) ORDER BY SALE_DATE;
-- 월별 매출
--   SELECT TRUNC(P.PAID_AT, 'MM') AS SALE_MONTH, SUM(P.AMOUNT) AS SALES
--     FROM PAYMENT P JOIN ORDERS O ON O.ORDER_ID = P.ORDER_ID
--    WHERE O.ORDER_STATUS = '완료'
--      AND P.PAID_AT >= :startDate AND P.PAID_AT < :endExclusive
--    GROUP BY TRUNC(P.PAID_AT, 'MM') ORDER BY SALE_MONTH;
-- 메뉴별 판매량·매출 (기간 내 완료 주문만, 0건 메뉴도 포함)
--   SELECT M.MENU_ID, M.MENU_NAME, NVL(SUM(X.QTY),0) AS QTY, NVL(SUM(X.SALE_AMOUNT),0) AS SALES
--     FROM MENU M LEFT JOIN (
--           SELECT D.MENU_ID, D.QTY, D.SALE_AMOUNT
--             FROM ORDER_DETAIL D
--             JOIN ORDERS O ON O.ORDER_ID = D.ORDER_ID
--             JOIN PAYMENT P ON P.ORDER_ID = O.ORDER_ID
--            WHERE O.ORDER_STATUS = '완료'
--              AND P.PAID_AT >= :startDate AND P.PAID_AT < :endExclusive
--         ) X ON X.MENU_ID = M.MENU_ID
--    GROUP BY M.MENU_ID, M.MENU_NAME
--    ORDER BY QTY DESC, SALES DESC, M.MENU_ID;
-- 최소 재고 이하 식자재
--   SELECT I.INGREDIENT_NAME,I.UNIT_NAME,S.CURRENT_QTY,I.MIN_QTY
--     FROM INGREDIENT I JOIN STOCK S ON S.INGREDIENT_ID=I.INGREDIENT_ID
--    WHERE S.CURRENT_QTY<=I.MIN_QTY;
-- =====================================================================

PROMPT restaurant.sql 실행이 완료되었습니다.
