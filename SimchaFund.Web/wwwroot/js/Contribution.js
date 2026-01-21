
$(() => {
    // Run on page load to set initial state
    $('.form-check-input').each(function () {
        const checkbox = $(this);
        const row = checkbox.closest('tr');
        const alwaysInclude = row.data('always-include');

        if (alwaysInclude) {
            // Show/hide icon based on checkbox state
            if (checkbox.is(':checked')) {
                row.find('.always-include-icon').show();
            } else {
                row.find('.always-include-icon').hide();
            }
        }
    });

// Handle checkbox changes
$('.form-check-input').on('change', function () {
        const checkbox = $(this);
const row = checkbox.closest('tr');
const amountInput = row.find('.Amount');

if (checkbox.is(':checked')) {
    amountInput.val(5);
        } else {
    amountInput.val(0);
        }

const alwaysInclude = row.data('always-include');
if (alwaysInclude) {
    row.find('.always-include-icon').toggle(checkbox.is(':checked'));
        }
    });
});

