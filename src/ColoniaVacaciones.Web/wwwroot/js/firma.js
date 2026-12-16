window.firma = (function () {
    let ctx = null;
    let drawing = false;

    function getCanvas(id) { return document.getElementById(id); }

    function setup(id) {
        const canvas = getCanvas(id);
        if (!canvas) return;
        ctx = canvas.getContext('2d');
        ctx.lineWidth = 2.5;
        ctx.lineCap = 'round';
        ctx.strokeStyle = '#0f2a3d';
        ctx.fillStyle = '#ffffff';
        ctx.fillRect(0, 0, canvas.width, canvas.height);

        let last = null;
        const pos = (e) => {
            const r = canvas.getBoundingClientRect();
            const cx = (e.touches ? e.touches[0].clientX : e.clientX) - r.left;
            const cy = (e.touches ? e.touches[0].clientY : e.clientY) - r.top;
            return { x: cx * (canvas.width / r.width), y: cy * (canvas.height / r.height) };
        };
        const start = (e) => { e.preventDefault(); drawing = true; last = pos(e); };
        const move = (e) => {
            if (!drawing) return;
            e.preventDefault();
            const p = pos(e);
            ctx.beginPath();
            ctx.moveTo(last.x, last.y);
            ctx.lineTo(p.x, p.y);
            ctx.stroke();
            last = p;
        };
        const end = () => { drawing = false; };

        canvas.addEventListener('mousedown', start);
        canvas.addEventListener('mousemove', move);
        canvas.addEventListener('mouseup', end);
        canvas.addEventListener('mouseleave', end);
        canvas.addEventListener('touchstart', start, { passive: false });
        canvas.addEventListener('touchmove', move, { passive: false });
        canvas.addEventListener('touchend', end);
    }

    function limpiar(id) {
        const canvas = getCanvas(id);
        if (!canvas) return;
        const c = canvas.getContext('2d');
        c.fillStyle = '#ffffff';
        c.fillRect(0, 0, canvas.width, canvas.height);
    }

    function toDataUrl(id) {
        const canvas = getCanvas(id);
        return canvas ? canvas.toDataURL('image/jpeg', 0.7) : null;
    }

    function estaVacia(id) {
        const canvas = getCanvas(id);
        if (!canvas) return true;

        const c = canvas.getContext('2d');
        const data = c.getImageData(0, 0, canvas.width, canvas.height).data;
        for (let i = 0; i < data.length; i += 4) {
            if (data[i] < 245 || data[i + 1] < 245 || data[i + 2] < 245) return false;
        }
        return true;
    }

    return { setup, limpiar, toDataUrl, estaVacia };
})();

window.descargarArchivo = function (nombre, base64, mime) {
    const link = document.createElement('a');
    link.download = nombre;
    link.href = 'data:' + mime + ';base64,' + base64;
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
};
