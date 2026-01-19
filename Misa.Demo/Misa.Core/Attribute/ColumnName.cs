using System;

namespace Misa.Core.Attribute
{
    [AttributeUsage(AttributeTargets.Property)]
    public class ColumnName : System.Attribute
    {
        public string Name { get; }

        public ColumnName(string name)
        {
            Name = name;
        }
    }
}
