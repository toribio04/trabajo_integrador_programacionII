using MySqlConnector;

using MySqlConnector;
using Microsoft.Extensions.Configuration;
using System;

namespace ApiProductos.Models
{
    public class DbConexion
    {
        private readonly string _connectionString;

        public DbConexion(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("No se encontró la cadena de conexión.");
        }

        public MySqlConnection CrearConexion()
        {
            return new MySqlConnection(_connectionString);
        }

        public bool ProbarConexion()
        {
            try
            {
                using (var conexion = CrearConexion())
                {
                    conexion.Open();
                    Console.WriteLine("✅ Conexión exitosa con MySQL.");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error detallado al conectar con MySQL: {ex.Message}");
                return false;
            }
        }
    }
}
