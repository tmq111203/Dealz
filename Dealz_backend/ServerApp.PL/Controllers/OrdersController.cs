using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ServerApp.BLL.Services;
using ServerApp.BLL.Services.InterfaceServices;
using ServerApp.BLL.ViewModels;
using ServerApp.DAL.Models;
using System.Security.Claims;

namespace ServerApp.PL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly IOrderDetailService _orderDetailService;
        private readonly IVnPayService _vnPayservice;
        private readonly ITrainModelService _trainModelService;

        public OrdersController(IOrderService orderService, IOrderDetailService orderDetailService, IVnPayService vnPayservice, ITrainModelService trainModelService)
        {
            _orderService = orderService;
            _orderDetailService = orderDetailService;
            _vnPayservice = vnPayservice;
            _trainModelService = trainModelService;
        }

        // GET: api/order/user/5
        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetOrdersByUser(int userId)
        {
            var orders = await _orderService.GetOrdersByUserAsync(userId);
            return Ok(orders);
        }
        [HttpGet]
        public async Task<IActionResult> GetOrdersBySeller([FromQuery] int sellerId)
        {
            var orders = await _orderService.GetOrdersBySellerAsync(sellerId);
            return Ok(orders);
        }

        // GET: api/order/5
        [HttpGet("{orderId}")]
        public async Task<IActionResult> GetOrderById(int orderId)
        {
            var order = await _orderService.GetOrderByIdAsync(orderId);
            if (order == null)
                return NotFound("Không tìm thấy đơn hàng.");

            return Ok(order);
        }

        // GET: api/order/details/5
        [HttpGet("details/{orderId}")]
        public async Task<IActionResult> GetOrderDetails(int orderId)
        {
            var details = await _orderDetailService.GetOrderDetailsAsync(orderId);
            return Ok(details);
        }

        // POST: api/order/create/5
        [HttpPost("create")]
        public async Task<IActionResult> CreateOrderFromCart([FromBody] orderUserInfo orderUserInfo)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return Ok(new
                {
                    success = false,
                    message = "Vui lòng đăng nhập"
                });
            }
            var result = await _orderService.CreateOrderFromCartAsync(int.Parse(userId), orderUserInfo);

            /*if (!result.Success)
                return BadRequest(new { success = false, message = result.Message }); */
            //var jsonString = result.Message;
            //var data = JsonConvert.DeserializeObject<OrderResult>(jsonString);
            var vnPayModel = new VnPaymentRequestModel
            {
                Amount = result.TotalAmount,
                CreatedDate = DateTime.Now,
                Description = $"Thanh toán đơn hàng",
                FullName = orderUserInfo.FirstName + " " + orderUserInfo.LastName,
                OrderIds = result.OrderIds
            };

            var paymentUrl = _vnPayservice.CreatePaymentUrl(HttpContext, vnPayModel);

            var success = await _trainModelService.RunTrainingScriptAsync();
            return Ok(new
            {
                success = true,
                paymentUrl = paymentUrl,
                orderIds = result.OrderIds,
                fullName = vnPayModel.FullName
            });
        }

        // PUT: api/order/cancel-by-customer/5/user/3
        [HttpPut("cancel-by-customer/{orderId}/user/{userId}")]
        public async Task<IActionResult> CancelOrderByCustomer(int orderId, int userId)
        {
            var result = await _orderService.CancelOrderByCustomerAsync(orderId, userId);
            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(result.Message);
        }

        // PUT: api/order/confirm-by-seller/5/seller/3
        [HttpPut("confirm-by-seller/{orderId}/seller/{sellerId}")]
        public async Task<IActionResult> ConfirmOrderBySeller(int orderId, int sellerId)
        {
            var result = await _orderService.ConfirmOrderBySellerAsync(orderId, sellerId);
            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(result.Message);
        }

        // PUT: api/order/update-status/5/seller/3?newStatus=Shipped
        [HttpPut("update-status/{orderId}/seller/{sellerId}")]
        public async Task<IActionResult> UpdateOrderStatusBySeller(int orderId, int sellerId, [FromQuery] string newStatus)
        {
            var result = await _orderService.UpdateOrderStatusBySellerAsync(orderId, newStatus, sellerId);
            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(result.Message);
        }

        // PUT: api/order/cancel-by-seller/5/seller/3
        [HttpPut("cancel-by-seller/{orderId}/seller/{sellerId}")]
        public async Task<IActionResult> CancelOrderBySeller(int orderId, int sellerId)
        {
            var result = await _orderService.CancelOrderBySellerAsync(orderId, sellerId);
            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(result.Message);
        }
    }
}
