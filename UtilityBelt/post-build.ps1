param(
    [string]$Configuration = "Release",
    [string]$Platform = "x86",
    [string]$ProjectDir = "",
    [string]$TargetDir = "",
    [string]$TargetName = "",
    [string]$TargetExt = ""
)

Write-Host "Post-build script started for $Configuration configuration" -ForegroundColor Green
Write-Host "Parameters received:" -ForegroundColor Cyan
Write-Host "  Configuration: '$Configuration'" -ForegroundColor Cyan
Write-Host "  Platform: '$Platform'" -ForegroundColor Cyan
Write-Host "  ProjectDir: '$ProjectDir'" -ForegroundColor Cyan
Write-Host "  TargetDir: '$TargetDir'" -ForegroundColor Cyan
Write-Host "  TargetName: '$TargetName'" -ForegroundColor Cyan
Write-Host "  TargetExt: '$TargetExt'" -ForegroundColor Cyan

# Validate required parameters
if ([string]::IsNullOrEmpty($ProjectDir)) {
    Write-Host "ERROR: ProjectDir parameter is empty or null" -ForegroundColor Red
    Write-Host "This usually means MSBuild variables are not being passed correctly" -ForegroundColor Red
    exit 1
}

if ([string]::IsNullOrEmpty($TargetDir)) {
    Write-Host "ERROR: TargetDir parameter is empty or null" -ForegroundColor Red
    Write-Host "This usually means MSBuild variables are not being passed correctly" -ForegroundColor Red
    exit 1
}

# Set paths
$ProjectRoot = Split-Path -Parent $ProjectDir
$OutputPath = Join-Path $ProjectRoot "bin\$Configuration"
$InstallerOutput = Join-Path $ProjectRoot "bin\$Configuration"

# Ensure output directory exists
if (!(Test-Path $InstallerOutput)) {
    New-Item -ItemType Directory -Path $InstallerOutput -Force | Out-Null
    Write-Host "Created output directory: $InstallerOutput" -ForegroundColor Yellow
}

# Check if NSIS is available
$NSISPath = Get-Command "makensis.exe" -ErrorAction SilentlyContinue
if (!$NSISPath) {
    Write-Host "NSIS not found in PATH. Trying to find it in NuGet packages..." -ForegroundColor Yellow
    
    # Try to find NSIS in NuGet packages first
    $NuGetPackagesPath = "$env:USERPROFILE\.nuget\packages\nsis-tool"
    if (Test-Path $NuGetPackagesPath) {
        $NSISVersions = Get-ChildItem -Path $NuGetPackagesPath -Directory | Sort-Object Name -Descending
        foreach ($version in $NSISVersions) {
            $NSISPath = Join-Path $version.FullName "tools\makensis.exe"
            if (Test-Path $NSISPath) {
                Write-Host "Found NSIS in NuGet package at: $NSISPath" -ForegroundColor Green
                break
            }
            # Also try the Bin subdirectory
            $NSISPath = Join-Path $version.FullName "tools\Bin\makensis.exe"
            if (Test-Path $NSISPath) {
                Write-Host "Found NSIS in NuGet package at: $NSISPath" -ForegroundColor Green
                break
            }
        }
    }
    
    # If still not found, try common installation paths
    if (!$NSISPath) {
        Write-Host "NSIS not found in NuGet packages. Trying common installation paths..." -ForegroundColor Yellow
        $NSISPaths = @(
            "${env:ProgramFiles}\NSIS\makensis.exe",
            "${env:ProgramFiles(x86)}\NSIS\makensis.exe",
            "$env:USERPROFILE\AppData\Local\Programs\NSIS\makensis.exe"
        )
        
        foreach ($path in $NSISPaths) {
            if (Test-Path $path) {
                $NSISPath = $path
                Write-Host "Found NSIS at: $NSISPath" -ForegroundColor Green
                break
            }
        }
    }
}

if (!$NSISPath) {
    Write-Host "ERROR: NSIS not found. Installer creation will be skipped." -ForegroundColor Red
    Write-Host "Please install NSIS or ensure it's in your PATH." -ForegroundColor Red
    exit 1
}

# Get version information from assembly
$AssemblyPath = Join-Path $TargetDir "$TargetName.dll"
if (Test-Path $AssemblyPath) {
    try {
        $Assembly = [System.Reflection.Assembly]::LoadFile($AssemblyPath)
        $Version = $Assembly.GetName().Version
        $VersionString = "$($Version.Major).$($Version.Minor).$($Version.Build)"
        Write-Host "Assembly version: $VersionString" -ForegroundColor Green
    }
    catch {
        Write-Host "Could not read assembly version, using default" -ForegroundColor Yellow
        $VersionString = "1.0.0"
    }
} else {
    Write-Host "Assembly not found, using default version" -ForegroundColor Yellow
    $VersionString = "1.0.0"
}

# Create installer name
$InstallerName = "UtilityBelt-Installer-$VersionString.exe"
$InstallerPath = Join-Path $InstallerOutput $InstallerName

Write-Host "Creating installer: $InstallerName" -ForegroundColor Green

# Check if installer.nsi exists
$NSIScriptPath = Join-Path $ProjectDir "installer.nsi"
if (!(Test-Path $NSIScriptPath)) {
    Write-Host "ERROR: installer.nsi not found at: $NSIScriptPath" -ForegroundColor Red
    exit 1
}

# Build NSIS installer
try {
    $NSISArgs = @(
        "/DConfiguration=$Configuration",
        "/DPlatform=$Platform",
        "/DProjectDir=$ProjectDir",
        "/DTargetDir=$TargetDir",
        "/DTargetName=$TargetName",
        "/DTargetExt=$TargetExt",
        "/DVersion=$VersionString",
        "/DOutputPath=$OutputPath",
        "/DInstallerOutput=$InstallerOutput",
        "/DInstallerName=$InstallerName",
        $NSIScriptPath
    )
    
    Write-Host "Running NSIS with arguments: $($NSISArgs -join ' ')" -ForegroundColor Cyan
    
    $Process = Start-Process -FilePath $NSISPath -ArgumentList $NSISArgs -Wait -PassThru -NoNewWindow
    
    if ($Process.ExitCode -eq 0) {
        Write-Host "NSIS installer created successfully!" -ForegroundColor Green
        
        # Verify the installer was created
        if (Test-Path $InstallerPath) {
            $FileInfo = Get-Item $InstallerPath
            $SizeMB = [math]::Round($FileInfo.Length / 1MB, 2)
            Write-Host "Installer created: $InstallerPath ($SizeMB MB)" -ForegroundColor Green
        } else {
            Write-Host "WARNING: Installer file not found at expected location: $InstallerPath" -ForegroundColor Yellow
        }
    } else {
        Write-Host "ERROR: NSIS failed with exit code: $($Process.ExitCode)" -ForegroundColor Red
        exit $Process.ExitCode
    }
}
catch {
    Write-Host "ERROR: Failed to run NSIS: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}

Write-Host "Post-build script completed successfully" -ForegroundColor Green