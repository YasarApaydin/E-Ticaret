using E_Ticaret.Domain.Dtos;
using E_Ticaret.Domain.Entities;
using E_Ticaret.Domain.Interfaces.Repositories;
using E_Ticaret.Infrastructure.Abstractions;
using E_Ticaret.Infrastructure.Options;
using Iyzipay.Model;
using Iyzipay.Request;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using IyzipayOptions = Iyzipay.Options;
namespace E_Ticaret.Persistence.Services;
internal sealed class IyzicoPaymentProvider : IPaymentProvider
{
    private readonly IyzicoSettings options;
    private readonly IOrderRepository orderRepository;
    private readonly UserManager<AppUser> userManager;
    private readonly IAddressRepository addressRepository;
    private readonly ICategoryRepository categoryRepository;
    private readonly IOrderItemRepository orderItemRepository;


    public IyzicoPaymentProvider(IOptions<IyzicoSettings> _options,  IOrderRepository orderRepository, UserManager<AppUser> userManager, IAddressRepository addressRepository, ICategoryRepository categoryRepository, IOrderItemRepository orderItemRepository)
    {
        options = _options.Value;
        this.orderRepository = orderRepository;
        this.userManager = userManager;
        this.addressRepository = addressRepository;
        this.categoryRepository = categoryRepository;

        this.orderItemRepository = orderItemRepository;
    }

    private IyzipayOptions CreateOptions()
    {
        return new IyzipayOptions
        {
            ApiKey = options.ApiKey,
            SecretKey = options.SecretKey,
            BaseUrl = options.BaseUrl
        };
    }



    private async Task<CreatePaymentRequest> BuildPaymentRequest(
        PaymentRequestDto request,
        bool include3DS,
        CancellationToken cancellationToken)
    {
        // -----------------------------
        // 📦 ORDER
        // -----------------------------
        var order = await orderRepository.GetByExpressionAsync(
            x => x.Id == request.OrderId,
            cancellationToken);

        if (order is null)
            throw new InvalidOperationException($"Order not found. OrderId: {request.OrderId}");

        // -----------------------------
        // 👤 USER
        // -----------------------------
        var user = await userManager.FindByIdAsync(order.UserId.ToString());
        if (user is null)
            throw new InvalidOperationException($"User not found. UserId: {order.UserId}");

        // -----------------------------
        // 🏠 ADDRESS
        // -----------------------------
        var address = await addressRepository.GetByExpressionAsync(
            x => x.UserId == user.Id && x.IsDefault,
            cancellationToken);

        if (address is null)
            throw new InvalidOperationException($"Default address not found. UserId: {user.Id}");

        // -----------------------------
        // 🧺 ORDER ITEMS (🔥 DOĞRU YER)
        // -----------------------------
        var orderItems = await orderItemRepository
            .Where(x => x.OrderId == order.Id)
            .Include(x => x.Product)
                .ThenInclude(p => p.Category)
            .ToListAsync(cancellationToken);

        if (!orderItems.Any())
            throw new InvalidOperationException(
                $"OrderItems empty. Iyzipay payment cannot be created. OrderId: {order.Id}");

        // -----------------------------
        // 🧾 BASKET ITEMS
        // -----------------------------
        var basketItems = orderItems.Select(item =>
        {
            var lineTotal = Math.Round(
                item.UnitPrice * item.Quantity,
                2,
                MidpointRounding.AwayFromZero);

            return new BasketItem
            {
                Id = item.Id.ToString(),
                Name = item.Product.Name,
                Category1 = item.Product.Category?.Name ?? "General",
                Category2 = item.Product.Category?.Name ?? "General",
                ItemType = BasketItemType.PHYSICAL.ToString(),
                Price = lineTotal.ToString("0.00", CultureInfo.InvariantCulture)
            };
        }).ToList();

        // -----------------------------
        // 💰 TOTAL
        // -----------------------------
        var basketTotal = basketItems.Sum(x =>
            decimal.Parse(x.Price, CultureInfo.InvariantCulture));

        // -----------------------------
        // 💳 PAYMENT REQUEST
        // -----------------------------
        var paymentRequest = new CreatePaymentRequest
        {
            Locale = Locale.TR.ToString(),
            ConversationId = order.Id.ToString(),
            Price = basketTotal.ToString("0.00", CultureInfo.InvariantCulture),
            PaidPrice = basketTotal.ToString("0.00", CultureInfo.InvariantCulture),
            Currency = Currency.TRY.ToString(),
            Installment = request.Installments,
            PaymentChannel = PaymentChannel.WEB.ToString(),
            PaymentGroup = PaymentGroup.PRODUCT.ToString(),
            BasketItems = basketItems,
            CallbackUrl = include3DS ? options.CallbackUrl : null
        };

        // -----------------------------
        // 💳 CARD
        // -----------------------------
        paymentRequest.PaymentCard = new PaymentCard
        {
            CardHolderName = request.CardHolderName,
            CardNumber = request.CardNumber,
            ExpireMonth = request.ExpireMonth,
            ExpireYear = request.ExpireYear,
            Cvc = request.Cvc,
            RegisterCard = 0
        };

        // -----------------------------
        // 👤 BUYER
        // -----------------------------
        paymentRequest.Buyer = new Buyer
        {
            Id = user.Id.ToString(),
            Name = user.FirstName,
            Surname = user.LastName,
            IdentityNumber = string.IsNullOrWhiteSpace(user.UserTC)
                ? "11111111111"
                : user.UserTC,
            Email = user.Email,
            GsmNumber = user.PhoneNumber ?? "905555555555",
            ZipCode = "34000",
            RegistrationAddress = address.AddressLine1,
            Ip = request.IpAddress,
            City = address.City,
            Country = address.Country,
            RegistrationDate = DateTime.UtcNow.AddMonths(-1)
                .ToString("yyyy-MM-dd HH:mm:ss"),
            LastLoginDate = DateTime.UtcNow
                .ToString("yyyy-MM-dd HH:mm:ss")
        };

        // -----------------------------
        // 📍 ADDRESS (SHIP & BILL)
        // -----------------------------
        var iyzicoAddress = new Address
        {
            ContactName = $"{user.FirstName} {user.LastName}",
            City = address.City,
            Country = address.Country,
            ZipCode = "34000",
            Description = address.Description
        };

        paymentRequest.ShippingAddress = iyzicoAddress;
        paymentRequest.BillingAddress = iyzicoAddress;

        return paymentRequest;
    }


    /*{
  "orderId": "9f2c3d8a-6a3e-4c22-bd12-8f7f1b2c1234",
  "cardHolderName": "John Doe",
  "cardNumber": "5528790000000008",
  "expireMonth": "12",
  "expireYear": "2030",
  "cvc": "123",
  "price": 1000
    Ip:85.34.78.112

}*/


    public async Task<ExternalPaymentResponse> PayAsync(PaymentRequestDto request, CancellationToken cancellationToken)
    {
        var optionst = CreateOptions();
        var paymentRequest = await BuildPaymentRequest(request, include3DS: false, cancellationToken);
        var payment = await Iyzipay.Model.Payment.Create(paymentRequest, optionst);
    if(payment.Status != "success")
        {
            return new ExternalPaymentResponse
            {
                IsSuccess = false,
                ErrorMessage = payment.ErrorMessage
            };

        }


        return new ExternalPaymentResponse
        {
            IsSuccess = true,
            ProviderPaymentId= payment.PaymentId
        };
    
    
    }










    public async Task<External3DSResponse> Start3DSAsync(
    PaymentRequestDto request,
    CancellationToken cancellationToken)
    {
        var options = CreateOptions();
        var paymentRequest = await BuildPaymentRequest(request, include3DS: true, cancellationToken);
        var threedsInit = await ThreedsInitialize.Create(paymentRequest, options);

            if(threedsInit.Status != "success")
        {
            return new External3DSResponse
            {
                IsRedirectRequired = false,
                ErrorMessage = threedsInit.ErrorMessage
            };

        }
        return new External3DSResponse
        {
            IsRedirectRequired = true,
            HtmlContent= threedsInit.HtmlContent,
            ProviderPaymentId= threedsInit.PaymentId
        };

    }
















    public async Task<External3DSCompleteResponse> Complete3DSAsync(string conversationId, string paymentId, CancellationToken cancellationToken)
    {
        var options = CreateOptions();
        var request = new CreateThreedsPaymentRequest
        {
            ConversationId = conversationId,
            PaymentId= paymentId
        };
        var payment = await ThreedsPayment.Create(request, options);
        if(payment.Status != "success")
        {

            return new External3DSCompleteResponse
            {
                IsSuccess= false,
                ErrorMessage = payment.ErrorMessage
            };

        }



        return new External3DSCompleteResponse
        {
            IsSuccess = true,
        ProviderPaymentId = payment.PaymentId
        };
    }





  


    public Task<bool> ValidateWebhookAsync(string body, IDictionary<string, string> headers)
    {
        if(!headers.TryGetValue("x-iyzi-signature",out var signature))
        {
            return Task.FromResult(false);

        }
        if (!headers.TryGetValue("x-iyzi-rnd", out var rnd))
        {
            return Task.FromResult(false);
        }
        var computedSignature = ComputeHmacSha512(body + rnd, options.SecretKey);

        return Task.FromResult(signature == computedSignature);

    }

    private static string ComputeHmacSha512(string data, string secretkey)
    {
        var keyBytes = Encoding.UTF8.GetBytes(secretkey);

        var dataBytes = Encoding.UTF8.GetBytes(data);
        using var hmac = new HMACSHA512(keyBytes);
        var hashBytes = hmac.ComputeHash(dataBytes);
        return Convert.ToBase64String(hashBytes);

    }


}

