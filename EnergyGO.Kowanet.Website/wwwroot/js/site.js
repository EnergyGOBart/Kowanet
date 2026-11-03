// Navigation menu: the collapse toggle for small screens and the dropdown menus.
(function () {
    'use strict';

    function closeDropdowns(except) {
        var open = document.querySelectorAll('.dropdown.open');
        for (var i = 0; i < open.length; i++) {
            if (open[i] !== except) {
                open[i].classList.remove('open');
                open[i].querySelector('[data-toggle="dropdown"]').setAttribute('aria-expanded', 'false');
            }
        }
    }

    document.addEventListener('click', function (event) {
        var toggle = event.target.closest('[data-toggle]');

        if (toggle && toggle.getAttribute('data-toggle') === 'collapse') {
            var target = document.querySelector(toggle.getAttribute('data-target'));
            var expanded = target.classList.toggle('in');
            toggle.setAttribute('aria-expanded', expanded ? 'true' : 'false');
            return;
        }

        if (toggle && toggle.getAttribute('data-toggle') === 'dropdown') {
            event.preventDefault();
            var dropdown = toggle.parentElement;
            closeDropdowns(dropdown);
            var open = dropdown.classList.toggle('open');
            toggle.setAttribute('aria-expanded', open ? 'true' : 'false');
            return;
        }

        closeDropdowns(null);
    });

    document.addEventListener('keydown', function (event) {
        if (event.key === 'Escape') {
            closeDropdowns(null);
        }
    });
})();
