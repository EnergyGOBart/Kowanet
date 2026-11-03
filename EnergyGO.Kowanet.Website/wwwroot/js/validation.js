// Client-side form validation, driven by the data-val-* attributes that ASP.NET Core
// generates from the model's data annotations. Supports the rules used on this site:
// required, length and email. The server validates again on submit.
(function () {
    'use strict';

    // Same rule as the server side EmailAddressAttribute: one '@', not first or last.
    var emailPattern = /^[^@]+@[^@]+$/;

    function getMessage(input) {
        var data = input.dataset;
        var value = input.value;

        if (data.valRequired !== undefined && value.trim() === '') {
            return data.valRequired;
        }

        if (value === '') {
            return '';
        }

        if (data.valLength !== undefined) {
            var min = parseInt(data.valLengthMin, 10) || 0;
            var max = parseInt(data.valLengthMax, 10);
            if (value.length < min || (!isNaN(max) && value.length > max)) {
                return data.valLength;
            }
        }

        if (data.valEmail !== undefined && !emailPattern.test(value)) {
            return data.valEmail;
        }

        return '';
    }

    function validate(input) {
        var message = getMessage(input);
        var span = input.form.querySelector('[data-valmsg-for="' + CSS.escape(input.name) + '"]');

        input.classList.toggle('input-validation-error', message !== '');
        if (span) {
            span.textContent = message;
            span.classList.toggle('field-validation-error', message !== '');
            span.classList.toggle('field-validation-valid', message === '');
        }

        return message === '';
    }

    var forms = document.querySelectorAll('form');
    for (var i = 0; i < forms.length; i++) {
        var inputs = forms[i].querySelectorAll('[data-val="true"]');
        if (inputs.length === 0) {
            continue;
        }

        // Use the messages from the data annotations instead of the browser's own.
        forms[i].noValidate = true;

        forms[i].addEventListener('submit', function (event) {
            var fields = this.querySelectorAll('[data-val="true"]');
            var firstInvalid = null;

            for (var j = 0; j < fields.length; j++) {
                if (!validate(fields[j]) && !firstInvalid) {
                    firstInvalid = fields[j];
                }
            }

            if (firstInvalid) {
                event.preventDefault();
                firstInvalid.focus();
            }
        });

        for (var k = 0; k < inputs.length; k++) {
            inputs[k].addEventListener('blur', function () {
                if (this.value !== '' || this.classList.contains('input-validation-error')) {
                    validate(this);
                }
            });

            inputs[k].addEventListener('input', function () {
                if (this.classList.contains('input-validation-error')) {
                    validate(this);
                }
            });
        }
    }
})();
