using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace HotelAPI.Controllers
{
    public class ReservacionDto
    {
        public int IdReservacion { get; set; }

        public int IdCliente { get; set; }

        public int IdEmpleado { get; set; }

        public int IdHotel { get; set; }

        public int IdHabitacion { get; set; }

        public DateTime FechaEntrada { get; set; }

        public DateTime FechaSalida { get; set; }

        public decimal Total { get; set; }

        public string Estado { get; set; } = "";

        public string Comentarios { get; set; } = "";
    }

    [ApiController]
    [Route("api/[controller]")]
    public class ReservacionController : ControllerBase
    {
        private readonly string _connectionString;

        public ReservacionController(IConfiguration config)
        {
            _connectionString =
                config.GetConnectionString("DefaultConnection")!;
        }

        // =========================================
        // GET TODAS LAS RESERVACIONES
        // =========================================

        [HttpGet]
        public IActionResult GetReservaciones()
        {
            try
            {
                var reservaciones = new List<object>();

                using var conn =
                    new SqlConnection(_connectionString);

                conn.Open();

                var query = @"
                    SELECT
                        r.IdReservacion,
                        c.Nombre + ' ' + c.Apellido AS Cliente,
                        e.Nombre + ' ' + e.Apellido AS Empleado,
                        h.Nombre AS Hotel,
                        hb.NumeroHabitacion,
                        r.FechaEntrada,
                        r.FechaSalida,
                        r.Estado,
                        dr.PrecioNoche,
                        dr.CantidadNoches,
                        dr.Subtotal
                    FROM Reservacion r
                    INNER JOIN Cliente c
                        ON r.IdCliente = c.IdCliente
                    INNER JOIN Empleado e
                        ON r.IdEmpleado = e.IdEmpleado
                    INNER JOIN Hotel h
                        ON r.IdHotel = h.IdHotel
                    INNER JOIN DetalleReservacion dr
                        ON r.IdReservacion = dr.IdReservacion
                    INNER JOIN Habitacion hb
                        ON dr.IdHabitacion = hb.IdHabitacion";

                using var cmd =
                    new SqlCommand(query, conn);

                using var reader =
                    cmd.ExecuteReader();

                while (reader.Read())
                {
                    reservaciones.Add(new
                    {
                        IdReservacion = reader["IdReservacion"],
                        Cliente = reader["Cliente"]?.ToString(),
                        Empleado = reader["Empleado"]?.ToString(),
                        Hotel = reader["Hotel"]?.ToString(),
                        NumeroHabitacion = reader["NumeroHabitacion"],
                        FechaEntrada = reader["FechaEntrada"],
                        FechaSalida = reader["FechaSalida"],
                        Estado = reader["Estado"]?.ToString(),
                        PrecioNoche = reader["PrecioNoche"],
                        CantidadNoches = reader["CantidadNoches"],
                        Subtotal = reader["Subtotal"]
                    });
                }

                return Ok(reservaciones);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    mensaje = "Error al obtener reservaciones",
                    error = ex.Message
                });
            }
        }

        // =========================================
        // GET RESERVACION COMPLETA
        // =========================================

        [HttpGet("{id}")]
        public IActionResult GetReservacionById(int id)
        {
            try
            {
                var reservaciones = new List<object>();

                using var conn =
                    new SqlConnection(_connectionString);

                conn.Open();

                var query = @"
                    SELECT
                        r.IdReservacion,
                        c.Nombre + ' ' + c.Apellido AS Cliente,
                        e.Nombre + ' ' + e.Apellido AS Empleado,
                        h.Nombre AS Hotel,
                        hb.NumeroHabitacion,
                        r.FechaEntrada,
                        r.FechaSalida,
                        r.Estado,
                        dr.PrecioNoche,
                        dr.CantidadNoches,
                        dr.Subtotal
                    FROM Reservacion r
                    INNER JOIN Cliente c
                        ON r.IdCliente = c.IdCliente
                    INNER JOIN Empleado e
                        ON r.IdEmpleado = e.IdEmpleado
                    INNER JOIN Hotel h
                        ON r.IdHotel = h.IdHotel
                    INNER JOIN DetalleReservacion dr
                        ON r.IdReservacion = dr.IdReservacion
                    INNER JOIN Habitacion hb
                        ON dr.IdHabitacion = hb.IdHabitacion
                    WHERE r.IdReservacion = @IdReservacion";

                using var cmd =
                    new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue
                (
                    "@IdReservacion",
                    id
                );

                using var reader =
                    cmd.ExecuteReader();

                while (reader.Read())
                {
                    reservaciones.Add(new
                    {
                        IdReservacion = reader["IdReservacion"],
                        Cliente = reader["Cliente"]?.ToString(),
                        Empleado = reader["Empleado"]?.ToString(),
                        Hotel = reader["Hotel"]?.ToString(),
                        NumeroHabitacion = reader["NumeroHabitacion"],
                        FechaEntrada = reader["FechaEntrada"],
                        FechaSalida = reader["FechaSalida"],
                        Estado = reader["Estado"]?.ToString(),
                        PrecioNoche = reader["PrecioNoche"],
                        CantidadNoches = reader["CantidadNoches"],
                        Subtotal = reader["Subtotal"]
                    });
                }

                return Ok(reservaciones);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    mensaje = "Error al obtener reservacion",
                    error = ex.Message
                });
            }
        }

        // =========================================
        // GET DETALLE DE RESERVACIONES (usado por Reportes/Exportar)
        // =========================================

        [HttpGet("detalles")]
        public IActionResult GetDetalles()
        {
            try
            {
                var detalles = new List<object>();

                using var conn =
                    new SqlConnection(_connectionString);

                conn.Open();

                var query = @"
                    SELECT
                        IdDetalle,
                        IdReservacion,
                        IdHabitacion,
                        PrecioNoche,
                        CantidadNoches,
                        Subtotal
                    FROM DetalleReservacion";

                using var cmd =
                    new SqlCommand(query, conn);

                using var reader =
                    cmd.ExecuteReader();

                while (reader.Read())
                {
                    detalles.Add(new
                    {
                        IdDetalle = reader["IdDetalle"],
                        IdReservacion = reader["IdReservacion"],
                        IdHabitacion = reader["IdHabitacion"],
                        PrecioNoche = reader["PrecioNoche"],
                        CantidadNoches = reader["CantidadNoches"],
                        Subtotal = reader["Subtotal"]
                    });
                }

                return Ok(detalles);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    mensaje = "Error al obtener detalles de reservacion",
                    error = ex.Message
                });
            }
        }

        // =========================================
        // GET SIMPLE PARA EDITAR
        // =========================================

        [HttpGet("editar/{id}")]
        public IActionResult GetReservacionEditar(int id)
        {
            try
            {
                using var conn =
                    new SqlConnection(_connectionString);

                conn.Open();

                var query = @"
                    SELECT
                        IdReservacion,
                        IdCliente,
                        IdEmpleado,
                        IdHotel,
                        FechaEntrada,
                        FechaSalida,
                        Total,
                        Estado,
                        Comentarios
                    FROM Reservacion
                    WHERE IdReservacion = @IdReservacion";

                using var cmd =
                    new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue
                (
                    "@IdReservacion",
                    id
                );

                using var reader =
                    cmd.ExecuteReader();

                if (reader.Read())
                {
                    var reservacion = new
                    {
                        IdReservacion = reader["IdReservacion"],
                        IdCliente = reader["IdCliente"],
                        IdEmpleado = reader["IdEmpleado"],
                        IdHotel = reader["IdHotel"],
                        FechaEntrada = reader["FechaEntrada"],
                        FechaSalida = reader["FechaSalida"],
                        Total = reader["Total"],
                        Estado = reader["Estado"]?.ToString(),
                        Comentarios = reader["Comentarios"]?.ToString()
                    };

                    return Ok(reservacion);
                }

                return NotFound();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    mensaje = "Error al obtener reservacion para editar",
                    error = ex.Message
                });
            }
        }

        // =========================================
        // CREAR RESERVACION
        // =========================================

        [HttpPost]
        public IActionResult CreateReservacion
        (
            [FromBody] ReservacionDto reservacion
        )
        {
            try
            {
                if (reservacion.FechaSalida.Date < reservacion.FechaEntrada.Date)
                {
                    return BadRequest(new
                    {
                        mensaje = "La fecha de salida no puede ser anterior a la fecha de entrada"
                    });
                }

                using var conn =
                    new SqlConnection(_connectionString);

                conn.Open();

                // All the steps below run in ONE transaction: if any step fails,
                // nothing is saved (no reservation without detail, no room
                // marked as occupied for a reservation that doesn't exist).
                using var tx = conn.BeginTransaction();

                // The room must exist and be available before we book it
                var queryDisponible = @"
                    SELECT Estado
                    FROM Habitacion
                    WHERE IdHabitacion = @IdHabitacion";

                using (var cmdDisponible = new SqlCommand(queryDisponible, conn, tx))
                {
                    cmdDisponible.Parameters.AddWithValue("@IdHabitacion", reservacion.IdHabitacion);

                    var estadoHabitacion = cmdDisponible.ExecuteScalar()?.ToString();

                    if (estadoHabitacion == null)
                    {
                        return NotFound(new { mensaje = "La habitacion no existe" });
                    }

                    if (estadoHabitacion != "Disponible")
                    {
                        return Conflict(new
                        {
                            mensaje = $"La habitacion no esta disponible (estado actual: {estadoHabitacion})"
                        });
                    }
                }

                var queryReservacion = @"
                    INSERT INTO Reservacion
                    (
                        IdCliente,
                        IdEmpleado,
                        IdHotel,
                        FechaEntrada,
                        FechaSalida,
                        Total,
                        Estado,
                        Comentarios
                    )
                    OUTPUT INSERTED.IdReservacion
                    VALUES
                    (
                        @IdCliente,
                        @IdEmpleado,
                        @IdHotel,
                        @FechaEntrada,
                        @FechaSalida,
                        0,
                        @Estado,
                        @Comentarios
                    )";

                using var cmdReservacion =
                    new SqlCommand(queryReservacion, conn, tx);

                cmdReservacion.Parameters.AddWithValue("@IdCliente", reservacion.IdCliente);

                cmdReservacion.Parameters.AddWithValue("@IdEmpleado", reservacion.IdEmpleado);

                cmdReservacion.Parameters.AddWithValue("@IdHotel", reservacion.IdHotel);

                cmdReservacion.Parameters.AddWithValue("@FechaEntrada", reservacion.FechaEntrada);

                cmdReservacion.Parameters.AddWithValue("@FechaSalida", reservacion.FechaSalida);

                cmdReservacion.Parameters.AddWithValue("@Estado", reservacion.Estado);

                cmdReservacion.Parameters.AddWithValue
                (
                    "@Comentarios",
                    string.IsNullOrWhiteSpace(reservacion.Comentarios)
                        ? DBNull.Value
                        : reservacion.Comentarios
                );

                int idReservacion =
                    Convert.ToInt32
                    (
                        cmdReservacion.ExecuteScalar()
                    );

                int cantidadNoches =
                    Math.Max
                    (
                        1,
                        (int)Math.Ceiling
                        (
                            (reservacion.FechaSalida.Date -
                             reservacion.FechaEntrada.Date)
                            .TotalDays
                        )
                    );

                var queryPrecio = @"
                    SELECT th.PrecioBase
                    FROM Habitacion h
                    INNER JOIN TipoHabitacion th
                        ON h.IdTipoHabitacion = th.IdTipoHabitacion
                    WHERE h.IdHabitacion = @IdHabitacion";

                using var cmdPrecio =
                    new SqlCommand(queryPrecio, conn, tx);

                cmdPrecio.Parameters.AddWithValue
                (
                    "@IdHabitacion",
                    reservacion.IdHabitacion
                );

                decimal precioNoche =
                    Convert.ToDecimal
                    (
                        cmdPrecio.ExecuteScalar()
                    );

                decimal subtotal =
                    cantidadNoches * precioNoche;

                var queryActualizarTotal = @"
                    UPDATE Reservacion
                    SET Total = @Total
                    WHERE IdReservacion = @IdReservacion";

                using var cmdActualizar =
                    new SqlCommand(queryActualizarTotal, conn, tx);

                cmdActualizar.Parameters.AddWithValue
                (
                    "@Total",
                    subtotal
                );

                cmdActualizar.Parameters.AddWithValue
                (
                    "@IdReservacion",
                    idReservacion
                );

                cmdActualizar.ExecuteNonQuery();

                var queryDetalle = @"
                    INSERT INTO DetalleReservacion
                    (
                        IdReservacion,
                        IdHabitacion,
                        PrecioNoche,
                        CantidadNoches,
                        Subtotal
                    )
                    VALUES
                    (
                        @IdReservacion,
                        @IdHabitacion,
                        @PrecioNoche,
                        @CantidadNoches,
                        @Subtotal
                    )";

                using var cmdDetalle =
                    new SqlCommand(queryDetalle, conn, tx);

                cmdDetalle.Parameters.AddWithValue
                (
                    "@IdReservacion",
                    idReservacion
                );

                cmdDetalle.Parameters.AddWithValue
                (
                    "@IdHabitacion",
                    reservacion.IdHabitacion
                );

                cmdDetalle.Parameters.AddWithValue
                (
                    "@PrecioNoche",
                    precioNoche
                );

                cmdDetalle.Parameters.AddWithValue
                (
                    "@CantidadNoches",
                    cantidadNoches
                );

                cmdDetalle.Parameters.AddWithValue
                (
                    "@Subtotal",
                    subtotal
                );

                cmdDetalle.ExecuteNonQuery();

                // =========================================
                // MARCAR HABITACION OCUPADA
                // =========================================

                var queryEstado = @"
                    UPDATE Habitacion
                    SET Estado = 'Ocupada'
                    WHERE IdHabitacion = @IdHabitacion";

                using var cmdEstado =
                    new SqlCommand(queryEstado, conn, tx);

                cmdEstado.Parameters.AddWithValue
                (
                    "@IdHabitacion",
                    reservacion.IdHabitacion
                );

                cmdEstado.ExecuteNonQuery();

                tx.Commit();

                return Ok(new
                {
                    mensaje = "Reservacion creada correctamente"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    mensaje = "Error al crear reservacion",
                    error = ex.Message
                });
            }
        }

        // =========================================
        // ACTUALIZAR RESERVACION
        // =========================================

        [HttpPut("{id}")]
        public IActionResult UpdateReservacion
        (
            int id,
            [FromBody] ReservacionDto reservacion
        )
        {
            try
            {
                using var conn =
                    new SqlConnection(_connectionString);

                conn.Open();

                using var tx = conn.BeginTransaction();

                int cantidadNoches =
                    Math.Max
                    (
                        1,
                        (int)Math.Ceiling
                        (
                            (reservacion.FechaSalida.Date -
                             reservacion.FechaEntrada.Date)
                            .TotalDays
                        )
                    );

                var queryPrecio = @"
                    SELECT th.PrecioBase
                    FROM Habitacion h
                    INNER JOIN TipoHabitacion th
                        ON h.IdTipoHabitacion = th.IdTipoHabitacion
                    INNER JOIN DetalleReservacion dr
                        ON h.IdHabitacion = dr.IdHabitacion
                    WHERE dr.IdReservacion = @IdReservacion";

                using var cmdPrecio =
                    new SqlCommand(queryPrecio, conn, tx);

                cmdPrecio.Parameters.AddWithValue
                (
                    "@IdReservacion",
                    id
                );

                decimal precioNoche =
                    Convert.ToDecimal
                    (
                        cmdPrecio.ExecuteScalar()
                    );

                decimal subtotal =
                    cantidadNoches * precioNoche;

                var queryReservacion = @"
                    UPDATE Reservacion
                    SET
                        IdCliente = @IdCliente,
                        IdEmpleado = @IdEmpleado,
                        IdHotel = @IdHotel,
                        FechaEntrada = @FechaEntrada,
                        FechaSalida = @FechaSalida,
                        Total = @Total,
                        Estado = @Estado,
                        Comentarios = @Comentarios
                    WHERE IdReservacion = @IdReservacion";

                using var cmdReservacion =
                    new SqlCommand(queryReservacion, conn, tx);

                cmdReservacion.Parameters.AddWithValue
                (
                    "@IdReservacion",
                    id
                );

                cmdReservacion.Parameters.AddWithValue
                (
                    "@IdCliente",
                    reservacion.IdCliente
                );

                cmdReservacion.Parameters.AddWithValue
                (
                    "@IdEmpleado",
                    reservacion.IdEmpleado
                );

                cmdReservacion.Parameters.AddWithValue
                (
                    "@IdHotel",
                    reservacion.IdHotel
                );

                cmdReservacion.Parameters.AddWithValue
                (
                    "@FechaEntrada",
                    reservacion.FechaEntrada
                );

                cmdReservacion.Parameters.AddWithValue
                (
                    "@FechaSalida",
                    reservacion.FechaSalida
                );

                cmdReservacion.Parameters.AddWithValue
                (
                    "@Total",
                    subtotal
                );

                cmdReservacion.Parameters.AddWithValue
                (
                    "@Estado",
                    reservacion.Estado
                );

                cmdReservacion.Parameters.AddWithValue
                (
                    "@Comentarios",
                    string.IsNullOrWhiteSpace(reservacion.Comentarios)
                        ? DBNull.Value
                        : reservacion.Comentarios
                );

                cmdReservacion.ExecuteNonQuery();

                var queryDetalle = @"
                    UPDATE DetalleReservacion
                    SET
                        PrecioNoche = @PrecioNoche,
                        CantidadNoches = @CantidadNoches,
                        Subtotal = @Subtotal
                    WHERE IdReservacion = @IdReservacion";

                using var cmdDetalle =
                    new SqlCommand(queryDetalle, conn, tx);

                cmdDetalle.Parameters.AddWithValue
                (
                    "@PrecioNoche",
                    precioNoche
                );

                cmdDetalle.Parameters.AddWithValue
                (
                    "@CantidadNoches",
                    cantidadNoches
                );

                cmdDetalle.Parameters.AddWithValue
                (
                    "@Subtotal",
                    subtotal
                );

                cmdDetalle.Parameters.AddWithValue
                (
                    "@IdReservacion",
                    id
                );

                cmdDetalle.ExecuteNonQuery();

                tx.Commit();

                return Ok(new
                {
                    mensaje = "Reservacion actualizada correctamente"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    mensaje = "Error al actualizar reservacion",
                    error = ex.Message
                });
            }
        }

        // =========================================
        // ELIMINAR RESERVACION
        // =========================================

        [HttpDelete("{id}")]
        public IActionResult DeleteReservacion(int id)
        {
            try
            {
                using var conn =
                    new SqlConnection(_connectionString);

                conn.Open();

                using var tx = conn.BeginTransaction();

                // Free the room(s) of this reservation before deleting it
                var queryLiberar = @"
                    UPDATE Habitacion
                    SET Estado = 'Disponible'
                    WHERE IdHabitacion IN
                    (
                        SELECT IdHabitacion
                        FROM DetalleReservacion
                        WHERE IdReservacion = @IdReservacion
                    )";

                using var cmdLiberar =
                    new SqlCommand(queryLiberar, conn, tx);

                cmdLiberar.Parameters.AddWithValue
                (
                    "@IdReservacion",
                    id
                );

                cmdLiberar.ExecuteNonQuery();

                var queryDetalle = @"
                    DELETE FROM DetalleReservacion
                    WHERE IdReservacion = @IdReservacion";

                using var cmdDetalle =
                    new SqlCommand(queryDetalle, conn, tx);

                cmdDetalle.Parameters.AddWithValue
                (
                    "@IdReservacion",
                    id
                );

                cmdDetalle.ExecuteNonQuery();

                var queryReservacion = @"
                    DELETE FROM Reservacion
                    WHERE IdReservacion = @IdReservacion";

                using var cmdReservacion =
                    new SqlCommand(queryReservacion, conn, tx);

                cmdReservacion.Parameters.AddWithValue
                (
                    "@IdReservacion",
                    id
                );

                int eliminadas = cmdReservacion.ExecuteNonQuery();

                if (eliminadas == 0)
                {
                    return NotFound(new { mensaje = "La reservacion no existe" });
                }

                tx.Commit();

                return Ok(new
                {
                    mensaje = "Reservacion eliminada correctamente"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    mensaje = "Error al eliminar reservacion",
                    error = ex.Message
                });
            }
        }
    }
}