using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServerApp.DAL.Data;
using ServerApp.DAL.Models;
using ServerApp.BLL.ViewModels;
using System;
using ServerApp.DAL.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace ServerApp.PL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public PaymentsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // Webhook nhận thông báo từ VNPay / MoMo (giả định POST webhook)
        [HttpPost("webhook")]
        public async Task<IActionResult> PaymentWebhook([FromBody] VnPaymentRequestModel dto)
        {
            foreach (var orderId in dto.OrderIds)
            {
                var order = await _unitOfWork.GenericRepository<Order>()
                    .GetQuery()
                    .Include(o => o.OrderDetails)
                    .ThenInclude(oi => oi.Product)
                    .FirstOrDefaultAsync(o => o.OrderID == orderId);

                if (order == null) continue;
                if (order.IsPaid == true) continue;

                order.IsPaid = true;
                order.PaidAt = DateTime.UtcNow;

                var groupedBySeller = order.OrderDetails.GroupBy(oi => oi.Product.SellerID);

                foreach (var sellerGroup in groupedBySeller)
                {
                    var sellerId = sellerGroup.Key;
                    var totalAmount = sellerGroup.Sum(oi => oi.Quantity * oi.UnitPrice);

                    var wallet = await _unitOfWork.GenericRepository<SellerWallet>()
                        .FirstOrDefaultAsync(w => w.SellerId == sellerId);

                    if (wallet == null)
                    {
                        wallet = new SellerWallet
                        {
                            SellerId = sellerId,
                            Balance = 0,
                            LastUpdated = DateTime.UtcNow
                        };
                        _unitOfWork.GenericRepository<SellerWallet>().Add(wallet);
                    }

                    wallet.Balance += totalAmount;
                    wallet.LastUpdated = DateTime.UtcNow;
                }
            }

            await _unitOfWork.SaveChangesAsync();

            return Ok(new { success = true });
        }
    }
}
