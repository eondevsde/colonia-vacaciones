// Comprobante público: vista previa del archivo seleccionado.
// El envío se hace con el formulario HTML nativo (POST /api/comprobantes/subir-form).
window.coloniaComprobante = {
    _ref: null,

    init: function (dotnetRef, inputId) {
        this._ref = dotnetRef;

        var ids = ["comprobanteFileInput", "comprobanteCamaraInput"];
        for (var i = 0; i < ids.length; i++) {
            var el = document.getElementById(ids[i]);
            if (el && !el._coloniaComprobanteBound) {
                el._coloniaComprobanteBound = true;
                el.addEventListener("change", function (e) {
                    var input = e.target;
                    if (!input) return;
                    window.coloniaComprobante._procesar(input);
                });
            }
        }
    },

    _procesar: async function (input) {
        try {
            var file = input.files && input.files[0];
            if (!file) return;

            var otro = document.getElementById(input.id === "comprobanteCamaraInput"
                ? "comprobanteFileInput"
                : "comprobanteCamaraInput");
            if (otro) otro.value = "";

            var ref = window.coloniaComprobante._ref;
            if (!ref) return;

            // Primero se avanza el paso (sin esperar la miniatura). Así una foto
            // grande o un formato que el celular no pueda dibujar no frena el flujo.
            await ref.invokeMethodAsync("ArchivoListo", file.name, file.size, file.type || "", null);

            var esImagen = /^image\//i.test(file.type || "") ||
                           /\.(jpe?g|png|webp|gif|bmp|heic|heif)$/i.test(file.name || "");

            if (esImagen) {
                var preview = null;
                try {
                    var espera = new Promise(function (resolve) {
                        setTimeout(function () { resolve(null); }, 4000);
                    });
                    preview = await Promise.race([window.coloniaComprobante._crearMiniatura(file), espera]);
                } catch (e) {
                    preview = null;
                }

                if (preview) {
                    try { await ref.invokeMethodAsync("ActualizarPreview", preview); } catch (e) { }
                }
            }
        } catch (e) {
            try {
                await window.coloniaComprobante._ref.invokeMethodAsync("ErrorArchivo",
                    "No se pudo preparar el archivo. " + (e && e.message ? e.message : e));
            } catch (ignored) { }
        }
    },

    _crearMiniatura: function (file) {
        return new Promise(function (resolve, reject) {
            var url = URL.createObjectURL(file);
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

    limpiar: function () {
        var archivo = document.getElementById("comprobanteFileInput");
        if (archivo) archivo.value = "";
        var camara = document.getElementById("comprobanteCamaraInput");
        if (camara) camara.value = "";
    },

    enviarFormulario: function () {
        var form = document.getElementById("formComprobante");
        if (form) form.submit();
    }
};
