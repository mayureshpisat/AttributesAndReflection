using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AttributesAndReflections
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public class IsPrimaryAttribute : Attribute
    {
        public bool isIndexed { get; set; }
        public string key { get; set; }
        public bool autoIncrement { get; set; }
        public IsPrimaryAttribute(bool isIndexed, string key, bool autoIncrement)
        {
            this.isIndexed = isIndexed;
            this.key = key;
            this.autoIncrement = autoIncrement;
        }
    }
}
