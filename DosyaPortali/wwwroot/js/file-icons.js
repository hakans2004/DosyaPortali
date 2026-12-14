function fileIcon(name) {
    var ext = (name || "").split(".").pop().toLowerCase();
    var types = [
        { list: ["pdf"], icon: "fa-file-pdf", color: "text-danger" },
        { list: ["doc", "docx"], icon: "fa-file-word", color: "text-primary" },
        { list: ["xls", "xlsx", "csv"], icon: "fa-file-excel", color: "text-success" },
        { list: ["ppt", "pptx"], icon: "fa-file-powerpoint", color: "text-warning" },
        { list: ["jpg", "jpeg", "png", "gif", "bmp", "webp"], icon: "fa-file-image", color: "text-info" },
        { list: ["mp4", "avi", "mov", "mkv"], icon: "fa-file-video", color: "text-dark" },
        { list: ["mp3", "wav"], icon: "fa-file-audio", color: "text-dark" },
        { list: ["zip", "rar", "7z"], icon: "fa-file-archive", color: "text-warning" },
        { list: ["txt"], icon: "fa-file-alt", color: "text-secondary" }
    ];
    var type = types.find(t => t.list.includes(ext)) || { icon: "fa-file", color: "text-secondary" };

    return '<i class="fas fa-lg mr-2 ' + type.icon + " " + type.color + '"></i>';
}

function fileType(name) {
    return (name || "").split(".").pop().toUpperCase();
}

function canPreview(name) {
    return ["PDF", "JPG", "JPEG", "PNG", "GIF", "WEBP"].includes(fileType(name));
}

function visibilityBadge(isPublic) {
    return isPublic
        ? '<span class="badge badge-success bg-success text-white">Herkese açık</span>'
        : '<span class="badge badge-secondary bg-secondary text-white">Gizli</span>';
}
