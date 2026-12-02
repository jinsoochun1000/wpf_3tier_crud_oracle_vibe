-- 읽기 전용. 기존 TB_USER / TB_POST를 변경하지 않는다.
SELECT table_name, column_name, data_type, data_precision, data_scale,
       char_used, char_length, nullable, data_default
FROM user_tab_columns
WHERE table_name IN ('TB_USER', 'TB_POST')
ORDER BY table_name, column_id;

SELECT table_name, constraint_name, constraint_type
FROM user_constraints
WHERE table_name IN ('TB_USER', 'TB_POST');

SELECT parameter, value FROM nls_database_parameters
WHERE parameter IN ('NLS_CHARACTERSET', 'NLS_NCHAR_CHARACTERSET');
