using ApiProductManagement.Models;
using ApiProductManagement.Models.Dtos;
using ApiProductManagement.Repository.IRepository;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace ApiProductManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductRepository _productRepo;
        private readonly IMapper _mapper;

        public ProductsController(IProductRepository productRepo, IMapper mapper)
        {
            _productRepo = productRepo;
            _mapper = mapper;
        }

        // GET: api/products?pageNumber=1&pageSize=10
        [HttpGet]
        public ActionResult<ApiResponseDto<IEnumerable<ProductDto>>> GetProducts([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var products = _productRepo.GetProducts(pageNumber, pageSize, out int totalRecords);
            var productsDto = _mapper.Map<IEnumerable<ProductDto>>(products);

            var pagination = new PaginationResponseDto(pageNumber, pageSize, totalRecords);

            var response = new ApiResponseDto<IEnumerable<ProductDto>>(200, productsDto, "Lista de productos obtenida", pagination);
            return Ok(response);
        }

        // GET: api/products/{id}
        [HttpGet("{id:int}", Name = "GetProduct")]
        public ActionResult<ApiResponseDto<ProductDto>> GetProduct(int id)
        {
            var product = _productRepo.GetProduct(id);
            if (product == null)
            {
                return NotFound(new ApiResponseDto<ProductDto>(404, null, $"No se encontró un producto con ID {id}"));
            }

            var dto = _mapper.Map<ProductDto>(product);
            return Ok(new ApiResponseDto<ProductDto>(200, dto, "Producto obtenido"));
        }

        // POST: api/products
        [HttpPost]
        public ActionResult<ApiResponseDto<ProductDto>> CreateProduct([FromBody] CreateProductDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new ApiResponseDto<ProductDto>(400, null, "Datos inválidos"));

            if (_productRepo.ExistProduct(dto.Name))
                return Conflict(new ApiResponseDto<ProductDto>(409, null, "Ya existe un producto con ese nombre"));

            var product = _mapper.Map<Product>(dto);
            var success = _productRepo.CreateProduct(product);

            if (!success)
                return StatusCode(500, new ApiResponseDto<ProductDto>(500, null, "Error al crear el producto"));

            var createdDto = _mapper.Map<ProductDto>(product);
            return CreatedAtRoute("GetProduct", new { id = product.Id }, new ApiResponseDto<ProductDto>(201, createdDto, "Producto creado correctamente"));
        }

        // PUT: api/products/{id}
        [HttpPut("{id:int}")]
        public ActionResult<ApiResponseDto<ProductDto>> UpdateProduct(int id, [FromBody] UpdateProductDto dto)
        {
            if (!_productRepo.ExistProduct(id))
                return NotFound(new ApiResponseDto<ProductDto>(404, null, "Producto no encontrado"));

            // Obtener el producto existente
            var existingProduct = _productRepo.GetProduct(id);

            // Mapear los datos del DTO al producto existente (CreatedAt se mantiene)
            _mapper.Map(dto, existingProduct);

            var success = _productRepo.UpdateProduct(existingProduct);
            if (!success)
                return StatusCode(500, new ApiResponseDto<ProductDto>(500, null, "Error al actualizar el producto"));

            var updatedDto = _mapper.Map<ProductDto>(existingProduct);
            return Ok(new ApiResponseDto<ProductDto>(200, updatedDto, "Producto actualizado correctamente"));
        }

        // DELETE: api/products/{id}
        [HttpDelete("{id:int}")]
        public ActionResult<ApiResponseDto<object>> DeleteProduct(int id)
        {
            var product = _productRepo.GetProduct(id);
            if (product == null)
                return NotFound(new ApiResponseDto<object>(404, null, "Producto no encontrado"));

            var success = _productRepo.DeleteProduct(product);
            if (!success)
                return StatusCode(500, new ApiResponseDto<object>(500, null, "Error al eliminar el producto"));

            return Ok(new ApiResponseDto<object>(200, null, "Producto eliminado correctamente"));
        }

    }
}
