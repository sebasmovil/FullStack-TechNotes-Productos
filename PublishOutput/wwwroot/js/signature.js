window.signaturePad = {
    instance: null,
    init: function (canvasId) {
        const canvas = document.getElementById(canvasId);
        if (!canvas) return;
        this.instance = new SignaturePad(canvas);
        
        // Ajustar resolución para que no se vea pixelado
        const ratio = Math.max(window.devicePixelRatio || 1, 1);
        canvas.width = canvas.offsetWidth * ratio;
        canvas.height = canvas.offsetHeight * ratio;
        canvas.getContext("2d").scale(ratio, ratio);
    },
    clear: function () {
        if (this.instance) this.instance.clear();
    },
    getSignature: function () {
        return this.instance ? this.instance.toDataURL() : null;
    }
};