const loadingDivCus30 = document.getElementById("loadingCustomer30");
const noDataDivCus30 = document.getElementById("nodataCustomer30");
const chartCanvasCus30 = document.getElementById("customerChart30");
const ctxCus30 = chartCanvasCus30.getContext("2d");
let myChartCus30 = null; // Biến để lưu trữ instance của chart

function loadProductStats() {
    loadingDivCus30.classList.remove("hidden");
    noDataDivCus30.classList.add("hidden");

    fetch("/admin/Report/GetDataCharCustomer30")
        .then(res => res.json())
        .then(data => {
            loadingDivCus30.classList.add("hidden");

            //if (!data || data.length === 0) {
            //    noDataDivCus30.classList.remove("hidden");
            //    return;
            //}

            // Lấy dữ liệu chart
            const labels = data.map(item => item.name);
            const values = data.map(item => item.value);
            const colors = data.map(item => item.fill || "#4F46E5");


            //const labels = ["Đã liên hệ", "Chờ liên hệ", "Khách tham khảo", "Đã chuyển"];
            //const values = [5, 3, 7, 2];
            //const colors = ["#4E79A7", "#F28E2B", "#E15759", "#76B7B2"];

            // Hiển thị canvas
            chartCanvasCus30.classList.remove("hidden");

            // Hủy chart cũ nếu có
            if (myChartCus30) {
                myChartCus30.destroy();
            }

            // Render chart
            myChartCus30 = new Chart(ctxCus30, {
                type: "bar",
                data: {
                    labels: labels,   // mảng label động
                    datasets: [{
                        label: "Số lượng sản phẩm",
                        data: values,   // mảng số liệu động
                        backgroundColor: colors, // mảng màu động
                        borderColor: colors.map(c => c + "FF"), // border màu đậm hơn
                        borderWidth: 1,
                        borderRadius: 4
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    plugins: {
                        legend: { display: false },
                        tooltip: {
                            backgroundColor: "rgba(255,255,255,0.9)",
                            titleColor: "#1f2937",
                            bodyColor: "#1f2937",
                            borderColor: "#d1d5db",
                            borderWidth: 1,
                            padding: 10,
                            cornerRadius: 6,
                            displayColors: false,
                            callbacks: {
                                label: (context) => `Số lượng: ${context.raw}`
                            }
                        }
                    },
                    scales: {
                        x: {
                            beginAtZero: true,
                            ticks: { color: "#6b7280" },
                            grid: { color: "#e5e7eb" }
                        },
                        y: {
                            ticks: { color: "#6b7280" },
                            grid: { display: false }
                        }
                    }
                }
            });
        })
        .catch((err) => {
            showToast_error(`Có lỗi khi tải dữ liệu bài viết: ${err}`);
        });
}

// Gọi khi trang load
document.addEventListener("DOMContentLoaded", loadProductStats);
