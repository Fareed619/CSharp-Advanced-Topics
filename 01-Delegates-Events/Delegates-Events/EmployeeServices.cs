using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delegates_Events.Employee {
    public class EmployeeServices {

        private readonly List<clsEmployee> _employees = new List<clsEmployee>();


        // Task 2
        public List<clsEmployee> FindEmployees(Predicate<clsEmployee> Condition) {

            List<clsEmployee> Result = new List<clsEmployee>();

            foreach(clsEmployee emp in _employees) {

                if (Condition(emp)) {

                    Result.Add(emp);
                }

            }

            return Result;
        }

        // Task 3
        public void ProcessEmployee(Action<clsEmployee> Operation) {

            foreach (clsEmployee e in _employees) {
                Operation(e);
            }
        }

        //Task 4
        public decimal CalculateTotal(Func<clsEmployee, decimal> Calculation) {

            decimal Total = 0;

            foreach (clsEmployee e in _employees) {
                Total += Calculation(e);
            }

            return Total;
        }

        public decimal CalculateTotal(Func<clsEmployee, decimal> Calculation, List<clsEmployee> employees) {

            decimal Total = 0;

            foreach (clsEmployee e in employees) {
                Total += Calculation(e);
            }

            return Total;
        }



        public bool AddEmployee(clsEmployee employee) {
            if (employee == null)
                return false;

            if (_employees.Any(e => e.EmployeeID == employee.EmployeeID))
                return false;

            _employees.Add(employee);

            return true;
        }

        public bool DeleteEmployee(int ID) {
            clsEmployee employee = _employees
                .FirstOrDefault(e => e.EmployeeID == ID);

            if (employee == null)
                return false;

            _employees.Remove(employee);
            return true;
        }

        public void PrintAllEmployees() {
            foreach (clsEmployee employee in _employees) {
                Console.WriteLine(
                    $"{employee.EmployeeID} - {employee.Name}");
            }
        }

        static public void PrintEmployees(List<clsEmployee> employees) {

            foreach (clsEmployee employee in employees) {
                Console.WriteLine(
                    $"{employee.EmployeeID} - {employee.Name}");
            }
        }
    }
}
