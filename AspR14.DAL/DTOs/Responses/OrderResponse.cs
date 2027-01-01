using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AspR14.DAL.Enums;
using AspR14.DAL.Models.KASHOP.DAL.Models;

namespace AspR14.DAL.DTOs.Responses
{
    public class OrderResponse
    {
        public int Id { get; set; }

        public DateTime OrderData { get; set; }

        public PaymentStatusEnum PaymentStatus { get; set; }

        public OrderStatusEnum OrderStatus { get; set; }

        public PaymentMethodEnum PaymentMethod { get; set; }

        public decimal? TotalAmount { get; set; }

        public string City { get; set; }

        public string Street { get; set; }

        public string PhoneNumber { get; set; }

        public List<OrderItemResponse> OrderItems { get; set; }

        public string? PaymentUrl {get; set;}
    }
}