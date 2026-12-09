window.vicinity = {
    isDesktopWidth: () => window.matchMedia('(min-width: 641px)').matches,
    copyText: (text) => navigator.clipboard.writeText(text),

    getCurrentPosition: function () {
        return new Promise(function (resolve) {
            if (!navigator.geolocation) {
                resolve(null);
                return;
            }
            navigator.geolocation.getCurrentPosition(
                function (pos) {
                    resolve({ latitude: pos.coords.latitude, longitude: pos.coords.longitude });
                },
                function () {
                    // Permission denied, timed out, or position unavailable - caller falls
                    // back to the default (non-location-scoped) event list.
                    resolve(null);
                },
                { timeout: 8000, maximumAge: 300000 }
            );
        });
    },

    _maps: {},

    // Leaflet (script + stylesheet) is only fetched the first time a map is actually shown, so
    // app startup never waits on a third-party CDN - a real cost on slow mobile connections.
    _leafletPromise: null,
    loadLeaflet: function () {
        if (typeof L !== 'undefined') return Promise.resolve();
        if (this._leafletPromise) return this._leafletPromise;
        var self = this;
        this._leafletPromise = new Promise(function (resolve, reject) {
            var css = document.createElement('link');
            css.rel = 'stylesheet';
            css.href = 'https://unpkg.com/leaflet@1.9.4/dist/leaflet.css';
            document.head.appendChild(css);
            var script = document.createElement('script');
            script.src = 'https://unpkg.com/leaflet@1.9.4/dist/leaflet.js';
            script.onload = function () { resolve(); };
            script.onerror = function () { self._leafletPromise = null; reject(new Error('Leaflet failed to load')); };
            document.head.appendChild(script);
        });
        return this._leafletPromise;
    },

    renderMap: async function (elementId, markers) {
        try { await this.loadLeaflet(); } catch (e) { return; }
        if (typeof L === 'undefined') return;
        var el = document.getElementById(elementId);
        if (!el || this._maps[elementId]) return;

        var map = L.map(elementId);
        L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
            maxZoom: 19,
            attribution: '&copy; OpenStreetMap contributors'
        }).addTo(map);

        this._maps[elementId] = { map: map, markerLayer: L.layerGroup().addTo(map) };
        this._plotMarkers(elementId, markers);
    },

    updateMarkers: function (elementId, markers) {
        if (!this._maps[elementId]) {
            this.renderMap(elementId, markers);
            return;
        }
        this._plotMarkers(elementId, markers);
    },

    _plotMarkers: function (elementId, markers) {
        var entry = this._maps[elementId];
        if (!entry) return;

        entry.markerLayer.clearLayers();

        var bounds = [];
        (markers || []).forEach(function (m) {
            var icon = L.divIcon({
                className: '',
                html: '<div style="width:16px;height:16px;border-radius:50%;background:' + m.color +
                      ';border:2px solid white;box-shadow:0 0 0 2px ' + m.color + ';"></div>',
                iconSize: [16, 16]
            });
            var marker = L.marker([m.lat, m.lng], { icon: icon });
            if (m.popup) marker.bindPopup(m.popup);
            marker.addTo(entry.markerLayer);
            bounds.push([m.lat, m.lng]);
        });

        if (bounds.length === 1) {
            entry.map.setView(bounds[0], 13);
        } else if (bounds.length > 1) {
            entry.map.fitBounds(bounds, { padding: [30, 30] });
        } else {
            entry.map.setView([20, 0], 2);
        }
    },

    destroyMap: function (elementId) {
        var entry = this._maps[elementId];
        if (entry) {
            entry.map.remove();
            delete this._maps[elementId];
        }
    }
};
