window.toastrHelper = {
    success: function (message, title) {
        toastr.success(message,title);
    },
    error: function (message, title) {
        toastr.error(message, title);
    },
    warning: function (message, title) {
        toastr.warning(message, title);
    },
    info: function (message, title) {
        toastr.info(message, title);
    }
}