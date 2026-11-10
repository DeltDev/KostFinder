# Auto-generate OpenAPI spec from .NET API and compile TypeScript SDK with TanStack Query
param (
    [string]$Configuration = "Debug"
)

$ErrorActionPreference = "Stop"

$rootDir = Split-Path -Parent (Split-Path -Parent (Split-Path -Parent (Split-Path -Parent $PSScriptRoot)))
Set-Location $rootDir

Write-Host "==> Building KostFinder.API..." -ForegroundColor Cyan
dotnet build KostFinder.API/KostFinder.API.csproj -c $Configuration

Write-Host "==> Exporting Swagger JSON..." -ForegroundColor Cyan
Set-Location "$rootDir/KostFinder.API"
dotnet swagger tofile --output swagger.json bin/$Configuration/net8.0/KostFinder.API.dll v1

Write-Host "==> Generating TypeScript SDK & TanStack Query Options via Hey API..." -ForegroundColor Cyan
Set-Location "$rootDir/KostFinder.Web"
npm run generate-api

Write-Host "==> SDK generation completed successfully!" -ForegroundColor Green
