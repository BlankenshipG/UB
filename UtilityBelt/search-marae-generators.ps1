# Comprehensive Search for Marae Plateau Generators
# This script searches through all database files to find the correct table structure

Write-Host "Comprehensive Search for Marae Plateau Generators" -ForegroundColor Green
Write-Host "=================================================" -ForegroundColor Green

# Search paths
$searchPaths = @(
    "C:\ACE",
    "C:\Scripting\utilitybelt\utilitybelt.gitlab.io\ACE",
    "C:\Scripting\utilitybelt\utilitybelt.gitlab.io\ACECustom"
)

# Search terms
$searchTerms = @(
    "Marae",
    "Plateau", 
    "Master Gen",
    "11195",
    "11196",
    "11197",
    "11198",
    "11199",
    "28412",
    "landblock_instance",
    "ace_world",
    "spawn"
)

Write-Host "`nSearching for database files..." -ForegroundColor Yellow

# Find all SQL files
$sqlFiles = @()
foreach ($path in $searchPaths) {
    if (Test-Path $path) {
        $files = Get-ChildItem -Path $path -Recurse -Include "*.sql" -ErrorAction SilentlyContinue
        $sqlFiles += $files
        Write-Host "Found $($files.Count) SQL files in $path" -ForegroundColor Cyan
    }
}

Write-Host "`nTotal SQL files found: $($sqlFiles.Count)" -ForegroundColor Green

# Search for each term
foreach ($term in $searchTerms) {
    Write-Host "`nSearching for: $term" -ForegroundColor Yellow
    
    $results = @()
    foreach ($file in $sqlFiles) {
        try {
            $content = Get-Content $file.FullName -Raw -ErrorAction SilentlyContinue
            if ($content -and $content -match $term) {
                $matches = [regex]::Matches($content, $term, [System.Text.RegularExpressions.RegexOptions]::IgnoreCase)
                foreach ($match in $matches) {
                    # Get context around the match
                    $start = [Math]::Max(0, $match.Index - 100)
                    $length = [Math]::Min(200, $content.Length - $start)
                    $context = $content.Substring($start, $length)
                    
                    $results += [PSCustomObject]@{
                        Term = $term
                        File = $file.Name
                        FullPath = $file.FullName
                        Context = $context.Trim()
                        MatchIndex = $match.Index
                    }
                }
            }
        }
        catch {
            Write-Host "Error reading $($file.Name): $($_.Exception.Message)" -ForegroundColor Red
        }
    }
    
    if ($results.Count -gt 0) {
        Write-Host "Found $($results.Count) matches for '$term':" -ForegroundColor Green
        foreach ($result in $results | Select-Object -First 5) {
            Write-Host "  File: $($result.File)" -ForegroundColor Gray
            Write-Host "  Context: ...$($result.Context)...`n" -ForegroundColor White
        }
        
        # Save detailed results to file
        $results | Export-Csv -Path "search-results-$term.csv" -NoTypeInformation
        Write-Host "  Detailed results saved to: search-results-$term.csv" -ForegroundColor Cyan
    } else {
        Write-Host "  No matches found for '$term'" -ForegroundColor Red
    }
}

# Special search for table structures
Write-Host "`nSearching for table creation statements..." -ForegroundColor Yellow

$tableResults = @()
foreach ($file in $sqlFiles) {
    try {
        $content = Get-Content $file.FullName -Raw -ErrorAction SilentlyContinue
        if ($content -and $content -match "CREATE TABLE") {
            $matches = [regex]::Matches($content, "CREATE TABLE.*?\(.*?\);", [System.Text.RegularExpressions.RegexOptions]::IgnoreCase -bor [System.Text.RegularExpressions.RegexOptions]::Singleline)
            foreach ($match in $matches) {
                $tableResults += [PSCustomObject]@{
                    File = $file.Name
                    TableDefinition = $match.Value.Trim()
                }
            }
        }
    }
    catch {
        # Ignore errors
    }
}

if ($tableResults.Count -gt 0) {
    Write-Host "Found $($tableResults.Count) table definitions:" -ForegroundColor Green
    foreach ($result in $tableResults | Select-Object -First 10) {
        Write-Host "  File: $($result.File)" -ForegroundColor Gray
        Write-Host "  Table: $($result.TableDefinition.Substring(0, [Math]::Min(100, $result.TableDefinition.Length)))..." -ForegroundColor White
    }
    
    $tableResults | Export-Csv -Path "table-definitions.csv" -NoTypeInformation
    Write-Host "  All table definitions saved to: table-definitions.csv" -ForegroundColor Cyan
}

Write-Host "`nSearch completed! Check the generated CSV files for detailed results." -ForegroundColor Green 