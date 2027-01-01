using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using AspR14.BLL.Services;
using AspR14.DAL.DTOs.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace AspR14.PL.Controllers
{
    [Route("[controller]")]
    public class CheckoutController : BaseApiController
    {
        private readonly ILogger<CheckoutController> _logger;
        private readonly ICheckoutService _checkoutService;
        private readonly IOrderService _orderService;

        public CheckoutController(ILogger<CheckoutController> logger,ICheckoutService checkoutService, IOrderService orderService)
        {
            _logger = logger;
            _checkoutService = checkoutService;
            _orderService = orderService;
        }

        [HttpPost("checkout")]
        public async Task<IActionResult> Checkout([FromBody] CheckoutRequest request)
        {
            var result = await _checkoutService.CheckOut(CurrentUserId, request);

            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpGet("payment/success")]
        [AllowAnonymous]
        public async Task<IActionResult> Payment(string sessionId)
        {
            return Content($"{sessionId}");
        }

        [HttpGet]
public async Task<IActionResult> GetMyOrders()
{
    var result = await _orderService.GetUserOrdersAsync(CurrentUserId);
    return Ok(result);
}
    }
}