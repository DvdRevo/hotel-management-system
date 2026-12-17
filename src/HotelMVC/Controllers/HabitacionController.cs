using Microsoft.AspNetCore.Mvc;
using HotelMVC.Models;
using System.Text.Json;
using System.Net.Http.Json;

namespace HotelMVC.Controllers
{
    public class HabitacionController : Controller
    {
        private readonly HttpClient _httpClient;

        public HabitacionController(IHttpClientFactory httpClientFactory)
        {
            // Base address comes from appsettings.json -> ApiSettings:BaseUrl
            _httpClient = httpClientFactory.CreateClient("HotelApi");
        }

        // =========================================
        // LISTAR HABITACIONES
        // =========================================

        public async Task<IActionResult> Index(string? filtroEstado)
        {
            var response = await _httpClient.GetAsync("api/Habitacion");

            List<HabitacionLista> habitaciones = new();

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                habitaciones = JsonSerializer.Deserialize<List<HabitacionLista>>(
                    json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                ) ?? new();
            }

            // Apply estado filter if provided
            if (!string.IsNullOrWhiteSpace(filtroEstado))
                habitaciones = habitaciones.Where(h => h.Estado == filtroEstado).ToList();

            // Pass the active filter to the view so the button stays highlighted
            ViewBag.FiltroEstado = filtroEstado;

            // Build list of unique estados for the filter buttons
            var todosEstados = habitaciones
                .Select(h => h.Estado)
                .Distinct()
                .OrderBy(e => e)
                .ToList();
            ViewBag.Estados = todosEstados;

            return View(habitaciones);
        }

        // =========================================
        // HABITACIONES DISPONIBLES (dedicated page)
        // Shows all rooms with Estado = Disponible
        // across all hotels, with PrecioBase
        // =========================================

        public async Task<IActionResult> Disponibles()
        {
            // We get all hotels, then fetch disponibles per hotel
            var responseHoteles = await _httpClient.GetAsync("api/Hotel");
            var hoteles = new List<Hotel>();
            if (responseHoteles.IsSuccessStatusCode)
            {
                var jsonHoteles = await responseHoteles.Content.ReadAsStringAsync();
                hoteles = JsonSerializer.Deserialize<List<Hotel>>(
                    jsonHoteles,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                ) ?? new();
            }

            var todasDisponibles = new List<HabitacionDisponible>();

            foreach (var hotel in hoteles)
            {
                var resp = await _httpClient.GetAsync(
                    $"api/Habitacion/disponibles?idHotel={hotel.IdHotel}");

                if (resp.IsSuccessStatusCode)
                {
                    var json = await resp.Content.ReadAsStringAsync();
                    var lista = JsonSerializer.Deserialize<List<HabitacionDisponible>>(
                        json,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                    );
                    if (lista != null) todasDisponibles.AddRange(lista);
                }
            }

            return View(todasDisponibles);
        }

        // =========================================
        // FORMULARIO CREAR
        // =========================================

        public async Task<IActionResult> Crear(
            int? idHotel,
            int? idTipoHabitacion,
            int? numeroHabitacion,
            int? piso,
            string? estado)
        {
            // Load hotels dropdown
            var responseHoteles = await _httpClient.GetAsync("api/Hotel");
            if (responseHoteles.IsSuccessStatusCode)
            {
                var jsonHoteles = await responseHoteles.Content.ReadAsStringAsync();
                ViewBag.Hoteles = JsonSerializer.Deserialize<List<Hotel>>(
                    jsonHoteles,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                );
            }

            // Load tipos de habitacion dropdown
            var responseTipos = await _httpClient.GetAsync("api/Habitacion/tipos");
            if (responseTipos.IsSuccessStatusCode)
            {
                var jsonTipos = await responseTipos.Content.ReadAsStringAsync();
                ViewBag.Tipos = JsonSerializer.Deserialize<List<TipoHabitacion>>(
                    jsonTipos,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                );
            }

            // If hotel selected, load available room numbers and floors
            if (idHotel.HasValue && idHotel > 0)
            {
                var responseNumeros = await _httpClient.GetAsync(
                    $"api/Habitacion/numerosDisponibles/{idHotel}");
                if (responseNumeros.IsSuccessStatusCode)
                {
                    var jsonNumeros = await responseNumeros.Content.ReadAsStringAsync();
                    ViewBag.NumerosDisponibles = JsonSerializer.Deserialize<List<NumeroDisponible>>(
                        jsonNumeros,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                    );
                }

                var responsePisos = await _httpClient.GetAsync(
                    $"api/Habitacion/pisos/{idHotel}");
                if (responsePisos.IsSuccessStatusCode)
                {
                    var jsonPisos = await responsePisos.Content.ReadAsStringAsync();
                    var pisosList = JsonSerializer.Deserialize<List<JsonElement>>(jsonPisos);
                    ViewBag.Pisos = pisosList?
                        .Select(p =>
                        {
                            // Try both casings since JSON serialization may vary
                            if (p.TryGetProperty("piso", out var val) ||
                                p.TryGetProperty("Piso", out val))
                                return val.GetInt32();
                            return 0;
                        })
                        .Where(p => p > 0)
                        .ToList();
                }
            }

            // Retain selected values across hotel-change reload
            var habitacion = new Habitacion
            {
                IdHotel = idHotel ?? 0,
                IdTipoHabitacion = idTipoHabitacion ?? 0,
                NumeroHabitacion = numeroHabitacion ?? 0,
                Piso = piso ?? 0,
                Estado = estado ?? "Disponible"
            };

            return View(habitacion);
        }

        // =========================================
        // GUARDAR HABITACION
        // =========================================

        [HttpPost]
        public async Task<IActionResult> Crear(Habitacion habitacion)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Habitacion", habitacion);

            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index");

            var error = await response.Content.ReadAsStringAsync();
            ViewBag.Error = error;
            return View(habitacion);
        }

        // =========================================
        // FORMULARIO EDITAR
        // =========================================

        public async Task<IActionResult> Editar(int id)
        {
            var response = await _httpClient.GetAsync($"api/Habitacion/editar/{id}");

            if (response.IsSuccessStatusCode)
            {
                var habitacion = await response.Content.ReadFromJsonAsync<Habitacion>();
                return View(habitacion);
            }

            return RedirectToAction("Index");
        }

        // =========================================
        // GUARDAR EDICION
        // =========================================

        [HttpPost]
        public async Task<IActionResult> Editar(Habitacion habitacion)
        {
            var response = await _httpClient.PutAsJsonAsync(
                $"api/Habitacion/{habitacion.IdHabitacion}", habitacion);

            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index");

            var error = await response.Content.ReadAsStringAsync();
            ViewBag.Error = error;
            return View(habitacion);
        }

        // =========================================
        // ELIMINAR HABITACION
        // =========================================

        public async Task<IActionResult> Eliminar(int id)
        {
            await _httpClient.DeleteAsync($"api/Habitacion/{id}");
            return RedirectToAction("Index");
        }
    }
}
