using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AspR14.DAL.Enums;

namespace AspR14.DAL.DTOs.Responses
{
    public class OrderSummaryResponse
    {
        public int Id { get; set; }
        public DateTime OrderData { get; set; }
        public OrderStatusEnum Status { get; set; }
        public PaymentStatusEnum PaymentStatus { get; set; }
        public PaymentMethodEnum PaymentMethod { get; set; }
        public decimal? TotalAmount { get; set; }
        public int ItemsCount { get; set; }
    }
}
