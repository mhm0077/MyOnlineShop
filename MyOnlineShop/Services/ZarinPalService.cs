using System.Text.Json;
using System.Text.Json.Serialization;

namespace MyOnlineShop.Services;

public class ZarinPalService(IConfiguration config, IHttpClientFactory httpFactory)
{
    private readonly string _merchantId = config["ZarinPal:MerchantId"]!;
    private readonly bool _sandbox = config.GetValue<bool>("ZarinPal:IsSandbox");

    private string BaseUrl => _sandbox
        ? "https://sandbox.zarinpal.com/pg/v4/payment"
        : "https://api.zarinpal.com/pg/v4/payment";

    private string StartPayUrl => _sandbox
        ? "https://sandbox.zarinpal.com/pg/StartPay"
        : "https://www.zarinpal.com/pg/StartPay";

    public async Task<PaymentRequestResult> RequestPaymentAsync(
        int amountToman, string description, string callbackUrl, string? email = null, string? mobile = null)
    {
        var client = httpFactory.CreateClient();
        var body = new
        {
            merchant_id = _merchantId,
            amount = amountToman * 10, // تبدیل تومان به ریال
            description,
            callback_url = callbackUrl,
            metadata = new { email, mobile }
        };

        var response = await client.PostAsJsonAsync($"{BaseUrl}/request.json", body);
        var json = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<ZarinPalResponse<PaymentData>>(json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        if (result?.Data?.Code == 100 && result.Data.Authority != null)
            return new PaymentRequestResult(true, $"{StartPayUrl}/{result.Data.Authority}", result.Data.Authority);

        return new PaymentRequestResult(false, null, null, result?.Errors?.ToString() ?? "خطا در اتصال به درگاه");
    }

    public async Task<PaymentVerifyResult> VerifyPaymentAsync(string authority, int amountToman)
    {
        var client = httpFactory.CreateClient();
        var body = new
        {
            merchant_id = _merchantId,
            amount = amountToman * 10,
            authority
        };

        var response = await client.PostAsJsonAsync($"{BaseUrl}/verify.json", body);
        var json = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<ZarinPalResponse<VerifyData>>(json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        var code = result?.Data?.Code;
        if (code == 100 || code == 101)
            return new PaymentVerifyResult(true, result!.Data!.RefId.ToString());

        return new PaymentVerifyResult(false, null, "پرداخت تایید نشد");
    }

    private sealed class ZarinPalResponse<T>
    {
        public T? Data { get; set; }
        public object? Errors { get; set; }
    }

    private sealed class PaymentData
    {
        public int Code { get; set; }
        public string? Authority { get; set; }
    }

    private sealed class VerifyData
    {
        public int Code { get; set; }
        [JsonPropertyName("ref_id")]
        public long RefId { get; set; }
    }
}

public record PaymentRequestResult(bool Success, string? PaymentUrl, string? Authority, string? Error = null);
public record PaymentVerifyResult(bool Success, string? RefId, string? Error = null);
