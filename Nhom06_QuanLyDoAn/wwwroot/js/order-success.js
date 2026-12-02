// @ts-nocheck

document.addEventListener("DOMContentLoaded", function () {
    const qrElement = document.getElementById("qrcode");

    if (!qrElement) return;

    const qrContent = qrElement.dataset.qrContent;
    const QRCodeLib = window.QRCode;

    if (!QRCodeLib) {
        console.error("Không tải được thư viện QRCode.");
        return;
    }

    new QRCodeLib(qrElement, {
        text: qrContent,
        width: 220,
        height: 220,
        correctLevel: QRCodeLib.CorrectLevel.H
    });
});
