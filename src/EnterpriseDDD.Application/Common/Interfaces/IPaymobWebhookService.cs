using EnterpriseDDD.Application.Common.Models.Payments;

namespace EnterpriseDDD.Application.Common.Interfaces;

public interface IPaymobWebhookService
{
    PaymentWebhookParseResult ParseTransactionCallback(string payloadJson, string? providedHmac);
}
