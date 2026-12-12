using System;
using System.Collections.Generic;
using System.Text;

namespace LINQ_Session02;

public class Customer
{
    public int CustomerID { get; set; }
    public string CompanyName { get; set; }
    public string Country { get; set; }
    public List<Order> Orders { get; set; }
}
