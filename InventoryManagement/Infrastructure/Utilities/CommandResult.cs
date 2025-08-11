namespace InventoryManagement.Infrastructure.Utilities
{
    public class CommandResult<T> where T : class
    {
        public bool success { get; set; }=false;
        public T? data { get; set; }
        public string? message {  get; set; }
    }
}
