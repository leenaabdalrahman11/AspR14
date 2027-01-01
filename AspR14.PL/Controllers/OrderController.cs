using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using AspR14.BLL.Services;
using AspR14.DAL.DTOs.Requests;
using AspR14.DAL.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace AspR14.PL.Controllers
{
    [Route("[controller]")]
    public class OrderController : BaseApiController
    {
        private readonly ILogger<OrderController> _logger;
        private readonly ICheckoutService _checkoutService;
        private readonly IOrderService _orderService;

        public OrderController(ILogger<OrderController> logger, ICheckoutService checkoutService, IOrderService orderService)
        {
            _logger = logger;
            _checkoutService = checkoutService;
            _orderService = orderService;
        }

        [HttpGet("payment/success")]
        [AllowAnonymous]
        public async Task<IActionResult> PaymentSuccess(string sessionId)
        {
            var result = await _checkoutService.HandleSuccess(sessionId);

            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetMyOrders()
        {
            var result = await _orderService.GetUserOrdersAsync(CurrentUserId);

            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetMyOrderDetails(int id)
        {
            var result = await _orderService.GetUserOrderDetailsAsync(id, CurrentUserId);

            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }
        // admin
        [HttpGet("admin")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllOrders(
            [FromQuery] OrderStatusEnum status = OrderStatusEnum.Pending)
        {
            var result = await _orderService.GetAllOrdersAsync(status);

            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }
        [HttpPatch("admin/{id}/status")]
        [Authorize(Roles = "Admin,SuperAdmin")]
        public async Task<IActionResult> ChangeStatus(
    [FromRoute] int id,
    [FromBody] ChangeOrderStatusRequest request)
        {
            var result = await _orderService.ChangeStatusAsync(id, request.Status);

            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }
    }
}