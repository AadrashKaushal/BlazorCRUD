namespace StudentManagement.Services.Common
{
    public class ApiResponse<T> where T : class
    {
        public string Message { get; set; } = "";
        public int StatusCode { get; set; }
        public bool Success { get; set; }
        public T? Result { get; set; }
    }
}
