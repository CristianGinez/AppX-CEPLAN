/**
 * AppX CEPLAN — login.js
 * Toggle visibilidad contraseña · Deshabilitar botón · Shake en error
 */
(function () {
    'use strict';

    // ── Toggle visibilidad de contraseña ─────────────────────────
    var passInput = document.getElementById('passInput');
    var passIcon  = document.getElementById('passIcon');
    var toggleBtn = passInput
        ? passInput.parentElement.querySelector('.btn-toggle-pass')
        : null;

    if (toggleBtn && passInput && passIcon) {
        toggleBtn.addEventListener('click', function () {
            var isPassword = passInput.type === 'password';
            passInput.type = isPassword ? 'text' : 'password';
            passIcon.classList.toggle('bi-eye',       !isPassword);
            passIcon.classList.toggle('bi-eye-slash',  isPassword);
        });
    }

    // ── Deshabilitar botón durante el POST ───────────────────────
    var form    = document.getElementById('loginForm');
    var btnSend = document.getElementById('btnIngresar');

    if (form && btnSend) {
        form.addEventListener('submit', function () {
            btnSend.disabled = true;
            btnSend.style.opacity = '0.75';
            btnSend.innerHTML = '<span class="spinner-border spinner-border-sm me-2" role="status"></span>Ingresando&hellip;';
        });
    }

    // ── Shake cuando hay error de credenciales ───────────────────
    var hayError = document.querySelector('.alert-error') ||
                   document.querySelector('.cvf-barra');

    if (hayError && form) {
        // Inyectar keyframes shake si no existen
        if (!document.getElementById('shake-style')) {
            var style = document.createElement('style');
            style.id = 'shake-style';
            style.textContent =
                '@keyframes shake {' +
                '  0%,100% { transform: translateX(0) }' +
                '  20%,60% { transform: translateX(-7px) }' +
                '  40%,80% { transform: translateX(7px) }' +
                '}' +
                '.shake { animation: shake .45s ease-out; }';
            document.head.appendChild(style);
        }

        // Aplicar shake a la card del login
        var card = document.querySelector('.login-card');
        if (card) {
            card.classList.add('shake');
            card.addEventListener('animationend', function () {
                card.classList.remove('shake');
            }, { once: true });
        }
    }
})();
