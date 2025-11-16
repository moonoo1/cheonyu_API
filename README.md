# CHEONYU.COM API

천유닷컴 API 서비스를 위한 C# WebAPI 프로젝트입니다.

## 기술 스택

- .NET 8.0
- ASP.NET Core Web API
- Swagger/OpenAPI

## 프로젝트 구조

```
CheonyuAPI/
├── Controllers/          # API 컨트롤러
│   ├── CommonController.cs
│   ├── ProductController.cs
│   ├── OrderController.cs
│   ├── BranchController.cs
│   ├── BranchOrderController.cs
│   └── MyPageController.cs
├── Models/              # 데이터 모델
│   ├── Common/         # 공통 모델
│   ├── Product/        # 상품 모델
│   ├── Order/          # 주문 모델
│   ├── Branch/         # 가맹점 모델
│   └── MyPage/         # 마이페이지 모델
├── Middleware/          # 미들웨어
│   └── ApiKeyAuthenticationMiddleware.cs
└── Program.cs          # 애플리케이션 진입점
```

## 주요 기능

### 1. 공통 API
- 서버 상태 확인 (`GET /api/status`)
- 카테고리 목록 조회 (`GET /api/category`)
- 공지사항 조회 (`GET /api/notice`)
- 브랜드 목록 조회 (`GET /api/brand`)

### 2. 상품 및 재고관리
- 상품 조회 (`GET /api/product`)
- 재고 조회 - 상품별 (`GET /api/pstocks`)
- 재고 조회 - 시간별 (`GET /api/pstocks_time`)
- 판매종료 상품 (`GET /api/pstate_end`)

### 3. 주문관리
- 주문 접수 (`POST /api/order_create`)

### 4. 가맹점 관리
- 가맹점 조회 (`POST /api/branch_list`)
- 가맹점 등록 (`POST /api/branch_create`)
- 가맹점 정보 수정 (`POST /api/branch_update`)

### 5. 가맹점 주문관리
- 가맹점 주문 접수 (`POST /api/order_branch_create`)
- 가맹점 주문 목록 조회 (`POST /api/order_branch_list`)
- 가맹점 주문 상세 조회 (`POST /api/order_branch_detail`)
- 가맹점 주문 취소 내역 (`POST /api/order_branch_list_cancel`)
- 가맹점 주문 취소 (`POST /api/order_branch_cancel`)

### 6. 마이페이지
- API 호출 이력 조회 (`GET /api/mypage_apilogs`)
- API 호출 이력 상세 (`GET /api/mypage_apilogs_detail`)

## API 인증

모든 API 요청은 `X-API-KEY` 헤더를 통한 인증이 필요합니다.

```http
X-API-KEY: your-api-key-here
```

## 실행 방법

### 개발 환경

```bash
# .NET SDK 설치 확인
dotnet --version

# 프로젝트 복원
dotnet restore

# 실행
dotnet run
```

### 빌드

```bash
dotnet build
```

### Swagger UI 접근

애플리케이션 실행 후 다음 URL로 접근:
```
https://localhost:5001/swagger
```

## 설정

### appsettings.json

API Key 설정:
```json
{
  "ApiKeys": [
    "test-api-key-12345",
    "demo-api-key-67890"
  ]
}
```

## 응답 형식

모든 API는 다음과 같은 공통 응답 형식을 사용합니다:

```json
{
  "code": 200,
  "message": "Success",
  "data": { ... },
  "pagination": {
    "totalRecords": 100,
    "currentPage": 1,
    "totalPages": 10
  }
}
```

## 에러 코드

- `200`: 성공
- `400`: 잘못된 요청
- `401`: 인증 실패
- `404`: 리소스를 찾을 수 없음
- `409`: 충돌 (예: 중복된 데이터)
- `500`: 서버 오류
- `503`: 서비스 사용 불가

## 라이선스

Copyright © CHEONYU.COM
