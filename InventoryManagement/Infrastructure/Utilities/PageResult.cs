namespace InventoryManagement.Infrastructure.Utilities
{
    public class PageResult<T> where T : class
    {
        public int total { get; set; }
        public List<T> data { get; set; }

        public PageResult() 
        {
            data=new List<T>();
        }
    }
}
