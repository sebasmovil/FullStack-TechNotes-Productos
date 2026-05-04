window.barcodeScanner = {
    html5QrCode: null, // Guardamos la instancia aquí para poder detenerla después

    startScanning: function (dotNetHelper) {
        // 1. Si ya había un escáner corriendo, lo detenemos antes de empezar
        if (this.html5QrCode) {
            this.html5QrCode.stop().catch(err => console.log("Limpieza previa:", err));
        }

        this.html5QrCode = new Html5Qrcode("reader");
       const config = { 
        fps: 15, 
        qrbox: { width: 300, height: 150 },
        // Agregamos explícitamente CODE_128 que es el que permite letras y números
        formatsToSupport: [ 
        Html5QrcodeSupportedFormats.QR_CODE,
        Html5QrcodeSupportedFormats.CODE_128, // Este es el de tu PL-01
        Html5QrcodeSupportedFormats.EAN_13,    // El de Hello Kitty
        Html5QrcodeSupportedFormats.CODE_39    // Otro común para etiquetas cortas
    ]
};

        this.html5QrCode.start(
            { facingMode: "environment" },
            config,
            (decodedText) => {
                // Enviar el código a Blazor
                dotNetHelper.invokeMethodAsync('OnCodeScanned', decodedText);
                
                // Detener la cámara inmediatamente al éxito
                this.stopScanning();
            }
        ).catch((err) => {
            console.error("Error al iniciar cámara:", err);
            // Avisar al usuario si falta HTTPS o permisos
            if (window.Swal) {
                Swal.fire("Cámara no disponible", "Asegúrate de dar permisos y usar una conexión segura (HTTPS).", "error");
            }
        });
    },

    stopScanning: function () {
        if (this.html5QrCode) {
            this.html5QrCode.stop()
                .then(() => {
                    console.log("Escáner detenido.");
                    this.html5QrCode = null;
                })
                .catch(err => console.error("Error al detener escáner:", err));
        }
    }
};