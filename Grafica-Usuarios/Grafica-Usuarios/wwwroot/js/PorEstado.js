document.addEventListener("DOMContentLoaded", function () {
    fetch("/Dashboard/DataPorEstado")
        .then(response => response.json())
        .then(data => {
            if (!data || data.length === 0) {
                console.warn("No hay datos para mostrar en la Gráfica.");
                return;
            }

            
            const labels = data.map(x => x.estado);
            const values = data.map(x => x.cantidad);

            
            const ctx = document.getElementById("graficoPorEstado").getContext("2d");
            new Chart(ctx, {
                type: "bar",
                data: {
                    labels: labels,
                    datasets: [{
                        label: "Cantidad de las tareas",
                        data: values,
                        backgroundColor: [
                            "#FFD700", 
                            "#FF0000", 
                            "#32CD32" 
                        ],
                        borderColor: "#fff",
                        borderWidth: 2,
                        borderRadius: 8,
                        barPercentage: 0.5
                    }]
                },
                options: {
                    responsive: true, 
                    maintainAspectRatio: false,
                    plugins: {
                        legend: {
                            display: false
                        },
                        title: {
                            display: true,
                            text: " ",
                            font: { size: 18, weight: "bold" },
                            color: "#333"
                        },
                        tooltip: {
                            backgroundColor: "#333",
                            titleColor: "#fff",
                            bodyColor: "#fff"
                        }
                    },
                    scales: {
                        y: {
                            beginAtZero: true,
                            ticks: { color: "#555" },
                            grid: { color: "#eee" }
                        },
                        x: {
                            ticks: { color: "#555" },
                            grid: { display: false }
                        }
                    }
                }
            });
        })
        .catch(error => console.error("Error al cargar datos de la Gráfica:", error));
});

