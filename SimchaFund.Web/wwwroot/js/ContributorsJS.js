$(() => {

    $('.edit-contributor').on('click', function () {

        var firstName = $(this).data('first-name');
        var lastName = $(this).data('last-name');
        var cell = $(this).data('cell');
        var id = $(this).data('id');
        var alwaysInclude = $(this).data('always-include');

        $('#edit-first-name').val(firstName);
        $('#edit-last-name').val(lastName);
        $('#edit-phone').val(cell);
        $('#edit-id').val(id);

        if (alwaysInclude) {
            $('#edit-always-include').prop('checked', true);
        } else {
            $('#edit-always-include').prop('checked', false);
        }

        const editModal = new bootstrap.Modal($("#editContributorModal")[0]);
        editModal.show();
    });

    $('.deposit-button').on('click', function () {
        var id = $(this).data('contribid');
        var name = $(this).data('contribname'); // all lowercase here
        $('#Contributor-ID').val(id);
        $('#Contributor-Name').text(name);
        const modal = new bootstrap.Modal($("#depositModal")[0]);
        modal.show();
    });


    $("#new-contributor").on('click', function () {
        const modal = new bootstrap.Modal($("#newContributorModal")[0]);
        modal.show();
    });


    $('#search').on('keyup', function () {

        var searchText = $(this).val().toLowerCase();

        $('tbody tr').each(function () {

            var rowText = $(this)
                .find('.Name')
                .text()
                .toLowerCase();

            if (rowText.includes(searchText)) {
                $(this).show();
            }
            else {
                $(this).hide();
            }
        });
    });


    $('#clear').on('click', function () {
        $('#search').val('');
        $('tbody tr').show();
    });
})