$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
dotnet run --no-build --project (Join-Path $root 'src/Board.Desktop')
exit $LASTEXITCODE
