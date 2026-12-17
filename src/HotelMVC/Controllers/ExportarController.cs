using Microsoft.AspNetCore.Mvc;
using HotelMVC.Models;
using HotelMVC.Services;

namespace HotelMVC.Controllers
{
    /// <summary>
    /// ExportarController handles the Reportes feature.
    /// GET  Index → Shows the export screen (format options + table checkboxes)
    /// POST Index → Receives selections and triggers the file download
    /// Supported formats: CSV, TXT, PDF
    /// </summary>
    public class ExportarController : Controller
    {
        private readonly ExportarService _exportarService;

        public ExportarController(ExportarService exportarService)
        {
            _exportarService = exportarService;
        }

        // =========================================
        // GET: /Exportar
        // =========================================

        [HttpGet]
        public IActionResult Index()
        {
            var model = new ExportarModel
            {
                TablasDisponibles = _exportarService.ObtenerTablas()
            };

            return View(model);
        }

        // =========================================
        // POST: /Exportar
        // =========================================

        [HttpPost]
        public async Task<IActionResult> Index(ExportarModel model)
        {
            // Validate at least one table selected
            if (model.TablasSeleccionadas == null || model.TablasSeleccionadas.Count == 0)
            {
                model.TablasDisponibles = _exportarService.ObtenerTablas();
                ViewBag.Error = "Por favor seleccione al menos una tabla para exportar.";
                return View(model);
            }

            // Validate format — now accepts csv, txt, and pdf
            if (model.Formato != "csv" && model.Formato != "txt" && model.Formato != "pdf")
            {
                model.Formato = "csv";
            }

            var (contenido, nombreArchivo, tipoContenido) =
                await _exportarService.ExportarAsync(model.TablasSeleccionadas, model.Formato);

            return File(contenido, tipoContenido, nombreArchivo);
        }
    }
}
