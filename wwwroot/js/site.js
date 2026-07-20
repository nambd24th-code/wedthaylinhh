// General site scripts (kept intentionally minimal, forms mostly post to the server).
document.addEventListener('DOMContentLoaded', function () {
    // Auto-dismiss success alerts after 4s
    document.querySelectorAll('.alert-success').forEach(function (el) {
        setTimeout(function () {
            el.style.transition = 'opacity .4s';
            el.style.opacity = '0';
            setTimeout(function () { el.remove(); }, 400);
        }, 4000);
    });
});
