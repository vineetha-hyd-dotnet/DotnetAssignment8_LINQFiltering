using DotnetAssignment8_LINQFiltering.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DotnetAssignment8_LINQFiltering
{
    internal class EmployeeRepository
    {
        public static List<Employee> employees = new List<Employee>
        {
            new Employee { Id = 1, Name = "John", Department = "     IT", Salary = 60000, DepartmentId = 1 },
            new Employee { Id = 2, Name = "Sarah", Department = "     HR", Salary = 50000, DepartmentId = 2 },
            new Employee { Id = 3, Name = "Steve", Department = "     IT", Salary = 70000, DepartmentId = 1 },
            new Employee { Id = 4, Name = "Anna", Department = "Finance", Salary = 80000, DepartmentId = 3 },
            new Employee { Id = 5, Name = "Mike", Department = "Finance", Salary = 65000, DepartmentId = 3 },
            new Employee { Id = 6, Name = "John", Department = "     IT", Salary = 60000, DepartmentId = 1 } // duplicate name
        };


        public static List<Department> departments = new List<Department>
        {
            new Department { DepartmentId = 1, DepartmentName = "IT" },
            new Department { DepartmentId = 2, DepartmentName = "HR" },
            new Department { DepartmentId = 3, DepartmentName = "Finance" }
        };
    }
}
