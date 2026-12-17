using Microsoft.AspNetCore.Mvc;
using HotelMVC.Models;
using System.Text.Json;
using System.Net.Http.Json;

namespace HotelMVC.Controllers
{
    public class ReservacionController : Controller
    {
        private readonly HttpClient _httpClient;

        public ReservacionController(IHttpClientFactory httpClientFactory)
        {
            // Base address comes from appsettings.json -> ApiSettings:BaseUrl
            _httpClient = httpClientFactory.CreateClient("HotelApi");
        }

        // =========================================
        // LISTAR RESERVACIONES
        // =========================================

        public async Task<IActionResult> Index()
        {
            var response =
                await _httpClient.GetAsync("api/Reservacion");

            if (response.IsSuccessStatusCode)
            {
                var json =
                    await response.Content.ReadAsStringAsync();

                var reservaciones =
                    JsonSerializer.Deserialize<List<ReservacionLista>>
                    (
                        json,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        }
                    );

                return View(reservaciones);
            }

            return View(new List<ReservacionLista>());
        }

        // =========================================
        // BUSCAR RESERVACION POR ID
        // =========================================

        public async Task<IActionResult> Buscar(int id)
        {
            var response =
                await _httpClient.GetAsync("api/Reservacion");

            if (response.IsSuccessStatusCode)
            {
                var json =
                    await response.Content.ReadAsStringAsync();

                var reservaciones =
                    JsonSerializer.Deserialize<List<ReservacionLista>>
                    (
                        json,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        }
                    );

                var resultado =
                    reservaciones
                    ?.Where(r => r.IdReservacion == id)
                    .ToList();

                return View("Index", resultado);
            }

            return View("Index", new List<ReservacionLista>());
        }

        // =========================================
        // FORMULARIO CREAR
        // =========================================

        public async Task<IActionResult> Crear
        (
            int? idHotel,
            int? idCliente,
            int? idEmpleado,
            DateTime? fechaEntrada,
            DateTime? fechaSalida,
            string? estado,
            string? comentarios
        )
        {
            // =========================================
            // CLIENTES
            // =========================================

            var responseClientes =
                await _httpClient.GetAsync("api/Cliente");

            if (responseClientes.IsSuccessStatusCode)
            {
                var jsonClientes =
                    await responseClientes.Content.ReadAsStringAsync();

                var clientes =
                    JsonSerializer.Deserialize<List<Cliente>>
                    (
                        jsonClientes,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        }
                    );

                ViewBag.Clientes = clientes;
            }

            // =========================================
            // EMPLEADOS
            // =========================================

            var responseEmpleados =
                await _httpClient.GetAsync("api/Empleado");

            if (responseEmpleados.IsSuccessStatusCode)
            {
                var jsonEmpleados =
                    await responseEmpleados.Content.ReadAsStringAsync();

                var empleados =
                    JsonSerializer.Deserialize<List<Empleado>>
                    (
                        jsonEmpleados,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        }
                    );

                ViewBag.Empleados = empleados;
            }

            // =========================================
            // HOTELES
            // =========================================

            var responseHoteles =
                await _httpClient.GetAsync("api/Hotel");

            if (responseHoteles.IsSuccessStatusCode)
            {
                var jsonHoteles =
                    await responseHoteles.Content.ReadAsStringAsync();

                var hoteles =
                    JsonSerializer.Deserialize<List<Hotel>>
                    (
                        jsonHoteles,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        }
                    );

                ViewBag.Hoteles = hoteles;
            }

            // =========================================
            // HABITACIONES DISPONIBLES
            // =========================================

            if (idHotel.HasValue)
            {
                var responseHabitaciones =
                    await _httpClient.GetAsync
                    (
                        $"api/Habitacion/disponibles?idHotel={idHotel}"
                    );

                if (responseHabitaciones.IsSuccessStatusCode)
                {
                    var jsonHabitaciones =
                        await responseHabitaciones
                            .Content
                            .ReadAsStringAsync();

                    var habitaciones =
                        JsonSerializer.Deserialize<List<HabitacionDisponible>>
                        (
                            jsonHabitaciones,
                            new JsonSerializerOptions
                            {
                                PropertyNameCaseInsensitive = true
                            }
                        );

                    ViewBag.Habitaciones =
                        habitaciones;
                }
            }

            // =========================================
            // MANTENER DATOS SELECCIONADOS
            // =========================================

            var reservacion =
                new Reservacion
                {
                    IdHotel = idHotel ?? 0,
                    IdCliente = idCliente ?? 0,
                    IdEmpleado = idEmpleado ?? 0,
                    FechaEntrada = fechaEntrada ?? DateTime.Today,
                    FechaSalida = fechaSalida ?? DateTime.Today.AddDays(1),
                    Estado = estado ?? "",
                    Comentarios = comentarios ?? ""
                };

            return View(reservacion);
        }

        // =========================================
        // GUARDAR RESERVACION
        // =========================================

        [HttpPost]
        public async Task<IActionResult> Crear
        (
            Reservacion reservacion
        )
        {
            var response =
                await _httpClient.PostAsJsonAsync
                (
                    "api/Reservacion",
                    reservacion
                );

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            var error =
                await response.Content.ReadAsStringAsync();

            ViewBag.Error = error;

            return View(reservacion);
        }

        // =========================================
        // ELIMINAR RESERVACION
        // =========================================

        public async Task<IActionResult> Eliminar(int id)
        {
            await _httpClient.DeleteAsync
            (
                $"api/Reservacion/{id}"
            );

            return RedirectToAction("Index");
        }

        // =========================================
        // FORMULARIO EDITAR
        // =========================================

        public async Task<IActionResult> Editar(int id)
        {
            var response =
                await _httpClient.GetAsync
                (
                    $"api/Reservacion/editar/{id}"
                );

            if (response.IsSuccessStatusCode)
            {
                var reservacion =
                    await response.Content.ReadFromJsonAsync<Reservacion>();

                return View(reservacion);
            }

            return RedirectToAction("Index");
        }

        // =========================================
        // GUARDAR EDICION
        // =========================================

        [HttpPost]
        public async Task<IActionResult> Editar
        (
            Reservacion reservacion
        )
        {
            var response =
                await _httpClient.PutAsJsonAsync
                (
                    $"api/Reservacion/{reservacion.IdReservacion}",
                    reservacion
                );

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            var error =
                await response.Content.ReadAsStringAsync();

            ViewBag.Error = error;

            return View(reservacion);
        }
    }
}