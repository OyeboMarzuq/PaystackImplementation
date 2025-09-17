using PaystackImplementation.DTO.RequestModel;
using PaystackImplementation.DTO.ResponseModel;

namespace PaystackImplementation.Interface
{
    public interface IPaystackService
    {
        Task<BaseResponse<InitializePaymentResponseDto>> InitializePaymentAsync(InitializePaymentRequestDto requestDto);
        Task<BaseResponse<VerifyPaymentRequestDto>> VerifyPaymentAsync(string reference);
    }
}
