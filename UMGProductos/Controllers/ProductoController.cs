using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UMGProductos.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace UMGProductos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductoController : ControllerBase
    {
        private readonly DbEstudiantesContext _dbcontext;

        public ProductoController(DbEstudiantesContext context )
        {
            _dbcontext = context;
        }
        [HttpGet]
        [Route("Lista")]
        public async Task<IActionResult> Lista()
        {
            List<TblProducto> lista = await _dbcontext.TblProductos.OrderByDescending(x => x.IdProducto).ToListAsync();

            return StatusCode(StatusCodes.Status200OK, lista);
        }

        [HttpPost]
        [Route("Guardar")]
        public async Task<IActionResult> Guardar([FromBody] TblProducto request)
        {
            await _dbcontext.TblProductos.AddRangeAsync(request);
            await _dbcontext.SaveChangesAsync();

            return StatusCode(StatusCodes.Status200OK, "ok");
        }

        [HttpPut]
        [Route("Editar")]
        public async Task<IActionResult> Editar([FromBody] TblProducto request)
        {
             _dbcontext.TblProductos.Update(request);
            await _dbcontext.SaveChangesAsync();

            return StatusCode(StatusCodes.Status200OK, "ok");
        }

        [HttpDelete]
        [Route("Eliminar")]
        public async Task<IActionResult> Eliminar(int idProducto)
        {
            TblProducto producto = _dbcontext.TblProductos.Find(idProducto);
            _dbcontext.TblProductos.Remove(producto);
            await _dbcontext.SaveChangesAsync();

            return StatusCode(StatusCodes.Status200OK, "ok");
        }

        [HttpGet]
        [Route("Buscar")]
        public async Task<IActionResult> Buscar(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                return BadRequest("Debe enviar un nombre");

            var lista = await _dbcontext.TblProductos
                .Where(x => x.Nombre.Contains(nombre))
                .ToListAsync();

            if (lista.Count == 0)
                return NotFound("No se encontraron productos con ese nombre");

            return Ok(lista);
        }

        [HttpPost]
        [Route("Pedido")]
        public IActionResult RecibirPedido( PedidoRequest request)
        {
            return Ok(new
            {
                mensaje = "Pedido recibido",
                data = request
            });
        }

        [HttpPost]
        [Route("GuardarSolicitud")]
        public async Task<IActionResult> GuardarSolicitud( TbSolicitudWhatsapp request)
        {
           
            return StatusCode(StatusCodes.Status200OK, "ok");
        }


    }
}
