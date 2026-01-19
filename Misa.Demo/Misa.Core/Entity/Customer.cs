using Misa.Core.Attribute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Misa.Core.Entity
{
    [TableName("Customer")]
    public class Customer
    {
        [ColumnName("CustomerId")]
        public Guid CustomerId { get; set; }
        public string CustomerCode { get; set; }
        public string FullName { get; set; }
    }
}
