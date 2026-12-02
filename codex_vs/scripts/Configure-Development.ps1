param(
    [Parameter(Mandatory=$true)][Security.SecureString]$DatabasePassword,
    [Parameter(Mandatory=$true)][Security.SecureString]$LoginPassword,
    [string]$DatabaseHost = '192.168.45.2',
    [string]$DatabaseUser = 'USERSTK6',
    [string]$LoginUsername = 'stk6'
)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$dbPlain = [Net.NetworkCredential]::new('', $DatabasePassword).Password
$loginPlain = [Net.NetworkCredential]::new('', $LoginPassword).Password
# Connection-string quoting preserves special characters in passwords.
$quotedPassword = '"' + $dbPlain.Replace('"', '""') + '"'
$api = @{ ConnectionStrings = @{ Oracle = "User Id=$DatabaseUser;Password=$quotedPassword;Data Source=${DatabaseHost}:1521/XEPDB1" } }
$desktop = @{ DemoLogin = @{ Username = $LoginUsername; Password = $loginPlain } }
$utf8 = [Text.UTF8Encoding]::new($false)
[IO.File]::WriteAllText((Join-Path $root 'src/Board.Api/appsettings.Local.json'), ($api | ConvertTo-Json -Depth 4), $utf8)
[IO.File]::WriteAllText((Join-Path $root 'src/Board.Desktop/appsettings.Local.json'), ($desktop | ConvertTo-Json -Depth 4), $utf8)
$dbPlain = $null
$loginPlain = $null
Write-Host '개발용 로컬 설정 저장 완료. appsettings.Local.json은 Git 제외 대상입니다.'
