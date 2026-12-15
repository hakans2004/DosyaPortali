$(function () {
    var form = $("form[action$='/Add']");
    if (!form.length) return;

    var button = form.find("[type=submit]");
    var error = $('<div class="alert alert-danger mt-3 d-none"></div>');
    var bar = $('<div class="progress mt-3 d-none"><div class="progress-bar progress-bar-striped progress-bar-animated" style="width: 0%">0%</div></div>');
    form.append(error, bar);

    function fail(message) {
        error.text(message).removeClass("d-none");
        bar.addClass("d-none");
        button.prop("disabled", false);
    }

    form.on("submit", function (e) {
        e.preventDefault();

        if ($.validator && !form.valid()) return;

        error.addClass("d-none");
        bar.removeClass("d-none").find(".progress-bar").css("width", "0%").text("0%");
        button.prop("disabled", true);

        var xhr = new XMLHttpRequest();
        xhr.open("POST", form.attr("action"));
        xhr.setRequestHeader("X-Requested-With", "XMLHttpRequest");

        xhr.upload.onprogress = function (ev) {
            if (!ev.lengthComputable) return;
            var percent = Math.round(ev.loaded * 100 / ev.total);
            bar.find(".progress-bar").css("width", percent + "%").text(percent + "%");
        };

        xhr.onload = function () {
            try {
                var result = JSON.parse(xhr.responseText);

                if (result.status) {
                    window.location.href = result.redirect;
                } else {
                    fail(result.message);
                }
            } catch (ex) {
                fail("Yükleme tamamlanamadı. Sayfayı yenileyip tekrar deneyin.");
            }
        };

        xhr.onerror = function () {
            fail("Bağlantı hatası oluştu.");
        };

        xhr.send(new FormData(form[0]));
    });
});
