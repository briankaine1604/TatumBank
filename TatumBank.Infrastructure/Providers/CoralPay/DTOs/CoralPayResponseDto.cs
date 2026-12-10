
namespace TatumBank.Infrastructure.Providers.CoralPay.DTOs
{
    public class CoralPayResponseDto<T>
    {
        public bool Error { get; set; }
        public string? Message { get; set; } 
        public string? ResponseCode { get; set; } 
        public T? ResponseData { get; set; }
    }
}
