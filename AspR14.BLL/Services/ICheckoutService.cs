using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AspR14.DAL.DTOs.Responses;

namespace AspR14.BLL.Services
{
    public interface ICheckoutService
    {
        Task<Result<OrderResponse>> CheckOut(string userId, CheckoutRequest request);
        Task<Result<OrderResponse>> HandleSuccess(string sessionId);
    }
}