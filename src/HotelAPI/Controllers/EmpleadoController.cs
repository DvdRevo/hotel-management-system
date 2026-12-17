using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace HotelAPI.Controllers
{
    public class EmpleadoDto
    {
        public int IdEmpleado { get; set; }

        public string Nombre { get; set; } = "";

        public string Apellido { get; set; } = "";

        public string Cargo { get; set; } = "";

        public string Telefono { get; set; } = "";

        public string Correo { get; set; } = "";
    }

    [ApiController]
    [Route("api/[controller]")]
    public class EmpleadoController : ControllerBase
    {
        private readonly string _connectionString;

        public EmpleadoController(IConfiguration config)
        {
            _connectionString =
                config.GetConnectionString("DefaultConnection")!;
        }

        // =========================================
        // GET EMPLEADOS
        // =========================================

        [HttpGet]
        public IActionResult GetEmpleados()
        {
            try
            {
                var empleados = new List<object>();

                using var conn =
                    new SqlConnection(_connectionString);

                conn.Open();

                var query = @"
                    SELECT
                        IdEmpleado,
                        Nombre,
                        Apellido,
                        Cargo,
                        Telefono,
                        Correo
                    FROM Empleado";

                using var cmd =
                    new SqlCommand(query, conn);

                using var reader =
                    cmd.ExecuteReader();

                while (reader.Read())
                {
                    empleados.Add(new
                    {
                        IdEmpleado = reader["IdEmpleado"],
                        Nombre = reader["Nombre"]?.ToString(),
                        Apellido = reader["Apellido"]?.ToString(),
                        Cargo = reader["Cargo"]?.ToString(),
                        Telefono = reader["Telefono"]?.ToString(),
                        Correo = reader["Correo"]?.ToString()
                    });
                }

                return Ok(empleados);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    mensaje = "Error al obtener empleados",
                    error = ex.Message
                });
            }
        }

        // =========================================
        // GET EMPLEADO POR ID
        // =========================================

        [HttpGet("{id}")]
        public IActionResult GetEmpleadoById(int id)
        {
            try
            {
                using var conn =
                    new SqlConnection(_connectionString);

                conn.Open();

                var query = @"
                    SELECT
                        IdEmpleado,
                        Nombre,
                        Apellido,
                        Cargo,
                        Telefono,
                        Correo
                    FROM Empleado
                    WHERE IdEmpleado = @IdEmpleado";

                using var cmd =
                    new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue
                (
                    "@IdEmpleado",
                    id
                );

                using var reader =
                    cmd.ExecuteReader();

                if (reader.Read())
                {
                    var empleado = new
                    {
                        IdEmpleado = reader["IdEmpleado"],
                        Nombre = reader["Nombre"]?.ToString(),
                        Apellido = reader["Apellido"]?.ToString(),
                        Cargo = reader["Cargo"]?.ToString(),
                        Telefono = reader["Telefono"]?.ToString(),
                        Correo = reader["Correo"]?.ToString()
                    };

                    return Ok(empleado);
                }

                return NotFound();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    mensaje = "Error al obtener empleado",
                    error = ex.Message
                });
            }
        }

        // =========================================
        // CREAR EMPLEADO
        // =========================================

        [HttpPost]
        public IActionResult CreateEmpleado
        (
            [FromBody] EmpleadoDto empleado
        )
        {
            try
            {
                using var conn =
                    new SqlConnection(_connectionString);

                conn.Open();

                var query = @"
                    INSERT INTO Empleado
                    (
                        Nombre,
                        Apellido,
                        Cargo,
                        Telefono,
                        Correo
                    )
                    VALUES
                    (
                        @Nombre,
                        @Apellido,
                        @Cargo,
                        @Telefono,
                        @Correo
                    )";

                using var cmd =
                    new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Nombre", empleado.Nombre);

                cmd.Parameters.AddWithValue("@Apellido", empleado.Apellido);

                cmd.Parameters.AddWithValue("@Cargo", empleado.Cargo);

                cmd.Parameters.AddWithValue("@Telefono", empleado.Telefono);

                cmd.Parameters.AddWithValue("@Correo", empleado.Correo);

                cmd.ExecuteNonQuery();

                return Ok(new
                {
                    mensaje = "Empleado creado correctamente"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    mensaje = "Error al crear empleado",
                    error = ex.Message
                });
            }
        }

        // =========================================
        // ACTUALIZAR EMPLEADO
        // =========================================

        [HttpPut("{id}")]
        public IActionResult UpdateEmpleado
        (
            int id,
            [FromBody] EmpleadoDto empleado
        )
        {
            try
            {
                using var conn =
                    new SqlConnection(_connectionString);

                conn.Open();

                var query = @"
                    UPDATE Empleado
                    SET
                        Nombre = @Nombre,
                        Apellido = @Apellido,
                        Cargo = @Cargo,
                        Telefono = @Telefono,
                        Correo = @Correo
                    WHERE IdEmpleado = @IdEmpleado";

                using var cmd =
                    new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@IdEmpleado", id);

                cmd.Parameters.AddWithValue("@Nombre", empleado.Nombre);

                cmd.Parameters.AddWithValue("@Apellido", empleado.Apellido);

                cmd.Parameters.AddWithValue("@Cargo", empleado.Cargo);

                cmd.Parameters.AddWithValue("@Telefono", empleado.Telefono);

                cmd.Parameters.AddWithValue("@Correo", empleado.Correo);

                cmd.ExecuteNonQuery();

                return Ok(new
                {
                    mensaje = "Empleado actualizado correctamente"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    mensaje = "Error al actualizar empleado",
                    error = ex.Message
                });
            }
        }

        // =========================================
        // ELIMINAR EMPLEADO
        // =========================================

        [HttpDelete("{id}")]
        public IActionResult DeleteEmpleado(int id)
        {
            try
            {
                using var conn =
                    new SqlConnection(_connectionString);

                conn.Open();

                var query = @"
                    DELETE FROM Empleado
                    WHERE IdEmpleado = @IdEmpleado";

                using var cmd =
                    new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue
                (
                    "@IdEmpleado",
                    id
                );

                cmd.ExecuteNonQuery();

                return Ok(new
                {
                    mensaje = "Empleado eliminado correctamente"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    mensaje = "Error al eliminar empleado",
                    error = ex.Message
                });
            }
        }
    }
}