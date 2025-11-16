using Microsoft.AspNetCore.Mvc;
using MySqlConnector;
using ApiProductos.Models;
using System;
using System.Collections.Generic;

namespace ApiProductos.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductosController : ControllerBase
    {
        private readonly DbConexion _dbConexion;

        public ProductosController(DbConexion dbConexion)
        {
            _dbConexion = dbConexion;
        }

        [HttpGet("test")]
        public IActionResult Test()
        {
            try
            {
                var conexionOk = _dbConexion.ProbarConexion();
                return Ok(new
                {
                    message = conexionOk ? "Conexión a la base de datos exitosa" : "Error al conectar con la base de datos",
                    conexion = conexionOk
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error al probar la conexión",
                    error = ex.Message
                });
            }
        }

        [HttpGet]
        public IActionResult Get()
        {
            try
            {
                var productos = new List<Producto>();
                using (var conexion = _dbConexion.CrearConexion())
                {
                    conexion.Open();
                    var cmd = new MySqlCommand(
                        "SELECT Id, Nombre, Precio, Categoria, Stock, id_restaurante FROM productos ORDER BY Id", conexion);
                    var reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        productos.Add(new Producto
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Nombre = reader["Nombre"].ToString() ?? string.Empty,
                            Precio = Convert.ToDecimal(reader["Precio"]),
                            Categoria = reader["Categoria"].ToString() ?? string.Empty,
                            Stock = Convert.ToInt32(reader["Stock"]),
                            IdRestaurante = Convert.ToInt32(reader["id_restaurante"])
                        });
                    }
                }
                return Ok(productos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al obtener productos", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            try
            {
                using (var conexion = _dbConexion.CrearConexion())
                {
                    conexion.Open();
                    var cmd = new MySqlCommand(
                        "SELECT Id, Nombre, Precio, Categoria, Stock, id_restaurante FROM productos WHERE Id = @id", conexion);
                    cmd.Parameters.AddWithValue("@id", id);
                    var reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        var producto = new Producto
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Nombre = reader["Nombre"].ToString() ?? string.Empty,
                            Precio = Convert.ToDecimal(reader["Precio"]),
                            Categoria = reader["Categoria"].ToString() ?? string.Empty,
                            Stock = Convert.ToInt32(reader["Stock"]),
                            IdRestaurante = Convert.ToInt32(reader["id_restaurante"])
                        };
                        return Ok(producto);
                    }
                    return NotFound(new { message = "Producto no encontrado" });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al obtener el producto", error = ex.Message });
            }
        }

        [HttpPost]
        public IActionResult Post([FromBody] Producto producto)
        {
            try
            {
                if (producto == null || string.IsNullOrWhiteSpace(producto.Nombre))
                    return BadRequest(new { message = "El nombre del producto es requerido" });

                using (var conexion = _dbConexion.CrearConexion())
                {
                    conexion.Open();
                    var sql = @"INSERT INTO productos (Nombre, Precio, Categoria, Stock, id_restaurante) 
                                VALUES (@nombre, @precio, @categoria, @stock, @idRestaurante);
                                SELECT LAST_INSERT_ID();";
                    var cmd = new MySqlCommand(sql, conexion);
                    cmd.Parameters.AddWithValue("@nombre", producto.Nombre);
                    cmd.Parameters.AddWithValue("@precio", producto.Precio);
                    cmd.Parameters.AddWithValue("@categoria", producto.Categoria ?? string.Empty);
                    cmd.Parameters.AddWithValue("@stock", producto.Stock);
                    cmd.Parameters.AddWithValue("@idRestaurante", producto.IdRestaurante);

                    var nuevoId = Convert.ToInt32(cmd.ExecuteScalar());
                    producto.Id = nuevoId;

                    return Ok(new { message = "Producto creado correctamente", producto });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al crear el producto", error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Producto producto)
        {
            try
            {
                if (producto == null || string.IsNullOrWhiteSpace(producto.Nombre))
                    return BadRequest(new { message = "El nombre del producto es requerido" });

                using (var conexion = _dbConexion.CrearConexion())
                {
                    conexion.Open();
                    var checkCmd = new MySqlCommand("SELECT COUNT(*) FROM productos WHERE Id = @id", conexion);
                    checkCmd.Parameters.AddWithValue("@id", id);
                    var exists = Convert.ToInt32(checkCmd.ExecuteScalar()) > 0;
                    if (!exists) return NotFound(new { message = "Producto no encontrado" });

                    var cmd = new MySqlCommand(
                        @"UPDATE productos 
                          SET Nombre = @nombre, Precio = @precio, Categoria = @categoria, Stock = @stock, id_restaurante = @idRestaurante 
                          WHERE Id = @id", conexion);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@nombre", producto.Nombre);
                    cmd.Parameters.AddWithValue("@precio", producto.Precio);
                    cmd.Parameters.AddWithValue("@categoria", producto.Categoria ?? string.Empty);
                    cmd.Parameters.AddWithValue("@stock", producto.Stock);
                    cmd.Parameters.AddWithValue("@idRestaurante", producto.IdRestaurante);

                    cmd.ExecuteNonQuery();
                    producto.Id = id;
                    return Ok(new { message = "Producto actualizado correctamente", producto });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al actualizar el producto", error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                using (var conexion = _dbConexion.CrearConexion())
                {
                    conexion.Open();
                    var checkCmd = new MySqlCommand("SELECT COUNT(*) FROM productos WHERE Id = @id", conexion);
                    checkCmd.Parameters.AddWithValue("@id", id);
                    var exists = Convert.ToInt32(checkCmd.ExecuteScalar()) > 0;
                    if (!exists) return NotFound(new { message = "Producto no encontrado" });

                    var cmd = new MySqlCommand("DELETE FROM productos WHERE Id = @id", conexion);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();

                    return Ok(new { message = "Producto eliminado correctamente" });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al eliminar el producto", error = ex.Message });
            }
        }

        [HttpGet("por-restaurante/{idRestaurante}")]
        public IActionResult GetProductosPorRestaurante(int idRestaurante)
        {
            try
            {
                var lista = new List<Producto>();
                using (var conexion = _dbConexion.CrearConexion())
                {
                    conexion.Open();
                    var cmd = new MySqlCommand(
                        "SELECT Id, Nombre, Precio, Categoria, Stock, id_restaurante FROM productos WHERE id_restaurante = @idRestaurante ORDER BY Id",
                        conexion);
                    cmd.Parameters.AddWithValue("@idRestaurante", idRestaurante);
                    var reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        lista.Add(new Producto
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Nombre = reader["Nombre"].ToString() ?? string.Empty,
                            Precio = Convert.ToDecimal(reader["Precio"]),
                            Categoria = reader["Categoria"].ToString() ?? string.Empty,
                            Stock = Convert.ToInt32(reader["Stock"]),
                            IdRestaurante = Convert.ToInt32(reader["id_restaurante"])
                        });
                    }
                }
                return Ok(lista);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al obtener productos por restaurante", error = ex.Message });
            }
        }
    }
}
