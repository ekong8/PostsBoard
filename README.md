# PostsBoard 게시판

글, 댓글, 좋아요 기능이 있는 회원제 게시판입니다.
화면을 만드는 컨트롤러와 데이터를 처리하는 REST API를 나누고, 댓글은 페이지를 새로고침하지 않고 갱신합니다.

- **데모:** https://postsboard.onrender.com
- **데모 계정:** `demo@postsboard.com` / `demo1234` (메인 화면의 버튼으로 바로 로그인할 수 있습니다)
- **개발:** 2021.02 1인 개발, 2026.12 AI를 활용해 디자인과 보안 개선
- **기술:** C#, ASP.NET Core 3.1 MVC, Entity Framework Core, MySQL, jQuery, Bootstrap, Docker

> 무료 서버를 사용해 15분 동안 접속이 없으면 대기 상태가 됩니다. 이때는 첫 화면이 열리기까지 1분 정도 걸릴 수 있습니다.

![메인 화면](docs/home.png)

| 글 목록 | 글과 댓글 | 휴대폰 |
| --- | --- | --- |
| ![글 목록](docs/list.png) | ![글과 댓글](docs/detail.png) | ![휴대폰 화면](docs/mobile.png) |

## 직접 구현한 기능 (2021)

화면부터 서버, 데이터베이스, AWS 배포까지 혼자 설계하고 구현했습니다.

| 영역 | 구현 내용 |
| --- | --- |
| 회원 | 가입, 세션 로그인과 로그아웃, 로그인한 회원만 게시판 이용 |
| 글 | 등록, 수정, 삭제, 카테고리, 조회수, 좋아요 |
| 글 목록 | Ajax로 불러오기, 제목·카테고리·작성자 필터, 페이지를 옮기지 않는 미리보기 창 |
| 댓글 | 등록, 수정, 삭제, 좋아요, 새로고침 없이 댓글 영역만 갱신 |
| API | 화면 컨트롤러와 분리한 REST API |
| DB | Entity Framework Core 모델과 마이그레이션 (회원, 글, 댓글, 카테고리, 태그) |
| 배포 | Travis CI로 Docker 이미지를 빌드해 AWS ECR, ECS에 배포, RDS(MySQL) 사용 |

- 화면을 응답하는 `PostController`와 JSON을 응답하는 `PostApiController`를 나눠 역할별로 관리했습니다.
- 댓글을 바꾸면 Partial View(`_CommentList`)만 다시 받아 와 보고 있던 화면을 유지합니다.

## AI를 활용한 개선 (2026)

직접 만든 서비스를 다시 살리면서 AI 도구(Claude)를 개발에 활용했습니다.
**방향과 요구 사항은 직접 정하고, 코드 작성과 테스트는 AI와 함께** 진행했습니다.

**프론트엔드 디자인**

- 메모지를 붙이는 게시판을 주제로 전체 화면을 새로 디자인했습니다. 분류마다 색을 정해 글 목록에서 바로 구분됩니다.
- "기존 기능은 모두 그대로 동작해야 한다"를 조건으로 두고, 2021년 코드와 대조해 가입부터 글, 댓글까지 브라우저에서 점검했습니다.
- 데모 계정 바로 로그인, 삭제 전 확인, 요청 실패 안내, 없는 글 안내 화면을 더했습니다.
- PC와 휴대폰 화면에 맞춰 배치가 바뀝니다. 휴대폰에서는 글 목록 표가 카드 모양이 됩니다.

**안정성과 운영**

- 비밀번호 저장, 작성자 권한 등 보안 문제를 찾아 고쳤습니다. (아래 "2026년에 고친 문제" 참고)
- 실제 MySQL과 함께 앱을 실행해 검사하는 API 테스트 10개와 GitHub Actions를 추가했습니다.
- Render와 TiDB Cloud에 직접 배포해 누구나 접속할 수 있게 했습니다.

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
| `wwwroot/js` | 화면별 JavaScript (목록, 상세, 글쓰기) |
| `tests` | API 테스트 |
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
| GET | `/api/posts/listcomment` | 전체 댓글 목록 |
| POST | `/api/posts/addcomment?postId={id}` | 댓글 등록 |
| PUT | `/api/posts/comment/{id}` | 댓글 수정 |
| DELETE | `/api/posts/comment/{id}` | 댓글 삭제 |
| POST | `/api/posts/comment/like?commentId={id}` | 댓글 좋아요 |

## 2026년에 고친 문제

AI와 함께 2021년 코드를 점검해 찾은 문제입니다.

| 문제 | 해결 |
| --- | --- |
| 비밀번호를 그대로 저장 | `PasswordHasher`로 해시해 저장 |
| 글 목록 API 응답에 작성자의 이메일과 비밀번호가 포함됨 | 화면에 필요한 값만 골라 응답 |
| 로그인하지 않거나 작성자가 아니어도 API로 글과 댓글을 수정·삭제할 수 있음 | 로그인(401)과 작성자(403) 확인 추가 |
| DB 비밀번호가 포함된 접속 문자열을 로그에 기록 | 로그 삭제 |
| 제목에 HTML 태그를 넣으면 글 목록에서 실행됨 | 문자로 바꿔 표시 |
| 빈 댓글을 저장하면 입력창이 잠긴 채로 남음 | 이유를 알려 주고 다시 입력할 수 있게 변경 |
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

## 테스트

```bash
docker compose up --build -d
node --test tests/api.test.mjs    # Node.js 22 이상
```

로그인 확인, 작성자 권한, 글과 댓글의 등록·수정·삭제, 동시 좋아요 등 10개 항목을 검사합니다. GitHub에 올리면 GitHub Actions에서도 자동으로 실행됩니다.

## 배포

- **현재:** [Render](https://render.com) 무료 서버와 [TiDB Cloud](https://tidbcloud.com)(MySQL 호환 DB). `render.yaml`에 설정이 있습니다.
- **2021년:** Travis CI로 Docker 이미지를 빌드해 AWS ECR, ECS에 배포하고 RDS를 사용했습니다. 설정은 `.travis.yml`과 `scripts`에 기록으로 남겨 뒀으며 지금은 쓰지 않습니다.

## 한계와 다음 계획

- .NET Core 3.1은 지원이 끝난 버전이라 최신 LTS로 올릴 계획입니다.
- 로그인 시도 횟수 제한이 없습니다.
- 한 사람이 좋아요를 여러 번 누를 수 있습니다.
