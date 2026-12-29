param(
    [string]$Root = (Join-Path $PSScriptRoot ".."),
    [string]$TargetFramework = "net11.0",
    [string]$TestFile = "",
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

if ([string]::IsNullOrWhiteSpace($TestFile)) {
    $TestFile = Join-Path $Root "tests/RegressionCases.json"
}

if ([string]::IsNullOrWhiteSpace($ResultsPath)) {
    $ResultsPath = Join-Path $Root "regression-results.csv"
}

if (-not (Test-Path -LiteralPath $TestFile)) {
    Write-Error "Regression test file not found: $TestFile"
    exit 2
}

if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    Write-Error "The .NET SDK is not available."
    exit 2
}

try {
    $testDocument = Get-Content -LiteralPath $TestFile -Raw | ConvertFrom-Json
    $tests = @($testDocument.tests)
}
catch {
    Write-Error "Could not read the regression test manifest: $_"
    exit 2
}

if ($tests.Count -eq 0) {
    Write-Error "The regression test manifest contains no tests."
    exit 2
}

$tempRoot = Join-Path ([System.IO.Path]::GetTempPath()) ("BlackbookRegression_" + [Guid]::NewGuid().ToString("N"))
New-Item -ItemType Directory -Path $tempRoot | Out-Null

$programPath = Join-Path $tempRoot "Program.cs"
$projectPath = Join-Path $tempRoot "BlackbookRegression.csproj"
$dllPath = Join-Path $tempRoot "bin/Debug/$TargetFramework/BlackbookRegression.dll"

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
$passed = 0
$failed = 0

try {
    & dotnet restore $projectPath --verbosity quiet -p:NuGetAudit=false
    if ($LASTEXITCODE -ne 0) {
        Write-Error "Could not restore the temporary regression project."
        exit 2
    }

    $testNumber = 0

    foreach ($test in $tests) {
        $testNumber++
        $relativePath = [string]$test.file
        $sourcePath = Join-Path $Root $relativePath
        $status = "FAIL"
        $errorSummary = ""

        if (-not (Test-Path -LiteralPath $sourcePath)) {
            $errorSummary = "Source file not found: $relativePath"
        }
        else {
            [System.IO.File]::WriteAllText(
                $programPath,
                [System.IO.File]::ReadAllText($sourcePath)
            )

            $buildOutput = @(& dotnet build $projectPath --no-restore --no-incremental --nologo --verbosity quiet -p:NuGetAudit=false -p:BuildProjectReferences=false 2>&1)
            $buildExitCode = $LASTEXITCODE

            if ($buildExitCode -ne 0) {
                $errorLines = @($buildOutput | ForEach-Object { "$_" } | Where-Object {
                    $_ -match "error CS\d+|error NETSDK|error MSB"
                } | Select-Object -First 3)

                if ($errorLines.Count -eq 0) {
                    $errorLines = @($buildOutput | ForEach-Object { "$_" } | Select-Object -Last 3)
                }

                $errorSummary = "Build failed: " + ($errorLines -join " | ")
            }
            else {
                $inputLines = [string]$test.input -split '\r?\n'
                $outputLines = @($inputLines | & dotnet $dllPath 2>&1)
                $runExitCode = $LASTEXITCODE

                $actualOutput = ($outputLines | ForEach-Object { "$_" }) -join [char]10
                $actualOutput = $actualOutput.Trim()
                $expectedOutput = [regex]::Replace([string]$test.expectedOutput, '\r\n?', [string][char]10)

                if ($runExitCode -eq 0 -and $actualOutput -ceq $expectedOutput) {
                    $status = "PASS"
                    $passed++
                }
                else {
                    if ($runExitCode -ne 0) {
                        $errorSummary = "Program exited with code $runExitCode. Output: $actualOutput"
                    }
                    else {
                        $errorSummary = "Expected [$expectedOutput] but received [$actualOutput]"
                    }
                }
            }
        }

        if ($status -eq "FAIL") {
            $failed++
        }

        $results.Add([PSCustomObject]@{
            Test = [string]$test.name
            File = $relativePath
            Status = $status
            ErrorSummary = $errorSummary
        })

        Write-Host ("[{0}/{1}] {2} - {3}" -f $testNumber, $tests.Count, $status, [string]$test.name)
    }

    $results | Export-Csv -LiteralPath $ResultsPath -NoTypeInformation -Encoding UTF8

    Write-Host ""
    Write-Host ("Total regression tests : {0}" -f $tests.Count)
    Write-Host ("Tests passed           : {0}" -f $passed)
    Write-Host ("Tests failed           : {0}" -f $failed)
    Write-Host ("CSV report             : {0}" -f $ResultsPath)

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
