using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AspR14.DAL.Enums;

namespace AspR14.DAL.DTOs.Requests
{
    public class ChangeOrderStatusRequest
    {
        public OrderStatusEnum Status { get; set; }
    }
}