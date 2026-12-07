-- Updated FEEDBACK_PACKAGE (Dapper style, same as the ERP project):
-- GET_ALL_FEEDBACK and GET_FEEDBACK_BY_ID now return their rows with DBMS_SQL.RETURN_RESULT
-- instead of an OUT SYS_REFCURSOR parameter. Run this whole file with F5 on the Feedback_App connection.

CREATE OR REPLACE PACKAGE FEEDBACK_PACKAGE AS
    PROCEDURE GET_ALL_FEEDBACK;

    PROCEDURE GET_FEEDBACK_BY_ID (
        p_feedback_id IN FEEDBACK.FEEDBACK_ID%TYPE
    );

    PROCEDURE ADD_FEEDBACK (
        p_customer_name IN  FEEDBACK.CUSTOMER_NAME%TYPE,
        p_subject       IN  FEEDBACK.SUBJECT%TYPE,
        p_description   IN  FEEDBACK.DESCRIPTION%TYPE,
        p_rating        IN  FEEDBACK.RATING%TYPE,
        p_feedback_date IN  FEEDBACK.FEEDBACK_DATE%TYPE DEFAULT SYSDATE,
        p_status        IN  FEEDBACK.STATUS%TYPE DEFAULT 'New',
        p_feedback_id   OUT FEEDBACK.FEEDBACK_ID%TYPE
    );

    PROCEDURE UPDATE_FEEDBACK (
        p_feedback_id   IN  FEEDBACK.FEEDBACK_ID%TYPE,
        p_customer_name IN  FEEDBACK.CUSTOMER_NAME%TYPE,
        p_subject       IN  FEEDBACK.SUBJECT%TYPE,
        p_description   IN  FEEDBACK.DESCRIPTION%TYPE,
        p_rating        IN  FEEDBACK.RATING%TYPE,
        p_feedback_date IN  FEEDBACK.FEEDBACK_DATE%TYPE,
        p_status        IN  FEEDBACK.STATUS%TYPE,
        p_rows_updated  OUT NUMBER
    );

    PROCEDURE DELETE_FEEDBACK (
        p_feedback_id  IN  FEEDBACK.FEEDBACK_ID%TYPE,
        p_rows_deleted OUT NUMBER
    );
END FEEDBACK_PACKAGE;
/

-- CREATE OR REPLACE PACKAGE BODY
CREATE OR REPLACE PACKAGE BODY FEEDBACK_PACKAGE AS

    PROCEDURE GET_ALL_FEEDBACK IS
        c_all SYS_REFCURSOR;
    BEGIN
        OPEN c_all FOR
            SELECT
                FEEDBACK_ID,
                CUSTOMER_NAME,
                SUBJECT,
                DESCRIPTION,
                RATING,
                FEEDBACK_DATE,
                STATUS
            FROM FEEDBACK
            ORDER BY FEEDBACK_ID DESC;
        DBMS_SQL.RETURN_RESULT(c_all);
    END GET_ALL_FEEDBACK;

    PROCEDURE GET_FEEDBACK_BY_ID (
        p_feedback_id IN FEEDBACK.FEEDBACK_ID%TYPE
    ) IS
        c_one SYS_REFCURSOR;
    BEGIN
        OPEN c_one FOR
            SELECT
                FEEDBACK_ID,
                CUSTOMER_NAME,
                SUBJECT,
                DESCRIPTION,
                RATING,
                FEEDBACK_DATE,
                STATUS
            FROM FEEDBACK
            WHERE FEEDBACK_ID = p_feedback_id;
        DBMS_SQL.RETURN_RESULT(c_one);
    END GET_FEEDBACK_BY_ID;

    PROCEDURE ADD_FEEDBACK (
        p_customer_name IN  FEEDBACK.CUSTOMER_NAME%TYPE,
        p_subject       IN  FEEDBACK.SUBJECT%TYPE,
        p_description   IN  FEEDBACK.DESCRIPTION%TYPE,
        p_rating        IN  FEEDBACK.RATING%TYPE,
        p_feedback_date IN  FEEDBACK.FEEDBACK_DATE%TYPE DEFAULT SYSDATE,
        p_status        IN  FEEDBACK.STATUS%TYPE DEFAULT 'New',
        p_feedback_id   OUT FEEDBACK.FEEDBACK_ID%TYPE
    ) IS
        v_new_id FEEDBACK.FEEDBACK_ID%TYPE;
    BEGIN
        SELECT FEEDBACK_SEQ.NEXTVAL INTO v_new_id FROM DUAL;

        INSERT INTO FEEDBACK (
            FEEDBACK_ID,
            CUSTOMER_NAME,
            SUBJECT,
            DESCRIPTION,
            RATING,
            FEEDBACK_DATE,
            STATUS
        ) VALUES (
            v_new_id,
            p_customer_name,
            p_subject,
            p_description,
            p_rating,
            NVL(p_feedback_date, SYSDATE),
            NVL(p_status, 'New')
        );

        p_feedback_id := v_new_id;
        COMMIT;
    EXCEPTION
        WHEN OTHERS THEN
            ROLLBACK;
            RAISE;
    END ADD_FEEDBACK;

    PROCEDURE UPDATE_FEEDBACK (
        p_feedback_id   IN  FEEDBACK.FEEDBACK_ID%TYPE,
        p_customer_name IN  FEEDBACK.CUSTOMER_NAME%TYPE,
        p_subject       IN  FEEDBACK.SUBJECT%TYPE,
        p_description   IN  FEEDBACK.DESCRIPTION%TYPE,
        p_rating        IN  FEEDBACK.RATING%TYPE,
        p_feedback_date IN  FEEDBACK.FEEDBACK_DATE%TYPE,
        p_status        IN  FEEDBACK.STATUS%TYPE,
        p_rows_updated  OUT NUMBER
    ) IS
    BEGIN
        UPDATE FEEDBACK
        SET
            CUSTOMER_NAME = p_customer_name,
            SUBJECT       = p_subject,
            DESCRIPTION   = p_description,
            RATING        = p_rating,
            FEEDBACK_DATE = NVL(p_feedback_date, FEEDBACK_DATE),
            STATUS        = NVL(p_status, STATUS)
        WHERE FEEDBACK_ID = p_feedback_id;

        p_rows_updated := SQL%ROWCOUNT;
        COMMIT;
    EXCEPTION
        WHEN OTHERS THEN
            ROLLBACK;
            RAISE;
    END UPDATE_FEEDBACK;

    PROCEDURE DELETE_FEEDBACK (
        p_feedback_id  IN  FEEDBACK.FEEDBACK_ID%TYPE,
        p_rows_deleted OUT NUMBER
    ) IS
    BEGIN
        DELETE FROM FEEDBACK
        WHERE FEEDBACK_ID = p_feedback_id;

        p_rows_deleted := SQL%ROWCOUNT;
        COMMIT;
    EXCEPTION
        WHEN OTHERS THEN
            ROLLBACK;
            RAISE;
    END DELETE_FEEDBACK;

END FEEDBACK_PACKAGE;
/

-- Test
EXEC FEEDBACK_PACKAGE.GET_ALL_FEEDBACK;
