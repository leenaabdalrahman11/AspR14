using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AspR14.DAL.Enums;
using AspR14.DAL.Models.KASHOP.DAL.Models;

namespace AspR14.DAL.Models
{
    public class Order
    {
        public int Id { get; set; }

        public DateTime OrderData { get; set; } = DateTime.UtcNow;

        public OrderStatusEnum Status { get; set; } = OrderStatusEnum.Pending;

        public PaymentMethodEnum PaymentMethod { get; set; }
        public PaymentStatusEnum PaymentStatusEnum { get; set; }

        public DateTime? ShippedDate { get; set; }

        public decimal? AmountPaid { get; set; }

        public decimal? TotalAmount { get; set; }

        public string UserId { get; set; }

        public ApplicationUser User { get; set; }

        public string City { get; set; }

        public string Street { get; set; }

        public string PhoneNumber { get; set; }

        public List<OrderItem> OrderItem { get; set; }
        public string? StripeSessionId { get; set; }

        public string? PaymentIntentId { get; set; }

        public DateTime? PaidAt { get; set; }

    }
}