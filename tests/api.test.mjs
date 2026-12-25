// 실행 중인 서버에 실제로 요청을 보내 확인합니다. 외부 패키지 없이 Node.js만 있으면 됩니다.
//   docker compose up --build -d
//   node --test tests/api.test.mjs
import { test, before } from "node:test"
import assert from "node:assert/strict"

const BASE_URL = process.env.BASE_URL || "http://localhost:5000"
const password = "password123"
let count = 0
let writer
let other
let categoryId

// 쿠키를 기억하는 간단한 브라우저입니다.
function createClient() {
  const cookies = new Map()
  return async (method, path, { json, form } = {}) => {
    const headers = { cookie: [...cookies].map(([name, value]) => `${name}=${value}`).join("; ") }
    if (json) headers["content-type"] = "application/json"
    const response = await fetch(BASE_URL + path, {
      method,
      headers,
      redirect: "manual",
      body: json ? JSON.stringify(json) : form && new URLSearchParams(form),
    })
    for (const cookie of response.headers.getSetCookie()) {
      const [, name, value] = cookie.match(/^([^=]+)=([^;]*)/)
      cookies.set(name, value)
    }
    const body = await response.text()
    return { status: response.status, location: response.headers.get("location"), body, data: () => JSON.parse(body) }
  }
}

// 가입과 로그인 양식에는 위조 방지 토큰이 필요합니다.
async function submitForm(request, path, fields) {
  const { body } = await request("GET", path)
  const token = body.match(/name="__RequestVerificationToken"[^>]*value="([^"]+)"/)[1]
  return request("POST", path, { form: { ...fields, __RequestVerificationToken: token } })
}

async function createMember(fullname) {
  const request = createClient()
  const username = `test-${Date.now()}-${++count}@example.com`
  const response = await submitForm(request, "/Account/Register", { username, fullname, password })
  assert.equal(response.status, 302)
  return { request, username }
}

async function createPost(title = "Test post") {
  const added = await writer.request("POST", "/api/posts/add", { json: { title, content: "Hello", categoryID: categoryId } })
  assert.equal(added.status, 200)
  return (await writer.request("GET", "/api/posts")).data()[0]
}

const commentIds = async (postId) => {
  const { body } = await writer.request("GET", `/Post/CommentListPartial?postId=${postId}`)
  return [...body.matchAll(/data-comment-id="(\d+)"/g)].map((match) => Number(match[1]))
}

before(async () => {
  for (let i = 0; i < 60; i++) {
    if (await fetch(`${BASE_URL}/healthz`).then((r) => r.ok, () => false)) break
    await new Promise((resolve) => setTimeout(resolve, 1000))
  }
  writer = await createMember("Writer")
  other = await createMember("Other")
  const { body } = await writer.request("GET", "/Post/AddPost")
  categoryId = Number(body.match(/<option value="(\d+)"/)[1])
})

test("로그인하지 않으면 화면은 로그인으로 보내고 API는 401을 돌려준다", async () => {
  const guest = createClient()
  assert.match((await guest("GET", "/Post/Index")).location, /\/Account\/Login/)
  assert.equal((await guest("GET", "/api/posts")).status, 401)
  assert.equal((await guest("POST", "/api/posts/add", { json: { title: "a", content: "b", categoryID: categoryId } })).status, 401)
})

test("맞는 비밀번호로만 로그인되고, 로그아웃하면 다시 막힌다", async () => {
  const guest = createClient()
  assert.equal((await submitForm(guest, "/Account/Login", { username: writer.username, password: "wrong-password" })).status, 200)
  assert.equal((await guest("GET", "/api/posts")).status, 401)
  assert.equal((await submitForm(guest, "/Account/Login", { username: writer.username, password })).status, 302)
  assert.equal((await guest("GET", "/api/posts")).status, 200)

  const { body } = await guest("GET", "/Post/Index")
  const token = body.match(/name="__RequestVerificationToken"[^>]*value="([^"]+)"/)[1]
  await guest("POST", "/Account/Logout", { form: { __RequestVerificationToken: token } })
  assert.equal((await guest("GET", "/api/posts")).status, 401)
})

test("같은 이메일로 두 번 가입할 수 없다", async () => {
  const response = await submitForm(createClient(), "/Account/Register", { username: writer.username, fullname: "Copy", password })
  assert.equal(response.status, 200)
  assert.match(response.body, /already registered/)
})

test("글을 쓰고 수정하고 삭제할 수 있다", async () => {
  const post = await createPost("First title")
  assert.equal(post.title, "First title")
  assert.equal(post.user.fullName, "Writer")

  const json = { title: "New title", content: "New content", categoryID: categoryId }
  assert.equal((await writer.request("PUT", `/api/posts/${post.postID}`, { json })).status, 200)
  assert.equal((await writer.request("GET", `/api/posts/${post.postID}`)).data().title, "New title")

  assert.equal((await writer.request("DELETE", `/api/posts/${post.postID}`)).status, 200)
  assert.equal((await writer.request("GET", `/api/posts/${post.postID}`)).status, 404)
})

test("빈 제목과 없는 카테고리는 거절한다", async () => {
  const send = (json) => writer.request("POST", "/api/posts/add", { json })
  assert.equal((await send({ title: "", content: "a", categoryID: categoryId })).status, 400)
  assert.equal((await send({ title: "a", content: "a", categoryID: 999999 })).status, 400)
})

test("작성자가 아니면 글과 댓글을 수정하거나 삭제할 수 없다", async () => {
  const { postID } = await createPost()
  await writer.request("POST", `/api/posts/addcomment?postId=${postID}`, { json: { content: "Mine" } })
  const [commentId] = await commentIds(postID)

  const json = { title: "x", content: "x", categoryID: categoryId }
  assert.equal((await other.request("PUT", `/api/posts/${postID}`, { json })).status, 403)
  assert.equal((await other.request("DELETE", `/api/posts/${postID}`)).status, 403)
  assert.equal((await other.request("PUT", `/api/posts/comment/${commentId}`, { json: { content: "x" } })).status, 403)
  assert.equal((await other.request("DELETE", `/api/posts/comment/${commentId}`)).status, 403)
  assert.equal((await other.request("GET", `/Post/EditPost/${postID}`)).status, 302)
})

test("댓글을 쓰고 수정하고 삭제할 수 있다", async () => {
  const { postID } = await createPost()
  await writer.request("POST", `/api/posts/addcomment?postId=${postID}`, { json: { content: "Hi" } })
  const [commentId] = await commentIds(postID)

  const listed = (await writer.request("GET", "/api/posts/listcomment")).data().find((c) => c.commentID === commentId)
  assert.equal(listed.content, "Hi")
  assert.equal(listed.postID, postID)
  assert.equal((await createClient()("GET", "/api/posts/listcomment")).status, 401)

  const updated = await writer.request("PUT", `/api/posts/comment/${commentId}`, { json: { content: "Edited" } })
  assert.equal(updated.data().content, "Edited")
  assert.equal((await writer.request("DELETE", `/api/posts/comment/${commentId}`)).status, 200)
  assert.deepEqual(await commentIds(postID), [])
})

test("동시에 눌러도 좋아요와 조회수가 빠지지 않는다", async () => {
  const { postID } = await createPost()
  await Promise.all(Array.from({ length: 10 }, () => writer.request("POST", `/api/posts/like?postId=${postID}`)))
  await Promise.all(Array.from({ length: 10 }, () => writer.request("GET", `/Post/${postID}`)))
  const post = (await writer.request("GET", `/api/posts/${postID}`)).data()
  assert.equal(post.likes, 10)
  assert.equal(post.views, 10)
})

test("API 응답에 이메일과 비밀번호가 없고, 화면에서 HTML 태그가 실행되지 않는다", async () => {
  const { postID } = await createPost("<script>alert(1)</script>")
  const { body } = await writer.request("GET", "/api/posts")
  assert.doesNotMatch(body, /password|userName|@example\.com/i)
  assert.doesNotMatch((await writer.request("GET", `/Post/${postID}`)).body, /<script>alert/)
})

test("없는 글은 404와 안내 화면을 보여 준다", async () => {
  const response = await writer.request("GET", "/Post/99999999")
  assert.equal(response.status, 404)
  assert.match(response.body, /Page not found/)
})
