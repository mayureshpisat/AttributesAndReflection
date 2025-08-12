using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Reflection;


namespace AttributesAndReflections
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string connectionString = "Server=DESKTOP-53KKGG8\\MSSQLSERVER02;Database=EmployeeAttrDB;Trusted_Connection=True;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                Console.WriteLine("Connected to database successfully!");
            }


            Console.WriteLine("Employee Properties");
            foreach(var prop in typeof(Employee).GetProperties())
            {
                Console.WriteLine($"{prop.Name}");

            }


            //Accessing custom attributes through Reflection API

            Console.WriteLine("\nAttributes on EmployeeID:");
            var employeeIdProp = typeof(Employee).GetProperty("EmployeeID");

            foreach(var attr in employeeIdProp.GetCustomAttributes())
            {
                Console.WriteLine($"{attr.GetType().Name}");

                // Check and print values
                if (attr is PrimaryKeyAttribute pk)
                    Console.WriteLine($"IsPrimary: {pk.IsPrimary}");

                if (attr is IndexAttribute idx)
                    Console.WriteLine($"IsIndexed: {idx.IsIndexed}");

                if (attr is AutoIncrementAttribute ai)
                    Console.WriteLine($"IsAutoIncrement: {ai.IsAutoIncrement}");

            }

            





        }
    }
}
