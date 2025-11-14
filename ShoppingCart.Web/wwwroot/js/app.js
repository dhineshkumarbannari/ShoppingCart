function showMessage(message, type = "success") {
    let bg = "bg-success";
    if (type === "error") bg = "bg-danger";
    if (type === "warning") bg = "bg-warning text-dark";
    if (type === "info") bg = "bg-info";

    const toastId = "toast_" + Date.now();

    const toastHtml = `
        <div id="${toastId}" class="toast align-items-center text-white ${bg} border-0 mb-2" role="alert">
            <div class="d-flex">
                <div class="toast-body">${message}</div>
            </div>
        </div>`;

    $("#toastContainer").append(toastHtml);

    const toastElem = new bootstrap.Toast(document.getElementById(toastId), {
        delay: 3000,
        autohide: true
    });
    toastElem.show();

}

function confirmDialog(message, onConfirm) {
    $("#confirmMessage").text(message);

    const modalElement = document.getElementById('confirmModal');
    const modalInstance = new bootstrap.Modal(modalElement);

    modalInstance.show();

    $("#confirmYesBtn").off("click").on("click", function () {
        modalInstance.hide();
        if (onConfirm) onConfirm();
    });
}

