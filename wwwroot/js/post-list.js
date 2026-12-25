// 글 목록: API에서 글을 받아 표를 만들고, 필터와 미리보기를 처리합니다.
$(function () {
    const tableBody = $("#posts-table tbody");

    function createRow(post) {
        // 제목이나 이름의 HTML 태그가 실행되지 않도록 text()로만 넣습니다.
        const stat = (icon, label, value) =>
            $("<td class='stat-cell'>").attr("title", label)
                .html(`<svg class="icon" aria-hidden="true"><use href="#${icon}"></use></svg>`)
                .append($("<span>").text(value));

        const category = $("<span class='tag'>");
        setCategory(category, post.category?.categoryName);

        return $("<tr>")
            .data({ id: post.postID, category: post.category?.categoryName, title: post.title, writer: post.user.fullName })
            .append(
                $("<td class='id-cell'>").text(post.postID),
                $("<td class='category-cell'>").append(category),
                $("<td class='title-cell'>").append($("<a>").attr("href", `/Post/${post.postID}`).text(post.title)),
                $("<td class='writer-cell'>").text(post.user.fullName),
                $("<td class='date-cell'>").text(toLocalDate(post.postedDate).toLocaleDateString([], { dateStyle: "medium" })),
                stat("i-eye", "Views", post.views),
                stat("i-heart", "Likes", post.likes),
                $("<td class='action-cell'>").append(
                    $("<button type='button' class='button button-small button-quiet preview-btn'>Preview</button>")
                        .attr("aria-label", `Preview ${post.title}`))
            );
    }

    function applyFilter() {
        const criteria = $("select[name=filter-criteria]").val();
        const filter = $("input[name=filter]").val().trim().toLowerCase();
        const rows = $("tr", tableBody);

        const count = rows.filter(function () {
            const visible = `${$(this).data(criteria) ?? ""}`.toLowerCase().includes(filter);
            $(this).prop("hidden", !visible);
            return visible;
        }).length;

        $("#post-count").text(`${count} ${count === 1 ? "post" : "posts"}`);
        $("#post-list-empty")
            .text(rows.length ? "No posts match this filter." : "No posts yet. Write the first one.")
            .prop("hidden", count > 0);
    }

    $("#filter-posts").on("submit", (e) => e.preventDefault());
    $("input[name=filter], select[name=filter-criteria]").on("input change", applyFilter);

    $.ajax("/api/posts")
        .done(function (posts) {
            tableBody.append(posts.map(createRow));
            applyFilter();
        })
        .always(() => $("#post-list-loading").prop("hidden", true));

    tableBody.on("click", ".preview-btn", function () {
        const button = $(this).prop("disabled", true);

        $.ajax(`/api/posts/${button.closest("tr").data("id")}`)
            .done(function (post) {
                setCategory("#preview-category", post.category?.categoryName);
                $("#preview-title").text(post.title);
                $("#preview-writer").text(post.user.fullName);
                $("#preview-content").text(post.content);
                $("#see-details-btn").attr("href", `/Post/${post.postID}`);
                $("#preview-modal").modal("show");
            })
            .always(() => button.prop("disabled", false));
    });
});
