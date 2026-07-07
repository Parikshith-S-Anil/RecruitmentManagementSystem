$(document).ready(function () {
    $('[data-toggle="tooltip"]').tooltip();
    $('.alert').delay(5000).fadeOut('slow');
    $('.select2').select2({ theme: 'bootstrap-5' });
});

function showToast(message, type) {
    toastr.options = {
        closeButton: true,
        progressBar: true,
        positionClass: 'toast-top-right',
        timeOut: 5000
    };
    toastr[type](message);
}

function confirmDelete(message) {
    return confirm(message || 'Are you sure you want to delete this?');
}

function formatDate(dateString) {
    const date = new Date(dateString);
    return date.toLocaleDateString('en-IN', {
        day: '2-digit',
        month: 'short',
        year: 'numeric',
        hour: '2-digit',
        minute: '2-digit'
    });
}

$.fn.serializeFormToJson = function() {
    const array = this.serializeArray();
    const json = {};
    $.each(array, function() {
        if (json[this.name]) {
            if (!json[this.name].push) {
                json[this.name] = [json[this.name]];
            }
            json[this.name].push(this.value || '');
        } else {
            json[this.name] = this.value || '';
        }
    });
    return json;
};
