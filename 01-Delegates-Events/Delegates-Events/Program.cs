using Delegates_Events.Employee;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Delegates_Events {


    internal class Program {

        static public void PrintEmployeeName(clsEmployee employee) {
            Console.WriteLine($"Employee's name is {employee.Name}");
        }

        static public void PrintEmployeeSalary(clsEmployee employee) {
            Console.WriteLine($"Employee's Salary is {employee.Salary}");
        }

        static public void IncreaseEmployeeSalary(clsEmployee employee) {
            employee.Salary *= 1.1m;
        }

        static public decimal MonthlySalary(clsEmployee employee) {
            return employee.Salary;
        }

        static public decimal MonthlySalaryWithBonus(clsEmployee employee) {
            // Add 10% bonus

            return employee.Salary * 1.1m;
        }


        static void Main(string[] args) {

            // This is for challenge 2

            EmployeeServices service = new EmployeeServices();



            service.AddEmployee(new clsEmployee { EmployeeID = 1, Name = "Fareed", Salary = 1360, Department = "IT" });
            service.AddEmployee(new clsEmployee { EmployeeID = 2, Name = "Ali", Salary = 1560, Department = "Marketing" });
            service.AddEmployee(new clsEmployee { EmployeeID = 3, Name = "Reem", Salary = 2460, Department = "Enginnering" });
            service.AddEmployee(new clsEmployee { EmployeeID = 4, Name = "John", Salary = 3000, Department = "IT" });
            service.AddEmployee(new clsEmployee { EmployeeID = 5, Name = "Mia", Salary = 4400, Department = "Marketing" });
            service.AddEmployee(new clsEmployee { EmployeeID = 6, Name = "Daived", Salary = 2600, Department = "HR" });

            // Task 2
            service.PrintAllEmployees();

            List<clsEmployee> res1 = service.FindEmployees(e => e.Department == "IT");
            Console.WriteLine("\nEmployees belong to 'IT' Department");
            EmployeeServices.PrintEmployees(res1);

            List<clsEmployee> res2 = service.FindEmployees(e => e.Salary >= 1500 && e.Salary <= 3000);
            Console.WriteLine("\nEmployees have salaries between 1500 and 3000");
            EmployeeServices.PrintEmployees(res2);

            List<clsEmployee> res3 = service.FindEmployees(e => e.Salary > 2000);
            Console.WriteLine("\nEmployees have salaries greater than 2000");
            EmployeeServices.PrintEmployees(res3);


            // Task 3
            service.ProcessEmployee(PrintEmployeeName);
            service.ProcessEmployee(PrintEmployeeSalary);
            service.ProcessEmployee(IncreaseEmployeeSalary);


            // Task 4
            decimal TotalSalaries = service.CalculateTotal(MonthlySalary);
            decimal TotalSalariesWithBonus = service.CalculateTotal(MonthlySalaryWithBonus);
            decimal TotalAnnualSalaries = TotalSalaries * 12;

            Console.WriteLine("Total Monthly Salaries: " + TotalSalaries);
            Console.WriteLine("Total Annual  Salaries: " + TotalAnnualSalaries);
            Console.WriteLine("Total Monthly Salaries With 10% Bonus: " + TotalSalariesWithBonus);


            // Task 5 (Report)
            List<clsEmployee> ITEmployees = service.FindEmployees(e => e.Department == "IT");
            decimal MonthlySalariesForITEmployees = service.CalculateTotal(MonthlySalary, ITEmployees);

            EmployeeServices.PrintEmployees(ITEmployees);
            Console.WriteLine("Total Monthly Salaries For IT Employees : " + MonthlySalariesForITEmployees);



        }
    }
}
