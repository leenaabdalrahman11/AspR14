using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AspR14.DAL.Enums;

namespace AspR14.DAL.DTOs.Responses
{
    public class CheckoutRequest
    {
        public PaymentMethodEnum PaymentMethod { get; set; }

        public string? City { get; set; }

        public string? Street { get; set; }

        public string? PhoneNumber { get; set; }

    }
}