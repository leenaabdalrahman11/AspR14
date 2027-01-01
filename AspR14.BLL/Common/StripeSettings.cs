using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AspR14.BLL.Common
{
    public class StripeSettings
    {
        public string SecretKey { get; init; } = null!;
        public string PublishKey {get; set;}
        
    }
}