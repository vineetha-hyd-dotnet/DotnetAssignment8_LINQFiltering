using DotnetAssignment8_LINQFiltering.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DotnetAssignment8_LINQFiltering
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Where() - data filtering
            var employees = EmployeeRepository.employees.Where(e => e.Salary > 60000).ToList();
            Console.WriteLine("Employees whose salary is greater than 60000 :");
            Console.WriteLine($"Id \t Name \t Salary  Department \t DepartmentId");
            foreach (var emp in employees)
            {
                Console.WriteLine($"{emp.Id} \t {emp.Name} \t {emp.Salary} \t {emp.Department} \t {emp.DepartmentId}");
            }
            Console.WriteLine();

            //Select() - data projection
            var employeeDetails = from emp in EmployeeRepository.employees select new { emp.Name, emp.Salary };
            Console.WriteLine("Employee Details: \nName \t Salary\t");
            foreach (var employee in employeeDetails)
            {
                Console.WriteLine($"{employee.Name} \t {employee.Salary}");
            }
            Console.WriteLine();

            //OrderBy 
            Console.WriteLine("Ordering employees in ascending order by name");
            var employeesByName = EmployeeRepository.employees.OrderBy(e => e.Name);
            Console.WriteLine($"Id \t Name \t Salary  Department \t DepartmentId");
            foreach (var emp in employeesByName)
            {
                Console.WriteLine($"{emp.Id} \t {emp.Name} \t {emp.Salary} \t {emp.Department} \t {emp.DepartmentId}");
            }
            Console.WriteLine();


            //OrderByDescending
            Console.WriteLine("Ordering employees in descending order by salary");
            var employeesBySalary = EmployeeRepository.employees.OrderByDescending(e => e.Salary);
            Console.WriteLine($"Id \t Name \t Salary  Department \t DepartmentId");
            foreach (var emp in employeesBySalary)
            {
                Console.WriteLine($"{emp.Id} \t {emp.Name} \t {emp.Salary} \t {emp.Department} \t {emp.DepartmentId}");
            }
            Console.WriteLine();

            //groupby
            var groupByDept = EmployeeRepository.employees.
                                GroupBy(e => e.Department).Select(g => new
                                {
                                    Department = g.Key,
                                    Employees = g.Select(e => e.Name).ToList()
                                });
            foreach (var emp in groupByDept)
            {
                Console.WriteLine($"Department {emp.Department}");
                foreach(var name in emp.Employees)
                {
                    Console.WriteLine($" - {name}");
                }
            }
            Console.WriteLine();

            //inner join
            var resultInnerJoin = EmployeeRepository.employees.Join(EmployeeRepository.departments,
                            emp => emp.DepartmentId,
                            dept => dept.DepartmentId,
                            (emp, dept) => new
                            {
                                Name = emp.Name,
                                Department = dept.DepartmentName
                            });
            Console.WriteLine("Name \t Department");
            foreach (var employee in resultInnerJoin)
            {
                Console.WriteLine($"{employee.Name} \t {employee.Department}");
            }
            Console.WriteLine();

            //group join
            var resultGroupJoin = EmployeeRepository.departments
                                  .GroupJoin(EmployeeRepository.employees,
                                           dept => dept.DepartmentId,
                                           emp => emp.DepartmentId,
                                           (dept, empGroup) => new
                                           {
                                               Department = dept.DepartmentName,
                                               Employees = empGroup
                                           });
            foreach (var dept in resultGroupJoin)
            {
                Console.WriteLine($"{dept.Department}:");
                foreach (var emp in dept.Employees)
                {
                    Console.WriteLine($" - {emp.Name}");
                }
            }
            Console.WriteLine();

            //Distinct Employee Names
            var distinctNames = (from emp in EmployeeRepository.employees
                                 select emp.Name).Distinct();

            Console.WriteLine("\nDistinct Employee Names:");
            foreach (var name in distinctNames)
            {
                Console.WriteLine(name);
            }

            //Pagination
            var secondPage = (from emp in EmployeeRepository.employees
                              select emp).Skip(2).Take(2);
            Console.WriteLine("\nSecond Page (2 employees per page):");
            foreach (var emp in secondPage)
            {
                Console.WriteLine($"{emp.Id} - {emp.Name}");
            }
        }
    }
}
