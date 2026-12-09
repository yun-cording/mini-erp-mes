# ERP (구매 · 품질 · 생산 · 영업)

다품종 소량생산 중소 제조업을 대상으로 한 1인 개발 ERP다.
구매부터 매출까지 하나의 거래가 끝까지 흐르는 것을 먼저 완성하고, 그 위에 현황·분석 화면을 얹었다.

## 업무 흐름

```
구매요청 > 발주 > 입고 > 수입검사
BOM > 작업지시 > 생산실적 > 공정검사
견적 > 수주 > 출고 > 출하검사 > 매출
```

## 화면

| 모듈 | 화면 |
| --- | --- |
| 기준정보 | 품목 마스터, 품목 현황, 재고 현황 |
| 구매 | 구매요청, 발주, 입고, 구매 현황 |
| 품질 | 수입검사, 공정검사, 출하검사, 품질 현황 |
| 생산 | BOM, BOM 현황(트리), 작업지시, 생산 현황, 설비 OEE |
| 영업 | 견적, 수주, 출고, 매출, 영업 현황 |
| 시스템 | 사용자 관리, 역할 관리, 테마 설정, 경영분석 대시보드 |

## 기술 스택

| 항목 | 선택 |
| --- | --- |
| 백엔드 | C# / .NET 8, EF Core |
| 화면 | Blazor Server, Pico.css |
| DB | PostgreSQL 16 (Docker Compose) |
| 인증 · 권한 | ASP.NET Core Identity, 역할 × 메뉴 권한 매트릭스 |

상용 라이선스가 필요한 구성 요소는 쓰지 않았다.

## 구조

모듈러 모놀리식이다. 모듈마다 엔터티, DbContext, 마이그레이션을 따로 두고 `ERP.Web`이 호스트한다.

```
src/
  ERP.Core/                # 기준정보, RBAC 엔터티, 공통 서비스
  ERP.Modules.Purchase/    # 구매
  ERP.Modules.Quality/     # 품질
  ERP.Modules.Production/  # 생산, 설비 OEE
  ERP.Modules.Sales/       # 영업
  ERP.Web/                 # Blazor Server 호스트, 화면, 시드 데이터
docs/design.md             # 전체 설계 문서
```

## 설계에서 신경 쓴 점

- **화면 권한**: 메뉴는 역할별 권한 매트릭스로 걸러서 보여 주고, 주소를 직접 입력해 들어오는 경우도 서버에서 다시 검사한다.
- **모듈 간 연동**: 입고가 수입검사로, 작업지시가 공정검사로, 출고가 출하검사로 이어진다.
- **설비 OEE**: 설비 가동 이력을 등록하면 가동률 × 성능 × 양품률로 계산한다 (`OeeCalculator`).
- **개발 순서**: 네 모듈을 동시에 넓히지 않고 Phase 0(기준정보 · 권한)부터 순서대로 세로 슬라이스를 완성했다. 로드맵은 [docs/design.md](docs/design.md)에 있다.

## 실행

.NET 8 SDK와 Docker가 필요하다.

```
docker compose up -d
dotnet run --project src/ERP.Web --urls http://localhost:5080
```

처음 실행하면 마이그레이션과 데모 데이터가 자동으로 들어간다.
데모 계정은 `admin`, `purchase`, `quality`, `production`, `sales`이고, 계정마다 보이는 메뉴가 다르다.
비밀번호는 `src/ERP.Web/Data/RbacSeeder.cs`의 `DevPassword`다. DB 비밀번호와 함께 로컬 개발용 값이므로 운영 환경에는 그대로 쓰면 안 된다.

## 개발 방식

설계 문서를 먼저 쓰고, Claude Code로 Phase 단위로 구현했다. 각 Phase는 빌드되고 실행되는 상태에서 다음으로 넘어갔다.

## 아직 없는 것

- 자동화 테스트
- 설비 데이터 자동 수집 (현재 가동 이력은 화면에서 직접 등록)
- 세금계산서 연동
- 배포 환경
