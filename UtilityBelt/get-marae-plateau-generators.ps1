# Marae Plateau Master Generator Landblock Finder
# This script queries the ACE database to find spawn locations for Marae Plateau generators
# Updated to use the correct table structure: landblock_instance

param(
    [string]$DatabasePath = "C:\ACE\Downloads\ACE-World-Database-v0.9.288.sql.ignore",
    [string]$OutputPath = "marae-plateau-zones.csv"
)

Write-Host "Searching for Marae Plateau Master Generator spawn data..." -ForegroundColor Green

# Generator mapping
$generators = @{
    11195 = @{ Name = "Northeast Marae Plateau Master Gen"; Zone = "Northeast" }
    11196 = @{ Name = "North Marae Plateau Master Gen"; Zone = "North" }
    11197 = @{ Name = "Northwest Marae Plateau Master Gen"; Zone = "Northwest" }
    11198 = @{ Name = "Southeast Marae Plateau Master Gen"; Zone = "Southeast" }
    11199 = @{ Name = "Southwest Marae Plateau Master Gen"; Zone = "Southwest" }
}

# Search for spawn data in the database files
Write-Host "Searching for generator spawn data..." -ForegroundColor Yellow

$spawnData = @()
foreach ($weenieId in $generators.Keys) {
    Write-Host "Searching for weenie ID: $weenieId" -ForegroundColor Cyan
    
    # Search for landblock_instance entries
    $landblockData = Get-ChildItem -Path "C:\ACE" -Recurse -Include "*.sql" | 
        Select-String -Pattern "INSERT INTO.*landblock_instance.*$weenieId" | 
        Select-Object -First 5
    
    if ($landblockData) {
        foreach ($entry in $landblockData) {
            # Extract coordinates from the INSERT statement
            if ($entry.Line -match "INSERT INTO.*landblock_instance.*VALUES.*?\(.*?,\s*$weenieId,\s*'([^']+)',\s*([^,]+),\s*([^,]+),\s*([^,]+)") {
                $cellId = $Matches[1]
                $originX = $Matches[2]
                $originY = $Matches[3]
                $originZ = $Matches[4]
                
                $spawnData += [PSCustomObject]@{
                    WeenieId = $weenieId
                    GeneratorName = $generators[$weenieId].Name
                    Zone = $generators[$weenieId].Zone
                    CellId = $cellId
                    OriginX = $originX
                    OriginY = $originY
                    OriginZ = $originZ
                    SourceFile = $entry.Filename
                }
            }
        }
    }
}

# If no spawn data found, try alternative search patterns
if ($spawnData.Count -eq 0) {
    Write-Host "No direct spawn data found, searching for alternative patterns..." -ForegroundColor Yellow
    
    # Search for any references to these weenie IDs
    foreach ($weenieId in $generators.Keys) {
        $references = Get-ChildItem -Path "C:\ACE" -Recurse -Include "*.sql" | 
            Select-String -Pattern "$weenieId" | 
            Select-Object -First 3
        
        if ($references) {
            Write-Host "Found references to weenie $weenieId:" -ForegroundColor Green
            foreach ($ref in $references) {
                Write-Host "  File: $($ref.Filename)" -ForegroundColor Gray
                Write-Host "  Line: $($ref.Line.Trim())" -ForegroundColor Gray
                Write-Host ""
            }
        }
    }
}

# Generate zone mapping
Write-Host "Generating zone mapping..." -ForegroundColor Green

$zoneMapping = @"
Marae Plateau Generator Zone Mapping
=====================================

Generator IDs and Zones:
"@

foreach ($weenieId in $generators.Keys | Sort-Object) {
    $zoneMapping += "`n- $weenieId: $($generators[$weenieId].Zone) Zone"
}

$zoneMapping += @"

Landblock: 28412

Zone Layout:
┌─────────────────┬─────────────────┬─────────────────┐
│   Northwest     │      North      │    Northeast    │
│     (11197)     │     (11196)     │     (11195)     │
│    Zone NW      │    Zone N       │    Zone NE      │
├─────────────────┼─────────────────┼─────────────────┤
│                 │                 │                 │
│                 │    Central      │                 │
│                 │   (No Gen)      │                 │
├─────────────────┼─────────────────┼─────────────────┤
│   Southwest     │                 │   Southeast     │
│     (11199)     │                 │     (11198)     │
│    Zone SW      │                 │    Zone SE      │
└─────────────────┴─────────────────┴─────────────────┘

To find exact coordinates, check the landblock_instance table in your database:
SELECT * FROM landblock_instance WHERE weenie_Class_Id IN (11195, 11196, 11197, 11198, 11199);

"@

# Save zone mapping to file
$zoneMapping | Out-File -FilePath "marae-plateau-zone-mapping.txt" -Encoding UTF8
Write-Host "Zone mapping saved to: marae-plateau-zone-mapping.txt" -ForegroundColor Green

# Display results
Write-Host "`nSearch Results:" -ForegroundColor Green
if ($spawnData.Count -gt 0) {
    $spawnData | Format-Table -AutoSize
} else {
    Write-Host "No spawn data found in database files." -ForegroundColor Yellow
    Write-Host "Use the SQL query in query-marae-generators-corrected.sql instead." -ForegroundColor Yellow
}

Write-Host "`nZone mapping completed!" -ForegroundColor Green