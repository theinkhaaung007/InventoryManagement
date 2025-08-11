using InventoryManagement.DataAccess;
using InventoryManagement.DataAccess.Entity;
using InventoryManagement.DataAccess.Interface;
using InventoryManagement.Infrastructure.Utilities;
using InventoryManagement.Mapper;
using InventoryManagement.ViewModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.Controllers.Setting
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : Controller
    {
        ICategoryRepository repo;
        CategoryMapper mapper;
        public CategoryController(ICategoryRepository categoryRepository)
        {
            repo = categoryRepository;
            mapper = new CategoryMapper();
        }

        [HttpPost]
        public JsonResult Save(CategoryViewModel vm)
        {
            CommandResult<Category> result = new CommandResult<Category>();
            if(vm.id > 0)
            {
                Category? category = repo.GetById(vm.id);
                category = mapper.MapViewModelToModel(category,vm);
                result = repo.Save(category);
            }
            else
            {
                Category category = new Category();
                category = mapper.MapViewModelToModel(category, vm);
                result = repo.Save(category);
            }
            return Json(result);
        }

        [HttpGet]
        public JsonResult GetAll()
        {
            List<Category> categories = repo.GetAll();
            return Json(categories);
        }

    }
}
