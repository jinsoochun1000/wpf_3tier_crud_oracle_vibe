$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$env:ASPNETCORE_ENVIRONMENT = 'Development'
dotnet run --no-build --project (Join-Path $root 'src/Board.Api') --no-launch-profile
exit $LASTEXITCODE
