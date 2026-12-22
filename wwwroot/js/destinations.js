/* Destinations page: live filter using JSON from the server. */
(function () {
    const form = document.getElementById("destination-filter");
    const results = document.getElementById("destination-results");
    if (!form || !results) {
        return;
    }

    function load() {
        const params = new URLSearchParams();
        const q = document.getElementById("filter-q").value;
        const type = document.getElementById("filter-type").value;
        const budget = document.getElementById("filter-budget").value;
        if (q) {
            params.set("q", q);
        }
        if (type) {
            params.set("type", type);
        }
        if (budget) {
            params.set("budget", budget);
        }

        fetch("/Api/DestinationsJson?" + params.toString())
            .then(function (response) { return response.json(); })
            .then(function (items) {
                if (!items.length) {
                    results.innerHTML = '<div class="empty-state" style="grid-column:1/-1"><h3>No places match those filters.</h3><p>Try another city name, or clear the filters.</p></div>';
                    return;
                }
                results.innerHTML = items.map(GoTrip.destinationCard).join("");
                GoTrip.bindFavorites(results);
            })
            .catch(function () {
                GoTrip.toast("Could not load destinations. The page list is still available.");
            });
    }

    form.addEventListener("submit", function (event) {
        event.preventDefault();
        load();
    });
})();
