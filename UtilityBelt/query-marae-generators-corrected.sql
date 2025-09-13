-- Marae Plateau Master Generator Location Query (CORRECTED)
-- Run this against your ACE database to get exact spawn coordinates
-- Uses the correct table structure: landblock_instance

-- Query 1: Get generator spawn locations from landblock_instance table
SELECT 
    li.guid,
    li.weenie_Class_Id,
    li.obj_Cell_Id AS landblock_cell,
    li.origin_X,
    li.origin_Y, 
    li.origin_Z,
    w.class_name,
    CASE li.weenie_Class_Id
        WHEN 11195 THEN 'Northeast Zone (11195)'
        WHEN 11196 THEN 'North Zone (11196)'
        WHEN 11197 THEN 'Northwest Zone (11197)'
        WHEN 11198 THEN 'Southeast Zone (11198)'
        WHEN 11199 THEN 'Southwest Zone (11199)'
        ELSE 'Unknown Zone'
    END AS zone_info
FROM landblock_instance li
LEFT JOIN weenie w ON li.weenie_Class_Id = w.class_id
WHERE li.weenie_Class_Id IN (11195, 11196, 11197, 11198, 11199)
ORDER BY li.weenie_Class_Id;

-- Query 2: Get all instances in landblock 28412 (if you want to see the full area)
SELECT 
    li.guid,
    li.weenie_Class_Id,
    li.obj_Cell_Id AS landblock_cell,
    li.origin_X,
    li.origin_Y, 
    li.origin_Z,
    w.class_name
FROM landblock_instance li
LEFT JOIN weenie w ON li.weenie_Class_Id = w.class_id
WHERE li.obj_Cell_Id LIKE '0x6EFC%'  -- Landblock 28412 in hex
ORDER BY li.origin_X, li.origin_Y;

-- Query 3: Get weenie definitions for the generators
SELECT 
    class_id,
    class_name,
    type
FROM weenie 
WHERE class_id IN (11195, 11196, 11197, 11198, 11199)
ORDER BY class_id;

-- Query 4: Find all generators with similar names (in case there are variations)
SELECT 
    class_id,
    class_name,
    type
FROM weenie 
WHERE class_name LIKE '%Marae%Plateau%Gen%'
ORDER BY class_id; 