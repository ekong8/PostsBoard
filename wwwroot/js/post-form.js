// 글 쓰기와 수정: 입력한 내용을 API로 보냅니다.
$(function () {
    $("#post-form").on("submit", function (e) {
        e.preventDefault();

        const form = $(this);
        const saveBtn = $("button[type=submit]", form).prop("disabled", true);

        $.ajax(form.data("url"), {
            method: form.data("method"),
            contentType: "application/json",
            data: JSON.stringify({
                title: $("input[name=title]", form).val(),
                content: $("textarea[name=content]", form).val(),
                categoryID: parseInt($("select[name=CategoryID]", form).val())
            })
        }).done(function () {
            window.location.href = form.data("next");
        }).fail(function () {
            saveBtn.prop("disabled", false);
        });
    });
});
