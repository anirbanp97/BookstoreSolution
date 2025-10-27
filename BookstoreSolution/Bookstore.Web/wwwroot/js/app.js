(function () {
    $.ajaxSetup({
        contentType: 'application/json; charset=utf-8',
        dataType: 'json'
    });

    window.apiBaseUrl = function () {
        return $('meta[name="api-base-url"]').attr('content') || window.location.origin;
    };
})();
