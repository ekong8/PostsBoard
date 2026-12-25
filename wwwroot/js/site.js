// 여러 화면에서 함께 쓰는 코드입니다.

// 분류 이름마다 색을 정합니다. 새로 추가된 분류는 기본색을 씁니다.
function setCategory(tag, name) {
    $(tag).text(name || "--").attr("data-category", name || "");
}

// 서버는 UTC로 저장합니다. 시간대 표시가 없으면 UTC로 읽어 보는 사람의 시간으로 바꿉니다.
function toLocalDate(value) {
    return new Date(/(Z|[+-]\d\d:\d\d)$/.test(value) ? value : `${value}Z`);
}

function showLocalTimes(root) {
    $("time[datetime]", root).each(function () {
        $(this).text(toLocalDate(this.dateTime).toLocaleString([], { dateStyle: "medium", timeStyle: "short" }));
    });
}

let noticeTimer;
function showNotice(message) {
    $("#notice").text(message).prop("hidden", false);
    clearTimeout(noticeTimer);
    noticeTimer = setTimeout(() => $("#notice").prop("hidden", true), 5000);
}

// 요청이 실패하면 아무 반응이 없는 대신 이유를 알려 줍니다.
$(document).ajaxError(function (event, jqXHR) {
    if (jqXHR.status === 401) {
        window.location.href = "/Account/Login";
        return;
    }
    const messages = {
        400: "Please fill in every field.",
        403: "Only the writer can do this.",
        404: "This item no longer exists."
    };
    showNotice(messages[jqXHR.status] || "The request failed. Please try again.");
});

$(() => showLocalTimes(document));
