using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace HotelAPI.Controllers
{
    public class HotelDto
    {
        public int IdHotel { get; set; }

        public string Nombre { get; set; } = "";

        public string Direccion { get; set; } = "";

        public string Ciudad { get; set; } = "";

        public string Telefono { get; set; } = "";
    }

    [ApiController]
    [Route("api/[controller]")]
    public class HotelController : ControllerBase
    {
        private readonly string _connectionString;

        public HotelController(IConfiguration config)
        {
            _connectionString =
                config.GetConnectionString("DefaultConnection")!;
        }

        // =========================================
        // GET HOTELES
        // =========================================

        [HttpGet]
        public IActionResult GetHoteles()
        {
            try
            {
                var hoteles = new List<object>();

                using var conn =
                    new SqlConnection(_connectionString);

                conn.Open();

                var query = @"
                    SELECT
                        IdHotel,
                        Nombre,
                        Direccion,
                        Ciudad,
                        Telefono
                    FROM Hotel";

                using var cmd =
                    new SqlCommand(query, conn);

                using var reader =
                    cmd.ExecuteReader();

                while (reader.Read())
                {
                    hoteles.Add(new
                    {
                        IdHotel = reader["IdHotel"],
                        Nombre = reader["Nombre"]?.ToString(),
                        Direccion = reader["Direccion"]?.ToString(),
                        Ciudad = reader["Ciudad"]?.ToString(),
                        Telefono = reader["Telefono"]?.ToString()
                    });
                }

                return Ok(hoteles);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    mensaje = "Error al obtener hoteles",
                    error = ex.Message
                });
            }
        }

        // =========================================
        // GET HOTEL POR ID
        // =========================================

        [HttpGet("{id}")]
        public IActionResult GetHotelById(int id)
        {
            try
            {
                using var conn =
                    new SqlConnection(_connectionString);

                conn.Open();

                var query = @"
                    SELECT
                        IdHotel,
                        Nombre,
                        Direccion,
                        Ciudad,
                        Telefono
                    FROM Hotel
                    WHERE IdHotel = @IdHotel";

                using var cmd =
                    new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue
                (
                    "@IdHotel",
                    id
                );

                using var reader =
                    cmd.ExecuteReader();

                if (reader.Read())
                {
                    var hotel = new
                    {
                        IdHotel = reader["IdHotel"],
                        Nombre = reader["Nombre"]?.ToString(),
                        Direccion = reader["Direccion"]?.ToString(),
                        Ciudad = reader["Ciudad"]?.ToString(),
                        Telefono = reader["Telefono"]?.ToString()
                    };

                    return Ok(hotel);
                }

                return NotFound();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    mensaje = "Error al obtener hotel",
                    error = ex.Message
                });
            }
        }

        // =========================================
        // CREAR HOTEL
        // =========================================

        [HttpPost]
        public IActionResult CreateHotel
        (
            [FromBody] HotelDto hotel
        )
        {
            try
            {
                using var conn =
                    new SqlConnection(_connectionString);

                conn.Open();

                var query = @"
                    INSERT INTO Hotel
                    (
                        Nombre,
                        Direccion,
                        Ciudad,
                        Telefono
                    )
                    VALUES
                    (
                        @Nombre,
                        @Direccion,
                        @Ciudad,
                        @Telefono
                    )";

                using var cmd =
                    new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Nombre", hotel.Nombre);

                cmd.Parameters.AddWithValue("@Direccion", hotel.Direccion);

                cmd.Parameters.AddWithValue("@Ciudad", hotel.Ciudad);

                cmd.Parameters.AddWithValue("@Telefono", hotel.Telefono);

                cmd.ExecuteNonQuery();

                return Ok(new
                {
                    mensaje = "Hotel creado correctamente"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    mensaje = "Error al crear hotel",
                    error = ex.Message
                });
            }
        }

        // =========================================
        // ACTUALIZAR HOTEL
        // =========================================

        [HttpPut("{id}")]
        public IActionResult UpdateHotel
        (
            int id,
            [FromBody] HotelDto hotel
        )
        {
            try
            {
                using var conn =
                    new SqlConnection(_connectionString);

                conn.Open();

                var query = @"
                    UPDATE Hotel
                    SET
                        Nombre = @Nombre,
                        Direccion = @Direccion,
                        Ciudad = @Ciudad,
                        Telefono = @Telefono
                    WHERE IdHotel = @IdHotel";

                using var cmd =
                    new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@IdHotel", id);

                cmd.Parameters.AddWithValue("@Nombre", hotel.Nombre);

                cmd.Parameters.AddWithValue("@Direccion", hotel.Direccion);

                cmd.Parameters.AddWithValue("@Ciudad", hotel.Ciudad);

                cmd.Parameters.AddWithValue("@Telefono", hotel.Telefono);

                cmd.ExecuteNonQuery();

                return Ok(new
                {
                    mensaje = "Hotel actualizado correctamente"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    mensaje = "Error al actualizar hotel",
                    error = ex.Message
                });
            }
        }

        // =========================================
        // ELIMINAR HOTEL
        // =========================================

        [HttpDelete("{id}")]
        public IActionResult DeleteHotel(int id)
        {
            try
            {
                using var conn =
                    new SqlConnection(_connectionString);

                conn.Open();

                var query = @"
                    DELETE FROM Hotel
                    WHERE IdHotel = @IdHotel";

                using var cmd =
                    new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue
                (
                    "@IdHotel",
                    id
                );

                cmd.ExecuteNonQuery();

                return Ok(new
                {
                    mensaje = "Hotel eliminado correctamente"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    mensaje = "Error al eliminar hotel",
                    error = ex.Message
                });
            }
        }
    }
}