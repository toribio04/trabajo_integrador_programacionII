using Microsoft.AspNetCore.Mvc;
using ApiProductos.Models;
using MySqlConnector;
using System.Collections.Generic;

[ApiController]
[Route("api/[controller]")]
public class RestaurantesController : ControllerBase
{
    private readonly DbConexion _db;

    public RestaurantesController(DbConexion db)
    {
        _db = db;
    }

    [HttpGet]
    public IActionResult GetRestaurantes()
    {
        var lista = new List<Restaurante>();
        using (var conexion = _db.CrearConexion())
        {
            conexion.Open();
            var cmd = new MySqlCommand("SELECT id_restaurante, nombre FROM Restaurantes", conexion);
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    lista.Add(new Restaurante
                    {
                        Id = reader.GetInt32("id_restaurante"),
                        Nombre = reader.GetString("nombre")
                    });
                }
            }
        }
        return Ok(lista);
    }
}
