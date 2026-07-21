document.addEventListener("DOMContentLoaded", function () {
    fetch("/Dashboard/DataPorResponsable")
        .then(response => response.json())
        .then(data => {
            if (!data || data.length === 0) {
                console.warn("No hay datos por responsable para mostrar en la Gráfica.");
                return;
            }

            const labels = data.map(x => x.responsable);
            const entregadas = data.map(x => x.entregadas);
            const pendientes = data.map(x => x.pendientes);
            const enProceso = data.map(x => x.enProceso);

            const ctx = document.getElementById("graficoPorResponsable").getContext("2d");
            new Chart(ctx, {
                type: "bar",
                data: {
                    labels: labels,
                    datasets: [
                        { label: "Entregadas", data: entregadas, backgroundColor: "#32CD32", stack: 'Stack 0' },
                        { label: "Pendientes", data: pendientes, backgroundColor: "#FF0000", stack: 'Stack 0' },
                        { label: "En Proceso", data: enProceso, backgroundColor: "#FFD700", stack: 'Stack 0' }
                    ]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    scales: {
                        x: { stacked: true, title: { display: true, text: 'Responsable' } },
                        y: { stacked: true, beginAtZero: true, title: { display: true, text: 'Cantidad de Tareas' } }
                    }
                }
            });
        })
        .catch(error => console.error("Error al cargar datos por Responsable:", error));
});

