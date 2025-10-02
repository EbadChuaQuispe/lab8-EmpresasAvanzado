using Lab07_EbadChuaQuispe.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace Lab07_EbadChuaQuispe.Controllers;

[ApiController]
[Route("api/products")]
public class ProductController : ControllerBase
{
    // Endpoint que recibirá el DTO para la prueba de validación
    [HttpPost]
    public IActionResult CreateProduct([FromBody] CreateProductDto product)
    { 
        // Esto es correcto para la Prueba C (500)
        //throw new System.Exception("Fallo simulado en el servidor."); 
        return Ok(new { message = "Producto creado exitosamente.", data = product });
    }
}