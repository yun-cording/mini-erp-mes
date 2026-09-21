# ERP 프로젝트 - Claude Code 작업 지침

이 파일은 Claude Code가 이 저장소에서 작업을 시작할 때 자동으로 읽는 컨텍스트 파일이다.

## 프로젝트 개요

1인 개발로 만드는 ERP. 영림원 K-System과 더존 ERP(ERP10+MES10)의 강점을 벤치마킹해
구매·영업·생산·품질 4개 모듈로 구성한다. 전체 설계는 `docs/design.md`를 반드시 먼저 읽을 것.

## 기술 스택 (비용 최소화가 최우선 기준)

- 백엔드: C#/.NET 8 + EF Core
- DB: PostgreSQL (docker-compose.yml로 로컬 구동, Host=localhost;Port=5432;Database=erp;Username=erp;Password=erp_dev_password)
- 프론트: Blazor Server
- 인증/화면권한: ASP.NET Core Identity + Policy 기반 RBAC
- 실시간: SignalR (필요해지면 추가)
- 배포: Docker + Docker Compose, 리눅스 서버

상용 라이선스가 필요한 선택지(MSSQL, 윈도우 서버 등)는 쓰지 않는다.

## 저장소 구조

```
ERP.sln
docker-compose.yml       # PostgreSQL
docs/design.md           # 전체 설계 문서 (원본)
src/
  ERP.Core/               # 공통 마스터데이터 + RBAC 엔터티, ErpDbContext
  ERP.Modules.Purchase/   # 구매 모듈 (Phase 1)
  ERP.Modules.Sales/      # 영업 모듈 (Phase 4)
  ERP.Modules.Production/ # 생산 모듈 (Phase 3)
  ERP.Modules.Quality/    # 품질 모듈 (Phase 2)
  ERP.Web/                # Blazor Server 호스트, Program.cs
```

## 지금까지 된 것 (Phase 0 진행 중)

- 솔루션/프로젝트 뼈대 생성 완료 (ERP.Core, 4개 모듈, ERP.Web)
- ERP.Core에 마스터데이터 엔터티 초안 작성 완료: Party, Item, BomLine, Warehouse/Location,
  Process/WorkCenter/Equipment, InspectionStandard
- ERP.Core에 RBAC 엔터티 초안 작성 완료: Menu, PermissionType, Role, RoleMenuPermission,
  UserRole, ApplicationUser(IdentityUser 확장)
- ErpDbContext 작성 완료 (IdentityDbContext 상속, 위 엔터티들의 DbSet 포함)
- ERP.Web에 Program.cs 작성 완료 (EF Core + Npgsql + ASP.NET Core Identity 등록)

**주의**: 이 파일들은 dotnet SDK가 없는 환경에서 직접 작성되어 아직 한 번도 빌드해보지 못했다.
Claude Code에서 가장 먼저 할 일은 `dotnet build`를 돌려서 나오는 에러를 고치는 것이다.

## 다음에 할 일 (순서대로)

1. `dotnet build`로 전체 솔루션이 빌드되는지 확인하고 에러 수정.
2. `docker compose up -d`로 PostgreSQL 띄우기.
3. EF Core 마이그레이션 생성 및 적용 (`dotnet ef migrations add InitialCreate`, `dotnet ef database update`),
   ERP.Web 프로젝트를 시작 프로젝트로 지정.
4. 로그인 화면(Identity 기본 스캐폴딩 또는 커스텀)과 메뉴 트리를 붙여서, 역할에 따라
   메뉴가 다르게 보이는 것까지 확인. 이게 Phase 0의 완료 기준.
5. Phase 0이 끝나면 `docs/design.md`의 구매 모듈 설계대로 Phase 1(구매요청~입고) 구현.

## 작업 방식

- 한 번에 여러 모듈을 만들지 말고, 로드맵 순서(Phase 0 -> 1 -> 2 -> 3 -> 4)를 지킬 것.
- 각 Phase 끝에는 실제로 빌드/실행되는 상태로 만들고 다음 단계로 넘어갈 것.
- 마스터데이터/RBAC 관련 스키마를 바꿀 때는 `docs/design.md`의 해당 표도 함께 갱신할 것.
