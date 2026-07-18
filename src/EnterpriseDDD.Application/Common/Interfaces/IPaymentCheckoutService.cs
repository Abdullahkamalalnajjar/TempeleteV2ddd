using EnterpriseDDD.Application.Common.Models.Payments;

namespace EnterpriseDDD.Application.Common.Interfaces;

public interface IPaymentCheckoutService
{
    Task<PaymentCheckoutSessionResponse> CreateSessionAsync(
        PaymentCheckoutSessionRequest request,
        CancellationToken cancellationToken = default);
}
