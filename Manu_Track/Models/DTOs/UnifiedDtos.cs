/// <summary>
/// Generic response wrapper to reduce DTO duplication
/// Provides consistent API responses across the application
/// </summary>
namespace Manu_Track.Models.DTOs
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }
        public Dictionary<string, string> Errors { get; set; }

        public ApiResponse(bool success, string message, T data = default, Dictionary<string, string> errors = null)
        {
            Success = success;
            Message = message;
            Data = data;
            Errors = errors ?? new Dictionary<string, string>();
        }

        public static ApiResponse<T> Ok(T data, string message = "Success")
            => new(true, message, data);

        public static ApiResponse<T> Error(string message, Dictionary<string, string> errors = null)
            => new(false, message, default, errors);

        public static ApiResponse<T> NotFound(string message = "Resource not found")
            => new(false, message);

        public static ApiResponse<T> BadRequest(string message, Dictionary<string, string> errors = null)
            => new(false, message, default, errors);
    }

    /// <summary>
    /// Unified DTO for all stock-related requests
    /// </summary>
    public class StockOperationRequestDto
    {
        public int InventoryId { get; set; }
        public int Quantity { get; set; }
        public string TransactionType { get; set; } // In, Out, Adjustment
        public string Reason { get; set; }
        public int UserId { get; set; }
        public string Notes { get; set; }
    }

    /// <summary>
    /// Unified DTO for all metric/summary requests
    /// </summary>
    public class MetricsRequestDto
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string GroupBy { get; set; } // Day, Week, Month, Category
        public int? PageNumber { get; set; }
        public int? PageSize { get; set; }
    }
}
