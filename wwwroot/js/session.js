(function () {
    'use strict';

    const TIMEOUT_MIN = parseInt(document.querySelector('meta[name="session-timeout"]')?.content || '20', 10);
    const WARNING_SEC = parseInt(document.querySelector('meta[name="session-warning"]')?.content || '49', 10);
    const TIMEOUT_MS  = TIMEOUT_MIN * 60 * 1000;
    const WARNING_MS  = TIMEOUT_MS - (WARNING_SEC * 1000);

    const bannerEl    = document.getElementById('sessionWarningBanner');
    const overlayEl   = document.getElementById('sessionOverlay');
    const countdownEl = document.getElementById('countdown');
    const btnExtend   = document.getElementById('btnExtend');

    if (!bannerEl) return; // not on authenticated page

    let warningTimer, logoutTimer, countdownInterval;

    function getToken() {
        return document.querySelector('input[name="__RequestVerificationToken"]')?.value || '';
    }

    function resetTimers() {
        clearTimeout(warningTimer);
        clearTimeout(logoutTimer);
        clearInterval(countdownInterval);
        warningTimer = setTimeout(showWarning, WARNING_MS);
        logoutTimer  = setTimeout(autoLogout, TIMEOUT_MS);
    }

    function showWarning() {
        let remaining = WARNING_SEC;
        if (countdownEl) countdownEl.textContent = remaining;
        bannerEl.classList.remove('hidden');
        overlayEl.classList.remove('hidden');

        countdownInterval = setInterval(function () {
            remaining--;
            if (countdownEl) countdownEl.textContent = remaining;
            if (remaining <= 0) clearInterval(countdownInterval);
        }, 1000);
    }

    function hideWarning() {
        bannerEl.classList.add('hidden');
        overlayEl.classList.add('hidden');
        clearInterval(countdownInterval);
    }

    function autoLogout() {
        clearInterval(countdownInterval);
        window.location.href = '/Account/Login?expired=1';
    }

    function extendSession() {
        var token = getToken();
        fetch('/Account/ExtendSession', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/x-www-form-urlencoded',
                'RequestVerificationToken': token
            },
            body: '__RequestVerificationToken=' + encodeURIComponent(token)
        })
        .then(function (r) { return r.json(); })
        .then(function (data) {
            if (data && data.success) {
                hideWarning();
                resetTimers();
            } else {
                window.location.href = '/Account/Login';
            }
        })
        .catch(function () {
            window.location.href = '/Account/Login';
        });
    }

    if (btnExtend) btnExtend.addEventListener('click', extendSession);

    // Activity tracking with throttle
    var throttle = false;
    ['click', 'keypress', 'mousemove', 'touchstart'].forEach(function (evt) {
        document.addEventListener(evt, function () {
            if (!throttle && bannerEl.classList.contains('hidden')) {
                throttle = true;
                resetTimers();
                setTimeout(function () { throttle = false; }, 10000);
            }
        }, { passive: true });
    });

    resetTimers();
})();
