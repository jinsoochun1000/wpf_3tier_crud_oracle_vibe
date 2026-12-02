param(
    [Parameter(Mandatory=$true)][Security.SecureString]$Password,
    [string]$Username = 'stk6'
)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
try {
    $env:Seed__Username = $Username
    $env:Seed__Password = [Net.NetworkCredential]::new('', $Password).Password
    dotnet run --no-build --project (Join-Path $root 'src/Board.Api') --no-launch-profile -- --seed-user
    if ($LASTEXITCODE -ne 0) { throw '계정 등록/검증에 실패했습니다.' }
} finally {
    Remove-Item Env:Seed__Username -ErrorAction SilentlyContinue
    Remove-Item Env:Seed__Password -ErrorAction SilentlyContinue
}
