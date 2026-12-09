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

## 현재 상태 (2026-12 기준)

- Phase 0~5 구현 완료: 기준정보, 로그인/RBAC, 구매, 수입검사, 생산(BOM~작업지시~실적), 영업(견적~수주~출고~매출),
  경영분석 대시보드, 설비 OEE. Phase 6은 로우코드 엔진 대신 사용자/역할 관리 화면으로 축소했다.
- `dotnet build` 통과(경고 0, 오류 0). 화면 목록과 실행 방법은 README.md 참고.

## 다음에 할 일

1. 자동화 테스트 추가 (OeeCalculator 등 계산 로직부터).
2. 설비 데이터 자동 수집(가상 설비 > 생산실적/가동이력).
3. 세금계산서 연동 등 Phase 5 잔여 항목.

## 작업 방식

- 한 번에 여러 모듈을 만들지 말고, 한 Phase씩 끝낼 것.
- 각 Phase 끝에는 실제로 빌드/실행되는 상태로 만들고 다음 단계로 넘어갈 것.
- 마스터데이터/RBAC 관련 스키마를 바꿀 때는 `docs/design.md`의 해당 표도 함께 갱신할 것.
