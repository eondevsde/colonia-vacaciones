// Subida de comprobantes: comprime la foto en el navegador y la envía por HTTP
// (así no pasa por SignalR y no se cae el circuito con fotos grandes).
window.coloniaComprobante = {
    _ref: null,
    _bound: false,
    _inputId: "comprobanteFileInput",
    _blob: null,
    _nombre: null,
    _tipo: null,

    init: function (dotnetRef, inputId) {
        this._ref = dotnetRef;
        if (inputId) this._inputId = inputId;
        if (this._bound) return;

        document.addEventListener("change", function (e) {
            var input = e.target;
            if (!input || input.id !== window.coloniaComprobante._inputId) return;
            window.coloniaComprobante._procesar(input);
        });

        this._bound = true;
    },

    _procesar: async function (input) {
        var file = input.files && input.files[0];
        if (!file) return;

        var ref = window.coloniaComprobante._ref;

        try {
            var tipo = file.type || "application/octet-stream";
            var esImagen = /^image\//i.test(file.type || "") ||
                           /\.(jpe?g|png|webp|gif|bmp|heic|heif)$/i.test(file.name || "");

            if (esImagen) {
                try {
                    window.coloniaComprobante._blob = await window.coloniaComprobante._comprimirBlob(file);
                    window.coloniaComprobante._nombre = window.coloniaComprobante._cambiarExt(file.name, "jpg");
                    window.coloniaComprobante._tipo = "image/jpeg";
                } catch (e) {
                    window.coloniaComprobante._blob = file;
                    window.coloniaComprobante._nombre = file.name;
                    window.coloniaComprobante._tipo = tipo;
                }
            } else {
                window.coloniaComprobante._blob = file;
                window.coloniaComprobante._nombre = file.name;
                window.coloniaComprobante._tipo = tipo;
            }

            var preview = null;
            if (window.coloniaComprobante._tipo && window.coloniaComprobante._tipo.indexOf("image/") === 0) {
                try { preview = await window.coloniaComprobante._crearMiniatura(window.coloniaComprobante._blob); }
                catch (e) { preview = null; }
            }

            await ref.invokeMethodAsync("ArchivoListo",
                window.coloniaComprobante._nombre,
                window.coloniaComprobante._blob.size,
                window.coloniaComprobante._tipo,
                preview);
        } catch (err) {
            try {
                await ref.invokeMethodAsync("ErrorArchivo",
                    "No se pudo preparar el archivo: " + (err && err.message ? err.message : err));
            } catch (ignored) { }
        } finally {
            input.value = "";
        }
    },

    _cambiarExt: function (nombre, ext) {
        var base = (nombre || "comprobante").replace(/\.[^.]+$/, "");
        return base + "." + ext;
    },

    _crearMiniatura: function (blob) {
        return new Promise(function (resolve, reject) {
            var url = URL.createObjectURL(blob);
            var img = new Image();

            img.onload = function () {
                try {
                    var max = 220;
                    var w = img.naturalWidth || img.width;
                    var h = img.naturalHeight || img.height;
                    var escala = Math.min(1, max / Math.max(w, h));
                    var canvas = document.createElement("canvas");
                    canvas.width = Math.max(1, Math.round(w * escala));
                    canvas.height = Math.max(1, Math.round(h * escala));
                    canvas.getContext("2d").drawImage(img, 0, 0, canvas.width, canvas.height);
                    URL.revokeObjectURL(url);
                    resolve(canvas.toDataURL("image/jpeg", 0.72));
                } catch (e) {
                    URL.revokeObjectURL(url);
                    reject(e);
                }
            };

            img.onerror = function () {
                URL.revokeObjectURL(url);
                reject(new Error("no se pudo crear la miniatura"));
            };

            img.src = url;
        });
    },

    _comprimirBlob: function (file) {
        return new Promise(function (resolve, reject) {
            var url = URL.createObjectURL(file);
            var img = new Image();

            img.onload = function () {
                try {
                    var max = 1600;
                    var w = img.naturalWidth || img.width;
                    var h = img.naturalHeight || img.height;
                    var escala = Math.min(1, max / Math.max(w, h));

                    var canvas = document.createElement("canvas");
                    canvas.width = Math.round(w * escala);
                    canvas.height = Math.round(h * escala);
                    canvas.getContext("2d").drawImage(img, 0, 0, canvas.width, canvas.height);

                    URL.revokeObjectURL(url);

                    canvas.toBlob(function (blob) {
                        blob ? resolve(blob) : reject(new Error("no se pudo comprimir la imagen"));
                    }, "image/jpeg", 0.82);
                } catch (e) {
                    URL.revokeObjectURL(url);
                    reject(e);
                }
            };

            img.onerror = function () {
                URL.revokeObjectURL(url);
                reject(new Error("formato de imagen no soportado por el navegador"));
            };

            img.src = url;
        });
    },

    enviar: async function (payload) {
        var ref = window.coloniaComprobante._ref;

        if (!window.coloniaComprobante._blob) {
            await ref.invokeMethodAsync("SubidaCompletada", false, "No hay archivo preparado.");
            return;
        }

        var fd = new FormData();
        fd.append("archivo", window.coloniaComprobante._blob, window.coloniaComprobante._nombre);
        fd.append("cuil", payload.cuil || "");
        fd.append("titular", payload.titular || "");
        fd.append("eventoId", String(payload.eventoId || 0));
        fd.append("inscripciones", payload.inscripciones || "");

        try {
            var r = await fetch("/api/comprobantes/subir", { method: "POST", body: fd });

            if (r.ok) {
                window.coloniaComprobante._blob = null;
                window.coloniaComprobante._nombre = null;
                window.coloniaComprobante._tipo = null;
                await ref.invokeMethodAsync("SubidaCompletada", true, "");
                return;
            }

            var detalle = null;
            try { detalle = await r.json(); } catch (e) { }
            await ref.invokeMethodAsync("SubidaCompletada", false,
                (detalle && detalle.error) ? detalle.error : ("Error " + r.status));
        } catch (err) {
            await ref.invokeMethodAsync("SubidaCompletada", false,
                "No se pudo enviar: " + (err && err.message ? err.message : err));
        }
    },

    abrir: function (inputId) {
        var input = document.getElementById(inputId || this._inputId);
        if (input) input.click();
    },

    limpiar: function () {
        this._blob = null;
        this._nombre = null;
        this._tipo = null;
        var input = document.getElementById(this._inputId);
        if (input) input.value = "";
    }
};
