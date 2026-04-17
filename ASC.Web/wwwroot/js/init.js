(function ($) {
    $(function () {
        $('.sidenav').sidenav();
        $('.parallax').parallax();
    });

    // Block browser back/forward navigation
    history.pushState(null, document.title, location.href);
    window.addEventListener('popstate', function () {
        history.pushState(null, document.title, location.href);
    });

    // Block right-click context menu
    document.addEventListener('contextmenu', function (e) {
        e.preventDefault();
    });
})(jQuery);
