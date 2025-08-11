namespace InventoryManagement.ViewModel
{
    public class UserViewModel
    {
        public int id { get; set; } = 0;
        public string name { get; set; }
        public string email { get; set; }
        public string password { get; set; }
        public string image {  get; set; }=string.Empty;
    }
}
