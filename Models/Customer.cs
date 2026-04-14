using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_42_LINQ_1.Models
{
    public class Customer
    {
        public string CustomerID { get; set; }
        public List<Order> Orders { get; set; }
    }
}
