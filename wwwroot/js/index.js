/* Home page: the search form already submits to Destinations. */
(function () {
    const form = document.getElementById("home-search");
    if (!form) {
        return;
    }
    form.addEventListener("submit", function () {
        // The browser sends q, type and budget to /Destinations.
    });
})();
