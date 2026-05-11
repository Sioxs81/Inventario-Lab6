using Inventario.BL;
using Inventario.MODEL;
using Microsoft.AspNetCore.Mvc;

namespace Inventario.SI.Controllers
{
    /// <summary>
    /// API REST para la gestión de productos del inventario.
    /// Base URL: api/productos
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class ProductosController : ControllerBase
    {
        private readonly GestorInventario _gestor;

        public ProductosController(GestorInventario gestor)
        {
            _gestor = gestor;
        }

        // ─────────────────────────────────────────────────────────────────
        // GET  api/productos
        // ─────────────────────────────────────────────────────────────────
        /// <summary>Obtiene todos los productos del inventario.</summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<Producto>), StatusCodes.Status200OK)]
        public ActionResult<IEnumerable<Producto>> GetAll()
        {
            var productos = _gestor.ObtenerProductos();
            return Ok(productos);
        }

        // ─────────────────────────────────────────────────────────────────
        // GET  api/productos/{id}
        // ─────────────────────────────────────────────────────────────────
        /// <summary>Obtiene un producto por su ID.</summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(Producto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<Producto> GetById(int id)
        {
            var producto = _gestor.ObtenerProductoPorId(id);

            if (producto is null)
                return NotFound(new { message = $"Producto con id={id} no encontrado." });

            return Ok(producto);
        }

        // ─────────────────────────────────────────────────────────────────
        // GET  api/productos/buscar?nombre=leche
        // ─────────────────────────────────────────────────────────────────
        /// <summary>Busca productos por nombre o categoría.</summary>
        [HttpGet("buscar")]
        [ProducesResponseType(typeof(IEnumerable<Producto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<IEnumerable<Producto>> Buscar([FromQuery] string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                return BadRequest(new { message = "El parámetro 'nombre' es requerido." });

            var resultados = _gestor.BuscarProductosPorNombre(nombre);
            return Ok(resultados);
        }

        // ─────────────────────────────────────────────────────────────────
        // GET  api/productos/categoria/{categoria}
        // ─────────────────────────────────────────────────────────────────
        /// <summary>Obtiene todos los productos de una categoría.</summary>
        [HttpGet("categoria/{categoria}")]
        [ProducesResponseType(typeof(IEnumerable<Producto>), StatusCodes.Status200OK)]
        public ActionResult<IEnumerable<Producto>> GetByCategoria(string categoria)
        {
            var productos = _gestor.BuscarProductosPorCategoria(categoria);
            return Ok(productos);
        }

        // ─────────────────────────────────────────────────────────────────
        // POST  api/productos
        // ─────────────────────────────────────────────────────────────────
        /// <summary>Agrega un nuevo producto al inventario.</summary>
        [HttpPost]
        [ProducesResponseType(typeof(Producto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<Producto> Post([FromBody] Producto producto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _gestor.AgregarProducto(producto);

            // 201 Created con la URL del recurso recién creado
            return CreatedAtAction(nameof(GetById),
                                   new { id = producto.Id },
                                   producto);
        }

        // ─────────────────────────────────────────────────────────────────
        // PUT  api/productos/{id}
        // ─────────────────────────────────────────────────────────────────
        /// <summary>Actualiza un producto existente.</summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(Producto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<Producto> Put(int id, [FromBody] Producto producto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // El id del body debe coincidir con el de la URL
            if (id != producto.Id)
                return BadRequest(new { message = "El id de la URL no coincide con el del cuerpo." });

            var existente = _gestor.ObtenerProductoPorId(id);
            if (existente is null)
                return NotFound(new { message = $"Producto con id={id} no encontrado." });

            _gestor.ActualizarProducto(producto);
            return Ok(producto);
        }

        // ─────────────────────────────────────────────────────────────────
        // DELETE  api/productos/{id}
        // ─────────────────────────────────────────────────────────────────
        /// <summary>Elimina un producto del inventario.</summary>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult Delete(int id)
        {
            var existente = _gestor.ObtenerProductoPorId(id);
            if (existente is null)
                return NotFound(new { message = $"Producto con id={id} no encontrado." });

            _gestor.EliminarProducto(id);
            return NoContent(); // 204 – eliminado correctamente
        }
    }
}
