-- LE-FIL | Verificacion de Claves Primarias, Relaciones (FK), Indices y Restricciones

-- 1. Verificar tablas base sin Primary Key (debe retornar 0 filas)
SELECT
    t.table_name AS tabla_sin_pk
FROM information_schema.tables t
WHERE t.table_schema = 'public'
  AND t.table_type = 'BASE TABLE'
  AND NOT EXISTS (
      SELECT 1
      FROM pg_constraint c
      JOIN pg_class cl ON cl.oid = c.conrelid
      WHERE cl.relname = t.table_name
        AND c.contype = 'p'
  )
ORDER BY t.table_name;

-- 2. Listar todas las Primary Keys (33 tablas)
SELECT
    c.conrelid::regclass AS tabla,
    c.conname AS nombre_pk,
    a.attname AS columna_pk
FROM pg_constraint c
JOIN pg_attribute a ON a.attrelid = c.conrelid AND a.attnum = ANY(c.conkey)
WHERE c.contype = 'p'
  AND c.connamespace = 'public'::regnamespace
ORDER BY 1;

-- 3. Listar todas las Foreign Keys y su tabla/columna referenciada (46 relaciones)
SELECT
    c.conrelid::regclass AS tabla_origen,
    a_src.attname AS columna_fk,
    c.confrelid::regclass AS tabla_destino,
    a_dst.attname AS columna_destino,
    c.conname AS nombre_fk
FROM pg_constraint c
JOIN pg_attribute a_src ON a_src.attrelid = c.conrelid AND a_src.attnum = ANY(c.conkey)
JOIN pg_attribute a_dst ON a_dst.attrelid = c.confrelid AND a_dst.attnum = ANY(c.confkey)
WHERE c.contype = 'f'
  AND c.connamespace = 'public'::regnamespace
ORDER BY 1, 2;

-- 4. Verificar FKs sin indice B-Tree completo (debe retornar 0 filas)
SELECT
    c.conrelid::regclass AS tabla,
    a.attname AS columna_fk_sin_indice,
    c.conname AS nombre_fk
FROM pg_constraint c
JOIN pg_attribute a ON a.attrelid = c.conrelid AND a.attnum = ANY(c.conkey)
WHERE c.contype = 'f'
  AND c.connamespace = 'public'::regnamespace
  AND NOT EXISTS (
      SELECT 1
      FROM pg_index i
      WHERE i.indrelid = c.conrelid
        AND i.indpred IS NULL
        AND a.attnum = i.indkey[0]
  )
ORDER BY 1, 2;

-- 5. Resumen general de restricciones en el esquema public
SELECT
    CASE contype
        WHEN 'p' THEN 'PRIMARY KEY'
        WHEN 'f' THEN 'FOREIGN KEY'
        WHEN 'u' THEN 'UNIQUE'
        WHEN 'c' THEN 'CHECK'
        WHEN 'n' THEN 'NOT NULL'
        ELSE contype::text
    END AS tipo_restriccion,
    COUNT(*) AS total
FROM pg_constraint
WHERE connamespace = 'public'::regnamespace
GROUP BY contype
ORDER BY 1;
