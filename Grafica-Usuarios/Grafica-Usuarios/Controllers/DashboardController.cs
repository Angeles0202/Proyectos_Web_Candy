using Grafica_Usuarios.Models.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using WebApplicationDemonCharts.Models;

namespace WebApplicationDemonCharts.Models
{
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult DataPorEstado()
        {
            var data = _context.Tareas
                .GroupBy(t => t.ESTADO)
                .Select(g => new

                {
                    estado = g.Key,
                    cantidad = g.Count()

                })
                .ToList();

            return Json(data);
        }


        [HttpGet]

        public IActionResult DataPorResponsable()
        {
            var data = _context.Tareas
                .Include(t => t.RESPONSABLE)
                .Where(t => t.RESPONSABLE != null)
                .GroupBy(t => t.RESPONSABLE.NOMBRE + " " + t.RESPONSABLE.APATERNO)
                .Select(g => new
                {
                    RESPONSABLE = g.Key,
                    TOTALTAREAS = g.Count(),
                    ENTREGADAS = g.Count(t => t.ESTADO == "Entregada"),
                    PENDIENTES = g.Count(t => t.ESTADO == "Pendiente"),
                    ENPROCESO = g.Count(t => t.ESTADO == "En Proceso")
                })
                .ToList();

            return Json(data);
        }


        [HttpGet]
        public IActionResult ExportarExcel()
        {
            var data = _context.Tareas
                // Aseguramos la carga de las propiedades de navegación
                .Include(t => t.RESPONSABLE)
                .Include(t => t.AUTORIZADOR)
                .Include(t => t.CONSULTADO)
                .Include(t => t.INFORMADO)
                .Select(t => new
                {
                    // Ya no usamos t.ID en el Excel, pero lo mantenemos en el select por si se necesita
                    t.ID,
                    t.TEMA,
                    Tarea = t.TAREA,

                    // Concatenación de nombres para SQL
                    Responsable = t.RESPONSABLE.NOMBRE + " " + t.RESPONSABLE.APATERNO,
                    Autorizador = t.AUTORIZADOR.NOMBRE + " " + t.AUTORIZADOR.APATERNO,
                    Consultado = t.CONSULTADO.NOMBRE + " " + t.CONSULTADO.APATERNO,
                    Informado = t.INFORMADO.NOMBRE + " " + t.INFORMADO.APATERNO,

                    t.FECHA_ASIGNACION,
                    t.FECHA_ENTREGA,
                    t.ESTADO
                })
                .ToList();

            using (var workbook = new ClosedXML.Excel.XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Reporte Tareas");

                // Encabezados
                //worksheet.Cell(1, 1).Value = "ID"; // CAMBIO: Usamos 'No.' en lugar de 'ID'
                worksheet.Cell(1, 2).Value = "Tema";
                worksheet.Cell(1, 3).Value = "Tarea";
                worksheet.Cell(1, 4).Value = "Responsable";
                worksheet.Cell(1, 5).Value = "Autorizador";
                worksheet.Cell(1, 6).Value = "Consultado";
                worksheet.Cell(1, 7).Value = "Informado";
                worksheet.Cell(1, 8).Value = "Fecha Asignación";
                worksheet.Cell(1, 9).Value = "Fecha Entrega";
                worksheet.Cell(1, 10).Value = "Estado";

                int fila = 2;
                int contador = 1; // INICIALIZAMOS EL CONTADOR

                foreach (var t in data)
                {
                    //worksheet.Cell(fila, 1).Value = t.ID.ToString();
                    worksheet.Cell(fila, 2).Value = t.TEMA;
                    worksheet.Cell(fila, 3).Value = t.Tarea;

                    // Columna D, E, F, G: Nombres completos
                    worksheet.Cell(fila, 4).Value = t.Responsable;
                    worksheet.Cell(fila, 5).Value = t.Autorizador;
                    worksheet.Cell(fila, 6).Value = t.Consultado;
                    worksheet.Cell(fila, 7).Value = t.Informado;

                    worksheet.Cell(fila, 8).Value = t.FECHA_ASIGNACION.ToString("yyyy-MM-dd");
                    worksheet.Cell(fila, 9).Value = t.FECHA_ENTREGA.HasValue
                        ? t.FECHA_ENTREGA.Value.ToString("yyyy-MM-dd")
                        : "Pendiente";

                    worksheet.Cell(fila, 10).Value = t.ESTADO;

                    fila++;
                    contador++; // INCREMENTAMOS EL CONTADOR
                }

                worksheet.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();

                    return File(content,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        "Reporte_Tareas.xlsx");
                }
            }
        }
    }
}



