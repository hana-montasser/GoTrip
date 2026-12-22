/* Shared helpers used on every GoTrip page. */
const GoTrip = {
    token: function () {
        const meta = document.querySelector('meta[name="request-verification-token"]');
        return meta ? meta.content : "";
    },
    money: function (value) {
        return "$" + Number(value).toLocaleString("en-US");
    },
    query: function (name) {
        return new URLSearchParams(location.search).get(name);
    },
    escape: function (value) {
        return String(value ?? "")
            .replace(/&/g, "&amp;")
            .replace(/</g, "&lt;")
            .replace(/"/g, "&quot;");
    },
    toast: function (message) {
        const element = document.getElementById("toast");
        if (!element) {
            return;
        }
        element.textContent = message;
        element.classList.add("show");
        clearTimeout(GoTrip.toastTimer);
        GoTrip.toastTimer = setTimeout(function () {
            element.classList.remove("show");
        }, 2600);
    },
    destinationCard: function (item) {
        const saved = item.isFavorite;
        const name = GoTrip.escape(item.name);
        const country = GoTrip.escape(item.country);
        const type = GoTrip.escape(item.type);
        const id = GoTrip.escape(item.id);
        const image = GoTrip.escape(item.image);
        return '<article class="destination-card"><img src="' + image + '" alt="' + name + '" loading="lazy" /><div class="destination-info"><p>' + country + " · " + type + '</p><h3>' + name + '</h3><a class="btn btn-gold btn-small" href="/Destinations/Details/' + encodeURIComponent(item.id) + '">Explore ↗</a><button class="favorite-toggle" data-favorite="' + id + '" type="button" aria-label="' + (saved ? "Remove " : "Save ") + name + '">' + (saved ? "♥" : "♡") + "</button></div></article>";
    },
    bindFavorites: function (scope) {
        (scope || document).querySelectorAll("[data-favorite]").forEach(function (button) {
            button.addEventListener("click", function () {
                if (document.body.getAttribute("data-logged-in") !== "1") {
                    location.href = "/Account/Login?ReturnUrl=" + encodeURIComponent(location.pathname + location.search);
                    return;
                }
                fetch("/Api/Favorite", {
                    method: "POST",
                    headers: {
                        "Content-Type": "application/json",
                        "RequestVerificationToken": GoTrip.token()
                    },
                    body: JSON.stringify({ destinationId: button.getAttribute("data-favorite") })
                })
                    .then(function (response) {
                        return response.json().then(function (data) {
                            return { status: response.status, data: data };
                        });
                    })
                    .then(function (result) {
                        if (!result) {
                            return;
                        }
                        if (result.status === 401) {
                            location.href = (result.data && result.data.loginUrl) || "/Account/Login";
                            return;
                        }
                        const data = result.data;
                        if (!data.ok) {
                            GoTrip.toast(data.message || "Could not update saved places.");
                            return;
                        }
                        button.textContent = data.saved ? "♥" : "♡";
                        if (button.classList.contains("btn")) {
                            button.textContent = data.saved ? "♥ Saved" : "♡ Save place";
                        }
                        GoTrip.toast(data.message);
                    })
                    .catch(function () {
                        GoTrip.toast("Could not update saved places.");
                    });
            });
        });
    }
};

const navToggle = document.getElementById("nav-toggle");
if (navToggle) {
    navToggle.addEventListener("click", function () {
        document.getElementById("nav-links").classList.toggle("open");
    });
}

document.addEventListener("DOMContentLoaded", function () {
    GoTrip.bindFavorites(document);
});

/* Resolve wiki: / commons: / photo: image keys to real photographs. */
const GoTripWikiImages = (function () {
    const cache = new Map();
    const usedSources = new Set();
    const FALLBACK = "/assets/images/image-fallback.svg";

    function commonsSearch(query) {
        const params = new URLSearchParams({
            action: "query",
            generator: "search",
            gsrsearch: query,
            gsrnamespace: "6",
            gsrlimit: "18",
            prop: "imageinfo",
            iiprop: "url|mime",
            iiurlwidth: "1000",
            format: "json",
            origin: "*"
        });
        return fetch("https://commons.wikimedia.org/w/api.php?" + params.toString())
            .then(function (r) {
                if (!r.ok) {
                    throw new Error("Commons search failed");
                }
                return r.json();
            })
            .then(function (data) {
                return Object.values(data.query && data.query.pages ? data.query.pages : {})
                    .map(function (page) { return page.imageinfo && page.imageinfo[0]; })
                    .filter(function (info) { return info && /^image\/(jpeg|png|webp)$/i.test(info.mime || ""); })
                    .map(function (info) { return info.thumburl || info.url; })
                    .filter(Boolean);
            });
    }

    function openverseSearch(query) {
        const params = new URLSearchParams({ q: query, page_size: "20" });
        return fetch("https://api.openverse.org/v1/images/?" + params.toString())
            .then(function (r) {
                if (!r.ok) {
                    throw new Error("Openverse search failed");
                }
                return r.json();
            })
            .then(function (data) {
                return (data.results || [])
                    .map(function (item) { return item.thumbnail || item.url; })
                    .filter(Boolean);
            });
    }

    async function candidatesFor(title, alt) {
        const queries = [...new Set([title, alt, title + " landmark", title + " travel"].filter(Boolean))];
        const all = [];
        for (const query of queries) {
            try {
                all.push.apply(all, await commonsSearch(query));
            } catch (e) { }
            if (all.length >= 18) {
                break;
            }
        }
        if (all.length < 3) {
            for (const query of queries.slice(0, 2)) {
                try {
                    all.push.apply(all, await openverseSearch(query));
                } catch (e) { }
                if (all.length >= 18) {
                    break;
                }
            }
        }
        return [...new Set(all)];
    }

    async function resolve(img) {
        const raw = img.getAttribute("src") || "";
        if ((!raw.startsWith("wiki:") && !raw.startsWith("commons:") && !raw.startsWith("photo:")) || img.dataset.wikiLoading === "1") {
            return;
        }
        const isCuratedCommons = raw.startsWith("commons:");
        const isDirectPhoto = raw.startsWith("photo:");
        const title = raw.slice(isCuratedCommons ? 8 : (isDirectPhoto ? 6 : 5)).trim();
        if (isDirectPhoto) {
            img.dataset.wikiLoading = "1";
            img.src = title;
            img.onerror = function () {
                img.onerror = null;
                img.src = FALLBACK;
            };
            return;
        }
        if (isCuratedCommons) {
            img.dataset.wikiLoading = "1";
            img.src = "https://commons.wikimedia.org/wiki/Special:Redirect/file/" + encodeURIComponent(title).replace(/%20/g, "_");
            img.onerror = function () {
                img.onerror = null;
                img.src = FALLBACK;
            };
            return;
        }
        if (!title) {
            return;
        }
        img.dataset.wikiLoading = "1";
        const alt = img.getAttribute("alt") || title;
        try {
            let pending = cache.get(title);
            if (!pending) {
                pending = (async function () {
                    let articleImage = null;
                    try {
                        const response = await fetch("https://en.wikipedia.org/api/rest_v1/page/summary/" + encodeURIComponent(title.replace(/ /g, "_")));
                        if (response.ok) {
                            const data = await response.json();
                            articleImage = (data.originalimage && data.originalimage.source) || (data.thumbnail && data.thumbnail.source) || null;
                        }
                    } catch (e) { }
                    const extra = await candidatesFor(title, alt);
                    return articleImage ? [articleImage].concat(extra) : extra;
                })();
                cache.set(title, pending);
            }
            const choices = await pending;
            const selected = choices.find(function (url) { return !usedSources.has(url); });
            if (!selected) {
                throw new Error("No unique photograph found");
            }
            usedSources.add(selected);
            img.src = selected;
            img.onerror = function () {
                const next = choices.find(function (url) { return !usedSources.has(url); });
                if (next) {
                    usedSources.add(next);
                    img.src = next;
                } else {
                    img.onerror = null;
                    img.src = FALLBACK;
                }
            };
        } catch (error) {
            img.src = FALLBACK;
            img.alt = alt + " (photograph temporarily unavailable)";
        }
    }

    function scan(root) {
        root = root || document;
        if (root.matches && root.matches('img[src^="wiki:"], img[src^="commons:"], img[src^="photo:"]')) {
            resolve(root);
        }
        if (root.querySelectorAll) {
            root.querySelectorAll('img[src^="wiki:"], img[src^="commons:"], img[src^="photo:"]').forEach(resolve);
        }
    }

    const observer = new MutationObserver(function (records) {
        records.forEach(function (record) {
            record.addedNodes.forEach(function (node) {
                if (node.nodeType === 1) {
                    scan(node);
                }
            });
            if (record.type === "attributes" && record.target.matches && record.target.matches('img[src^="wiki:"], img[src^="commons:"], img[src^="photo:"]')) {
                record.target.dataset.wikiLoading = "";
                resolve(record.target);
            }
        });
    });
    observer.observe(document.documentElement, { childList: true, subtree: true, attributes: true, attributeFilter: ["src"] });
    document.addEventListener("DOMContentLoaded", function () { scan(); });
    scan();
    return { scan: scan };
})();
