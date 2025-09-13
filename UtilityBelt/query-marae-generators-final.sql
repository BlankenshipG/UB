-- FINAL CORRECTED QUERY for Marae Plateau Master Generators
-- This uses the actual table structure found in your database

-- Query 1: Get generator spawn locations from weenie_properties_position table
SELECT 
    wp.object_Id,
    wp.weenie_Class_Id,
    wp.position_Type,
    wp.obj_Cell_Id AS landblock_cell,
    wp.origin_X,
    wp.origin_Y, 
    wp.origin_Z,
    w.class_name,
    CASE wp.weenie_Class_Id
        WHEN 11195 THEN 'Northeast Zone (11195)'
        WHEN 11196 THEN 'North Zone (11196)'
        WHEN 11197 THEN 'Northwest Zone (11197)'
        WHEN 11198 THEN 'Southeast Zone (11198)'
        WHEN 11199 THEN 'Southwest Zone (11199)'
        ELSE 'Unknown Zone'
    END AS zone_info
FROM weenie_properties_position wp
LEFT JOIN weenie w ON wp.weenie_Class_Id = w.class_id
WHERE wp.weenie_Class_Id IN (11195, 11196, 11197, 11198, 11199)
ORDER BY wp.weenie_Class_Id;

-- Query 2: Get weenie definitions for the generators
SELECT 
    class_id,
    class_name,
    type
FROM weenie 
WHERE class_id IN (11195, 11196, 11197, 11198, 11199)
ORDER BY class_id;

-- Query 3: Find all generators with similar names (in case there are variations)
SELECT 
    class_id,
    class_name,
    type
FROM weenie 
WHERE class_name LIKE '%Marae%Plateau%Gen%'
   OR class_name LIKE '%marae%plateau%gen%'
ORDER BY class_id;

-- Query 4: Check if there are any spawn entries in other tables
-- (This will help identify if the generators are spawned elsewhere)
SELECT 'weenie_properties_position' as table_name, COUNT(*) as count
FROM weenie_properties_position 
WHERE weenie_Class_Id IN (11195, 11196, 11197, 11198, 11199)
UNION ALL
SELECT 'landblock_instance' as table_name, COUNT(*) as count
FROM landblock_instance 
WHERE weenie_Class_Id IN (11195, 11196, 11197, 11198, 11199)
UNION ALL
SELECT 'ace_world.spawn' as table_name, COUNT(*) as count
FROM ace_world.spawn 
WHERE weenie_class_id IN (11195, 11196, 11197, 11198, 11199);

-- Query 5: Get all position data for these generators (in case there are multiple positions)
SELECT 
    wp.object_Id,
    wp.weenie_Class_Id,
    wp.position_Type,
    wp.obj_Cell_Id AS landblock_cell,
    wp.origin_X,
    wp.origin_Y, 
    wp.origin_Z,
    w.class_name
FROM weenie_properties_position wp
LEFT JOIN weenie w ON wp.weenie_Class_Id = w.class_id
WHERE wp.weenie_Class_Id IN (11195, 11196, 11197, 11198, 11199)
ORDER BY wp.weenie_Class_Id, wp.position_Type; 