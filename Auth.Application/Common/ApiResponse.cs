namespace Auth.Application.Common
{
    // 1. Base Class: Sabhi responses ka baap
    public class ApiResponse
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int StatusCode { get; set; } // New: HTTP status codes (200, 400, etc.)
        public List<string> Errors { get; set; } = new(); // New: Multiple errors ke liye

        public static ApiResponse Success(string message = "Success", int statusCode = 200)
            => new() { IsSuccess = true, Message = message, StatusCode = statusCode };

        public static ApiResponse Failure(string errorMessage, int statusCode = 400)
            => new() { IsSuccess = false, Message = errorMessage, StatusCode = statusCode, Errors = new List<string> { errorMessage } };
    }

    // 2. Generic Class: when we paas the data like  (User, List, etc.) return 
    public class ApiResponse<T> : ApiResponse
    {
        public T Data { get; set; } 
        public object Metadata { get; set; } // Additional data ke liye

        public static ApiResponse<T> Success(T data, string message = "Success", object metadata = null)
            => new() { IsSuccess = true, Data = data, Message = message, StatusCode = 200, Metadata = metadata };

        public new static ApiResponse<T> Failure(string errorMessage, int statusCode = 400)
            => new() { IsSuccess = false, Message = errorMessage, StatusCode = statusCode, Errors = new List<string> { errorMessage } };

        // Validation errors ke liye naya method
        public static ApiResponse<T> ValidationError(List<string> errors, string message = "Validation failed")
            => new() { IsSuccess = false, Message = message, StatusCode = 422, Errors = errors };
    }
}
