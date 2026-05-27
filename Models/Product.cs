using System;
using System.Collections.Generic;
using System.Text;

namespace WpfApp12.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }
}
