using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Misa.Core.Attribute
{
    [AttributeUsage(AttributeTargets.Class)]
    public class TableName(string name) : System.Attribute
    {
        public string Name { get; set; } = name;
    }
}
