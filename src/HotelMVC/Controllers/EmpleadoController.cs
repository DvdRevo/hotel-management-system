using Microsoft.AspNetCore.Mvc;
using HotelMVC.Models;
using System.Text.Json;
using System.Net.Http.Json;

namespace HotelMVC.Controllers
{
    public class EmpleadoController : Controller
    {
        private readonly HttpClient _httpClient;

        public EmpleadoController(IHttpClientFactory httpClientFactory)
        {
            // Base address comes from appsettings.json -> ApiSettings:BaseUrl
            _httpClient = httpClientFactory.CreateClient("HotelApi");
        }

        // =========================================
        // LISTAR EMPLEADOS
        // =========================================

        public async Task<IActionResult> Index()
        {
            var response =
                await _httpClient.GetAsync("api/Empleado");

            if (response.IsSuccessStatusCode)
            {
                var json =
                    await response.Content.ReadAsStringAsync();

                var empleados =
                    JsonSerializer.Deserialize<List<Empleado>>
                    (
                        json,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        }
                    );

                return View(empleados);
            }

            return View(new List<Empleado>());
        }

        // =========================================
        // FORMULARIO CREAR
        // =========================================

        public IActionResult Crear()
        {
            return View();
        }

        // =========================================
        // GUARDAR EMPLEADO
        // =========================================

        [HttpPost]
        public async Task<IActionResult> Crear
        (
            Empleado empleado
        )
        {
            var response =
                await _httpClient.PostAsJsonAsync
                (
                    "api/Empleado",
                    empleado
                );

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            var error =
                await response.Content.ReadAsStringAsync();

            ViewBag.Error = error;

            return View(empleado);
        }

        // =========================================
        // FORMULARIO EDITAR
        // =========================================

        public async Task<IActionResult> Editar(int id)
        {
            var response =
                await _httpClient.GetAsync
                (
                    $"api/Empleado/{id}"
                );

            if (response.IsSuccessStatusCode)
            {
                var empleado =
                    await response.Content.ReadFromJsonAsync<Empleado>();

                return View(empleado);
            }

            return RedirectToAction("Index");
        }

        // =========================================
        // GUARDAR EDICION
        // =========================================

        [HttpPost]
        public async Task<IActionResult> Editar
        (
            Empleado empleado
        )
        {
            var response =
                await _httpClient.PutAsJsonAsync
                (
                    $"api/Empleado/{empleado.IdEmpleado}",
                    empleado
                );

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            var error =
                await response.Content.ReadAsStringAsync();

            ViewBag.Error = error;

            return View(empleado);
        }

        // =========================================
        // ELIMINAR EMPLEADO
        // =========================================

        public async Task<IActionResult> Eliminar(int id)
        {
            await _httpClient.DeleteAsync
            (
                $"api/Empleado/{id}"
            );

            return RedirectToAction("Index");
        }
    }
}