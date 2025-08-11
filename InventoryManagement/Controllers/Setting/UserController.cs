using InventoryManagement.DataAccess.Entity;
using InventoryManagement.DataAccess.Interface;
using InventoryManagement.Infrastructure;
using InventoryManagement.Infrastructure.Utilities;
using InventoryManagement.Mapper;
using InventoryManagement.ViewModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Web.Helpers;

namespace InventoryManagement.Controllers.Setting
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : Controller
    {
        IUserRepository repo;
        UserMapper mapper;
        public UserController(IUserRepository userRepo)
        {
            repo=userRepo;
            mapper=new UserMapper();
        }

        [HttpPost]
        public JsonResult Save(UserViewModel vm)
        {
            CommandResult<User> result = new CommandResult<User>();
            if (vm.id > 0)
            {
                User? user = repo.GetById(vm.id);
                user = mapper.MapViewModelToModel(user,vm);
                result = repo.Save(user);
            }
            else
            {
                User user = new User();
                user = mapper.MapViewModelToModel(user,vm);
                result = repo.Save(user);
            }
            return Json(result);
        }

        [HttpGet]
        public JsonResult GetAll()
        {
            List<User> users = repo.GetAll();
            return Json(users);
        }

        [HttpGet]
        [Route("getbyid")]
        public JsonResult GetById(int id)
        {
            User? user = repo.GetById(id);
            return Json(user);
        }

        [HttpGet]
        [Route("getbyname")]
        public JsonResult GetByName(string name)
        {
            List<User> users = repo.GetByName(name);
            return Json(users);
        }

        [HttpDelete]
        [Route("delete")]
        public JsonResult Delete(int id)
        {
            CommandResult<User> result = new CommandResult<User>();
            User? user = repo.GetById(id);
            if (user != null)
            {
                result = repo.Delete(user);
            }
            return Json(result);
        }

    }
}
