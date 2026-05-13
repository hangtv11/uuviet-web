const loadingDivSchol = document.getElementById("loadingScholship");
const noDataDivSchol = document.getElementById("nodataScholaship");
const chartCanvasSchol = document.getElementById("scholShipChart");
const ctxSchol = chartCanvasSchol.getContext("2d");
let myChartSchol = null; // Biến để lưu trữ instance của chart

function loadProductStats() {
    loadingDivSchol.classList.remove("hidden");
    noDataDivSchol.classList.add("hidden");

    fetch("/admin/report/GetDataChar")
        .then(res => res.json())
        .then(data => {
            loadingDivSchol.classList.add("hidden");

            //if (!data || data.length === 0) {
            //    noDataDivSchol.classList.remove("hidden");
            //    return;
            //}

            // Lấy dữ liệu chart
            const labels = data.map(item => item.name);
            const values = data.map(item => item.value);
            const colors = data.map(item => item.fill || "#4F46E5");

            // Hiển thị canvas
            chartCanvasSchol.classList.remove("hidden");

            // Hủy chart cũ nếu có
            if (myChartSchol) {
                myChartSchol.destroy();
            }

            // Render chart
            myChartSchol = new Chart(ctxSchol, {
                type: "bar",
                data: {
                    labels: labels,
                    datasets: [{
                        label: "Số lượng sản phẩm",
                        data: values,
                        backgroundColor: colors,
                        borderColor: colors.map(c => c + "FF"),
                        borderWidth: 1,
                        borderRadius: 4
                    }]
                },
                options: {
                    indexAxis: "y",
                    responsive: true,
                    maintainAspectRatio: false,
                    plugins: {
                        legend: {
                            position: "bottom",
                            labels: { color: "#374151" }
                                },
                        tooltip: {
                            backgroundColor: "rgba(255,255,255,0.9)",
                            titleColor: "#111827",
                            bodyColor: "#111827",
                            borderColor: "#D1D5DB",
                            borderWidth: 1,
                            padding: 10,
                            cornerRadius: 6,
                        }
                    },
                    scales: {
                        x: {
                            ticks: { color: "#6B7280" },
                            grid: { color: "#E5E7EB" }
                        },
                        y: {
                            ticks: { color: "#6B7280" },
                            grid: { color: "#E5E7EB" }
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
