# ERP

1인 개발 ERP 프로젝트. 구매·영업·생산·품질 4개 모듈로 구성한다.

- 전체 설계: [docs/design.md](docs/design.md)
- Claude Code 작업 지침 및 현재 진행 상황: [CLAUDE.md](CLAUDE.md)

## 로컬 실행 (dotnet SDK, Docker 설치된 환경 기준)

```
docker compose up -d
dotnet build
dotnet run --project src/ERP.Web
```
