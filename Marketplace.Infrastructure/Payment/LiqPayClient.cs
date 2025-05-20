using Marketplace.Domain.Entities;
using Newtonsoft.Json;
using System.Security.Cryptography;
using System.Text;

namespace Marketplace.Infrastructure.Payments;

public interface IPaymentService
{
    Task<string> ProcessPaymentAsync(Payment payment, Guid userId);
}
public class LiqPayClient : IPaymentService
{
    private readonly string _publicKey;
    private readonly string _privateKey;
    private readonly HttpClient _httpClient;

    public LiqPayClient(string publicKey, string privateKey)
    {
        _publicKey = publicKey;
        _privateKey = privateKey;
        _httpClient = new HttpClient();
    }

    private string GenerateSignature(string data)
    {
        var concatenated = _privateKey + data + _privateKey;
        using (var sha1 = SHA1.Create())
        {
            var hashBytes = sha1.ComputeHash(Encoding.UTF8.GetBytes(concatenated));
            return Convert.ToBase64String(hashBytes);
        }
    }

    public async Task<string> ProcessPaymentAsync(Payment payment, Guid userId)
    {
        try
        {
            // Prepare JSON payload
            var payload = new
            {
                public_key = _publicKey,
                version = 3,
                action = "pay",
                amount = payment.Amount,
                currency = payment.Amount.Currency.ToString(), // Adjust as needed (e.g., UAH, EUR)
                order_id = payment.OrderId,
                language = "ua"
            };

            string jsonData = JsonConvert.SerializeObject(payload);
            string data = Convert.ToBase64String(Encoding.UTF8.GetBytes(jsonData));
            string signature = GenerateSignature(data);

            var formContent = new FormUrlEncodedContent(new[]
            {
                    new KeyValuePair<string, string>("data", data),
                    new KeyValuePair<string, string>("signature", signature)
                });

            var response = await _httpClient.PostAsync("https://www.liqpay.ua/api/3/checkout", formContent);
            string responseContent = await response.Content.ReadAsStringAsync();

            return response.IsSuccessStatusCode
                ? $"Платіж {payment.OrderId} пройшов успішно. Відповідь: {responseContent}"
                : $"Не вдалося провести платіж {payment.OrderId}. Статус: {response.StatusCode}, Відповідь: {responseContent}";
        }
        catch (Exception ex)
        {
            return $"Помилка проведення платіжу {payment.OrderId}: {ex.Message}";
        }
    }
}