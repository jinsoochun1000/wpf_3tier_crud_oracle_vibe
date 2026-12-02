# WPF + ASP.NET Core 10 Web API + Oracle 21c 게시판 튜토리얼 (개발자 가이드)

본 프로젝트는 **WPF 데스크톱 클라이언트**, **ASP.NET Core 10 Web API 백엔드**, 그리고 **Oracle Database 21c Express Edition(XE)**을 연동한 3-Tier 아키텍처 게시판 애플리케이션입니다.

---

## 1. 아키텍처 및 기술 스택 개요

```mermaid
flowchart LR
    subgraph Client ["Frontend (WPF)"]
        WPF["WPF Client (.NET 10)\nWPF-UI + MVVM Toolkit"]
    end

    subgraph Server ["Backend (Web API)"]
        API["ASP.NET Core 10 Web API\nController / Service / Repository"]
    end

    subgraph Database ["Database (Oracle)"]
        DB[("Oracle 21c XE (XEPDB1)\nTB_USER / TB_POST")]
    end

    WPF -- "HTTP / REST (JSON UTF-8)" --> API
    API -- "ODP.NET / EF Core 10" --> DB
```

### 1.1 기술 스택 명세 (`rules.md` 표준 준수)
| 영역 | 항목 | 기술 스택 및 버전 |
| :--- | :--- | :--- |
| **공통** | Framework / Language | **.NET 10 LTS**, C# 14, UTF-8 인코딩 |
| **프론트엔드 (WPF)** | UI Framework | WPF (`net10.0-windows`), XAML |
| | UI Library | **WPF-UI 4.3.0** (FluentWindow, Mica 백드롭, 모던 다크 테마) |
| | MVVM Framework | **CommunityToolkit.Mvvm 8.4.2** (`[ObservableProperty]`, `[RelayCommand]`) |
| | HTTP / DI | `IHttpClientFactory`, `Microsoft.Extensions.Hosting`, `System.Text.Json` |
| **백엔드 (API)** | Framework | **ASP.NET Core 10 Web API** (Controller 기반) |
| | ORM / DB Driver | **Oracle.EntityFrameworkCore 10.23.26301**, `Oracle.ManagedDataAccess.Core` |
| | 로깅 / 유효성 검사 | **Serilog.AspNetCore 10.0.0**, **FluentValidation 11.3.1** |
| | 암호화 / 인증 | **BCrypt.Net-Next 4.2.0** |
| | API 문서화 | **Scalar.AspNetCore 2.17.14** (`/scalar/v1`), OpenAPI |
| **데이터베이스** | DBMS | **Oracle Database 21c Express Edition (XE)** |
| | 접속 정보 | Host: `192.168.45.2`, Port: `1521`, Service: `XEPDB1`, User: `USERSTK6` |

---

## 2. 데이터베이스 스키마 및 초기 계정

### 2.1 테이블 명세
1. **`TB_USER`** (사용자 테이블)
   - `USER_ID` : `NUMBER` (PK, GENERATED ALWAYS AS IDENTITY)
   - `USERNAME` : `VARCHAR2(50)` (NOT NULL)
   - `PASSWORD` : `VARCHAR2(255)` (NOT NULL, BCrypt Hashed)
   - `EMAIL` : `VARCHAR2(100)` (NOT NULL)
   - `ROLE` : `VARCHAR2(20)` (NOT NULL, 예: `ROLE_USER`, `ROLE_ADMIN`)
   - `CREATED_AT` : `TIMESTAMP(6)` (NOT NULL)
   - `UPDATED_AT` : `TIMESTAMP(6)` (NOT NULL)

2. **`TB_POST`** (게시글 테이블)
   - `POST_ID` : `NUMBER` (PK, GENERATED ALWAYS AS IDENTITY)
   - `TITLE` : `VARCHAR2(200)` (NOT NULL)
   - `CONTENT` : `CLOB` (NOT NULL, 대용량 본문)
   - `USER_ID` : `NUMBER` (NOT NULL, FK -> `TB_USER.USER_ID`)
   - `VIEW_COUNT` : `NUMBER` (NOT NULL, 기본값 0)
   - `CREATED_AT` : `TIMESTAMP(6)` (NOT NULL)
   - `UPDATED_AT` : `TIMESTAMP(6)` (NOT NULL)

### 2.2 기본 로그인 계정 (자동 시딩 완료)
- **아이디**: `stk6`
- **비밀번호**: 소스에 기록하지 않음 (`Seed:Password` 설정으로 주입, 5.3절 참고)
- **권한**: `ROLE_USER`
- **이메일**: `stk6@example.com`
> 백엔드 API 실행 시 `Seed:Username` / `Seed:Password` 설정이 있으면 `DbInitializer`가 `TB_USER`에 해당 계정이 없을 경우 BCrypt 해시로 자동 등록합니다. 설정이 없으면 시딩을 건너뜁니다.

---

## 3. 솔루션 및 프로젝트 구조

```
antigravity_ide/
├── BoardApp.slnx                     # .NET 10 솔루션 파일
├── rules.md                          # .NET 표준 개발 가이드라인
├── prompt.md                         # 사용자 요구사항 명세
├── README.md                         # 개발자 가이드 (본 문서)
├── src/
│   ├── BoardApp.Shared/              # 공통 DTO 및 모델 라이브러리 (net10.0)
│   │   ├── Common/ApiResponse.cs     # 표준 응답 래퍼 (Success, Message, Data, Errors)
│   │   └── Dtos/
│   │       ├── AuthDtos.cs           # LoginRequestDto, LoginResponseDto, UserDto
│   │       └── PostDtos.cs           # PostDto, CreatePostDto, UpdatePostDto
│   │
│   ├── BoardApp.Api/                 # ASP.NET Core 10 Web API 백엔드 (net10.0)
│   │   ├── Controllers/
│   │   │   ├── AuthController.cs     # POST /api/auth/login
│   │   │   └── PostsController.cs    # GET, POST, PUT, DELETE /api/posts
│   │   ├── Services/
│   │   │   ├── IAuthService.cs / AuthService.cs
│   │   │   └── IPostService.cs / PostService.cs
│   │   ├── Data/
│   │   │   ├── BoardDbContext.cs     # Oracle EF Core Context
│   │   │   ├── DbInitializer.cs      # 기본 계정 자동 시딩 (Seed 설정 기반)
│   │   │   ├── Entities/User.cs, Post.cs
│   │   │   └── Repositories/         # UserRepository, PostRepository
│   │   ├── Validators/               # FluentValidation 유효성 검사기
│   │   ├── appsettings.json          # Serilog 등 공통 설정 (민감정보 없음)
│   │   └── Program.cs
│   │
│   └── BoardApp.Wpf/                 # WPF 클라이언트 앱 (net10.0-windows)
│       ├── App.xaml / App.xaml.cs    # Microsoft.Extensions.Hosting & DI 구성
│       ├── Services/
│       │   ├── ApiClientService.cs   # IHttpClientFactory 기반 REST 통신
│       │   ├── AuthContext.cs        # 현재 로그인 세션 상태 관리
│       │   └── WindowService.cs      # 윈도우 전환 및 모달 다이얼로그 서비스
│       ├── ViewModels/
│       │   ├── LoginViewModel.cs     # 로그인 뷰모델 (아이디 기본값: stk6)
│       │   ├── MainViewModel.cs      # 메인 게시판 뷰모델 (목록, 검색, 삭제, 로그아웃)
│       │   ├── PostCreateViewModel.cs# 게시글 등록 뷰모델
│       │   ├── PostDetailViewModel.cs# 게시글 상세 조회 뷰모델 (조회수 증가)
│       │   └── PostEditViewModel.cs  # 게시글 수정 뷰모델
│       ├── Views/
│       │   ├── LoginWindow.xaml      # 로그인 윈도우 (최초 실행)
│       │   ├── MainWindow.xaml       # 메인 게시판 윈도우
│       │   ├── PostCreateWindow.xaml # 게시글 등록 모달
│       │   ├── PostDetailWindow.xaml # 게시글 상세 모달
│       │   └── PostEditWindow.xaml   # 게시글 수정 모달
│       └── BoardApp.Wpf.csproj
│
└── tests/
    └── BoardApp.Tests/               # xUnit 단위 테스트 (net10.0)
        ├── AuthServiceTests.cs       # 로그인 및 암호 검증 테스트
        ├── PostServiceTests.cs       # 게시판 비즈니스 로직 CRUD 테스트
        ├── ValidatorTests.cs         # FluentValidation 규칙 검증 테스트
        └── SerializationTests.cs     # UTF-8 한글 직렬화 테스트
```

---

## 4. 백엔드 REST API 규격

서버 기본 URL: `http://localhost:5171`  
인터랙티브 API 문서: `http://localhost:5171/scalar/v1`

### 4.1 엔드포인트 요약
| 메서드 | 경로 | 설명 | 요청 본문 | 응답 |
| :--- | :--- | :--- | :--- | :--- |
| `POST` | `/api/auth/login` | 로그인 인증 | `{ "username": "stk6", "password": "<비밀번호>" }` | `ApiResponse<LoginResponseDto>` |
| `GET` | `/api/posts` | 전체 게시글 목록 (페이징 미사용) | 없음 | `ApiResponse<List<PostDto>>` |
| `GET` | `/api/posts/{id}` | 특정 게시글 상세 (조회수 +1) | 없음 | `ApiResponse<PostDto>` |
| `POST` | `/api/posts` | 게시글 신규 등록 | `{ "title": "...", "content": "...", "userId": 21 }` | `ApiResponse<PostDto>` |
| `PUT` | `/api/posts/{id}` | 게시글 수정 (제목, 내용) | `{ "title": "...", "content": "..." }` | `ApiResponse<PostDto>` |
| `DELETE` | `/api/posts/{id}` | 게시글 삭제 | 없음 | `ApiResponse` |

### 4.2 cURL 테스트 예시
```bash
# 1. 로그인 테스트
curl -X POST http://localhost:5171/api/auth/login \
  -H "Content-Type: application/json" \
  -d "{\"username\":\"stk6\",\"password\":\"<비밀번호>\"}"

# 2. 전체 목록 조회
curl -X GET http://localhost:5171/api/posts

# 3. 새 게시글 등록 (UTF-8)
curl -X POST http://localhost:5171/api/posts \
  -H "Content-Type: application/json; charset=utf-8" \
  -d "{\"title\":\"테스트 게시글\",\"content\":\"본문 내용입니다.\",\"userId\":21}"
```

---

## 5. 실행 및 빌드 방법

### 5.1 사전 준비 사항
- .NET 10 SDK 설치 (`10.0.401` 이상)
- Oracle Database 21c 인스턴스 접근 가능 여부 (`192.168.45.2:1521/XEPDB1`)

### 5.2 전체 솔루션 빌드 및 테스트
```powershell
# 솔루션 빌드
dotnet build BoardApp.slnx

# 전체 단위 테스트 실행 (19개 테스트 통과)
dotnet test BoardApp.slnx
```

### 5.3 백엔드 Web API 실행

**① 민감정보 설정 (최초 1회)**

DB 연결 문자열과 시딩 비밀번호는 소스에 포함되지 않습니다. 예제 파일을 복사한 뒤 실제 값을 입력하세요. `appsettings.Local.json`은 `.gitignore`에 등록되어 있어 커밋되지 않습니다.

```powershell
Copy-Item src/BoardApp.Api/appsettings.Local.example.json src/BoardApp.Api/appsettings.Local.json
# 이후 appsettings.Local.json 을 열어 <DB_PASSWORD>, <LOGIN_PASSWORD> 값을 채움
```

또는 환경변수로 지정할 수 있습니다 (환경변수가 `appsettings.Local.json`보다 우선).

```powershell
$env:ConnectionStrings__OracleConnection = 'Data Source=<HOST>:1521/XEPDB1;User Id=<DB_USER>;Password=<DB_PASSWORD>;'
$env:Seed__Password = '<LOGIN_PASSWORD>'
```

설정 적용 순서: `appsettings.json` → `appsettings.{Environment}.json` → `appsettings.Local.json` → 환경변수 → 명령줄 인수

**② 실행**

```powershell
dotnet run --project src/BoardApp.Api/BoardApp.Api.csproj --urls "http://localhost:5171"
```
> 실행 시 `http://localhost:5171`에서 수신 대기하며, `Seed` 설정이 있으면 `TB_USER`에 기본 계정이 자동 시딩됩니다.

### 5.4 프론트엔드 WPF 클라이언트 실행
새 터미널 또는 Visual Studio에서:
```powershell
dotnet run --project src/BoardApp.Wpf/BoardApp.Wpf.csproj
```

---

## 6. 기능 흐름 및 사용자 경험 (UX)

1. **로그인 창 우선 기동 (`LoginWindow`)**
   - 앱 기동 시 로그인 창이 먼저 화면 중앙에 띄워집니다.
   - 아이디(`stk6`)와 API URL(`http://localhost:5171`)이 기본값으로 입력되어 있으며, 비밀번호는 직접 입력합니다.
   - 인증 성공 시 로그인 창이 닫히며 메인 게시판 화면으로 부드럽게 전환됩니다.

2. **메인 게시판 목록 (`MainWindow`)**
   - 로그인 직후 Oracle DB의 모든 게시글 목록이 DataGrid에 표시됩니다. (페이징 미사용)
   - 최신 게시글 순으로 정렬되며 번호, 제목, 작성자, 조회수, 작성일시, 수정일시가 표시됩니다.
   - 상단 실시간 검색창으로 제목/작성자/내용 필터링이 가능합니다.
   - 게시글 행 더블클릭 또는 [보기] 버튼으로 상세 화면이 열립니다.

3. **게시글 등록 (`PostCreateWindow`)**
   - 상단 [새 글 작성] 버튼 클릭 시 모달 창이 표시됩니다.
   - 제목, 내용을 입력하고 [등록하기] 클릭 시 Oracle DB에 저장되며 목록이 자동 새로고침됩니다.

4. **게시글 상세 조회 (`PostDetailWindow`)**
   - 게시글을 열람하면 `VIEW_COUNT`가 자동으로 1 증가합니다.
   - 본인이 작성한 글이거나 관리자일 경우 [수정], [삭제] 버튼이 활성화됩니다.

5. **게시글 수정 (`PostEditWindow`)**
   - 기존 제목과 내용이 불러와진 상태에서 수정 후 [수정 완료]를 누르면 즉시 반영됩니다.

6. **게시글 삭제 (`MainWindow` / `PostDetailWindow`)**
   - [삭제] 버튼 클릭 시 실수 방지를 위한 확인 대화상자가 표시되며, 동의 시 안전하게 DB에서 삭제됩니다.

---

## 7. 주요 설계 특징 및 규칙 준수 사항

- **3-Tier 격리 준수**: WPF 클라이언트는 DB 연결 문자열이나 ODP.NET 드라이버를 직접 갖지 않으며, 오직 Web API의 RESTful 엔드포인트를 통해서만 통신합니다.
- **MVVM 패턴 엄수**: View 코드 비하인드에 비즈니스 로직을 배제하고, `CommunityToolkit.Mvvm`의 `ObservableProperty`와 `RelayCommand`로 완전 분리하였습니다.
- **계층 분리**: API 백엔드는 `Controller` → `Service` → `Repository` → `DbContext` 구조를 철저히 지킵니다.
- **한글 UTF-8 완전 보장**: `System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping` 적용 및 Oracle NLS UTF-8 호환 통신으로 한글 깨짐이 발생하지 않습니다.
- **보안**: 비밀번호는 `BCrypt` 알고리즘으로 단방향 솔트 해싱 처리되어 데이터베이스에 안전하게 보관됩니다.
