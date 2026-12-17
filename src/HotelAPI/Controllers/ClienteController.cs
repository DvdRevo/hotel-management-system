using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace HotelAPI.Controllers
{
    public class ClienteCreateDto
    {
        public string Nombre { get; set; } = "";
        public string Apellido { get; set; } = "";
        public string Documento { get; set; } = "";
        public string Telefono { get; set; } = "";
        public string Correo { get; set; } = "";
    }

    [ApiController]
    [Route("api/[controller]")]
    public class ClienteController : ControllerBase
    {
        private readonly string _connectionString;

        public ClienteController(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("DefaultConnection")!;
        }

        [HttpGet]
        public IActionResult GetClientes()
        {
            try
            {
                var clientes = new List<object>();

                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                var query = "SELECT IdCliente, Nombre, Apellido, Documento, Telefono, Correo FROM Cliente";

                using var cmd = new SqlCommand(query, conn);
                using var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    clientes.Add(new
                    {
                        Id = reader["IdCliente"],
                        Nombre = reader["Nombre"]?.ToString(),
                        Apellido = reader["Apellido"]?.ToString(),
                        Documento = reader["Documento"]?.ToString(),
                        Telefono = reader["Telefono"]?.ToString(),
                        Correo = reader["Correo"]?.ToString()
                    });
                }

                return Ok(clientes);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    mensaje = "Error al obtener clientes",
                    error = ex.Message,
                    detalle = ex.InnerException?.Message
                });
            }
        }
[HttpGet("{id}")]
public IActionResult GetClienteById(int id)
{
    try
    {
        using var conn = new SqlConnection(_connectionString);
        conn.Open();

        var query = @"
            SELECT IdCliente, Nombre, Apellido, Documento, Telefono, Correo
            FROM Cliente
            WHERE IdCliente = @IdCliente";

        using var cmd = new SqlCommand(query, conn);

        cmd.Parameters.AddWithValue("@IdCliente", id);

        using var reader = cmd.ExecuteReader();

        if (reader.Read())
        {
            var cliente = new
            {
                Id = reader["IdCliente"],
                Nombre = reader["Nombre"]?.ToString(),
                Apellido = reader["Apellido"]?.ToString(),
                Documento = reader["Documento"]?.ToString(),
                Telefono = reader["Telefono"]?.ToString(),
                Correo = reader["Correo"]?.ToString()
            };

            return Ok(cliente);
        }

        return NotFound(new
        {
            mensaje = "Cliente no encontrado"
        });
    }
    catch (Exception ex)
    {
        return StatusCode(500, new
        {
            mensaje = "Error al buscar cliente",
            error = ex.Message,
            detalle = ex.InnerException?.Message
        });
    }
}
        [HttpPost]
        public IActionResult CreateCliente([FromBody] ClienteCreateDto cliente)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                var query = @"
                    INSERT INTO Cliente (Nombre, Apellido, Documento, Telefono, Correo)
                    OUTPUT INSERTED.IdCliente
                    VALUES (@Nombre, @Apellido, @Documento, @Telefono, @Correo);";

                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Nombre", cliente.Nombre);
                cmd.Parameters.AddWithValue("@Apellido", cliente.Apellido);
                cmd.Parameters.AddWithValue("@Documento", cliente.Documento);
                cmd.Parameters.AddWithValue("@Telefono", cliente.Telefono);
                cmd.Parameters.AddWithValue("@Correo", cliente.Correo);

                var nuevoId = cmd.ExecuteScalar();

                return Ok(new
                {
                    mensaje = "Cliente creado correctamente",
                    IdCliente = nuevoId,
                    cliente.Nombre,
                    cliente.Apellido
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    mensaje = "Error al crear cliente",
                    error = ex.Message,
                    detalle = ex.InnerException?.Message
                });
            }
        }
    [HttpPut("{id}")]
public IActionResult UpdateCliente(int id, [FromBody] ClienteCreateDto cliente)
{
    try
    {
        using var conn = new SqlConnection(_connectionString);
        conn.Open();

        var query = @"
            UPDATE Cliente
            SET Nombre = @Nombre,
                Apellido = @Apellido,
                Documento = @Documento,
                Telefono = @Telefono,
                Correo = @Correo
            WHERE IdCliente = @IdCliente";

        using var cmd = new SqlCommand(query, conn);

        cmd.Parameters.AddWithValue("@IdCliente", id);
        cmd.Parameters.AddWithValue("@Nombre", cliente.Nombre);
        cmd.Parameters.AddWithValue("@Apellido", cliente.Apellido);
        cmd.Parameters.AddWithValue("@Documento", cliente.Documento);
        cmd.Parameters.AddWithValue("@Telefono", cliente.Telefono);
        cmd.Parameters.AddWithValue("@Correo", cliente.Correo);

        int filasAfectadas = cmd.ExecuteNonQuery();

        if (filasAfectadas > 0)
        {
            return Ok(new
            {
                mensaje = "Cliente actualizado correctamente"
            });
        }

        return NotFound(new
        {
            mensaje = "Cliente no encontrado"
        });
    }
    catch (Exception ex)
    {
        return StatusCode(500, new
        {
            mensaje = "Error al actualizar cliente",
            error = ex.Message,
            detalle = ex.InnerException?.Message
        });
    }
}
[HttpDelete("{id}")]
public IActionResult DeleteCliente(int id)
{
    try
    {
        using var conn = new SqlConnection(_connectionString);
        conn.Open();

        var query = @"
            DELETE FROM Cliente
            WHERE IdCliente = @IdCliente";

        using var cmd = new SqlCommand(query, conn);

        cmd.Parameters.AddWithValue("@IdCliente", id);

        int filasAfectadas = cmd.ExecuteNonQuery();

        if (filasAfectadas > 0)
        {
            return Ok(new
            {
                mensaje = "Cliente eliminado correctamente"
            });
        }

        return NotFound(new
        {
            mensaje = "Cliente no encontrado"
        });
    }
    catch (Exception ex)
    {
        return StatusCode(500, new
        {
            mensaje = "Error al eliminar cliente",
            error = ex.Message,
            detalle = ex.InnerException?.Message
        });
    }
}
    }
}