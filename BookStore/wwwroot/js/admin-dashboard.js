// ===== Animated Number Counter =====
document.querySelectorAll(".count-up").forEach(el => {
    let target = +el.dataset.value;
    let count = 0;
    let speed = target / 40;

    let update = () => {
        count += speed;
        el.textContent = Math.floor(count);

        if (count < target) requestAnimationFrame(update);
        else el.textContent = target;
    };

    update();
});

// ===== Sales Chart (Fake live data for now) =====
const salesChart = new Chart(document.getElementById("salesChart"), {
    type: "line",
    data: {
        labels: ["Jan", "Feb", "Mar", "Apr", "May", "Jun"],
        datasets: [{
            label: "Sales (PKR)",
            data: [5000, 8000, 6000, 12000, 9000, 15000],
            borderWidth: 2,
            fill: true
        }]
    }
});

// ===== Category Chart (Pie) =====
const categoryChart = new Chart(document.getElementById("categoryChart"), {
    type: "doughnut",
    data: {
        labels: ["Tech", "Fiction", "Kids", "History"],
        datasets: [{
            data: [12, 19, 6, 9],
            borderWidth: 1
        }]
    }
});
