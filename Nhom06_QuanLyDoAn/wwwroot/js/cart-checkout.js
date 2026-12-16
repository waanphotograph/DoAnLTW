// wwwroot/js/cart-checkout.js

document.addEventListener("DOMContentLoaded", function () {

    const checkoutForm = document.getElementById("checkoutForm");
    const summary = document.getElementById("checkoutSummary");

    if (!checkoutForm || !summary) return;

    const subtotalValue = summary.dataset.subtotal;

    if (subtotalValue === undefined) return;

    const subTotal = Number(subtotalValue);

    if (!Number.isFinite(subTotal)) return;

    // Tọa độ cửa hàng FreshMart
    const storeLat = 10.806178;
    const storeLon = 106.628658;

    /** @type {number | null} */
    let currentDistance = null;

    /** @type {HTMLInputElement | null} */
    const latInput = document.getElementById("deliveryLatitude");

    /** @type {HTMLInputElement | null} */
    const lonInput = document.getElementById("deliveryLongitude");

    /** @type {HTMLButtonElement | null} */
    const locationButton = document.getElementById("getLocation");

    /** @type {HTMLElement | null} */
    const locationMessage = document.getElementById("locationMessage");

    /** @type {HTMLElement | null} */
    const distanceText = document.getElementById("distanceText");

    /** @type {HTMLElement | null} */
    const shippingText = document.getElementById("shippingText");

    /** @type {HTMLElement | null} */
    const grandTotalText = document.getElementById("grandTotalText");

    /** @type {HTMLButtonElement | null} */
    const checkoutButton = document.getElementById("checkoutButton");

    if (
        !latInput ||
        !lonInput ||
        !locationButton ||
        !locationMessage ||
        !distanceText ||
        !shippingText ||
        !grandTotalText ||
        !checkoutButton
    ) {
        console.error("Không tìm thấy phần tử giao diện.");
        return;
    }

    function formatMoney(value) {
        return value.toLocaleString("vi-VN") + "đ";
    }

    function calculateDistance(lat1, lon1, lat2, lon2) {
        const R = 6371;
        const dLat = (lat2 - lat1) * Math.PI / 180;
        const dLon = (lon2 - lon1) * Math.PI / 180;

        const a =
            Math.sin(dLat / 2) ** 2 +
            Math.cos(lat1 * Math.PI / 180) *
            Math.cos(lat2 * Math.PI / 180) *
            Math.sin(dLon / 2) ** 2;

        return 2 * R * Math.atan2(
            Math.sqrt(a),
            Math.sqrt(1 - a)
        );
    }

    function calculateShipping(distance) {
        if (subTotal > 200000) {
            return 0;
        }
        if (distance <= 2) {
            return 15000;
        }
        return 15000 + Math.ceil(distance - 2) * 4000;
    }

    function updateShipping(distance) {
        const shipping = calculateShipping(distance);

        distanceText.innerText = distance.toFixed(2) + " km";
        shippingText.innerText = shipping === 0
            ? "Miễn phí"
            : formatMoney(shipping);
        grandTotalText.innerText = formatMoney(subTotal + shipping);
    }

    // Nhấn nút xác định GPS
    locationButton.addEventListener("click", function () {
        if (!navigator.geolocation) {
            locationMessage.innerText = "Trình duyệt không hỗ trợ GPS.";
            return;
        }

        currentDistance = null;
        latInput.value = "";
        lonInput.value = "";

        checkoutButton.disabled = true;
        locationButton.disabled = true;

        locationMessage.innerText = "Đang xác định vị trí...";
        locationMessage.style.color = "black";

        navigator.geolocation.getCurrentPosition(
            function (position) {
                const lat = position.coords.latitude;
                const lon = position.coords.longitude;

                const distance = calculateDistance(storeLat, storeLon, lat, lon);
                locationButton.disabled = false;

                if (distance > 15) {
                    locationMessage.innerText = "Bạn nằm ngoài phạm vi giao hàng 15 km.";
                    locationMessage.style.color = "red";
                    distanceText.innerText = distance.toFixed(2) + " km";
                    shippingText.innerText = "Không hỗ trợ";
                    grandTotalText.innerText = formatMoney(subTotal);
                    return;
                }

                currentDistance = distance;
                latInput.value = String(lat);
                lonInput.value = String(lon);

                locationMessage.innerText = "Đã xác định vị trí thành công! Bạn được phép đặt hàng.";
                locationMessage.style.color = "green";

                const addressInput = document.getElementById("shippingAddress");
                if (addressInput && !addressInput.value.trim()) {
                    fetch(`https://nominatim.openstreetmap.org/reverse?format=json&lat=${lat}&lon=${lon}&accept-language=vi`)
                        .then(res => res.ok ? res.json() : null)
                        .then(data => {
                            if (data && data.display_name) {
                                addressInput.value = data.display_name;
                            } else if (!addressInput.value.trim()) {
                                addressInput.value = `Vị trí GPS (${lat.toFixed(5)}, ${lon.toFixed(5)})`;
                            }
                        })
                        .catch(() => {
                            if (!addressInput.value.trim()) {
                                addressInput.value = `Vị trí GPS (${lat.toFixed(5)}, ${lon.toFixed(5)})`;
                            }
                        });
                }

                updateShipping(distance);
                checkoutButton.disabled = false;
            },
            function (error) {
                locationButton.disabled = false;
                currentDistance = null;
                latInput.value = "";
                lonInput.value = "";
                checkoutButton.disabled = true;

                locationMessage.innerText = "Không lấy được vị trí. Vui lòng bật Dịch vụ vị trí (Location) và cho phép trình duyệt truy cập GPS.";
                locationMessage.style.color = "red";
                console.error("Lỗi GPS:", error.message);
            },
            {
                enableHighAccuracy: false,
                timeout: 10000,
                maximumAge: 60000
            }
        );
    });

    // Kiểm tra trước khi gửi đơn hàng
    checkoutForm.addEventListener("submit", function (event) {
        if (
            currentDistance === null ||
            currentDistance > 15 ||
            latInput.value === "" ||
            lonInput.value === ""
        ) {
            event.preventDefault();
            alert("Vui lòng xác định GPS trước khi đặt hàng.");
        }
    });
});
