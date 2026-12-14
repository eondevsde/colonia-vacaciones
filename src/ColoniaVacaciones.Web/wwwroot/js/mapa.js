window.mapa = (function () {
    let map = null;
    let marker = null;
    let dotnetRef = null;
    let viewbox = '';

    function iniciar(id, queries, vb, lat0, lng0, ref) {
        dotnetRef = ref;
        viewbox = vb || '';
        const el = document.getElementById(id);
        if (!el || typeof L === 'undefined') return;

        if (map) { map.remove(); map = null; }
        marker = null;

        const inicial = (lat0 && lng0) ? [lat0, lng0] : [-27.7357, -64.2434];
        map = L.map(id).setView(inicial, (lat0 && lng0) ? 17 : 13);

        L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
            maxZoom: 19,
            attribution: '© OpenStreetMap'
        }).addTo(map);

        map.on('click', function (e) {
            ponerMarcador(e.latlng.lat, e.latlng.lng, 'Ubicación seleccionada manualmente.');
        });

        setTimeout(function () { map.invalidateSize(); }, 200);

        if (lat0 && lng0) {
            ponerMarcador(lat0, lng0, 'Ubicación guardada previamente.');
        } else {
            geocodificar(queries || [], 0);
        }
    }

    function ponerMarcador(lat, lng, msg) {
        if (!map) return;
        if (marker) map.removeLayer(marker);
        marker = L.marker([lat, lng]).addTo(map);
        map.setView([lat, lng], 17);
        if (dotnetRef) dotnetRef.invokeMethodAsync('ActualizarUbicacion', lat, lng, msg);
    }

    function ubicar(lat, lng) {
        if (!map) return;
        if (marker) map.removeLayer(marker);
        marker = L.marker([lat, lng]).addTo(map);
        map.setView([lat, lng], 17);
        if (dotnetRef) dotnetRef.invokeMethodAsync('ActualizarUbicacion', lat, lng, 'Coordenadas cargadas desde Google Maps.');
    }

    function geocodificar(queries, idx) {
        if (!dotnetRef) return;

        if (!queries || idx >= queries.length) {
            dotnetRef.invokeMethodAsync('ActualizarUbicacion', null, null, 'No se encontró la dirección. Tocá el mapa para ubicar la casa.');
            return;
        }

        const q = queries[idx];
        if (!q) { geocodificar(queries, idx + 1); return; }

        const url = 'https://nominatim.openstreetmap.org/search?format=json&limit=1'
            + (viewbox ? ('&bounded=1&viewbox=' + encodeURIComponent(viewbox)) : '')
            + '&q=' + encodeURIComponent(q);

        fetch(url, { headers: { 'Accept': 'application/json' } })
            .then(function (r) { return r.json(); })
            .then(function (data) {
                if (data && data.length > 0) {
                    const lat = parseFloat(data[0].lat);
                    const lng = parseFloat(data[0].lon);
                    ponerMarcador(lat, lng, 'Encontrado: ' + q + '. Si no es exacta, tocá el mapa o pegá el link de Google Maps.');
                } else {
                    geocodificar(queries, idx + 1);
                }
            })
            .catch(function () { geocodificar(queries, idx + 1); });
    }

    return { iniciar, ubicar };
})();
