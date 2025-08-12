using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace AttributesAndReflections
{

    [AttributeUsage(AttributeTargets.Property)]
    public class PrimaryKeyAttribute : Attribute
    {
        public bool IsPrimary { get; }
        public PrimaryKeyAttribute(bool isPrimary = true)
        {
            IsPrimary = isPrimary;
        }
    }

    [AttributeUsage(AttributeTargets.Property)]
    public class IndexAttribute : Attribute
    {
        public bool IsIndexed { get; }
        public IndexAttribute(bool isIndexed = true)
        {
            IsIndexed = isIndexed;
        }
    }

    [AttributeUsage(AttributeTargets.Property)]
    public class AutoIncrementAttribute : Attribute
    {
        public bool IsAutoIncrement { get; }
        public AutoIncrementAttribute(bool isAutoIncrement = true)
        {
            IsAutoIncrement = isAutoIncrement;
        }
    }
    public class Employee
    {
        [PrimaryKey(true)]
        [AutoIncrement(true)]
        [Index(true)]
        public int EmployeeID { get; set; }
        public string Name { get; set; }
        public string EmployeeDepratment { get; set; }
        public string EmployeeType { get; set; }

    }
}
