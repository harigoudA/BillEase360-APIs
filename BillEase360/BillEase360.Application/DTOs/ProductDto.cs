using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BillEase360.Application.DTOs
{
    public class ProductDto
    {
        public Guid ProductID { get; set; }
        public string Name { get; set; }
        public string CategoryName { get; set; }
        public string TaxSlab { get; set; }
        public decimal SalesPrice { get; set; }
        public decimal GST_Rate { get; set; }
        public List<ProductAttributeDto> Attributes { get; set; }
    }

    public class ProductAttributeDto
    {
        public string AttributeName { get; set; }
        public string AttributeValue { get; set; }
    }
}
