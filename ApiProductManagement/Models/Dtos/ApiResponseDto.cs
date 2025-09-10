namespace ApiProductManagement.Models.Dtos
{
    public class ApiResponseDto<T>
    {
        public int StatusCode { get; set; }
        public string? Message { get; set; }
        public T? Data { get; set; }
        public PaginationResponseDto? Pagination { get; set; }

        public ApiResponseDto() { }

        public ApiResponseDto(int statusCode, T? data, string? message = null, PaginationResponseDto? pagination = null)
        {
            StatusCode = statusCode;
            Data = data;
            Message = message;
            Pagination = pagination;
        }
    }
}
