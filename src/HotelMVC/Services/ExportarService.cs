using System.IO.Compression;
using System.Text;
using System.Text.Json;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace HotelMVC.Services
{
    /// <summary>
    /// ExportarService handles all export logic for the Reportes feature.
    ///
    /// Supported formats:
    ///   CSV  — comma-separated, opens in Excel
    ///   TXT  — pipe-separated plain text
    ///   PDF  — real binary PDF generated with QuestPDF (Community license)
    ///
    /// PDF behaviour:
    ///   - One table selected  → downloads a single .pdf file
    ///   - Multiple tables     → downloads a .zip containing one .pdf per table
    ///
    /// Each PDF matches the same visual style used in the MVC views:
    ///   dark header row, striped body rows, right-aligned numeric values.
    /// </summary>
    public class ExportarService
    {
        private readonly HttpClient _httpClient;

        // Maps each table name to its API endpoint
        private readonly Dictionary<string, string> _tablaEndpoints = new()
        {
            { "Hotel",                      "api/Hotel"                                     },
            { "Cliente",                    "api/Cliente"                                   },
            { "Empleado",                   "api/Empleado"                                  },
            { "Habitacion",                 "api/Habitacion"                                },
            { "Reservacion",                "api/Reservacion"                               },
            { "TipoHabitacion",             "api/Habitacion/tipos"                          },
            { "DetalleReservacion",         "api/Reservacion/detalles"                      },
            // ── Habitaciones filtradas por estado (reportes globales) ──
            { "Habitaciones_Disponibles",   "api/Habitacion/porEstado?estado=Disponible"    },
            { "Habitaciones_Ocupadas",      "api/Habitacion/porEstado?estado=Ocupada"       },
            { "Habitaciones_Mantenimiento", "api/Habitacion/porEstado?estado=Mantenimiento" }
        };

        // Columns whose values should be right-aligned (numeric / currency)
        private readonly HashSet<string> _columnasNumericas = new(StringComparer.OrdinalIgnoreCase)
        {
            "id", "idcliente", "idempleado", "idhotel", "idhabitacion",
            "idreservacion", "idtipohabitacion", "idusuario",
            "preciobase", "precionoche", "subtotal", "total",
            "cantidadnoches", "numerohabitacion", "piso"
        };

        public ExportarService(HttpClient httpClient)
        {
            // Set QuestPDF Community license once on construction
            QuestPDF.Settings.License = LicenseType.Community;

            _httpClient = httpClient; // configured in Program.cs
        }

        // =========================================
        // PUBLIC API
        // =========================================

        /// <summary>Returns all available table names (drives the checkboxes).</summary>
        public List<string> ObtenerTablas() => _tablaEndpoints.Keys.ToList();

        /// <summary>
        /// Main export entry point.
        ///   CSV / TXT : single file, or ZIP when multiple tables selected
        ///   PDF       : single .pdf, or ZIP of multiple .pdf files
        /// </summary>
        public async Task<(byte[] contenido, string nombreArchivo, string tipoContenido)>
            ExportarAsync(List<string> tablas, string formato)
        {
            formato = formato.ToLower();

            switch (formato)
            {
                case "pdf":
                    return await ExportarPdfAsync(tablas);

                case "txt":
                case "csv":
                default:
                    return await ExportarTextoAsync(tablas, formato);
            }
        }

        // =========================================
        // PDF EXPORT
        // =========================================

        private async Task<(byte[], string, string)> ExportarPdfAsync(List<string> tablas)
        {
            // Single table → single PDF file
            if (tablas.Count == 1)
            {
                string tabla = tablas[0];
                var (filas, columnas) = await FetchTablaAsync(tabla);
                byte[] pdf = GenerarPdfTabla(tabla, filas, columnas);
                return (pdf, $"{tabla}.pdf", "application/pdf");
            }

            // Multiple tables → ZIP with one PDF per table
            using var ms = new MemoryStream();
            using (var zip = new ZipArchive(ms, ZipArchiveMode.Create, leaveOpen: true))
            {
                foreach (var tabla in tablas)
                {
                    var (filas, columnas) = await FetchTablaAsync(tabla);
                    byte[] pdf = GenerarPdfTabla(tabla, filas, columnas);

                    var entry = zip.CreateEntry($"{tabla}.pdf", CompressionLevel.Optimal);
                    using var stream = entry.Open();
                    await stream.WriteAsync(pdf);
                }
            }

            return (ms.ToArray(), "reportes.zip", "application/zip");
        }

        /// <summary>
        /// Generates a real binary PDF for one table using QuestPDF.
        ///
        /// Visual style mirrors the MVC table views:
        ///   - Dark (#212529) header row with white bold text
        ///   - Light grey (#F8F9FA) even rows, white odd rows
        ///   - Thin grey border on every cell
        ///   - Right-aligned numbers and IDs
        ///   - Hotel name + table name in the page header
        ///   - Page number + date in the page footer
        /// </summary>
        private byte[] GenerarPdfTabla(
            string tabla,
            List<Dictionary<string, JsonElement>> filas,
            List<string> columnas)
        {
            var colorHeaderBg   = QuestPDF.Helpers.Colors.Grey.Darken4;
            var colorHeaderText = QuestPDF.Helpers.Colors.White;
            var colorRowEven    = "#F8F9FA";
            var colorRowOdd     = QuestPDF.Helpers.Colors.White;
            var colorBorder     = "#DEE2E6";
            var colorSubtitle   = "#6C757D";

            // Etiqueta amigable para las tablas de estado
            string tituloReporte = tabla switch
            {
                "Habitaciones_Disponibles"   => "HABITACIONES DISPONIBLES",
                "Habitaciones_Ocupadas"      => "HABITACIONES OCUPADAS",
                "Habitaciones_Mantenimiento" => "HABITACIONES EN MANTENIMIENTO",
                _                            => tabla.ToUpper()
            };

            string fecha = DateTime.Now.ToString("dd/MM/yyyy HH:mm");

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    // ── Page setup ──────────────────────────────────────
                    page.Size(PageSizes.A4.Landscape());
                    page.MarginTop(20);
                    page.MarginBottom(20);
                    page.MarginLeft(25);
                    page.MarginRight(25);
                    page.DefaultTextStyle(x => x.FontSize(9).FontFamily("Arial"));

                    // ── Page header ─────────────────────────────────────
                    page.Header().Column(col =>
                    {
                        col.Item().BorderBottom(2).BorderColor(colorHeaderBg).Row(row =>
                        {
                            row.RelativeItem().Column(inner =>
                            {
                                inner.Item()
                                     .Text("Grupo Hotelero \"Los Engasaurios\"")
                                     .FontSize(14).Bold().FontColor(colorHeaderBg);

                                inner.Item()
                                     .Text($"Reporte: {tituloReporte}")
                                     .FontSize(10).FontColor(colorSubtitle);
                            });

                            row.ConstantItem(160).AlignRight().Column(inner =>
                            {
                                inner.Item()
                                     .Text($"Generado: {fecha}")
                                     .FontSize(8).FontColor(colorSubtitle);

                                inner.Item()
                                     .Text($"Registros: {filas.Count}")
                                     .FontSize(8).FontColor(colorSubtitle);
                            });
                        });

                        col.Item().Height(8);
                    });

                    // ── Page footer ─────────────────────────────────────
                    page.Footer()
                        .BorderTop(1).BorderColor(colorBorder)
                        .PaddingTop(4)
                        .Row(row =>
                        {
                            row.RelativeItem()
                               .Text($"Grupo Hotelero \"Los Engasaurios\" — {fecha}")
                               .FontSize(7).FontColor(colorSubtitle);

                            row.ConstantItem(80).AlignRight()
                               .Text(txt =>
                               {
                                   txt.Span("Página ").FontSize(7).FontColor(colorSubtitle);
                                   txt.CurrentPageNumber().FontSize(7).FontColor(colorSubtitle);
                                   txt.Span(" de ").FontSize(7).FontColor(colorSubtitle);
                                   txt.TotalPages().FontSize(7).FontColor(colorSubtitle);
                               });
                        });

                    // ── Content ─────────────────────────────────────────
                    page.Content().PaddingTop(4).Table(table =>
                    {
                        int colCount = columnas.Count > 0 ? columnas.Count : 1;
                        table.ColumnsDefinition(cols =>
                        {
                            for (int i = 0; i < colCount; i++)
                                cols.RelativeColumn();
                        });

                        // ── Header row ──
                        table.Header(header =>
                        {
                            foreach (var col in columnas)
                            {
                                bool esNumerico = _columnasNumericas.Contains(col);

                                header.Cell()
                                      .Background(colorHeaderBg)
                                      .Border(1).BorderColor(colorHeaderBg)
                                      .PaddingVertical(5).PaddingHorizontal(6)
                                      .AlignMiddle()
                                      .Element(esNumerico
                                          ? c => c.AlignRight()
                                          : c => c.AlignLeft())
                                      .Text(col)
                                      .Bold()
                                      .FontColor(colorHeaderText)
                                      .FontSize(8);
                            }
                        });

                        // ── Data rows ──
                        for (int rowIndex = 0; rowIndex < filas.Count; rowIndex++)
                        {
                            var fila = filas[rowIndex];
                            string rowBg = rowIndex % 2 == 0 ? colorRowOdd : colorRowEven;

                            foreach (var col in columnas)
                            {
                                string valor = fila.TryGetValue(col, out JsonElement el)
                                    ? el.ToString()
                                    : "";

                                bool esNumerico = _columnasNumericas.Contains(col);

                                table.Cell()
                                     .Background(rowBg)
                                     .Border(1).BorderColor(colorBorder)
                                     .PaddingVertical(4).PaddingHorizontal(6)
                                     .AlignMiddle()
                                     .Element(esNumerico
                                         ? c => c.AlignRight()
                                         : c => c.AlignLeft())
                                     .Text(valor)
                                     .FontSize(8);
                            }
                        }

                        // ── Empty state ──
                        if (filas.Count == 0)
                        {
                            table.Cell()
                                 .ColumnSpan((uint)colCount)
                                 .Border(1).BorderColor(colorBorder)
                                 .PaddingVertical(10)
                                 .AlignCenter()
                                 .Text("Sin datos disponibles para esta tabla.")
                                 .FontColor(colorSubtitle)
                                 .Italic();
                        }
                    });
                });
            })
            .GeneratePdf();
        }

        // =========================================
        // CSV / TXT EXPORT
        // =========================================

        private async Task<(byte[], string, string)> ExportarTextoAsync(
            List<string> tablas, string formato)
        {
            string mime = formato == "csv" ? "text/csv" : "text/plain";

            if (tablas.Count == 1)
            {
                string tabla = tablas[0];
                var (filas, columnas) = await FetchTablaAsync(tabla);
                byte[] contenido = formato == "csv"
                    ? ConvertirACsv(filas, columnas)
                    : ConvertirATxt(filas, columnas, tabla);
                return (contenido, $"{tabla}.{formato}", mime);
            }

            using var ms = new MemoryStream();
            using (var zip = new ZipArchive(ms, ZipArchiveMode.Create, leaveOpen: true))
            {
                foreach (var tabla in tablas)
                {
                    var (filas, columnas) = await FetchTablaAsync(tabla);
                    byte[] contenido = formato == "csv"
                        ? ConvertirACsv(filas, columnas)
                        : ConvertirATxt(filas, columnas, tabla);

                    var entry = zip.CreateEntry($"{tabla}.{formato}", CompressionLevel.Optimal);
                    using var stream = entry.Open();
                    await stream.WriteAsync(contenido);
                }
            }

            return (ms.ToArray(), $"exportacion.zip", "application/zip");
        }

        private byte[] ConvertirACsv(List<Dictionary<string, JsonElement>> filas, List<string> columnas)
        {
            var sb = new StringBuilder();
            sb.AppendLine(string.Join(",", columnas));

            foreach (var fila in filas)
            {
                var valores = columnas.Select(col =>
                {
                    string valor = fila.TryGetValue(col, out JsonElement el) ? el.ToString() : "";
                    if (valor.Contains(',') || valor.Contains('\n') || valor.Contains('"'))
                        valor = $"\"{valor.Replace("\"", "\"\"")}\"";
                    return valor;
                });
                sb.AppendLine(string.Join(",", valores));
            }

            return Encoding.UTF8.GetBytes(sb.ToString());
        }

        private byte[] ConvertirATxt(
            List<Dictionary<string, JsonElement>> filas, List<string> columnas, string tabla)
        {
            // Etiqueta amigable para el encabezado TXT
            string tituloTxt = tabla switch
            {
                "Habitaciones_Disponibles"   => "HABITACIONES DISPONIBLES",
                "Habitaciones_Ocupadas"      => "HABITACIONES OCUPADAS",
                "Habitaciones_Mantenimiento" => "HABITACIONES EN MANTENIMIENTO",
                _                            => tabla.ToUpper()
            };

            var sb = new StringBuilder();
            sb.AppendLine($"=== TABLA: {tituloTxt} ===");
            sb.AppendLine($"Total de registros: {filas.Count}");
            sb.AppendLine(new string('-', 60));
            sb.AppendLine(string.Join(" | ", columnas.Select(c => c.PadRight(15))));
            sb.AppendLine(new string('-', 60));

            foreach (var fila in filas)
            {
                var valores = columnas.Select(col =>
                {
                    string valor = fila.TryGetValue(col, out JsonElement el) ? el.ToString() : "";
                    return valor.PadRight(15);
                });
                sb.AppendLine(string.Join(" | ", valores));
            }

            sb.AppendLine(new string('=', 60));
            return Encoding.UTF8.GetBytes(sb.ToString());
        }

        // =========================================
        // SHARED DATA FETCH
        // =========================================

        private async Task<(List<Dictionary<string, JsonElement>> filas, List<string> columnas)>
            FetchTablaAsync(string tabla)
        {
            var emptyResult = (
                new List<Dictionary<string, JsonElement>>(),
                new List<string>()
            );

            try
            {
                if (!_tablaEndpoints.TryGetValue(tabla, out string? endpoint))
                    return emptyResult;

                var response = await _httpClient.GetAsync(endpoint);
                if (!response.IsSuccessStatusCode)
                    return emptyResult;

                string json = await response.Content.ReadAsStringAsync();

                var filas = JsonSerializer.Deserialize<List<Dictionary<string, JsonElement>>>(
                    json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                    ?? new();

                var columnas = filas.Count > 0
                    ? filas[0].Keys.ToList()
                    : new List<string>();

                return (filas, columnas);
            }
            catch
            {
                return emptyResult;
            }
        }
    }
}
