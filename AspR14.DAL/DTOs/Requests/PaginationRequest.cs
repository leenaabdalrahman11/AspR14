using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AspR14.DAL.DTOs.Requests
{
    public class PaginationRequest
{
    public int Page { get; set; } = 1;
    public int Limit { get; set; } = 5;

    public string? Search { get; set; }
}
}