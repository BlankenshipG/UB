# Extract Landblock Coordinates for Marae Plateau Generators
# This script searches through ACE database files to find exact spawn coordinates

param(
    [string]$DatabaseDirectory = "C:\ACE",
    [switch]$Verbose
)

function Convert-LandblockToCoords {
    param([string]$CellId)
    
    if ($CellId -match "^0x(.{8})$") {
        $hexValue = $Matches[1]
        $intValue = [Convert]::ToInt64($hexValue, 16)
        
        # Extract landblock coordinates
        $landblockId = ($intValue -shr 16) -band 0xFFFF
        $landblockX = ($landblockId -shr 8) -band 0xFF
        $landblockY = $landblockId -band 0xFF
        
        return @{
            LandblockId = "0x$($landblockId.ToString('X4'))"
            LandblockX = $landblockX
            LandblockY = $landblockY
            CellId = $CellId
        }
    }
    return $null
}

Write-Host "Searching for Marae Plateau Master Generator coordinates..." -ForegroundColor Green

# Generator information
$generators = @{
    "11195" = @{ Name = "Northeast Marae Plateau Master Gen"; Zone = "Northeast"; SpawnId = "27752" }
    "11196" = @{ Name = "North Marae Plateau Master Gen"; Zone = "North"; SpawnId = "27753" }
    "11197" = @{ Name = "Northwest Marae Plateau Master Gen"; Zone = "Northwest"; SpawnId = "27754" }
    "11198" = @{ Name = "Southeast Marae Plateau Master Gen"; Zone = "Southeast"; SpawnId = "27755" }
    "11199" = @{ Name = "Southwest Marae Plateau Master Gen"; Zone = "Southwest"; SpawnId = "27756" }
}

$foundCoordinates = @()

# Search patterns for spawn data
$searchPaths = @(
    "$DatabaseDirectory\Downloads\*.sql*",
    "$DatabaseDirectory\Repository\ACE-master\Database\*.sql*"
)

foreach ($searchPath in $searchPaths) {
    $files = Get-ChildItem -Path $searchPath -ErrorAction SilentlyContinue
    
    foreach ($file in $files) {
        if ($Verbose) { Write-Host "Searching file: $($file.Name)" -ForegroundColor Gray }
        
        try {
            # Read file in chunks to handle large files
            $reader = [System.IO.File]::OpenText($file.FullName)
            $lineNumber = 0
            
            while (($line = $reader.ReadLine()) -ne $null) {
                $lineNumber++
                
                # Look for spawn table entries with our generator IDs
                foreach ($genId in $generators.Keys) {
                    $spawnId = $generators[$genId].SpawnId
                    
                    # Pattern for spawn entries: (spawnId, weenieId, cellId, x, y, z, ...)
                    if ($line -match "\($spawnId,\s*$genId,\s*(0x[0-9A-Fa-f]{8}),\s*([-\d\.]+),\s*([-\d\.]+),\s*([-\d\.]+)") {
                        $cellId = $Matches[1]
                        $x = [decimal]$Matches[2]
                        $y = [decimal]$Matches[3] 
                        $z = [decimal]$Matches[4]
                        
                        $landblockInfo = Convert-LandblockToCoords $cellId
                        
                        $coordinate = [PSCustomObject]@{
                            WeenieId = $genId
                            SpawnId = $spawnId
                            Zone = $generators[$genId].Zone
                            Name = $generators[$genId].Name
                            CellId = $cellId
                            LandblockId = if ($landblockInfo) { $landblockInfo.LandblockId } else { "Unknown" }
                            LandblockX = if ($landblockInfo) { $landblockInfo.LandblockX } else { 0 }
                            LandblockY = if ($landblockInfo) { $landblockInfo.LandblockY } else { 0 }
                            WorldX = $x
                            WorldY = $y
                            WorldZ = $z
                            SourceFile = $file.Name
                            LineNumber = $lineNumber
                        }
                        
                        $foundCoordinates += $coordinate
                        Write-Host "Found $($generators[$genId].Zone): Landblock $($coordinate.LandblockId), World Coords ($x, $y, $z)" -ForegroundColor Cyan
                    }
                    
                    # Alternative pattern for different table formats
                    elseif ($line -match "$spawnId.*$genId.*0x([0-9A-Fa-f]{8}).*?([-\d\.]+).*?([-\d\.]+).*?([-\d\.]+)") {
                        Write-Host "Alternative pattern match for $($generators[$genId].Zone): $($Matches[0])" -ForegroundColor Yellow
                    }
                }
            }
            
            $reader.Close()
        }
        catch {
            if ($Verbose) { Write-Host "Error reading $($file.Name): $($_.Exception.Message)" -ForegroundColor Red }
        }
    }
}

# Output results
if ($foundCoordinates.Count -gt 0) {
    Write-Host "`nFound coordinates for $($foundCoordinates.Count) generators!" -ForegroundColor Green
    
    # Export to CSV
    $csvPath = "marae-plateau-coordinates.csv"
    $foundCoordinates | Export-Csv -Path $csvPath -NoTypeInformation
    Write-Host "Coordinates exported to: $csvPath" -ForegroundColor Green
    
    # Display results
    Write-Host "`nMarae Plateau Generator Coordinates:" -ForegroundColor Yellow
    $foundCoordinates | Sort-Object Zone | Format-Table Zone, LandblockId, LandblockX, LandblockY, WorldX, WorldY, WorldZ -AutoSize
    
    # Create zone map
    $zoneMapPath = "marae-plateau-zone-map.txt"
    $zoneMap = @"
Marae Plateau Zone Coordinate Map
=================================

"@
    
    foreach ($coord in ($foundCoordinates | Sort-Object Zone)) {
        $zoneMap += "`n$($coord.Zone) Zone:"
        $zoneMap += "`n  Weenie ID: $($coord.WeenieId)"
        $zoneMap += "`n  Spawn ID: $($coord.SpawnId)"
        $zoneMap += "`n  Landblock: $($coord.LandblockId) (X:$($coord.LandblockX), Y:$($coord.LandblockY))"
        $zoneMap += "`n  World Coordinates: ($($coord.WorldX), $($coord.WorldY), $($coord.WorldZ))"
        $zoneMap += "`n"
    }
    
    $zoneMap | Out-File -FilePath $zoneMapPath -Encoding UTF8
    Write-Host "`nZone map saved to: $zoneMapPath" -ForegroundColor Green
    
} else {
    Write-Host "`nNo generator coordinates found in the searched files." -ForegroundColor Red
    Write-Host "You may need to:" -ForegroundColor Yellow
    Write-Host "1. Check if the database files are in the expected locations" -ForegroundColor Yellow
    Write-Host "2. Run the SQL queries directly against your database" -ForegroundColor Yellow
    Write-Host "3. Check if the spawn data is in a different table format" -ForegroundColor Yellow
}

Write-Host "`nDone!" -ForegroundColor Green