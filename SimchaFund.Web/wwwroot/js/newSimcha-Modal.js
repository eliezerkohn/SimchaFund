$(() => {
    const modal = new bootstrap.Modal($("#newSimchaModal")[0]);

    $("#new-simcha").on('click', function () {
        modal.show();
    });

    $(".btn-secondary").on('click', function () {
        modal.hide();
    });
})