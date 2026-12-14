// Ubicación del dispositivo (GPS del celular / ubicación del navegador).
window.coloniaGeo = {
    obtener: function () {
        return new Promise(function (resolve, reject) {
            if (!navigator.geolocation) {
                reject("Este dispositivo no soporta geolocalización.");
                return;
            }

            navigator.geolocation.getCurrentPosition(
                function (pos) {
                    resolve({
                        lat: pos.coords.latitude,
                        lng: pos.coords.longitude,
                        accuracy: pos.coords.accuracy || 0
                    });
                },
                function (err) {
                    var msg = "No se pudo obtener la ubicación.";
                    if (err && err.code === 1) msg = "Permiso de ubicación denegado.";
                    else if (err && err.code === 2) msg = "Ubicación no disponible.";
                    else if (err && err.code === 3) msg = "Se agotó el tiempo para obtener la ubicación.";
                    reject(msg);
                },
                { enableHighAccuracy: true, timeout: 20000, maximumAge: 0 }
            );
        });
    }
};
