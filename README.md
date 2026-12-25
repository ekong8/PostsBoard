# PostsBoard 게시판

글, 댓글, 좋아요 기능이 있는 회원제 게시판입니다.
화면을 만드는 컨트롤러와 데이터를 처리하는 REST API를 나누고, 댓글은 페이지를 새로고침하지 않고 갱신합니다.

- **데모:** https://postsboard.onrender.com
- **데모 계정:** `demo@postsboard.com` / `demo1234`
- **개발:** 2021.02 1인 개발, 2026.12 보안 개선
- **기술:** C#, ASP.NET Core 3.1 MVC, Entity Framework Core, MySQL, jQuery, Bootstrap, Docker

> 무료 서버라서 15분 동안 접속이 없으면 잠듭니다. 첫 화면이 뜨기까지 1분 정도 걸릴 수 있습니다.

| 글 목록 | 글과 댓글 |
| --- | --- |
| ![글 목록](docs/list.png) | ![글과 댓글](docs/detail.png) |

## 구조

```
브라우저
 ├─ 화면 요청  → Controllers/PostController      → Razor View
 └─ Ajax 요청  → ApiController/PostApiController → JSON
                          ↓
              Entity Framework Core → MySQL
```

| 폴더 | 내용 |
| --- | --- |
| `Controllers` | 화면 응답, 회원 가입과 로그인 |
| `ApiController` | 글과 댓글 REST API |
| `Filters` | 로그인 확인 |
| `Models`, `Data` | DB 테이블과 연결 설정 |
| `Views` | Razor 화면 |
| `db/schema.sql` | 테이블 생성 SQL |

## API

모든 API는 로그인이 필요합니다. 수정과 삭제는 작성자만 할 수 있습니다.

| 메서드 | 주소 | 기능 |
| --- | --- | --- |
| GET | `/api/posts` | 글 목록 |
| GET | `/api/posts/{id}` | 글 상세 |
| POST | `/api/posts/add` | 글 등록 |
| PUT | `/api/posts/{id}` | 글 수정 |
| DELETE | `/api/posts/{id}` | 글 삭제 |
| POST | `/api/posts/like?postId={id}` | 글 좋아요 |
| POST | `/api/posts/addcomment?postId={id}` | 댓글 등록 |
| PUT | `/api/posts/comment/{id}` | 댓글 수정 |
| DELETE | `/api/posts/comment/{id}` | 댓글 삭제 |
| POST | `/api/posts/comment/like?commentId={id}` | 댓글 좋아요 |

## 2026년에 고친 문제

| 문제 | 해결 |
| --- | --- |
| 비밀번호를 그대로 저장 | `PasswordHasher`로 해시해 저장 |
| 글 목록 API 응답에 작성자의 이메일과 비밀번호가 포함됨 | 화면에 필요한 값만 골라 응답 |
| 로그인하지 않거나 작성자가 아니어도 API로 글과 댓글을 수정·삭제할 수 있음 | 로그인(401)과 작성자(403) 확인 추가 |
| DB 비밀번호가 포함된 접속 문자열을 로그에 기록 | 로그 삭제 |
| 제목에 HTML 태그를 넣으면 글 목록에서 실행됨 | 문자로 바꿔 표시 |
| 동시에 요청하면 조회수와 좋아요가 누락될 수 있음 | DB에서 바로 1을 더하도록 변경 |

## 실행 방법

### Docker로 한 번에 실행

```bash
docker compose up --build    # http://localhost:5000
```

### 직접 실행

.NET Core 3.1 SDK와 MySQL이 필요합니다.

1. MySQL에 `postsboard` 데이터베이스를 만들고 `db/schema.sql`을 실행합니다.
2. `appsettings.Example.json`을 `appsettings.json`으로 복사하고 DB 비밀번호를 넣습니다.
3. `dotnet run`을 실행합니다.

| 환경 변수 | 설명 |
| --- | --- |
| `SQL_HOST`, `SQL_PORT` | DB 주소와 포트 (기본 3306) |
| `SQL_SCHEMA` | DB 이름 |
| `SQL_USERNAME`, `SQL_PASSWORD` | DB 계정 |
| `SQL_SSL_MODE` | TLS 설정. TiDB Cloud는 `VerifyFull` |

처음 실행하면 카테고리 3개와 데모 계정이 자동으로 만들어집니다.

## 배포

- **현재:** [Render](https://render.com) 무료 서버와 [TiDB Cloud](https://tidbcloud.com)(MySQL 호환 DB). `render.yaml`에 설정이 있습니다.
- **2021년:** Travis CI로 Docker 이미지를 빌드해 AWS ECR, ECS에 배포하고 RDS를 사용했습니다. 설정은 `.travis.yml`과 `scripts`에 기록으로 남겨 뒀으며 지금은 쓰지 않습니다.

## 한계와 다음 계획

- .NET Core 3.1은 지원이 끝난 버전이라 최신 LTS로 올릴 계획입니다.
- 자동 테스트가 없습니다. API 권한 테스트부터 추가할 계획입니다.
- 한 사람이 좋아요를 여러 번 누를 수 있습니다.
