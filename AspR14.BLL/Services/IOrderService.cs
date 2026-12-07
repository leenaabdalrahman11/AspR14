using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AspR14.DAL.DTOs.Responses;
using AspR14.DAL.Enums;

namespace AspR14.BLL.Services
{
    public interface IOrderService
{
    Task<Result<List<OrderSummaryResponse>>> GetUserOrdersAsync(string userId);

    Task<Result<OrderDetailsResponse>> GetUserOrderDetailsAsync(int orderId, string userId);
    Task<Result<List<OrderSummaryResponse>>> GetAllOrdersAsync(OrderStatusEnum? status);

    Task<Result<OrderDetailsResponse>> ChangeStatusAsync(
    int orderId, OrderStatusEnum newStatus);
}
}