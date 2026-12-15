// Comprobante público: solo vista previa del archivo seleccionado.
// El envío se hace con el formulario HTML nativo (POST /api/comprobantes/subir-form).
window.coloniaComprobante = {
    _ref: null,
    _bound: false,

    init: function (dotnetRef, inputId) {
        this._ref = dotnetRef;
        if (this._bound) return;

        document.addEventListener("change", function (e) {
            var input = e.target;
            if (!input) return;
            if (input.id !== "comprobanteFileInput" && input.id !== "comprobanteCamaraInput") return;
            window.coloniaComprobante._procesar(input);
        });

        this._bound = true;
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

            var preview = null;
            var esImagen = /^image\//i.test(file.type || "") ||
                           /\.(jpe?g|png|webp|gif|bmp|heic|heif)$/i.test(file.name || "");

            if (esImagen) {
                try { preview = await window.coloniaComprobante._crearMiniatura(file); }
                catch (e) { preview = null; }
            }

            await ref.invokeMethodAsync("ArchivoListo", file.name, file.size, file.type || "", preview);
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
