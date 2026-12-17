using Microsoft.AspNetCore.Mvc;
using HotelMVC.Models;
using System.Text.Json;
using System.Net.Http.Json;

namespace HotelMVC.Controllers
{
    public class ClienteController : Controller
    {
        private readonly HttpClient _httpClient;

        public ClienteController(IHttpClientFactory httpClientFactory)
        {
            // Base address comes from appsettings.json -> ApiSettings:BaseUrl
            _httpClient = httpClientFactory.CreateClient("HotelApi");
        }

        public async Task<IActionResult> Index()
        {
            var response = await _httpClient.GetAsync("api/Cliente");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();

                var clientes = JsonSerializer.Deserialize<List<Cliente>>
                (
                    json,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }
                );

                return View(clientes);
            }

            return View(new List<Cliente>());
        }

        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Crear(Cliente cliente)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Cliente", cliente);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            return View(cliente);
        }

        public async Task<IActionResult> Editar(int id)
        {
            var response = await _httpClient.GetAsync($"api/Cliente/{id}");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();

                var cliente = JsonSerializer.Deserialize<Cliente>
                (
                    json,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }
                );

                return View(cliente);
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Editar(Cliente cliente)
        {
            var response = await _httpClient.PutAsJsonAsync
            (
                $"api/Cliente/{cliente.Id}",
                cliente
            );

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            return View(cliente);
        }

        public async Task<IActionResult> Eliminar(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/Cliente/{id}");

            return RedirectToAction("Index");
        }
    }
}