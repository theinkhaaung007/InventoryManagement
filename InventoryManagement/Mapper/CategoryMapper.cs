using InventoryManagement.DataAccess.Entity;
using InventoryManagement.ViewModel;

namespace InventoryManagement.Mapper
{
    public class CategoryMapper
    {
        public Category MapViewModelToModel(Category category,CategoryViewModel vm)
        {
            if (vm.id > 0)
            {
                category.id = vm.id;
            }
            category.name = vm.name;
            return category;
        }
    }
}
