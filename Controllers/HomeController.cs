using System.Diagnostics;
using System.Text.Json;
using mashtalweb.Models;
using mashtalweb.Services;
using mashtalweb.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace mashtalweb.Controllers;

public class HomeController(StorefrontService storefront, IConfiguration configuration) : Controller
{
    private const string CartSessionKey = "store-cart";

    public IActionResult Index()
    {
        return View();
    }

    public async Task<IActionResult> Catalog(string scope = "plants", string? q = null, string? type = null, CancellationToken cancellationToken = default)
    {
        var activeScope = scope == "natural" ? "natural" : "plants";
        ViewBag.Scope = activeScope;
        ViewBag.Query = q?.Trim();
        ViewBag.Type = type;
        ViewBag.Products = await storefront.GetCatalogAsync(activeScope, type, q, cancellationToken);
        ViewBag.DatabaseConfigured = storefront.IsConfigured;
        return View();
    }

    public async Task<IActionResult> Cart(CancellationToken cancellationToken)
    {
        await PopulateCartAsync(cancellationToken);
        return View(new CheckoutInput());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddToCart(long productId, int quantity = 1, CancellationToken cancellationToken = default)
    {
        if (quantity is < 1 or > 20)
        {
            TempData["CartError"] = "اختار كمية بين 1 و20.";
            return RedirectToAction(nameof(Product), new { id = productId });
        }

        var product = await storefront.GetProductAsync(productId, cancellationToken);
        if (product is null || !product.IsAvailable)
        {
            TempData["CartError"] = "هذا المنتج غير متوفر حالياً.";
            return RedirectToAction(nameof(Catalog));
        }

        var cart = ReadCart();
        cart[productId] = Math.Min(20, cart.GetValueOrDefault(productId) + quantity);
        WriteCart(cart);
        return RedirectToAction(nameof(Cart));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult UpdateCart(long productId, int quantity)
    {
        var cart = ReadCart();
        if (quantity <= 0)
            cart.Remove(productId);
        else if (quantity <= 20 && cart.ContainsKey(productId))
            cart[productId] = quantity;
        WriteCart(cart);
        return RedirectToAction(nameof(Cart));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult RemoveFromCart(long productId)
    {
        var cart = ReadCart();
        cart.Remove(productId);
        WriteCart(cart);
        return RedirectToAction(nameof(Cart));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SubmitOrder(CheckoutInput input, CancellationToken cancellationToken)
    {
        await PopulateCartAsync(cancellationToken);
        if (!ModelState.IsValid)
            return View("Cart", input);

        if (!storefront.IsConfigured)
        {
            ModelState.AddModelError(string.Empty, "قاعدة البيانات غير مربوطة حالياً؛ لم يتم إرسال الطلب.");
            return View("Cart", input);
        }

        var cart = ReadCart();
        try
        {
            var request = await storefront.CreateBuyRequestAsync(input.CustomerName, input.CustomerPhone, cart, cancellationToken);
            HttpContext.Session.Remove(CartSessionKey);
            TempData["SavedOrderId"] = request.Id.ToString(System.Globalization.CultureInfo.InvariantCulture);
            TempData["OrderWhatsAppUrl"] = BuildWhatsAppUrl(request);
            return RedirectToAction(nameof(OrderSubmitted), new { id = request.Id });
        }
        catch (OrderValidationException)
        {
            ModelState.AddModelError(string.Empty, "السلة فارغة أو تغيّر توفر أحد المنتجات؛ راجع السلة قبل الإرسال.");
            await PopulateCartAsync(cancellationToken);
            return View("Cart", input);
        }
    }

    public IActionResult OrderSubmitted(long id)
    {
        var savedOrderId = TempData["SavedOrderId"] as string;
        if (!long.TryParse(savedOrderId, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var savedId) || savedId != id)
            return RedirectToAction(nameof(Cart));

        var whatsappUrl = TempData["OrderWhatsAppUrl"] as string;
        return View(new OrderSubmittedViewModel(id, whatsappUrl));
    }

    public async Task<IActionResult> Product(long? id, CancellationToken cancellationToken)
    {
        ViewBag.Product = id.HasValue ? await storefront.GetProductAsync(id.Value, cancellationToken) : null;
        ViewBag.DatabaseConfigured = storefront.IsConfigured;
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }


    private string? BuildWhatsAppUrl(BuyRequest request)
    {
        var phoneSetting = configuration["WhatsApp:BusinessPhone"];
        var phone = new string((phoneSetting ?? "").Where(char.IsAsciiDigit).ToArray());
        if (phone.Length is < 8 or > 15)
            return null;

        var lines = request.Items.Select(item => $"{item.ProductName} × {item.Quantity} = {item.LineTotal:N0} د.ع");
        var message = $"طلب شراء رقم {request.Id}\nالاسم: {request.CustomerName}\nالهاتف: {request.CustomerPhone}\n{string.Join("\n", lines)}\nالمجموع: {request.Total:N0} د.ع";
        return $"https://wa.me/{phone}?text={Uri.EscapeDataString(message)}";
    }

    private async Task PopulateCartAsync(CancellationToken cancellationToken)
    {
        var cart = ReadCart();
        var products = await storefront.GetProductsAsync(cart.Keys, cancellationToken);
        var productMap = products.ToDictionary(product => product.Id);
        var lines = cart
            .Where(entry => productMap.ContainsKey(entry.Key))
            .Select(entry => new CartLineViewModel(productMap[entry.Key], entry.Value))
            .ToList();
        ViewBag.CartLines = lines;
        ViewBag.CartTotal = lines.Sum(line => line.LineTotal);
        ViewBag.DatabaseConfigured = storefront.IsConfigured;
    }

    private Dictionary<long, int> ReadCart()
    {
        var json = HttpContext.Session.GetString(CartSessionKey);
        if (string.IsNullOrWhiteSpace(json))
            return [];

        try
        {
            return JsonSerializer.Deserialize<Dictionary<long, int>>(json) ?? [];
        }
        catch (JsonException)
        {
            HttpContext.Session.Remove(CartSessionKey);
            return [];
        }
    }

    private void WriteCart(Dictionary<long, int> cart)
    {
        HttpContext.Session.SetString(CartSessionKey, JsonSerializer.Serialize(cart));
    }
}
