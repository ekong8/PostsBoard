// 글 상세: 좋아요, 글 삭제, 댓글 추가·수정·삭제를 처리합니다.
$(function () {
    const postId = $("#post").data("post-id");
    const comments = $("#comment-section");
    const commentIdOf = (element) => $(element).closest(".comment").data("comment-id");

    function sendJson(url, method, body) {
        return $.ajax(url, { method, contentType: "application/json", data: JSON.stringify(body) });
    }

    // 댓글 목록만 다시 받아 바꿉니다. 페이지는 새로고침하지 않습니다.
    function refreshComments() {
        $("#comment-refresh-btn").prop("disabled", true);
        return $.ajax(`/Post/CommentListPartial?postId=${postId}`)
            .done(function (html) {
                comments.html(html);
                showLocalTimes(comments);
                $("#comment-section-header").text(`Comments (${$(".comment", comments).length})`);
            })
            .always(() => $("#comment-refresh-btn").prop("disabled", false));
    }

    function like(button, url) {
        $.ajax(url, { method: "POST" }).done(function (result) {
            $(button).addClass("liked").find(".like-count").text(result.likes);
        });
    }

    // ---------- 글 ----------
    $(".post .like-btn").on("click", function () {
        like(this, `/api/posts/like?postId=${postId}`);
    });

    $("#delete-post").on("click", function () {
        if (!window.confirm("Delete this post and its comments?")) {
            return;
        }
        $.ajax(`/api/posts/${postId}`, { method: "DELETE" })
            .done(() => (window.location.href = "/Post/Index"));
    });

    // ---------- 댓글 ----------
    $("#comment-refresh-btn").on("click", refreshComments);

    $("form[name=add-comment]").on("submit", function (e) {
        e.preventDefault();
        const form = this;
        const saveBtn = $("button[type=submit]", form).prop("disabled", true);

        sendJson(`/api/posts/addcomment?postId=${postId}`, "POST", { content: form.elements.content.value })
            .done(function () {
                form.reset();
                refreshComments();
            })
            .always(() => saveBtn.prop("disabled", false));
    });

    // 댓글 목록은 계속 바뀌므로 바깥 요소에 한 번만 이벤트를 겁니다.
    function setEditing(element, editing) {
        const comment = $(element).closest(".comment");
        $(".comment-edit", comment).prop("hidden", !editing);
        $(".comment-content, .comment-actions", comment).prop("hidden", editing);
        if (editing) {
            $("textarea", comment).trigger("focus");
        }
    }

    comments
        .on("click", ".like-btn", function () {
            like(this, `/api/posts/comment/like?commentId=${commentIdOf(this)}`);
        })
        .on("click", ".edit-btn", function () {
            setEditing(this, true);
        })
        .on("reset", ".comment-edit", function () {
            setEditing(this, false);
        })
        .on("submit", ".comment-edit", function (e) {
            e.preventDefault();
            sendJson(`/api/posts/comment/${commentIdOf(this)}`, "PUT", { content: this.elements.content.value })
                .done(refreshComments);
        })
        .on("click", ".delete-btn", function () {
            if (window.confirm("Delete this comment?")) {
                $.ajax(`/api/posts/comment/${commentIdOf(this)}`, { method: "DELETE" }).done(refreshComments);
            }
        });
});
