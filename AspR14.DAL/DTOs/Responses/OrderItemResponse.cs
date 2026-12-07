using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AspR14.DAL.DTOs.Responses
{
    public class OrderItemResponse
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; }

        public int Count { get; set; }

        public decimal PriceAtPurchase { get; set; }

        public decimal Total => PriceAtPurchase * Count;
    }
}