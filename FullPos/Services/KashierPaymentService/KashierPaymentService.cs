using FullPos.Models;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Configuration;
using System.Security.Cryptography;
using System.Text;

namespace FullPos.Services;

public class KashierPaymentService
{
    private readonly IConfiguration _config;
    private readonly NavigationManager _nav;

    public KashierPaymentService(IConfiguration config, NavigationManager nav)
    {
        _config = config;
        _nav = nav;
    }

    public string? GeneratePaymentUrl(OnlineOrder order, string customerName, string customerEmail, string? customerPhone)
    {
        var mid = _config["Kashier:MerchantId"];          // MID-42053-560
        var secret = _config["Kashier:SecretKey"];        // الـ secret الطويل اللي عندك
        var baseUrl = _config["Kashier:BaseUrl"] ?? "https://checkout.kashier.io/";

        var amount = Math.Round(order.TotalAmount, 2).ToString("F2", System.Globalization.CultureInfo.InvariantCulture);
        var currency = "EGP";

        // معرف الطلب الفريد (Merchant Order ID) – لازم يكون unique لكل طلب
        var merchantOrderId = $"ORD-{order.OnlineOrderId}";  // أو أضف جزء عشوائي: + $"-{Guid.NewGuid().ToString("N")[..6]}"

        // حساب الـ hash – الصيغة الشائعة جدًا في كاشير (amount + currency + order + secret)
        var hashString = $"{amount}{currency}{merchantOrderId}{secret}";
        var hash = ComputeSHA256(hashString);

        // رابط الرجوع بعد الدفع
        var redirectUrl = _nav.ToAbsoluteUri($"/PaymentCallback?orderId={order.OnlineOrderId}");

        var parameters = new Dictionary<string, string>
    {
        { "merchantId", mid! },
        { "amount", amount },
        { "currency", currency },
        { "order", merchantOrderId },                  // ← التعديل الرئيسي: استخدم "order" هنا
        { "hash", hash },
        { "merchantRedirect", redirectUrl.ToString() },  // ده الاسم الشائع للـ callback في أمثلة كاشير
        { "displayCurrencyIso", currency },
        { "customerName", Uri.EscapeDataString(customerName ?? "عميل") },
        { "customerEmail", Uri.EscapeDataString(customerEmail ?? "") },
        { "customerMobile", customerPhone ?? "" },
        //{ "allowedMethods", "card,mobile,wallet,bank_installments" },
         //{ "mode", "test" } 
    };

        var query = string.Join("&", parameters.Select(p => $"{p.Key}={p.Value}"));
        return $"{baseUrl}?{query}";
    }

    private static string ComputeSHA256(string text)
    {
        using var sha256 = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(text);
        var hash = sha256.ComputeHash(bytes);
        return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
    }

}