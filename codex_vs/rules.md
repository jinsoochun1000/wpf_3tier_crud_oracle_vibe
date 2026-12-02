# Microsoft .NET Development Rules

## 1. TECH STACK — 표준 기술 스택

### 1.1 Development Environment
- Primary IDE: Visual Studio 2026
- Secondary IDE: Visual Studio Code
- Legacy IDE: Visual Studio 2022
- Language: C#
- Target Framework: .NET 10 LTS
- .NET SDK: 10.x
- OS: Windows 11
- Encoding: UTF-8

### 1.2 Frontend — WPF
- Framework: WPF (.NET 10 / net10.0-windows)
- Language: C#
- Markup: XAML
- Architecture Pattern: MVVM
- MVVM Library: CommunityToolkit.Mvvm
- UI Library: WPF-UI
- Future UI Components: DevExpress WPF
- HTTP Communication: HttpClient + IHttpClientFactory
- JSON Serialization: System.Text.Json
- Dependency Injection: Microsoft.Extensions.DependencyInjection
- Application Hosting: Microsoft.Extensions.Hosting
- Configuration: Microsoft.Extensions.Configuration

### 1.3 Backend — ASP.NET Core Web API
- Framework: ASP.NET Core 10
- Language: C#
- API Architecture: RESTful API
- API Implementation: Controller-based Web API
- API Specification: OpenAPI
- API Documentation UI: Swagger UI 또는 Scalar (프로젝트에서 하나 확정)
- ORM: Entity Framework Core 10
- Database Provider: Oracle.EntityFrameworkCore
- ADO.NET Provider: Oracle.ManagedDataAccess.Core (ODP.NET)
- SQL Optimization: Dapper (필요 시)
- Logging: Serilog
- Validation: FluentValidation
- Object Mapping: 수동 매핑 기본, 필요 시 Mapster
- Authentication: 프로젝트 인증 정책에 따름
- Authorization: ASP.NET Core Authorization
- Exception Handling: IExceptionHandler / ProblemDetails

### 1.4 Database
- DBMS: Oracle Database 21c Express Edition (XE)
- Database Architecture: CDB / PDB
- Default PDB Service: XEPDB1 (기본 설치 기준)
- SQL Dialect: Oracle SQL
- Procedural Language: PL/SQL
- Data Access: EF Core 기본, Dapper 선택
- Database Driver: Oracle Managed Data Access (ODP.NET)
- Database Connection: SERVICE_NAME 기반 연결
- Database Schema: 업무용 별도 Schema 사용
- Database Schema Management: 프로젝트 DB 변경 정책 준수
- Database Migration: EF Core Migrations는 승인 후 실행

## 2. ARCHITECTURE RULES — 아키텍처 규칙

- WPF Client → Web API → Oracle 의 3-Tier 구조를 기본으로 한다.
- WPF Client에서 운영 DB에 직접 접근하지 않는다.
- Frontend는 MVVM 패턴을 준수한다.
- Backend는 Controller → Service → Data Access 계층을 기본으로 한다.
- Controller에 비즈니스 로직을 직접 작성하지 않는다.
- 데이터 접근은 Service와 분리한다.
- 비즈니스 계층이 WPF 또는 ASP.NET Core UI 요소에 의존하지 않도록 한다.
- 기존 프로젝트 아키텍처가 있는 경우 기존 표준을 우선한다.

## 3. CODING RULES — 코딩 규칙

- C# 공식 명명 규칙을 기본으로 한다.
- Class, Method, Property는 PascalCase를 사용한다.
- 지역변수 및 Parameter는 camelCase를 사용한다.
- Private Field는 _camelCase를 사용한다.
- Nullable Reference Types를 활성화한다.
- 비동기 I/O는 async/await를 사용한다.
- 비동기 메서드는 Async 접미사를 사용한다.
- 필요한 비동기 작업에는 CancellationToken을 전달한다.
- 중복 코드 작성을 지양한다.
- 메서드는 가능한 한 단일 책임 원칙을 따른다.
- 기존 프로젝트의 코드 스타일과 .editorconfig를 우선 준수한다.

## 4. WPF RULES — 프론트엔드 규칙

- View는 XAML로 작성한다.
- ViewModel은 CommunityToolkit.Mvvm을 사용한다.
- 가능한 경우 ObservableProperty 및 RelayCommand를 사용한다.
- UI Code-Behind에 비즈니스 로직을 구현하지 않는다.
- UI Thread에서 동기 네트워크 및 DB I/O를 수행하지 않는다.
- API 통신은 별도의 Service에서 수행한다.
- ViewModel에서 HttpClient를 직접 생성하지 않는다.
- UI 스타일은 프로젝트 표준 리소스와 테마를 재사용한다.
- DevExpress 도입 전 기존 UI 라이브러리와의 호환성을 확인한다.

## 5. WEB API RULES — 백엔드 규칙

- RESTful API 설계 원칙을 준수한다.
- Controller-based API를 기본으로 사용한다.
- API 경로는 기존 프로젝트의 라우팅 규칙을 따른다.
- 요청 및 응답에는 DTO를 사용한다.
- 입력값은 서버에서 검증한다.
- HTTP Status Code를 의미에 맞게 사용한다.
- 예외 처리는 중앙집중식 Exception Handler를 사용한다.
- 오류 응답은 ProblemDetails 형식을 기본으로 한다.
- API 계약 변경 시 OpenAPI 명세와 관련 테스트를 함께 갱신한다.
- 인증 및 권한 검사는 서버에서 시행한다.

### 6. DATABASE RULES — Oracle DB 규칙

- EF Core를 기본 ORM으로 사용한다.
- Oracle 공식 EF Core Provider인 Oracle.EntityFrameworkCore를 사용한다.
- Oracle 21c와 호환되는 SQL 및 데이터 타입을 사용한다.
- Oracle SQL Compatibility는 대상 DB 버전에 맞게 설정한다.
- 복잡한 SQL 또는 성능상 필요한 구간은 Dapper 사용을 검토한다.
- Oracle 직접 연결은 Oracle.ManagedDataAccess.Core를 사용한다.
- SQL은 Oracle SQL 문법을 준수한다.
- Stored Procedure, Function, Package 등은 PL/SQL을 사용한다.
- SQL Server 전용 구문(TOP, ISNULL, GETDATE 등)을 사용하지 않는다.
- SQL 파라미터는 바인드 변수를 사용한다.
- 동적 SQL에 사용자 입력을 문자열 연결 방식으로 삽입하지 않는다.
- Dapper 및 ODP.NET 사용 시 Oracle 파라미터 바인딩 규칙을 준수한다.
- 읽기 전용 EF Core 조회는 필요 시 AsNoTracking을 사용한다.
- 대량 데이터 조회는 서버 측 페이징과 필터링을 적용한다.
- Oracle NUMBER의 Precision 및 Scale을 명확히 정의한다.
- Oracle DATE와 TIMESTAMP의 차이를 고려하여 매핑한다.
- 문자열은 VARCHAR2 및 NVARCHAR2의 특성을 고려하여 정의한다.
- LOB 데이터는 CLOB 또는 BLOB을 사용하고 대량 로딩을 최소화한다.
- NULL 및 빈 문자열 처리 시 Oracle의 특성을 고려한다.
- 트랜잭션 경계를 명확히 정의하고 Commit / Rollback을 관리한다.
- EF Core와 Dapper를 동일 트랜잭션에서 사용할 경우 연결과 트랜잭션을 공유한다.
- Oracle Schema 및 DB Object 명명 규칙을 준수한다.
- DB 스키마 및 Stored Procedure는 승인 없이 변경하지 않는다.
- 운영 데이터 삭제 및 일괄 수정은 사전 승인을 받는다.
- DB Connection String에 비밀번호를 하드코딩하지 않는다.
- 운영 DB 계정에는 최소 권한 원칙을 적용한다.
- 운영 SQL 실행 전 영향 범위와 성능을 검토한다.다.
- DB Connection String에 비밀번호를 하드코딩하지 않는다.

## 7. SECURITY RULES — 보안 규칙

- API 통신에는 HTTPS를 사용한다.
- 인증 토큰과 Secret을 로그에 출력하지 않는다.
- 비밀번호와 인증 정보는 소스 코드에 저장하지 않는다.
- 개발, 테스트, 운영 환경의 설정을 분리한다.
- 개발 인증서를 운영 인증서로 사용하지 않는다.
- 운영 환경에서 Swagger 등 API 문서에 대한 접근을 제한한다.
- 모든 권한 검증은 서버 측에서 수행한다.

## 8. TEST & QUALITY RULES — 품질 규칙

- 변경된 소스는 빌드 오류가 없어야 한다.
- 신규 비즈니스 로직에는 가능한 범위에서 단위 테스트를 작성한다.
- API 계약 변경 시 호출 클라이언트에 미치는 영향을 검토한다.
- 불필요한 NuGet 패키지를 추가하지 않는다.
- NuGet 패키지 버전은 프로젝트 기준에 맞게 관리한다.
- 기존 테스트를 임의로 삭제하거나 비활성화하지 않는다.
- 빌드 및 테스트를 실행하지 못했다면 그 사실을 명확히 보고한다.

## 9. AI CODING RULES — AI 코딩 작업 규칙

- 코드 생성 전 기존 프로젝트 구조와 기술 스택을 분석한다.
- 기존 구현 패턴과 공통 모듈을 우선 재사용한다.
- 요청 범위를 벗어난 대규모 리팩터링을 수행하지 않는다.
- 새로운 프레임워크 또는 라이브러리 도입 전 승인받는다.
- Target Framework와 주요 패키지 버전을 임의로 변경하지 않는다.
- 기존 공개 API 및 DB 스키마에 영향을 주는 변경은 사전 승인받는다.
- 운영 설정, 인증 정보, DB 데이터를 임의로 변경하지 않는다.
- 기존 기능의 동작을 유지하는 것을 우선한다.
- 변경 후 빌드 및 관련 테스트를 확인한다.
- 작업 결과에는 수정 파일, 변경 내용, 테스트 결과, 미해결 사항을 요약한다.

## 10. VERSION POLICY — 버전 관리 정책

- 신규 프로젝트 기준: .NET 10 LTS
- 기존 .NET 8 프로젝트는 호환성 및 전환 계획을 고려한다.
- .NET 9를 신규 프로젝트 기본 버전으로 선정하지 않는다.
- .NET 버전 업그레이드는 별도 작업으로 관리한다.
- WPF 및 ASP.NET Core 프로젝트의 Target Framework는 명시적으로 관리한다.
- EF Core의 주요 버전은 대상 .NET 버전과 호환되도록 선정한다.
- 사용 중인 NuGet 패키지의 지원 상태를 확인한다.
