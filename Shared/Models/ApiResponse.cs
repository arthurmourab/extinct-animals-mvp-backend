namespace Shared.Models
{
    public class ApiResponse
    {
        public int StatusCode { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; }
        public object? Data { get; set; }
        public DateTime TimeStamp { get; set; } = DateTime.UtcNow;
    }
}
