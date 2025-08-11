using InventoryManagement.DataAccess.Entity;
using InventoryManagement.ViewModel;

namespace InventoryManagement.Mapper
{
    public class UserMapper
    {
        public User MapViewModelToModel(User user,UserViewModel vm)
        {
            if (vm.id > 0)
            {
                user.id = vm.id;
            }
            user.name = vm.name.Trim();
            user.email = vm.email.Trim();
            user.password = vm.password.Trim();
            user.image = vm.image;
            return user;
        }
    }
}
