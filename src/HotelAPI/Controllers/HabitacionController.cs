using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace HotelAPI.Controllers
{
    public class HabitacionDto
    {
        public int IdHabitacion { get; set; }
        public int IdHotel { get; set; }
        public int IdTipoHabitacion { get; set; }
        public int NumeroHabitacion { get; set; }
        public int Piso { get; set; }
        public string Estado { get; set; } = "";
    }

    [ApiController]
    [Route("api/[controller]")]
    public class HabitacionController : ControllerBase
    {
        private readonly string _connectionString;

        public HabitacionController(IConfiguration config)
        {
            _connectionString =
                config.GetConnectionString("DefaultConnection")!;
        }

        // =========================================
        // GET TODAS LAS HABITACIONES
        // =========================================

        [HttpGet]
        public IActionResult GetHabitaciones()
        {
            try
            {
                var habitaciones = new List<object>();

                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                var query = @"
                    SELECT
                        h.IdHabitacion,
                        ho.Nombre AS Hotel,
                        th.Nombre AS TipoHabitacion,
                        h.NumeroHabitacion,
                        h.Piso,
                        h.Estado
                    FROM Habitacion h
                    INNER JOIN Hotel ho ON h.IdHotel = ho.IdHotel
                    INNER JOIN TipoHabitacion th ON h.IdTipoHabitacion = th.IdTipoHabitacion";

                using var cmd = new SqlCommand(query, conn);
                using var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    habitaciones.Add(new
                    {
                        IdHabitacion = reader["IdHabitacion"],
                        Hotel = reader["Hotel"]?.ToString(),
                        TipoHabitacion = reader["TipoHabitacion"]?.ToString(),
                        NumeroHabitacion = reader["NumeroHabitacion"],
                        Piso = reader["Piso"],
                        Estado = reader["Estado"]?.ToString()
                    });
                }

                return Ok(habitaciones);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    mensaje = "Error al obtener habitaciones",
                    error = ex.Message
                });
            }
        }

        // =========================================
        // GET SIMPLE EDITAR
        // =========================================

        [HttpGet("editar/{id}")]
        public IActionResult GetHabitacionEditar(int id)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                var query = @"
                    SELECT IdHabitacion, IdHotel, IdTipoHabitacion,
                           NumeroHabitacion, Piso, Estado
                    FROM Habitacion
                    WHERE IdHabitacion = @IdHabitacion";

                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@IdHabitacion", id);
                using var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return Ok(new
                    {
                        IdHabitacion = reader["IdHabitacion"],
                        IdHotel = reader["IdHotel"],
                        IdTipoHabitacion = reader["IdTipoHabitacion"],
                        NumeroHabitacion = reader["NumeroHabitacion"],
                        Piso = reader["Piso"],
                        Estado = reader["Estado"]?.ToString()
                    });
                }

                return NotFound();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    mensaje = "Error al obtener habitacion",
                    error = ex.Message
                });
            }
        }

        // =========================================
        // GET TIPOS DE HABITACION
        // =========================================

        [HttpGet("tipos")]
        public IActionResult GetTiposHabitacion()
        {
            try
            {
                var tipos = new List<object>();

                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                var query = @"
                    SELECT IdTipoHabitacion, Nombre, PrecioBase
                    FROM TipoHabitacion
                    ORDER BY Nombre";

                using var cmd = new SqlCommand(query, conn);
                using var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    tipos.Add(new
                    {
                        IdTipoHabitacion = reader["IdTipoHabitacion"],
                        Nombre = reader["Nombre"]?.ToString(),
                        PrecioBase = reader["PrecioBase"]
                    });
                }

                return Ok(tipos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    mensaje = "Error al obtener tipos de habitacion",
                    error = ex.Message
                });
            }
        }

        // =========================================
        // GET PISOS POR HOTEL
        // =========================================

        [HttpGet("pisos/{idHotel}")]
        public IActionResult GetPisosPorHotel(int idHotel)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                var query = @"
                    SELECT ISNULL(MAX(Piso), 0)
                    FROM Habitacion
                    WHERE IdHotel = @IdHotel";

                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@IdHotel", idHotel);

                int maxPiso = Convert.ToInt32(cmd.ExecuteScalar());

                if (maxPiso < 10) maxPiso = 10;

                var pisos = Enumerable.Range(1, maxPiso)
                    .Select(p => new { Piso = p })
                    .ToList<object>();

                return Ok(pisos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    mensaje = "Error al obtener pisos",
                    error = ex.Message
                });
            }
        }

        // =========================================
        // GET NUMEROS DISPONIBLES POR HOTEL
        // =========================================

        [HttpGet("numerosDisponibles/{idHotel}")]
        public IActionResult GetNumerosDisponibles(int idHotel)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                var queryExistentes = @"
                    SELECT NumeroHabitacion
                    FROM Habitacion
                    WHERE IdHotel = @IdHotel
                    ORDER BY NumeroHabitacion";

                using var cmd = new SqlCommand(queryExistentes, conn);
                cmd.Parameters.AddWithValue("@IdHotel", idHotel);
                using var reader = cmd.ExecuteReader();

                var numerosExistentes = new HashSet<int>();
                while (reader.Read())
                    numerosExistentes.Add(Convert.ToInt32(reader["NumeroHabitacion"]));

                reader.Close();

                var disponibles = new List<object>();

                if (numerosExistentes.Count == 0)
                {
                    for (int i = 101; i <= 110; i++)
                        disponibles.Add(new { Numero = i });
                    return Ok(disponibles);
                }

                var secuencias = numerosExistentes
                    .Select(n => (n / 100) * 100)
                    .Distinct()
                    .OrderBy(s => s)
                    .ToList();

                int nuevaSecuencia = (secuencias.Max() + 100);
                secuencias.Add(nuevaSecuencia);

                foreach (int base100 in secuencias)
                {
                    int inicio = base100 + 1;
                    int fin = base100 + 99;

                    var enSecuencia = numerosExistentes
                        .Where(n => n >= inicio && n <= fin)
                        .OrderBy(n => n)
                        .ToList();

                    if (enSecuencia.Count == 0)
                    {
                        for (int i = inicio; i <= inicio + 4 && i <= fin; i++)
                            disponibles.Add(new { Numero = i });
                        continue;
                    }

                    for (int num = inicio; num <= enSecuencia.Max() + 1 && num <= fin; num++)
                    {
                        if (!numerosExistentes.Contains(num))
                            disponibles.Add(new { Numero = num });
                    }
                }

                return Ok(disponibles.OrderBy(o => ((dynamic)o).Numero).ToList());
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    mensaje = "Error al obtener numeros disponibles",
                    error = ex.Message
                });
            }
        }

        // =========================================
        // CREAR HABITACION
        // =========================================

        [HttpPost]
        public IActionResult CreateHabitacion([FromBody] HabitacionDto habitacion)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                var query = @"
                    INSERT INTO Habitacion (IdHotel, IdTipoHabitacion, NumeroHabitacion, Piso, Estado)
                    VALUES (@IdHotel, @IdTipoHabitacion, @NumeroHabitacion, @Piso, @Estado)";

                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@IdHotel", habitacion.IdHotel);
                cmd.Parameters.AddWithValue("@IdTipoHabitacion", habitacion.IdTipoHabitacion);
                cmd.Parameters.AddWithValue("@NumeroHabitacion", habitacion.NumeroHabitacion);
                cmd.Parameters.AddWithValue("@Piso", habitacion.Piso);
                cmd.Parameters.AddWithValue("@Estado", habitacion.Estado);
                cmd.ExecuteNonQuery();

                return Ok(new { mensaje = "Habitacion creada correctamente" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    mensaje = "Error al crear habitacion",
                    error = ex.Message
                });
            }
        }

        // =========================================
        // ACTUALIZAR HABITACION
        // =========================================

        [HttpPut("{id}")]
        public IActionResult UpdateHabitacion(int id, [FromBody] HabitacionDto habitacion)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                var query = @"
                    UPDATE Habitacion
                    SET IdHotel = @IdHotel,
                        IdTipoHabitacion = @IdTipoHabitacion,
                        NumeroHabitacion = @NumeroHabitacion,
                        Piso = @Piso,
                        Estado = @Estado
                    WHERE IdHabitacion = @IdHabitacion";

                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@IdHabitacion", id);
                cmd.Parameters.AddWithValue("@IdHotel", habitacion.IdHotel);
                cmd.Parameters.AddWithValue("@IdTipoHabitacion", habitacion.IdTipoHabitacion);
                cmd.Parameters.AddWithValue("@NumeroHabitacion", habitacion.NumeroHabitacion);
                cmd.Parameters.AddWithValue("@Piso", habitacion.Piso);
                cmd.Parameters.AddWithValue("@Estado", habitacion.Estado);
                cmd.ExecuteNonQuery();

                return Ok(new { mensaje = "Habitacion actualizada correctamente" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    mensaje = "Error al actualizar habitacion",
                    error = ex.Message
                });
            }
        }

        // =========================================
        // ELIMINAR HABITACION
        // =========================================

        [HttpDelete("{id}")]
        public IActionResult DeleteHabitacion(int id)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                var query = @"
                    DELETE FROM Habitacion
                    WHERE IdHabitacion = @IdHabitacion";

                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@IdHabitacion", id);
                cmd.ExecuteNonQuery();

                return Ok(new { mensaje = "Habitacion eliminada correctamente" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    mensaje = "Error al eliminar habitacion",
                    error = ex.Message
                });
            }
        }

        // =========================================
        // HABITACIONES DISPONIBLES (por hotel)
        // Usado por la vista de Reservaciones
        // =========================================

        [HttpGet("disponibles")]
        public IActionResult GetHabitacionesDisponibles(int idHotel)
        {
            try
            {
                var habitaciones = new List<object>();

                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                var query = @"
                    SELECT
                        h.IdHabitacion,
                        ho.Nombre AS Hotel,
                        th.Nombre AS TipoHabitacion,
                        th.PrecioBase,
                        h.NumeroHabitacion,
                        h.Piso,
                        h.Estado
                    FROM Habitacion h
                    INNER JOIN Hotel ho ON h.IdHotel = ho.IdHotel
                    INNER JOIN TipoHabitacion th ON h.IdTipoHabitacion = th.IdTipoHabitacion
                    WHERE h.Estado = 'Disponible'
                    AND h.IdHotel = @IdHotel";

                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@IdHotel", idHotel);
                using var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    habitaciones.Add(new
                    {
                        IdHabitacion = reader["IdHabitacion"],
                        Hotel = reader["Hotel"]?.ToString(),
                        TipoHabitacion = reader["TipoHabitacion"]?.ToString(),
                        PrecioBase = reader["PrecioBase"],
                        NumeroHabitacion = reader["NumeroHabitacion"],
                        Piso = reader["Piso"],
                        Estado = reader["Estado"]?.ToString()
                    });
                }

                return Ok(habitaciones);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    mensaje = "Error al obtener habitaciones disponibles",
                    error = ex.Message
                });
            }
        }

        // =========================================
        // HABITACIONES POR ESTADO — REPORTE GLOBAL
        // GET api/Habitacion/porEstado?estado=Disponible
        // GET api/Habitacion/porEstado?estado=Ocupada
        // GET api/Habitacion/porEstado?estado=Mantenimiento
        // Devuelve todas las habitaciones del estado
        // indicado sin filtrar por hotel, para reportes.
        // =========================================

        [HttpGet("porEstado")]
        public IActionResult GetHabitacionesPorEstado([FromQuery] string estado = "Disponible")
        {
            var estadosValidos = new[] { "Disponible", "Ocupada", "Mantenimiento" };
            if (!estadosValidos.Contains(estado, StringComparer.OrdinalIgnoreCase))
            {
                return BadRequest(new
                {
                    mensaje = "Estado inválido. Use: Disponible, Ocupada o Mantenimiento."
                });
            }

            try
            {
                var habitaciones = new List<object>();

                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                var query = @"
                    SELECT
                        h.IdHabitacion,
                        ho.Nombre        AS Hotel,
                        th.Nombre        AS TipoHabitacion,
                        th.PrecioBase,
                        h.NumeroHabitacion,
                        h.Piso,
                        h.Estado
                    FROM Habitacion h
                    INNER JOIN Hotel          ho ON h.IdHotel          = ho.IdHotel
                    INNER JOIN TipoHabitacion th ON h.IdTipoHabitacion = th.IdTipoHabitacion
                    WHERE h.Estado = @Estado
                    ORDER BY ho.Nombre, h.NumeroHabitacion";

                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Estado", estado);
                using var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    habitaciones.Add(new
                    {
                        IdHabitacion     = reader["IdHabitacion"],
                        Hotel            = reader["Hotel"]?.ToString(),
                        TipoHabitacion   = reader["TipoHabitacion"]?.ToString(),
                        PrecioBase       = reader["PrecioBase"],
                        NumeroHabitacion = reader["NumeroHabitacion"],
                        Piso             = reader["Piso"],
                        Estado           = reader["Estado"]?.ToString()
                    });
                }

                return Ok(habitaciones);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    mensaje = "Error al obtener habitaciones por estado",
                    error   = ex.Message
                });
            }
        }
    }
}
