$(function () {
    var input = $("#UploadFile");
    var zone = $("<div class='border border-primary rounded text-center p-4 mb-2' style='border-style: dashed !important; cursor: pointer'></div>");
    var text = $("<div>").text("Dosyayı buraya sürükleyin veya seçmek için tıklayın");

    zone.append('<i class="fas fa-cloud-upload-alt fa-2x text-primary mb-2"></i>', text);
    input.before(zone).addClass("d-none");

    function showName() {
        var file = input[0].files[0];
        if (!file) return;

        text.text(file.name + " (" + (file.size / 1024 / 1024).toFixed(2) + " MB)");

        if (!$("#Title").val()) {
            $("#Title").val(file.name.replace(/\.[^.]+$/, ""));
        }
    }

    $(document).on("dragover drop", function (e) {
        e.preventDefault();
    });

    zone.on("click", function () {
        input.trigger("click");
    });

    zone.on("dragover", function () {
        zone.addClass("bg-light");
    });

    zone.on("dragleave drop", function () {
        zone.removeClass("bg-light");
    });

    zone.on("drop", function (e) {
        var files = e.originalEvent.dataTransfer.files;
        if (!files.length) return;

        var transfer = new DataTransfer();
        transfer.items.add(files[0]);
        input[0].files = transfer.files;
        showName();
    });

    input.on("change", showName);
});
