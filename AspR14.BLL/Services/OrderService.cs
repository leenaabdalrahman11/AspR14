using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AspR14.DAL.DTOs.Responses;
using AspR14.DAL.Enums;
using AspR14.DAL.Models;
using AspR14.DAL.Repositories;
using Mapster;

namespace AspR14.BLL.Services
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _unitOfWork;
        public OrderService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<Result<List<OrderSummaryResponse>>> GetUserOrdersAsync(string userId)
        {
            var orders = await _unitOfWork.OrderRepository.GetAllAsync(
                filter: o => o.UserId == userId,
                includes: new[] { nameof(Order.OrderItem) }
            );

            var response = orders.OrderByDescending(o => o.OrderData)
                .Adapt<List<OrderSummaryResponse>>();

            return Result<List<OrderSummaryResponse>>.Ok(response);
        }

        public async Task<Result<OrderDetailsResponse>> GetUserOrderDetailsAsync(
            int orderId, string userId)
        {
            var order = await _unitOfWork.OrderRepository.GetOne(
                filter: o => o.Id == orderId && o.UserId == userId
            );

            return Result<OrderDetailsResponse>.Ok(
                order.Adapt<OrderDetailsResponse>()
            );
        }
        public async Task<Result<List<OrderSummaryResponse>>> GetAllOrdersAsync(OrderStatusEnum? status)
{
    var orders = await _unitOfWork.OrderRepository.GetAllAsync(
        filter: o => status == null || o.Status == status
    );

    var response = orders.OrderByDescending(o => o.OrderData)
        .Adapt<List<OrderSummaryResponse>>();

    return Result<List<OrderSummaryResponse>>.Ok(response);
}
public async Task<Result<OrderDetailsResponse>> ChangeStatusAsync(
    int orderId, OrderStatusEnum newStatus)
{
    var order = await _unitOfWork.OrderRepository.GetOne(
        filter: o => o.Id == orderId
    );

    if (order is null)
        return Result<OrderDetailsResponse>.Fail("Order Not Found");

    if (order.Status == newStatus)
        return Result<OrderDetailsResponse>.Fail($"Order Is Already {newStatus}");

    if (order.PaymentMethod == PaymentMethodEnum.Visa &&
        order.PaymentStatusEnum != PaymentStatusEnum.Paid)
    {
        return Result<OrderDetailsResponse>.Fail($"Visa Order Is Not Paid Yet");
    }

    bool IsAllowed = false;

    if (order.Status == OrderStatusEnum.Pending &&
        newStatus == OrderStatusEnum.Confirmed)
        IsAllowed = true;

    if (order.Status == OrderStatusEnum.Confirmed &&
        newStatus == OrderStatusEnum.Preparing)
        IsAllowed = true;

    if (order.Status == OrderStatusEnum.Preparing &&
        newStatus == OrderStatusEnum.Delivered)
        IsAllowed = true;

    if (!IsAllowed)
        return Result<OrderDetailsResponse>.Fail(
            $"Can't change status from {order.Status} to {newStatus}");

    order.Status = newStatus;

    if (newStatus == OrderStatusEnum.Delivered)
    {
        order.ShippedDate = DateTime.UtcNow;

        if (order.PaymentMethod == PaymentMethodEnum.Cash)
        {
            order.PaymentStatusEnum = PaymentStatusEnum.Paid;
            order.AmountPaid = order.TotalAmount;
            order.PaidAt = DateTime.UtcNow;
        }
    }

    await _unitOfWork.CompleteAsync();

    return Result<OrderDetailsResponse>.Ok(
        order.Adapt<OrderDetailsResponse>());
}
    }
}