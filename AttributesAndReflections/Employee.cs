using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace AttributesAndReflections
{
    public class Employee
    {

        [IsPrimary(true, "Primary", true)]
        public int EmployeeID { get; set; }
        public string Name { get; set; }
        public string EmployeeDepratment { get; set; }
        public string EmployeeType { get; set; }

    }
}
