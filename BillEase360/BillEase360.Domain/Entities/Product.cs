using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BillEase360.Domain.Entities
{
    public class Product
    {
        public Guid ProductID { get; set; }
        public string Name { get; set; }
        public string HSN_SAC_Code { get; set; }
        public decimal GST_Rate { get; set; }
        public string Unit { get; set; }
        public decimal SalesPrice { get; set; }
        public decimal PurchasePrice { get; set; }
        public string Description { get; set; }
        public decimal StockQty { get; set; }
        public decimal ReorderLevel { get; set; }
    }
}
