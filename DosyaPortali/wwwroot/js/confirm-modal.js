function confirmDelete(text, onConfirm) {
    if (!$("#confirmModal").length) {
        $("body").append(
            '<div class="modal fade" id="confirmModal" tabindex="-1" role="dialog" aria-hidden="true">' +
            '<div class="modal-dialog modal-dialog-centered" role="document"><div class="modal-content">' +
            '<div class="modal-header bg-danger text-white"><h5 class="modal-title">Silme Onayı</h5>' +
            '<button class="close text-white" type="button" data-dismiss="modal"><span>&times;</span></button></div>' +
            '<div class="modal-body" id="confirmText"></div>' +
            '<div class="modal-footer"><button class="btn btn-secondary" type="button" data-dismiss="modal">Vazgeç</button>' +
            '<button class="btn btn-danger" type="button" id="confirmYes">Evet, Sil</button></div>' +
            '</div></div></div>');
    }

    $("#confirmText").text(text);
    $("#confirmYes").off("click").on("click", function () {
        $("#confirmModal").modal("hide");
        onConfirm();
    });
    $("#confirmModal").modal("show");
}
