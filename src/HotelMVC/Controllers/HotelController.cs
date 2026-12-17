using Microsoft.AspNetCore.Mvc;
using HotelMVC.Models;
using System.Text.Json;
using System.Net.Http.Json;

namespace HotelMVC.Controllers
{
    public class HotelController : Controller
    {
        private readonly HttpClient _httpClient;

        public HotelController(IHttpClientFactory httpClientFactory)
        {
            // Base address comes from appsettings.json -> ApiSettings:BaseUrl
            _httpClient = httpClientFactory.CreateClient("HotelApi");
        }

        // =========================================
        // LISTAR HOTELES
        // =========================================

        public async Task<IActionResult> Index()
        {
            var response =
                await _httpClient.GetAsync("api/Hotel");

            if (response.IsSuccessStatusCode)
            {
                var json =
                    await response.Content.ReadAsStringAsync();

                var hoteles =
                    JsonSerializer.Deserialize<List<Hotel>>
                    (
                        json,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        }
                    );

                return View(hoteles);
            }

            return View(new List<Hotel>());
        }

        // =========================================
        // FORMULARIO CREAR
        // =========================================

        public IActionResult Crear()
        {
            return View();
        }

        // =========================================
        // GUARDAR HOTEL
        // =========================================

        [HttpPost]
        public async Task<IActionResult> Crear
        (
            Hotel hotel
        )
        {
            var response =
                await _httpClient.PostAsJsonAsync
                (
                    "api/Hotel",
                    hotel
                );

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            var error =
                await response.Content.ReadAsStringAsync();

            ViewBag.Error = error;

            return View(hotel);
        }

        // =========================================
        // FORMULARIO EDITAR
        // =========================================

        public async Task<IActionResult> Editar(int id)
        {
            var response =
                await _httpClient.GetAsync
                (
                    $"api/Hotel/{id}"
                );

            if (response.IsSuccessStatusCode)
            {
                var hotel =
                    await response.Content.ReadFromJsonAsync<Hotel>();

                return View(hotel);
            }

            return RedirectToAction("Index");
        }

        // =========================================
        // GUARDAR EDICION
        // =========================================

        [HttpPost]
        public async Task<IActionResult> Editar
        (
            Hotel hotel
        )
        {
            var response =
                await _httpClient.PutAsJsonAsync
                (
                    $"api/Hotel/{hotel.IdHotel}",
                    hotel
                );

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            var error =
                await response.Content.ReadAsStringAsync();

            ViewBag.Error = error;

            return View(hotel);
        }

        // =========================================
        // ELIMINAR HOTEL
        // =========================================

        public async Task<IActionResult> Eliminar(int id)
        {
            await _httpClient.DeleteAsync
            (
                $"api/Hotel/{id}"
            );

            return RedirectToAction("Index");
        }
    }
}