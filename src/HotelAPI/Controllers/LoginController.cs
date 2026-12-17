using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace HotelAPI.Controllers
{
    public class LoginDto
    {
        public string Usuario { get; set; } = "";

        public string Contrasena { get; set; } = "";
    }

    [ApiController]
    [Route("api/[controller]")]
    public class LoginController : ControllerBase
    {
        private readonly string _connectionString;

        private static readonly PasswordHasher<string> _passwordHasher = new();

        public LoginController(IConfiguration config)
        {
            _connectionString =
                config.GetConnectionString("DefaultConnection")!;
        }

        // =========================================
        // LOGIN
        // =========================================

        [HttpPost]
        public IActionResult Login
        (
            [FromBody] LoginDto login
        )
        {
            try
            {
                using var conn =
                    new SqlConnection(_connectionString);

                conn.Open();

                // Passwords are stored as salted PBKDF2 hashes (ASP.NET Core
                // PasswordHasher), never as plain text. We read the hash for the
                // user and let the hasher verify the password.
                var query = @"
                    SELECT Contrasena
                    FROM Usuarios
                    WHERE Usuario = @Usuario";

                using var cmd =
                    new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue
                (
                    "@Usuario",
                    login.Usuario
                );

                var hash = cmd.ExecuteScalar() as string;

                if (hash != null &&
                    _passwordHasher.VerifyHashedPassword(login.Usuario, hash, login.Contrasena)
                        != PasswordVerificationResult.Failed)
                {
                    return Ok(new
                    {
                        mensaje = "Login correcto"
                    });
                }

                return Unauthorized(new
                {
                    mensaje = "Usuario o contraseña incorrectos"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    mensaje = "Error login",
                    error = ex.Message
                });
            }
        }
    }
}