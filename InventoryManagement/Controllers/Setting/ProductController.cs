using InventoryManagement.DataAccess;
using InventoryManagement.DataAccess.Entity;
using InventoryManagement.DataAccess.Interface;
using InventoryManagement.Infrastructure.Utilities;
using InventoryManagement.Mapper;
using InventoryManagement.ViewModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Controllers.Setting
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : Controller
    {
        IProductRepository repo;
        ProductMapper mapper;
        public ProductController(IProductRepository productRepository, IDbContext dbContext)
        {
            repo = productRepository;
            mapper = new ProductMapper(dbContext);
        }

        [HttpPost]
        public JsonResult Save(ProductViewModel vm)
        {
            CommandResult<Product> result = new CommandResult<Product>();
            if (vm.id > 0)
            {
                Product? product = repo.GetById(vm.id);
                vm.sku = product.sku;
                vm.barcode = product.barcode;
                vm.barcode_image = product.barcode_image;
                product = mapper.MapViewModelToModel(product,vm);
                result = repo.Save(product);
            }
            else
            {
                Product product = new Product();
                product = mapper.MapViewModelToModel(product,vm);
                result = repo.Save(product);
            }
            return Json(result);
        }

        [HttpGet]
        public JsonResult Get()
        {
            List<Product> products = repo.GetAll();
            return Json(products);
        }

    }
}
