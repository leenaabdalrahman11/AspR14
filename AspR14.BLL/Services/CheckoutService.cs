using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AspR14.DAL.DTOs.Responses;
using AspR14.DAL.Models;
using AspR14.DAL.Models.KASHOP.DAL.Models;
using AspR14.DAL.Repositories;
using Mapster;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Stripe.Checkout;

namespace AspR14.BLL.Services
{
    public class CheckoutService : ICheckoutService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CheckoutService(
            IUnitOfWork unitOfWork,
            UserManager<ApplicationUser> userManager,
            HttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<Result<OrderResponse>> CheckOut(
            string userId, CheckoutRequest request)
        {
            var cartItems = await _unitOfWork.CartRepository.GetAllAsync(
                filter: c => c.UserId == userId,
                includes: new string[] { nameof(CartItem.Product),
                $"{nameof(CartItem.Product)}.{nameof(Product.Translations)}"}
            );

            if (!cartItems.Any())
            {
                return Result<OrderResponse>.Fail("Cart Is Empty");
            }

            foreach (var item in cartItems)
            {
                if (item.Product.Quantity < item.Count)
                {
                    return Result<OrderResponse>.Fail(
                        $"Not Enough stock for product {item.ProductId}");
                }
            }

            var user = await _userManager.FindByIdAsync(userId);

            if (user is null)
            {
                return Result<OrderResponse>.Fail("User Not Found");
            }

            var city = request.City ?? user.City;
            var street = request.Street ?? user.Street;
            var phoneNumber = request.PhoneNumber ?? user.PhoneNumber;

            if (string.IsNullOrEmpty(city) ||
                string.IsNullOrEmpty(street) ||
                string.IsNullOrEmpty(phoneNumber))
            {
                return Result<OrderResponse>.Fail("Shipping Info Is Required");
            }

            var order = new Order
            {
                UserId = userId,
                PaymentMethod = request.PaymentMethod,
                Status = DAL.Enums.OrderStatusEnum.Pending,
                PaymentStatusEnum = DAL.Enums.PaymentStatusEnum.Pending,
                City = city,
                Street = street,
                PhoneNumber = phoneNumber,
                OrderItem = new List<OrderItem>()
            };

            decimal totalAmount = 0;

            foreach (var item in cartItems)
            {
                var orderItem = new OrderItem
                {
                    ProductId = item.ProductId,
                    Count = item.Count,
                    PriceAtPurchase = item.Product.Price
                };

                order.OrderItem.Add(orderItem);

                totalAmount += orderItem.PriceAtPurchase * orderItem.Count;
            }

            order.TotalAmount = totalAmount;

            return request.PaymentMethod == DAL.Enums.PaymentMethodEnum.Cash
                ? await PlaceCashOrderAsync(order, cartItems)
                : await PlaceVisaOrderAsync(order, cartItems);

        }
        public async Task<Result<OrderResponse>> HandleSuccess(string sessionId)
        {
            var order = await _unitOfWork.OrderRepository.GetOne(
                filter: o => o.StripeSessionId == sessionId,
                includes: new[]
                {
            $"{nameof(Order.OrderItem)}.{nameof(OrderItem.Product)}"
                }
            );

            if (order.PaymentStatusEnum == DAL.Enums.PaymentStatusEnum.Paid)
            {
                return Result<OrderResponse>.Fail("order already paid");
            }

            var session = await new SessionService().GetAsync(sessionId);

            if (session.PaymentStatus != "paid")
            {
                return Result<OrderResponse>.Fail("payment not completed");
            }

            order.PaymentStatusEnum = DAL.Enums.PaymentStatusEnum.Paid;
            order.Status = DAL.Enums.OrderStatusEnum.Confirmed;
            order.AmountPaid = session.AmountTotal;
            order.PaidAt = DateTime.UtcNow;
            order.PaymentIntentId = session.PaymentIntentId;

            foreach (var item in order.OrderItem)
            {
                item.Product.Quantity -= item.Count;
            }

            var cartItems = await _unitOfWork.CartRepository.GetAllAsync(
                filter: c => c.UserId == order.UserId
            );

            foreach (var item in cartItems)
            {
                _unitOfWork.CartRepository.Delete(item);
            }

            await _unitOfWork.CompleteAsync();

            return Result<OrderResponse>.Ok(
                order.Adapt<OrderResponse>(),
                "payment completed"
            );
        }
        private async Task<Result<OrderResponse>> PlaceVisaOrderAsync(
            Order order, List<CartItem> cartItems)
        {
            var request = _httpContextAccessor.HttpContext.Request;

            var baseUrl = $"{request.Scheme}://{request.Host}";

            Console.WriteLine("base url");
            Console.WriteLine(baseUrl);

            var options = new SessionCreateOptions
            {
                Mode = "payment",

                LineItems = cartItems.Select(item => new SessionLineItemOptions
                {
                    Quantity = item.Count,

                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        Currency = "USD",

                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = item.Product.Translations
                                .FirstOrDefault(t => t.Language == "en")?.Name,
                        },

                        UnitAmount = (long)(item.Product.Price * 100),
                    },

                }).ToList(),

                SuccessUrl = $"{baseUrl}/api/orders/payment/success?sessionId={{CHECKOUT_SESSION_ID}}",

                ExpiresAt = DateTime.UtcNow.AddHours(1)
            };
            var service = new SessionService();

            var session = await service.CreateAsync(options);
            order.StripeSessionId = session.Id;

            await _unitOfWork.OrderRepository.CreateAsync(order);
            await _unitOfWork.CompleteAsync();

            var response = order.Adapt<OrderResponse>();

            response.PaymentUrl = session.Url;

            return Result<OrderResponse>.Ok(response, "redirect to payment");
        }
        private async Task<Result<OrderResponse>> PlaceCashOrderAsync(
            Order order, List<CartItem> cartItems)
        {
            foreach (var item in cartItems)
            {
                item.Product.Quantity -= item.Count;
                _unitOfWork.CartRepository.Delete(item);
            }

            await _unitOfWork.OrderRepository.CreateAsync(order);
            await _unitOfWork.CompleteAsync();

            return Result<OrderResponse>.Ok(
                order.Adapt<OrderResponse>(),
                "order placed successfully");
        }
    }
}