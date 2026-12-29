param(
    [string]$Root = (Join-Path $PSScriptRoot ".."),
    [string]$TargetFramework = "net11.0",
    [string]$ResultsPath = ""
)

$ErrorActionPreference = "Stop"

try {
    $Root = (Resolve-Path -LiteralPath $Root).Path
}
catch {
    Write-Error "Repository root not found: $Root"
    exit 2
}

if ([string]::IsNullOrWhiteSpace($ResultsPath)) {
    $ResultsPath = Join-Path $Root "verification-results.csv"
}

if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    Write-Error "The .NET SDK is not available. Install the .NET SDK, open a new PowerShell window, and run this script again."
    exit 2
}

$sourceFiles = @(Get-ChildItem -LiteralPath $Root -Filter "*.cs" -File -Recurse | Sort-Object FullName)

if ($sourceFiles.Count -eq 0) {
    Write-Error "No C# source files were found under: $Root"
    exit 2
}

$tempRoot = Join-Path ([System.IO.Path]::GetTempPath()) ("BlackbookBuildAudit_" + [Guid]::NewGuid().ToString("N"))
New-Item -ItemType Directory -Path $tempRoot | Out-Null

$programPath = Join-Path $tempRoot "Program.cs"
$projectPath = Join-Path $tempRoot "BlackbookBuildAudit.csproj"

$projectContent = @"
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>$TargetFramework</TargetFramework>
    <OutputType>Exe</OutputType>
    <ImplicitUsings>disable</ImplicitUsings>
    <Nullable>disable</Nullable>
    <EnableDefaultCompileItems>false</EnableDefaultCompileItems>
    <LangVersion>latest</LangVersion>
    <RestoreIgnoreFailedSources>true</RestoreIgnoreFailedSources>
    <NuGetAudit>false</NuGetAudit>
  </PropertyGroup>
  <ItemGroup>
    <Compile Include="Program.cs" />
  </ItemGroup>
</Project>
"@

Set-Content -LiteralPath $projectPath -Value $projectContent -Encoding UTF8

$results = New-Object System.Collections.Generic.List[object]
$index = 0
$passed = 0
$failed = 0

try {
    foreach ($sourceFile in $sourceFiles) {
        $index++
        $relativePath = $sourceFile.FullName.Substring($Root.TrimEnd('\').Length).TrimStart('\')

        [System.IO.File]::WriteAllText(
            $programPath,
            [System.IO.File]::ReadAllText($sourceFile.FullName)
        )

        $buildOutput = @(& dotnet build $projectPath --nologo --verbosity quiet -p:RestoreIgnoreFailedSources=true -p:NuGetAudit=false 2>&1)
        $exitCode = $LASTEXITCODE

        if ($exitCode -eq 0) {
            $status = "PASS"
            $errorSummary = ""
            $passed++
        }
        else {
            $status = "FAIL"
            $errorLines = @($buildOutput | ForEach-Object { "$_" } | Where-Object {
                $_ -match "error CS\d+|error NETSDK|error MSB"
            } | Select-Object -First 5)

            if ($errorLines.Count -eq 0) {
                $errorLines = @($buildOutput | ForEach-Object { "$_" } | Select-Object -Last 5)
            }

            $errorSummary = $errorLines -join " | "
            $failed++
        }

        $results.Add([PSCustomObject]@{
            File = $relativePath
            Status = $status
            ErrorSummary = $errorSummary
        })

        Write-Host ("[{0}/{1}] {2} - {3}" -f $index, $sourceFiles.Count, $status, $relativePath)
    }

    $results | Export-Csv -LiteralPath $ResultsPath -NoTypeInformation -Encoding UTF8

    Write-Host ""
    Write-Host ("Total source files : {0}" -f $sourceFiles.Count)
    Write-Host ("Build passed       : {0}" -f $passed)
    Write-Host ("Build failed       : {0}" -f $failed)
    Write-Host ("CSV report         : {0}" -f $ResultsPath)

    if ($failed -gt 0) {
        exit 1
    }

    exit 0
}
finally {
    if (Test-Path -LiteralPath $tempRoot) {
        Remove-Item -LiteralPath $tempRoot -Recurse -Force
    }
}
