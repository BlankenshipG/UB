-- Troubleshooting Script for Marae Plateau Generators
-- Run these queries one by one to find the correct data

-- 1. First, let's see what tables exist in your database
SHOW TABLES;

-- 2. Look for any tables that might contain world objects
SHOW TABLES LIKE '%world%';
SHOW TABLES LIKE '%spawn%';
SHOW TABLES LIKE '%instance%';
SHOW TABLES LIKE '%object%';

-- 3. Search for any references to "Marae" in any table
SELECT table_name, column_name 
FROM information_schema.columns 
WHERE table_schema = DATABASE() 
AND (column_name LIKE '%name%' OR column_name LIKE '%class%' OR column_name LIKE '%weenie%');

-- 4. If you have a weenie table, search for Marae Plateau references
-- (Uncomment and run if you have a weenie table)
/*
SELECT class_id, class_name, type 
FROM weenie 
WHERE class_name LIKE '%Marae%' 
   OR class_name LIKE '%Plateau%' 
   OR class_name LIKE '%Gen%'
ORDER BY class_id;
*/

-- 5. Search for any tables that might contain coordinates
SELECT table_name, column_name 
FROM information_schema.columns 
WHERE table_schema = DATABASE() 
AND (column_name LIKE '%x%' OR column_name LIKE '%y%' OR column_name LIKE '%z%' 
     OR column_name LIKE '%coord%' OR column_name LIKE '%position%')
ORDER BY table_name, column_name;

-- 6. Check if landblock_instance table exists and has data
-- (Uncomment and run if the table exists)
/*
SELECT COUNT(*) as total_records FROM landblock_instance;
SELECT * FROM landblock_instance LIMIT 5;
*/

-- 7. Search for any references to "28412" (the landblock we found earlier)
-- (This will help identify which table contains the spawn data)
/*
SELECT table_name, column_name 
FROM information_schema.columns 
WHERE table_schema = DATABASE() 
AND column_name LIKE '%landblock%' 
   OR column_name LIKE '%cell%';
*/ 