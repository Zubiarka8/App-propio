document.addEventListener('DOMContentLoaded', function () {
    if (typeof L === 'undefined') {
        return;
    }

    var mapEl = document.getElementById('map');
    if (!mapEl) {
        return;
    }

    var locations = [
        {
            name: 'PinKIDS Akademia',
            address: 'C. Areso, 8, Bajo, 20210 Lazkao, Gipuzkoa',
            lat: 43.0342244,
            lon: -2.1854238,
        },
        {
            name: 'CEIP San Juan HLHI',
            address: 'Aralar Bidea, 8B, 20260 Errotaldea, Gipuzkoa',
            lat: 43.09983149988428,
            lon: -2.097904201246049,
        },
    ];

    var map = L.map('map', { scrollWheelZoom: false });

    L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png', {
        maxZoom: 19,
        attribution:
            '&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a> contributors',
    }).addTo(map);

    var bounds = [];
    locations.forEach(function (loc) {
        var latLng = [loc.lat, loc.lon];
        bounds.push(latLng);

        var gmapsUrl =
            'https://www.google.com/maps/dir/?api=1&destination=' +
            encodeURIComponent(loc.lat + ',' + loc.lon);

        L.marker(latLng)
            .addTo(map)
            .bindPopup(
                '<strong>' +
                    loc.name +
                    '</strong><br>' +
                    loc.address +
                    '<br><a href="' +
                    gmapsUrl +
                    '" target="_blank" rel="noopener">Abrir en Google Maps</a>'
            );
    });

    map.fitBounds(bounds, { padding: [30, 30] });
});

// Spinner control functions
function showSpinner() {
    var s = document.getElementById('global-spinner');
    if (s) {
        s.classList.add('show');
        s.setAttribute('aria-hidden', 'false');
    }
}

function hideSpinner() {
    var s = document.getElementById('global-spinner');
    if (s) {
        s.classList.remove('show');
        s.setAttribute('aria-hidden', 'true');
    }
}

// Show spinner briefly when navigating away via regular links (not external or anchors)
document.addEventListener('click', function (e) {
    var a = e.target.closest('a');
    if (!a) return;
    var href = a.getAttribute('href');
    var target = a.getAttribute('target');
    if (!href) return;
    if (href.startsWith('#')) return; // anchor
    if (href.startsWith('mailto:') || href.startsWith('tel:')) return;
    if (target && target === '_blank') return; // external, don't intercept

    // show spinner and let navigation proceed
    showSpinner();
});

// Hide spinner when page fully loaded
window.addEventListener('load', function () {
    hideSpinner();
});

// Expose functions for other scripts
window.showSpinner = showSpinner;
window.hideSpinner = hideSpinner;