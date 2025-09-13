-- Marae Plateau Master Generator Location Query
-- Run this against your ACE database to get exact spawn coordinates

-- Query 1: Get generator spawn locations
SELECT 
    s.object_id AS generator_id,
    s.weenie_class_id,
    s.cell_id AS landblock_cell,
    s.origin_x,
    s.origin_y, 
    s.origin_z,
    w.class_name,
    CASE s.object_id
        WHEN 27752 THEN 'Northeast Zone (11195)'
        WHEN 27753 THEN 'North Zone (11196)'
        WHEN 27754 THEN 'Northwest Zone (11197)'
        WHEN 27755 THEN 'Southeast Zone (11198)'
        WHEN 27756 THEN 'Southwest Zone (11199)'
        ELSE 'Unknown Zone'
    END AS zone_info
FROM ace_world.spawn s
LEFT JOIN ace_world.weenie w ON s.weenie_class_id = w.class_id
WHERE s.object_id IN (27752, 27753, 27754, 27755, 27756)
ORDER BY s.object_id;

-- Query 2: Get weenie definitions
SELECT 
    class_id,
    class_name,
    type
FROM ace_world.weenie 
WHERE class_id IN (11195, 11196, 11197, 11198, 11199)
ORDER BY class_id;

-- Query 3: Get generator links if they exist
SELECT 
    parent_id,
    child_id
FROM ace_world.generator_links 
WHERE parent_id IN (27752, 27753, 27754, 27755, 27756)
   OR child_id IN (27752, 27753, 27754, 27755, 27756);

-- Query 4: Search for landblock 28412 objects
SELECT 
    object_id,
    weenie_class_id,
    cell_id,
    origin_x,
    origin_y,
    origin_z
FROM ace_world.spawn 
WHERE (cell_id >> 16) = 0x6E6C  -- Landblock 28412 in hex
ORDER BY origin_x, origin_y;

-- Query 5: Get all generators in the area (broader search)
SELECT 
    s.object_id,
    s.weenie_class_id,
    s.cell_id,
    s.origin_x,
    s.origin_y,
    s.origin_z,
    w.class_name
FROM ace_world.spawn s
LEFT JOIN ace_world.weenie w ON s.weenie_class_id = w.class_id
WHERE w.class_name LIKE '%marae%plateau%master%gen%'
   OR w.class_name LIKE '%generator%'
   AND s.weenie_class_id IN (11195, 11196, 11197, 11198, 11199)
ORDER BY s.origin_x, s.origin_y;