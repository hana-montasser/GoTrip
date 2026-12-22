/* Trip planner: destinations come from XML, flights/hotels from JSON. */
(function () {
    const state = {
        destination: null,
        flight: null,
        hotel: null,
        days: {}
    };

    const list = document.getElementById("destination-options-list");
    if (!list) {
        return;
    }

    function nights() {
        const start = document.getElementById("start-date").value;
        const end = document.getElementById("end-date").value;
        if (!start || !end) {
            return 1;
        }
        const diff = (new Date(end) - new Date(start)) / (1000 * 60 * 60 * 24);
        return diff > 0 ? diff : 1;
    }

    function showStep(number) {
        [1, 2, 3, 4].forEach(function (step) {
            const section = document.getElementById("step-" + step);
            if (section) {
                section.hidden = step !== number;
            }
        });
        document.querySelectorAll("#planner-steps .step").forEach(function (el) {
            el.classList.toggle("active", el.getAttribute("data-step") === String(number));
        });
        window.scrollTo({ top: 0, behavior: "smooth" });
    }

    function updateSummary() {
        document.getElementById("sum-destination").textContent = state.destination ? state.destination.name : "—";
        const start = document.getElementById("start-date").value;
        const end = document.getElementById("end-date").value;
        document.getElementById("sum-dates").textContent = start && end ? start + " → " + end : "—";
        const travelers = Number(document.getElementById("travelers").value || 1);
        document.getElementById("sum-travelers").textContent = String(travelers);
        document.getElementById("sum-flight").textContent = state.flight ? GoTrip.money(state.flight.price) : "—";
        document.getElementById("sum-hotel").textContent = state.hotel ? GoTrip.money(state.hotel.price) : "—";

        let activityTotal = 0;
        Object.keys(state.days).forEach(function (day) {
            state.days[day].forEach(function (activity) {
                activityTotal += Number(activity.price || 0);
            });
        });
        document.getElementById("sum-activities").textContent = GoTrip.money(activityTotal);

        const flightTotal = state.flight ? Number(state.flight.price) * travelers : 0;
        const hotelTotal = state.hotel ? Number(state.hotel.price) * nights() : 0;
        document.getElementById("sum-total").textContent = GoTrip.money(flightTotal + hotelTotal + activityTotal);
    }

    function parseDestinations(xmlText) {
        const xml = new DOMParser().parseFromString(xmlText, "application/xml");
        const nodes = xml.querySelectorAll("destination");
        const items = [];
        nodes.forEach(function (node) {
            const activities = [];
            node.querySelectorAll("activities > activity").forEach(function (act) {
                activities.push({
                    id: text(act, "id"),
                    name: text(act, "name"),
                    category: text(act, "category"),
                    duration: text(act, "duration"),
                    price: Number(text(act, "price") || 0),
                    description: text(act, "description"),
                    image: text(act, "image")
                });
            });
            items.push({
                id: text(node, "id"),
                name: text(node, "name"),
                country: text(node, "country"),
                type: text(node, "type"),
                budget: text(node, "budget"),
                dailyBudget: text(node, "dailyBudget"),
                image: text(node, "image"),
                description: text(node, "description"),
                activities: activities
            });
        });
        return items;
    }

    function text(node, tag) {
        const el = node.querySelector(tag);
        return el ? el.textContent : "";
    }

    function renderDestinations(items) {
        list.innerHTML = items.map(function (item) {
            return '<button class="destination-suggestion" type="button" data-id="' + GoTrip.escape(item.id) + '">' +
                '<img src="' + GoTrip.escape(item.image) + '" alt="' + GoTrip.escape(item.name) + '" />' +
                "<div><strong>" + GoTrip.escape(item.name) + "</strong><small>" + GoTrip.escape(item.country) + " · " + GoTrip.escape(item.type) + "</small></div></button>";
        }).join("");

        list.querySelectorAll(".destination-suggestion").forEach(function (button) {
            button.addEventListener("click", function () {
                list.querySelectorAll(".destination-suggestion").forEach(function (el) { el.classList.remove("selected"); });
                button.classList.add("selected");
                state.destination = items.find(function (item) { return item.id === button.getAttribute("data-id"); });
                state.flight = null;
                state.hotel = null;
                state.days = {};
                updateSummary();
            });
        });

        const preset = GoTrip.query("destinationId");
        if (preset) {
            const match = items.find(function (item) { return item.id === preset; });
            if (match) {
                const button = list.querySelector('[data-id="' + match.id + '"]');
                if (button) {
                    button.click();
                }
            }
        }
    }

    fetch("/Api/DestinationsXml")
        .then(function (response) { return response.text(); })
        .then(function (xmlText) {
            renderDestinations(parseDestinations(xmlText));
        })
        .catch(function () {
            document.getElementById("step-1-error").textContent = "Could not load destinations from XML.";
        });

    function renderFlights(items) {
        const box = document.getElementById("flight-options");
        if (!items.length) {
            box.innerHTML = "<p>No sample flights for this city.</p>";
            return;
        }
        box.innerHTML = items.map(function (item) {
            return '<label class="choice-card"><img src="' + GoTrip.escape(item.image) + '" alt="" /><div class="choice-description"><span class="tag">' + GoTrip.escape(item.stops) + "</span><h3>" + GoTrip.escape(item.airline) + "</h3><p>" + GoTrip.escape(item.from) + " → " + GoTrip.escape(item.to) + "</p><p>" + GoTrip.escape(item.depart) + " – " + GoTrip.escape(item.arrive) + " · " + GoTrip.escape(item.duration) + '</p></div><div class="choice-action"><div class="price">' + GoTrip.money(item.price) + "</div><input type=\"radio\" name=\"flight\" value=\"" + GoTrip.escape(item.id) + "\" /></div></label>";
        }).join("");
        box.querySelectorAll("input[name=flight]").forEach(function (input) {
            input.addEventListener("change", function () {
                state.flight = items.find(function (item) { return item.id === input.value; });
                updateSummary();
            });
        });
    }

    function renderHotels(items) {
        const box = document.getElementById("hotel-options");
        if (!items.length) {
            box.innerHTML = "<p>No sample hotels for this city.</p>";
            return;
        }
        box.innerHTML = items.map(function (item) {
            return '<label class="choice-card"><img src="' + GoTrip.escape(item.image) + '" alt="" /><div class="choice-description"><span class="tag">' + GoTrip.escape(item.tag) + "</span><h3>" + GoTrip.escape(item.name) + "</h3><p>" + GoTrip.escape(item.city) + " · " + item.stars + " stars</p><p>" + GoTrip.escape(item.features) + '</p></div><div class="choice-action"><div class="price">' + GoTrip.money(item.price) + "<small>per night</small></div><input type=\"radio\" name=\"hotel\" value=\"" + GoTrip.escape(item.id) + "\" /></div></label>";
        }).join("");
        box.querySelectorAll("input[name=hotel]").forEach(function (input) {
            input.addEventListener("change", function () {
                state.hotel = items.find(function (item) { return item.id === input.value; });
                updateSummary();
            });
        });
    }

    function renderDays() {
        const count = nights();
        const box = document.getElementById("day-list");
        const activities = state.destination.activities || [];
        let html = "";
        for (let day = 1; day <= count; day += 1) {
            if (!state.days[day]) {
                state.days[day] = [];
            }
            html += '<article class="day-card"><div class="day-title"><h3>Day ' + day + '</h3></div><div class="selected-activities" id="selected-' + day + '"></div><div class="activity-picker"><h4>Add an activity</h4><div class="activity-grid">';
            activities.forEach(function (activity) {
                html += '<article class="activity-card"><img src="' + GoTrip.escape(activity.image) + '" alt="" /><div class="card-body"><span class="tag">' + GoTrip.escape(activity.category) + "</span><h3>" + GoTrip.escape(activity.name) + "</h3><p>" + GoTrip.escape(activity.description) + "</p><p class=\"muted\">" + GoTrip.escape(activity.duration) + " · " + (activity.price ? GoTrip.money(activity.price) : "Free") + '</p><button class="btn btn-outline btn-small" type="button" data-add="' + GoTrip.escape(activity.id) + '" data-day="' + day + '">Add</button></div></article>';
            });
            html += "</div></div></article>";
        }
        box.innerHTML = html;
        box.querySelectorAll("[data-add]").forEach(function (button) {
            button.addEventListener("click", function () {
                const day = Number(button.getAttribute("data-day"));
                const activity = activities.find(function (item) { return item.id === button.getAttribute("data-add"); });
                if (!activity) {
                    return;
                }
                const already = state.days[day].some(function (item) { return item.id === activity.id; });
                if (already) {
                    return;
                }
                state.days[day].push(activity);
                drawSelected(day);
                updateSummary();
            });
        });
        Object.keys(state.days).forEach(function (day) { drawSelected(Number(day)); });
    }

    function drawSelected(day) {
        const box = document.getElementById("selected-" + day);
        if (!box) {
            return;
        }
        if (!state.days[day].length) {
            box.innerHTML = "<p class=\"muted\">No activities yet for this day.</p>";
            return;
        }
        box.innerHTML = state.days[day].map(function (activity) {
            return '<div class="selected-activity"><img src="' + GoTrip.escape(activity.image) + '" alt="" /><div><strong>' + GoTrip.escape(activity.name) + "</strong><p>" + GoTrip.escape(activity.duration) + '</p></div><button class="remove" type="button" data-remove="' + GoTrip.escape(activity.id) + '" data-day="' + day + '">×</button></div>';
        }).join("");
        box.querySelectorAll("[data-remove]").forEach(function (button) {
            button.addEventListener("click", function () {
                const currentDay = Number(button.getAttribute("data-day"));
                state.days[currentDay] = state.days[currentDay].filter(function (item) { return item.id !== button.getAttribute("data-remove"); });
                drawSelected(currentDay);
                updateSummary();
            });
        });
    }

    document.getElementById("to-step-2").addEventListener("click", function () {
        const error = document.getElementById("step-1-error");
        error.textContent = "";
        const start = document.getElementById("start-date").value;
        const end = document.getElementById("end-date").value;
        const travelers = Number(document.getElementById("travelers").value || 0);
        if (!state.destination) {
            error.textContent = "Please choose a destination.";
            return;
        }
        if (!start || !end) {
            error.textContent = "Please choose start and end dates.";
            return;
        }
        if (new Date(end) < new Date(start)) {
            error.textContent = "The end date must be after the start date.";
            return;
        }
        if (travelers < 1 || travelers > 10) {
            error.textContent = "Number of travellers must be between 1 and 10.";
            return;
        }
        updateSummary();
        fetch("/Api/FlightsJson?destinationId=" + encodeURIComponent(state.destination.id))
            .then(function (response) { return response.json(); })
            .then(function (items) {
                renderFlights(items);
                showStep(2);
            })
            .catch(function () {
                error.textContent = "Could not load flights.";
            });
    });

    document.getElementById("to-step-3").addEventListener("click", function () {
        const error = document.getElementById("step-2-error");
        error.textContent = "";
        if (!state.flight) {
            error.textContent = "Please choose a flight.";
            return;
        }
        fetch("/Api/HotelsJson?destinationId=" + encodeURIComponent(state.destination.id))
            .then(function (response) { return response.json(); })
            .then(function (items) {
                renderHotels(items);
                showStep(3);
            })
            .catch(function () {
                error.textContent = "Could not load hotels.";
            });
    });

    document.getElementById("to-step-4").addEventListener("click", function () {
        const error = document.getElementById("step-3-error");
        error.textContent = "";
        if (!state.hotel) {
            error.textContent = "Please choose a hotel.";
            return;
        }
        renderDays();
        showStep(4);
    });

    document.getElementById("back-1").addEventListener("click", function () { showStep(1); });
    document.getElementById("back-2").addEventListener("click", function () { showStep(2); });
    document.getElementById("back-3").addEventListener("click", function () { showStep(3); });
    ["start-date", "end-date", "travelers"].forEach(function (id) {
        document.getElementById(id).addEventListener("change", updateSummary);
    });

    document.getElementById("save-trip").addEventListener("click", function () {
        const error = document.getElementById("step-4-error");
        error.textContent = "";
        const days = [];
        Object.keys(state.days).forEach(function (day) {
            days.push({
                day: Number(day),
                activityIds: state.days[day].map(function (item) { return item.id; })
            });
        });
        if (document.body.getAttribute("data-logged-in") !== "1") {
            location.href = "/Account/Login?ReturnUrl=" + encodeURIComponent(location.pathname + location.search);
            return;
        }
        fetch("/Api/SaveTrip", {
            method: "POST",
            headers: {
                "Content-Type": "application/json",
                "RequestVerificationToken": GoTrip.token()
            },
            body: JSON.stringify({
                destinationId: state.destination.id,
                startDate: document.getElementById("start-date").value,
                endDate: document.getElementById("end-date").value,
                travelers: Number(document.getElementById("travelers").value),
                flightId: state.flight.id,
                hotelId: state.hotel.id,
                days: days
            })
        })
            .then(function (response) { return response.json().then(function (data) { return { ok: response.ok, status: response.status, data: data }; }); })
            .then(function (result) {
                if (result.status === 401) {
                    location.href = (result.data && result.data.loginUrl) || "/Account/Login";
                    return;
                }
                if (!result.ok) {
                    error.textContent = result.data.message || "Could not save the trip.";
                    return;
                }
                GoTrip.toast("Trip saved.");
                location.href = result.data.url;
            })
            .catch(function () {
                error.textContent = "Could not save the trip. Please try again.";
            });
    });
})();
