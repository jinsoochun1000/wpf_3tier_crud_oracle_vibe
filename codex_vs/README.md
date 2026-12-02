# WPF + ASP.NET Core + Oracle 튜토리얼 게시판

`rules.md`를 기준으로 작성한 .NET 10 기반 3-Tier 게시판입니다. WPF 앱에서 API를 호출하고, API만 Oracle에 접근합니다. 모든 소스·설정·문서는 UTF-8이며 Windows PowerShell용 스크립트에는 UTF-8 BOM을 사용합니다.

## 1. 구현 결과

- 앱 실행 시 로그인 화면을 먼저 표시합니다. 개발용 로컬 설정에 등록한 아이디와 비밀번호를 기본 입력하며, 비밀번호는 PasswordBox로 마스킹합니다.
- 로그인 성공 후 전체 게시글을 최신순으로 표시합니다. 요청에 따라 페이징을 적용하지 않았습니다.
- 제목·내용 등록, 상세 조회, 제목·내용 수정, 삭제를 제공합니다.
- 전체 사용자의 글을 조회할 수 있으며, 수정·삭제는 작성자에게만 허용합니다. API에서도 소유권을 검사합니다.
- 입력값 오류, 통신 실패, 세션 만료를 화면에 표시합니다. 처리 중 중복 조작을 차단합니다.
- 삭제 확인과 미저장 변경 사항을 버릴지 확인하는 대화상자를 제공합니다.
- `UPDATED_AT`을 이용해 동시 수정·삭제 충돌을 감지하고 HTTP 409를 반환합니다.
- 로그인 시도는 IP별 분당 10회로 제한합니다.

### 기존 Oracle 데이터 처리

실제 접속하여 `USERSTK6.TB_USER`, `USERSTK6.TB_POST`의 컬럼·제약조건·문자셋을 확인하고 기존 구조에 매핑했습니다. **테이블 생성, ALTER, EF Migration, 기존 게시글 일괄 수정은 실행하지 않았습니다.**

요청된 `stk6` 계정은 이미 존재했습니다(USER_ID=21). 지정된 비밀번호가 기존 BCrypt 해시와 일치함을 검증했으므로 중복 등록이나 비밀번호 재설정은 하지 않았습니다. `Seed-User.ps1`은 계정이 없을 때만 신규 등록하며, 존재하면 비밀번호를 검증합니다. 일치하지 않으면 기존 계정을 바꾸지 않고 실패합니다.

검증 시 기존 게시글은 13개였고, 통합 테스트가 만든 한 건만 수정·삭제한 뒤 동일한 13개를 확인했습니다. Identity 시퀀스의 번호 공백은 정상입니다.

## 2. 기술 스택

| 구분 | 적용 기술 |
|---|---|
| 런타임 | .NET 10, C#, Nullable 활성화 |
| WPF | net10.0-windows, XAML, MVVM |
| MVVM / UI | CommunityToolkit.Mvvm 8.4.2 / WPF-UI 4.3.0 |
| 클라이언트 인프라 | Generic Host, DI, IConfiguration, IHttpClientFactory, System.Text.Json |
| API | ASP.NET Core 10, Controller 기반 REST API |
| 데이터 접근 | Oracle.EntityFrameworkCore 10.23.26301, Oracle.ManagedDataAccess.Core 23.26.301 |
| Oracle SQL 호환성 | DatabaseVersion21, Oracle 21c XE |
| 검증 / 로깅 | FluentValidation 12.1.1 / Serilog.AspNetCore 10.0.0 |
| 문서화 | Swagger UI / Swashbuckle.AspNetCore 10.3.0 |
| 인증 | ASP.NET Core 내장 BearerToken 인증, BCrypt.Net-Next 4.2.0 |
| 테스트 | xUnit, Microsoft.NET.Test.Sdk |

BCrypt는 기존 TB_USER 비밀번호와 호환하기 위해 사용합니다. 신규 계정에는 work factor 12를 적용합니다. Dapper, DevExpress, 별도 매핑 라이브러리는 필요하지 않아 추가하지 않았습니다.

패키지는 프로젝트 파일에 버전을 고정했습니다. 공식 패키지 정보: [Oracle EF Core](https://www.nuget.org/packages/Oracle.EntityFrameworkCore/10.23.26301), [CommunityToolkit.Mvvm](https://www.nuget.org/packages/CommunityToolkit.Mvvm/8.4.2), [WPF-UI](https://www.nuget.org/packages/WPF-UI/4.3.0).

## 3. 디렉터리와 의존 관계

```text
TutorialBoard.slnx
src/
  Board.Contracts/    요청/응답 DTO, UI·API의 공통 계약
  Board.Core/         엔티티, Repository 인터페이스, 인증·게시판 서비스, 검증
  Board.Data/         Oracle EF 매핑 및 Repository 구현
  Board.Api/          Controller, 인증, 예외 처리, DI, 계정 초기화
  Board.Desktop/      WPF View·ViewModel, HTTP 통신, 세션·대화상자 서비스
tests/Board.Tests/   비즈니스 로직 단위 테스트
scripts/            설정, 계정 등록/확인, 실행, 실DB 통합 검증
database/           읽기 전용 스키마 확인 SQL
```

```text
WPF View → ViewModel → BoardApiClient → HTTPS Controller
                                            ↓
                                      Core Service
                                            ↓
                                     IBoardRepository
                                            ↓
                                EF Core / Oracle Repository
                                            ↓
                                      TB_USER / TB_POST
```

Core는 WPF나 ASP.NET Core UI에 의존하지 않습니다. Controller는 요청 전달·인증 주체 추출·HTTP 응답만 담당합니다. View 코드 비하인드는 PasswordBox 입력 전달, 창 닫기 확인 등 뷰 동작에 한정합니다.

## 4. 개발 환경 준비

- Windows 11, .NET 10 SDK 및 WPF 개발 환경
- Visual Studio 2026의 `.NET 데스크톱 개발`, `ASP.NET 및 웹 개발` 워크로드 또는 VS Code와 .NET SDK
- Oracle `192.168.45.2:1521/XEPDB1`에 접근 가능한 네트워크
- DB 계정 `USERSTK6`의 기존 TB_USER / TB_POST 조회·입력·수정·삭제 권한
- NuGet 복원 시 인터넷 접속

저장소 루트에서 다음을 실행합니다.

```powershell
# 암호는 대화형 입력. 소스 코드나 Git에 기록하지 않습니다.
$dbPassword = Read-Host 'Oracle DB 비밀번호' -AsSecureString
$loginPassword = Read-Host '튜토리얼 로그인 비밀번호' -AsSecureString
./scripts/Configure-Development.ps1 -DatabasePassword $dbPassword -LoginPassword $loginPassword

dotnet dev-certs https --trust
dotnet build TutorialBoard.slnx --nologo -m:1 -nr:false

# 계정이 없으면 생성, 이미 있으면 비밀번호 일치 여부만 확인
./scripts/Seed-User.ps1 -Password $loginPassword
```

이 작업 환경에는 전달받은 값으로 로컬 설정을 작성해 두었습니다. 로그인 아이디 기본값은 `stk6`입니다. 암호는 전달받은 값을 사용하며 README와 공유 소스에는 기록하지 않습니다.

### 로컬 설정과 비밀 관리

설정 스크립트는 다음 두 파일을 생성합니다.

- `src/Board.Api/appsettings.Local.json`: `ConnectionStrings:Oracle`
- `src/Board.Desktop/appsettings.Local.json`: `DemoLogin:Username`, `DemoLogin:Password`

두 파일 모두 `.gitignore` 대상입니다. 개발용 파일에는 평문 비밀이 들어가며 **WPF 기본 입력 설정은 빌드 출력에도 복사됩니다. 출력 폴더나 배포물을 그대로 외부 공유하지 마세요.** 운영 배포에서는 DemoLogin 설정을 제거하고 환경 변수 또는 별도 비밀 저장소를 사용해야 합니다.

API는 `appsettings.json` → `appsettings.Local.json` → 환경 변수 순서로 설정을 적용합니다. WPF 설정 기준 경로는 실행 파일 디렉터리입니다. 환경 변수 예: `ConnectionStrings__Oracle`, `Api__BaseUrl`, `DemoLogin__Username`, `DemoLogin__Password`. DB 접속 문자열은 API에만 설정합니다.

기본 Oracle 연결 형식은 `User Id=USERSTK6;Password=<비밀>;Data Source=192.168.45.2:1521/XEPDB1`입니다. SID가 아니라 서비스명을 사용합니다. 설정 스크립트는 암호의 특수문자를 위해 연결 문자열 따옴표를 처리합니다.

## 5. 실행

먼저 빌드한 후 PowerShell 창 두 개에서 각각 실행합니다. 실행 스크립트는 `--no-build`를 사용하므로 코드를 수정한 뒤에는 다시 빌드해야 합니다.

**첫 번째 창: API**

```powershell
./scripts/Start-Api.ps1
```

- API: `https://localhost:7240`
- 개발용 Swagger UI: `https://localhost:7240/swagger`
- OpenAPI: `https://localhost:7240/swagger/v1/swagger.json`
- API 종료: 실행 터미널에서 Ctrl+C

**두 번째 창: WPF**

```powershell
./scripts/Start-Desktop.ps1
```

Visual Studio에서는 `TutorialBoard.slnx`를 열고 먼저 API를 시작한 뒤 Desktop을 실행합니다. API의 환경 변수를 `ASPNETCORE_ENVIRONMENT=Development`로 설정하면 Swagger UI가 제공됩니다. 연결 설정은 API 프로젝트 폴더를 기준으로 읽습니다.

### 사용 순서

1. 미리 입력된 계정으로 로그인합니다.
2. 왼쪽에서 모든 게시글을 확인합니다. 목록은 작성 시각 내림차순, 같은 시각이면 번호 내림차순입니다.
3. 게시글 행을 선택한 후 **선택 글 열기**로 오른쪽 상세 화면을 엽니다.
4. **새 글**을 누르고 제목·내용을 작성한 뒤 **저장**합니다.
5. 본인 글을 열어 수정 후 **저장**합니다. 다른 사용자의 글은 읽기 전용입니다.
6. 본인 글에서 **삭제**를 누르고 확인합니다.
7. **새로고침**은 목록을 갱신합니다. 편집 중 입력은 유지합니다. 상세 내용을 다시 읽으려면 행을 선택하고 **선택 글 열기**를 누릅니다.
8. **로그아웃**하면 메모리의 토큰과 사용자 정보를 제거하고 로그인 화면으로 돌아갑니다.

## 6. 데이터베이스 매핑

### TB_USER

| 컬럼 | 실제 타입 | 용도 |
|---|---|---|
| USER_ID | NUMBER(19,0), Identity | PK |
| USERNAME | VARCHAR2(50 BYTE), UNIQUE | 로그인 아이디 |
| PASSWORD | VARCHAR2(255 BYTE) | BCrypt 해시 |
| EMAIL | VARCHAR2(100 BYTE), UNIQUE | 필수 이메일, 신규 튜토리얼 계정은 `{아이디}@example.com` |
| ROLE | VARCHAR2(20 BYTE) | 기존 ROLE_USER 값 유지 |
| CREATED_AT / UPDATED_AT | TIMESTAMP(6) | 생성·수정 시각 |

### TB_POST

| 컬럼 | 실제 타입 | 용도 |
|---|---|---|
| POST_ID | NUMBER(19,0), Identity | PK |
| TITLE | VARCHAR2(200 BYTE) | 제목 |
| CONTENT | CLOB | 내용 |
| USER_ID | NUMBER(19,0) | TB_USER FK |
| VIEW_COUNT | NUMBER(10,0), 기본값 0 | 기존 필수 컬럼 호환; 조회수 증가 기능은 범위 외 |
| CREATED_AT / UPDATED_AT | TIMESTAMP(6) | 생성·수정 시각 및 동시성 검사 |

- DB 문자셋은 AL32UTF8, NCHAR 문자셋은 AL16UTF16입니다.
- 제목은 양쪽 공백을 제거한 뒤 UTF-8 200바이트 이하로 검증합니다. 한글 66자+영문 2자는 가능하지만 한글 67자는 201바이트이므로 불가합니다.
- 제목과 내용에 공백만 입력하는 것은 허용하지 않습니다. Oracle 빈 문자열의 NULL 처리를 고려했습니다.
- 내용은 최대 100,000자이며 줄바꿈과 앞뒤 공백은 보존합니다.
- 목록은 `AsNoTracking` DTO Projection으로 CLOB 본문을 읽지 않습니다. 본문은 상세 조회에서만 가져옵니다.
- 신규 글의 시각은 UTC로 기록합니다. TIMESTAMP는 시간대가 없는 타입이므로 기존 레코드의 시간대는 별도로 변환하지 않습니다. 현재 UI에는 저장된 시각을 그대로 표시합니다. 다른 기존 앱과 함께 사용할 경우 시간대 정책을 통일해야 합니다.
- Oracle TIMESTAMP(6)에 맞춰 .NET의 100ns tick을 마이크로초 단위로 절삭하여 저장·응답의 버전을 일치시킵니다.
- EF Core `SaveChangesAsync`의 트랜잭션으로 각 변경을 처리합니다. SQL 파라미터는 Provider가 바인딩하며 사용자 입력으로 SQL을 조합하지 않습니다.
- EF Migration / EnsureCreated / 자동 DDL을 실행하지 않습니다. 빈 스키마에 배포하려면 별도 승인을 거쳐 같은 구조의 테이블을 준비해야 합니다.

읽기 전용 확인 SQL은 `database/inspect-schema.sql`에 있습니다.

## 7. REST API 계약

로그인을 제외한 게시판 API는 `Authorization: Bearer <accessToken>` 헤더가 필요합니다.

| Method | 경로 | 요청 | 성공 |
|---|---|---|---|
| POST | /api/auth/login | username, password | 200, accessToken 등 |
| GET | /api/auth/me | 없음 | 200, id/username |
| GET | /api/posts | 없음 | 200, 전체 요약 배열 |
| GET | /api/posts/{id} | 없음 | 200, 본문 포함 상세 |
| POST | /api/posts | title, content | 201, 상세 및 Location |
| PUT | /api/posts/{id} | title, content, updatedAt | 200, 변경된 상세 |
| DELETE | /api/posts/{id}?updatedAt=... | 조회한 수정 시각 | 204 |

POST 요청 예:

```json
{ "title": "첫 번째 글", "content": "안녕하세요.\n게시판 튜토리얼입니다." }
```

PUT/DELETE의 `updatedAt`은 상세 응답에서 받은 ISO 8601 문자열을 그대로 전달합니다. DELETE에서는 URL 인코딩합니다. 클라이언트에서 임의로 만든 현재 시각을 보내면 409가 발생합니다.

오류는 ProblemDetails 또는 ValidationProblemDetails입니다.

- 400: 필수값, 길이, 형식 오류
- 401: 인증 실패, 토큰 누락·만료
- 403: 다른 작성자의 게시글 수정·삭제
- 404: 없는 게시글
- 409: 수정 시각 불일치 또는 EF 동시성 충돌
- 429: 로그인 요청 제한
- 500: 내부 오류; SQL·접속 비밀 대신 일반 메시지와 traceId 제공

Controller 메타데이터와 공유 DTO가 OpenAPI·WPF 계약의 기준입니다. 계약을 바꾸면 두 소비자와 테스트도 함께 수정해야 합니다.

## 8. 인증 및 운영 시 고려 사항

- 내장 BearerToken은 Data Protection으로 보호된 **opaque token**이며 JWT가 아닙니다. 토큰 유효기간은 1시간입니다.
- 프레임워크의 로그인 응답에는 refreshToken도 포함될 수 있지만, 이 앱은 갱신 API를 제공하지 않고 만료 시 재로그인합니다.
- WPF는 토큰을 메모리에만 보관합니다. 로그아웃은 클라이언트 세션 삭제이며 이미 발급된 토큰의 서버 측 강제 폐기를 구현하지 않았습니다.
- 서버 재시작 후 토큰 유지나 다중 인스턴스 운영에는 Data Protection 키 저장소·공유·보호 설정이 필요합니다.
- 존재하지 않는 사용자도 더미 해시를 검증하며 인증 실패 이유를 동일하게 반환합니다. BCrypt의 72바이트 제한을 고려해 로그인 입력을 제한합니다.
- UI에서 버튼을 숨기거나 비활성화하는 것과 별개로 서버가 인증·작성자 권한을 검사합니다.
- HTTPS 인증서 검증을 끄는 우회 코드는 없습니다. 운영에서는 정식 인증서·비밀 관리·AllowedHosts·키 보관 정책을 구성하세요.
- Swagger는 Development에서만 제공합니다. UI에서 인증 헤더를 자동 입력하는 기능은 추가하지 않았으므로 인증 포함 테스트는 제공 스크립트 또는 HTTP 클라이언트를 사용합니다.
- 로그인 제한은 단일 인스턴스 메모리 기준입니다. 프록시·다중 인스턴스 환경에서는 신뢰할 프록시와 분산 정책을 별도로 설정하세요.
- 기본 요청 로그에 비밀번호·토큰·요청 본문을 기록하지 않습니다.

## 9. 테스트 및 검증 결과

2026-10-10 검증:

| 항목 | 결과 |
|---|---|
| 전체 솔루션 Debug 빌드 | 경고 0, 오류 0 |
| Core 단위 테스트 | 15개 통과 |
| 실제 Oracle 연동 HTTPS API | 18개 검증 통과 |
| Swagger/OpenAPI | HTTP 200, 전체 API 경로 생성 확인 |
| WPF 앱 시작 | 창 제목 `Tutorial Board · 게시판`, 프로세스 응답 정상 확인 |
| 기존 stk6 비밀번호 확인 | 일치, 계정 데이터 변경 없음 |
| 통합 테스트 데이터 정리 | 완료, 기존 게시글 수 유지 |
| WPF 시각·클릭 검증 | Windows Computer Use native pipe 연결 실패로 미완료 |

단위 테스트:

```powershell
dotnet testtests/Board.Tests/Board.Tests.csproj --no-build --no-restore --nologo -m:1 -nr:false
```

필수값, 한글 바이트 제한, 내용 길이, BCrypt 로그인, 작성자 지정, 비작성자 수정·삭제 금지, 오래된 버전 수정·삭제 금지, 정상 수정·삭제, 없는 글, 잘못된 생성 요청을 검증합니다.

API를 실행한 상태에서 실DB 테스트:

```powershell
$loginPassword = Read-Host '로그인 비밀번호' -AsSecureString
./scripts/Test-LiveApi.ps1 -Password $loginPassword
```

이 테스트는 식별 가능한 임시 게시글 한 건을 생성·수정·삭제합니다. 인증·검증·한국어 CLOB 왕복·목록 반영·충돌 처리·404 응답·원래 게시글 수 복원을 확인합니다. 실패 시 `finally`에서 생성한 글만 정리합니다. 기존 게시글에는 쓰기 작업을 하지 않습니다. 다른 사용자가 동시에 글을 생성·삭제하면 게시글 수 비교는 실패할 수 있습니다.

화면 수동 검증 항목:

1. 로그인 화면 기본 아이디와 마스킹된 비밀번호 확인
2. 잘못된 비밀번호 오류, 정상 로그인 후 전체 목록 표시
3. 한글 제목·여러 줄 내용 입력 및 저장, 새로고침 후 상세 재조회
4. 본인 글 수정·삭제 및 삭제 취소
5. 다른 작성자의 글 읽기 전용, 본문 스크롤·복사
6. 두 클라이언트에서 동일 글 편집 시 오래된 요청의 409 안내
7. API 중지 시 연결 오류, 토큰 만료 시 로그인 화면 이동
8. 미저장 상태에서 새 글·다른 글 열기·로그아웃·창 닫기의 확인 동작

## 10. 문제 해결

| 증상 | 확인 사항 |
|---|---|
| Oracle 연결 설정 없음 | Configure-Development.ps1 실행 여부, API 작업 디렉터리 |
| ORA-01017 | DB 비밀번호·사용자·서비스명 확인 |
| ORA-125xx / 연결 시간 초과 | 192.168.45.2:1521 접근, Listener와 XEPDB1 상태 |
| HTTPS 연결 실패 | `dotnet dev-certs https --trust`, localhost 이름, API 실행 여부 |
| 7240 포트 사용 중 | 기존 API 종료 또는 API Urls와 WPF Api:BaseUrl을 함께 변경 |
| 로그인 기본값이 비어 있음 | Desktop 로컬 설정 생성 후 재빌드하여 출력 폴더에 복사 |
| seed 실패: 기존 비밀번호 다름 | 기존 계정 자동 변경 없음. 담당자 확인 후 별도 변경 절차 필요 |
| 저장 시 409 | 목록 새로고침 → 선택 글 열기 → 최신 본문에서 재편집 |
| 한글 제목이 200자보다 짧은데 거절됨 | 컬럼은 200 BYTE. 화면의 UTF-8 바이트 수 확인 |
| NuGet NU1900 / 복원 실패 | NuGet 인터넷 접근·프록시 확인. 취약성 검사를 비활성화하지 말 것 |
| 빌드 프로세스 정체 | 제공 명령처럼 `-m:1 -nr:false` 사용 |

## 11. 확장 지점

현재 범위는 로그인과 기본 게시판 CRUD입니다. 회원가입 UI, 검색, 첨부파일, 댓글, 관리자 강제 수정, 비밀번호 변경, 조회수 증가, 서버 측 로그아웃 토큰 폐기는 포함하지 않습니다. 요청에 따라 목록은 무페이징입니다. 데이터가 커지면 승인된 계약 변경을 통해 서버 페이징·검색을 추가하고, 시간대와 계정 관리 정책을 확정하는 것이 다음 단계입니다.
