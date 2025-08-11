namespace InventoryManagement.Application
{
    public static class SkuGenerator
    {
        public static string GenerateSku(string productName,string categoryName)
        {
            string safeProduct = string.IsNullOrWhiteSpace(productName) ? "XXX" : productName;
            string safeCategory = string.IsNullOrWhiteSpace(categoryName) ? "YYY" : categoryName;
            
            string productCode = new string(safeProduct.ToUpper().Where(char.IsLetter).Take(3).ToArray());
            string categoryCode = new string(safeCategory.ToUpper().Where(char.IsLetter).Take(3).ToArray());

            string dateCode = DateTime.Now.ToString("yyMMdd");

            string randomNumber = new Random().Next(1000, 9999).ToString();

            return $"{categoryCode}-{productCode}-{dateCode}-{randomNumber}";
        }
    }
}
