using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AspR14.DAL.Enums;

namespace AspR14.DAL.DTOs.Responses
{
    public class OrderDetailsResponse
{
    public int Id { get; set; }
    public DateTime OrderData { get; set; }
    public OrderStatusEnum Status { get; set; }
    public PaymentStatusEnum PaymentStatus { get; set; }
    public PaymentMethodEnum PaymentMethod { get; set; }
    public decimal? TotalAmount { get; set; }
    public decimal? AmountPaid { get; set; }
    public DateTime? PaidAt { get; set; }
    public DateTime? ShippedDate { get; set; }
    public string City { get; set; }
    public string Street { get; set; }
    public string PhoneNumber { get; set; }
}
}