
using eCommerce.Domain.ViewModels;

namespace eCommerce.Application.Payments;

public interface ICheckoutPaymentService
{
    Task<CheckoutViewModel> CreateCheckoutAsync(
        int cartId,
        CancellationToken cancellationToken = default);

    Task<PaymentVerificationResult> VerifyPaymentAsync(
        RazorpayVerifyRequest request,
        CancellationToken cancellationToken = default);

    Task<OrderReceiptViewModel?> GetReceiptAsync(
        int customerOrderId,
        CancellationToken cancellationToken = default);
}
