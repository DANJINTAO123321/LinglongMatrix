<#
.SYNOPSIS
    Feeds tasks from a directory to the console (simulating feeding to Trae).
.DESCRIPTION
    This script reads YAML task files from a specified directory and outputs their content.
    It serves as a helper to automate task context loading.
.PARAMETER TaskDir
    The directory containing task YAML files. Defaults to current directory.
#>

param (
    [string]$TaskDir = "."
)

if (-not (Test-Path $TaskDir)) {
    Write-Error "Directory not found: $TaskDir"
    exit 1
}

$taskFiles = Get-ChildItem -Path $TaskDir -Filter "*.yaml" -Recurse

if ($taskFiles.Count -eq 0) {
    Write-Warning "No YAML task files found in $TaskDir"
    exit
}

foreach ($file in $taskFiles) {
    Write-Host "--- Feeding Task: $($file.Name) ---" -ForegroundColor Cyan
    Get-Content $file.FullName | Write-Host
    Write-Host "`n-----------------------------------`n"
}

Write-Host "All tasks processed." -ForegroundColor Green
