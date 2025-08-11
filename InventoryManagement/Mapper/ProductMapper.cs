using InventoryManagement.Application;
using InventoryManagement.DataAccess;
using InventoryManagement.DataAccess.Entity;
using InventoryManagement.ViewModel;

namespace InventoryManagement.Mapper
{
    public class ProductMapper
    {
        IDbContext context;

        public ProductMapper()
        {
        }

        public ProductMapper(IDbContext dbContext)
        {
            context = dbContext;
        }

        public Product MapViewModelToModel(Product product,ProductViewModel vm)
        {
            if (vm.id > 0)
            {
                product.id = vm.id;
            }
            product.name = vm.name;
            if (vm.id > 0)
            {
                product.sku = vm.sku;
                product.barcode= vm.barcode;
                product.barcode_image = vm.barcode_image;
            }
            else
            {
                var category = context.SetEntity<Category>().FirstOrDefault(c => c.id == vm.category_id);
                string categoryName = category != null ? category.name : "";
                vm.sku = SkuGenerator.GenerateSku(product.name, categoryName);
                vm.barcode = BarCodeGenerator.GenerateBarcodeNumber(vm.sku);
                vm.barcode_image = BarCodeGenerator.GenerateBarcodeImage(vm.barcode);
                product.sku = vm.sku;
                product.barcode = vm.barcode;
                product.barcode_image = vm.barcode_image;
            }
            product.description=vm.description;
            product.price = vm.price;
            product.image=vm.image;
            product.category_id= vm.category_id;
            return product;
        }
    }
}
