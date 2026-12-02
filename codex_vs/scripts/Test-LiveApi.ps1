param(
    [Parameter(Mandatory=$true)][Security.SecureString]$Password,
    [string]$Username = 'stk6',
    [string]$BaseUrl = 'https://localhost:7240'
)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Net.Http
$client = [Net.Http.HttpClient]::new()
$client.Timeout = [TimeSpan]::FromSeconds(30)
$script:token = $null
$script:checks = 0
$createdId = $null
function Invoke-Api([string]$Method, [string]$Path, $Body = $null, [switch]$Anonymous) {
    $request = [Net.Http.HttpRequestMessage]::new([Net.Http.HttpMethod]::new($Method), "$BaseUrl/$Path")
    if ($script:token -and !$Anonymous) { $request.Headers.Authorization = [Net.Http.Headers.AuthenticationHeaderValue]::new('Bearer', $script:token) }
    if ($null -ne $Body) { $request.Content = [Net.Http.StringContent]::new(($Body | ConvertTo-Json -Depth 8), [Text.Encoding]::UTF8, 'application/json') }
    try {
        $response = $client.SendAsync($request).GetAwaiter().GetResult()
        try {
            $text = $response.Content.ReadAsStringAsync().GetAwaiter().GetResult()
            $data = if ($text) { $text | ConvertFrom-Json } else { $null }
            return @{ Status = [int]$response.StatusCode; Data = $data }
        } finally { $response.Dispose() }
    } finally { $request.Dispose() }
}
function Check([bool]$Condition, [string]$Name) {
    if (!$Condition) { throw "FAIL: $Name" }
    $script:checks++
    Write-Host "PASS: $Name"
}
try {
    $r = Invoke-Api GET 'api/posts' -Anonymous
    Check ($r.Status -eq 401) 'anonymous list rejected'
    $r = Invoke-Api POST 'api/auth/login' @{ Username=$Username; Password='invalid-test-password' } -Anonymous
    Check ($r.Status -eq 401) 'incorrect password rejected'
    $plain = [Net.NetworkCredential]::new('', $Password).Password
    $r = Invoke-Api POST 'api/auth/login' @{ Username=$Username; Password=$plain } -Anonymous
    $plain = $null
    Check ($r.Status -eq 200 -and !!$r.Data.accessToken) 'login succeeds'
    $script:token = $r.Data.accessToken
    $me = Invoke-Api GET 'api/auth/me'
    Check ($me.Status -eq 200 -and $me.Data.username -eq $Username) 'authenticated profile'
    $before = Invoke-Api GET 'api/posts'
    Check ($before.Status -eq 200) 'all posts listed'
    $r = Invoke-Api POST 'api/posts' @{ Title='   '; Content='본문' }
    Check ($r.Status -eq 400 -and $null -ne $r.Data.errors) 'blank title returns validation problem'
    $r = Invoke-Api POST 'api/posts' @{ Title=('가' * 67); Content='본문' }
    Check ($r.Status -eq 400) 'Korean title byte limit'
    $r = Invoke-Api POST 'api/posts' @{ Title='제목'; Content='   ' }
    Check ($r.Status -eq 400) 'blank content rejected'
    $marker = [Guid]::NewGuid().ToString('N').Substring(0, 8)
    $body = "한글 본문 테스트 $marker`n둘째 줄과 이모지 🌱"
    $r = Invoke-Api POST 'api/posts' @{ Title="자동검증 $marker"; Content=$body }
    Check ($r.Status -eq 201) 'post created'
    $createdId = $r.Data.id
    $version = $r.Data.updatedAt
    Check ($r.Data.authorId -eq $me.Data.id -and $r.Data.content -ceq $body) 'owner and Korean content preserved'
    $r = Invoke-Api GET "api/posts/$createdId"
    Check ($r.Status -eq 200 -and $r.Data.content -ceq $body) 'CLOB round trip'
    $r = Invoke-Api GET 'api/posts'
    Check (@($r.Data | Where-Object id -eq $createdId).Count -eq 1) 'new post visible in list'
    $r = Invoke-Api PUT "api/posts/$createdId" @{ Title="수정 검증 $marker"; Content='수정된 한글 본문'; UpdatedAt=$version }
    Check ($r.Status -eq 200 -and $r.Data.content -eq '수정된 한글 본문') 'post updated'
    $latestVersion = $r.Data.updatedAt
    $r = Invoke-Api PUT "api/posts/$createdId" @{ Title='충돌'; Content='충돌'; UpdatedAt=$version }
    Check ($r.Status -eq 409) 'stale update rejected'
    $r = Invoke-Api DELETE "api/posts/${createdId}?updatedAt=$([Uri]::EscapeDataString($version))"
    Check ($r.Status -eq 409) 'stale delete rejected'
    $r = Invoke-Api DELETE "api/posts/${createdId}?updatedAt=$([Uri]::EscapeDataString($latestVersion))"
    Check ($r.Status -eq 204) 'post deleted'
    $deletedId = $createdId
    $createdId = $null
    $r = Invoke-Api GET "api/posts/$deletedId"
    Check ($r.Status -eq 404) 'deleted post returns 404'
    $r = Invoke-Api GET 'api/posts'
    Check (@($r.Data).Count -eq @($before.Data).Count) 'original post count preserved'
    Write-Host "All $script:checks live API checks passed."
} finally {
    if ($null -ne $createdId) {
        $current = Invoke-Api GET "api/posts/$createdId"
        if ($current.Status -eq 200) {
            $cleanup = Invoke-Api DELETE "api/posts/${createdId}?updatedAt=$([Uri]::EscapeDataString($current.Data.updatedAt))"
            if ($cleanup.Status -ne 204) { Write-Warning "테스트 게시글 정리 실패: $createdId" }
        }
    }
    $script:token = $null
    $client.Dispose()
}
