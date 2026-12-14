// Abre Mercado Pago: intenta la app instalada y, si no está, cae en la web.
window.abrirMercadoPago = function () {
    const ua = navigator.userAgent || '';
    const web = 'https://www.mercadopago.com.ar/';

    if (/Android/i.test(ua)) {
        const intent = 'intent://#Intent;scheme=mercadopago;package=com.mercadopago.wallet;S.browser_fallback_url='
            + encodeURIComponent(web) + ';end';
        window.location.href = intent;
        return;
    }

    if (/iPhone|iPad|iPod/i.test(ua)) {
        const inicio = Date.now();
        window.location.href = 'mercadopago://';
        setTimeout(function () {
            if (Date.now() - inicio < 1800) {
                window.location.href = web;
            }
        }, 1400);
        return;
    }

    window.open(web, '_blank');
};
