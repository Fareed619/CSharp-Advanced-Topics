# Challenge 02 — Employee Filtering & Processing System

**Difficulty:** Intermediate  
**Topics:** Predefined Delegates (`Predicate`, `Action`, `Func`)

## 1. Problem Description

Imagine you're developing an employee management application that contains hundreds of employees.

As the application grows, you need to perform different operations on employee records, such as:

- Finding employees based on their salaries.
- Filtering employees by department.
- Calculating bonuses.
- Calculating total salaries.
- Printing employee information in different formats.

A traditional approach would be to create a separate method for every filtering condition and every operation.

However, this creates unnecessary code duplication and makes the application harder to maintain.

The goal of this challenge is to build a reusable employee processing system using predefined delegates. Instead of writing a new method for every operation, you will pass different methods or lambda expressions as parameters to reusable methods.

## 2. Requirements

### Task 1 — Create the Employee Class

Create an `Employee` class containing the following properties:

- `EmployeeID`
- `Name`
- `Salary`
- `Department`

Use `decimal` for salary values.

### Task 2 — Employee Filtering Using Predicate

Create a reusable method with the following signature:

```csharp
List<clsEmployee> FindEmployees(
    Predicate<clsEmployee> condition);
```

The method should iterate through the employee collection and return only employees that satisfy the supplied condition.

Test your method with the following conditions:

1. Find employees whose salary is greater than 2000.
2. Find employees belonging to the IT department.
3. Find employees whose salaries are between 1500 and 3000.

The method should work with any condition without requiring modifications.

### Task 3 — Employee Processing Using Action

Create a reusable method with the following signature:

```csharp
void ProcessEmployees(Action<clsEmployee> operation);
```

The method should execute the supplied operation for every employee in the collection.

Test it with the following operations:

1. Print each employee's name.
2. Print each employee's salary.
3. Increase every employee's salary by 10%.

The same method should support all these operations.

### Task 4 — Employee Calculations Using Func

Create a reusable method with the following signature:

```csharp
decimal CalculateTotal(
    Func<clsEmployee, decimal> calculation);
```

The method should iterate through all employees, execute the supplied calculation for each employee, and return the sum of the results.

Test it with the following calculations:

1. Calculate the total monthly salaries.
2. Calculate the total monthly salaries after adding a 10% bonus.
3. Calculate the total annual salaries (monthly salary multiplied by 12).

### Task 5 — Combine the Concepts

Create an employee report for the IT department.

The report should:

1. Find all employees belonging to the IT department.
2. Calculate their total monthly salaries.
3. Print the information of all matching employees.
4. Display the total salary of the IT department.

Reuse your previously implemented methods instead of repeating the filtering, processing, and calculation logic.

## 3. Sample Data

Use the following employee records to test your implementation:

| EmployeeID | Name | Salary | Department |
|---:|---|---:|---|
| 1 | John | 2500 | IT |
| 2 | Sarah | 1800 | HR |
| 3 | Ali | 3200 | IT |
| 4 | Rema | 2200 | Finance |
| 5 | Mark | 1500 | IT |
| 6 | David | 2800 | HR |

## 4. Rules & Constraints

1. Use `Predicate<T>` for filtering conditions.
2. Use `Action<T>` for operations that perform actions without returning a value.
3. Use `Func<T, TResult>` for calculations that return values.
4. Do not create separate filtering methods for every condition.
5. Do not use LINQ for filtering, processing, or calculating. Implement the loops manually.
6. Keep the employee collection private and expose only the necessary operations.
7. Methods must be reusable with different delegate implementations.
8. Do not use custom delegates or C# events in this challenge.

## 5. Expected Learning Outcomes

After completing this challenge, you should understand:

- The purpose and structure of `Predicate<T>`, `Action<T>`, and `Func<T, TResult>`.
- How predefined delegates can replace custom delegate definitions.
- How to pass methods and lambda expressions as parameters.
- How to create reusable methods that accept different behaviors.
- How delegates help achieve flexibility and reduce code duplication.
- How to combine multiple delegate types to solve a practical problem.

## 6. Bonus Challenges (Optional)

### Bonus 1 — Find the Highest-Paid Employee

Create a reusable method that accepts a `Func<clsEmployee, decimal>` and finds the employee with the highest calculated value.

### Bonus 2 — Multiple Processing Operations

Use multicast `Action<clsEmployee>` delegates to execute multiple operations on every employee.

For example:

- Print employee information.
- Calculate and display a bonus.
- Display the employee's department.

### Bonus 3 — Custom Conditions

Allow the user to enter a minimum salary and use it to dynamically filter employees without creating a new method for every salary threshold.

**Important:** Focus on understanding how predefined delegates allow you to pass behavior into reusable methods rather than hardcoding that behavior inside them.




# ------------------- Go and Solve the chanllenge before checking the solution ----------------------


# Solution  C# Delegates – Practical Challenge 02

## 1. clsEmployee Class

Represents an employee with basic information.

```csharp
public class clsEmployee
{
    public int EmployeeID { get; set; }
    public string Name { get; set; }
    public decimal Salary { get; set; }
    public string Department { get; set; }
}
```

## 2. EmployeeServices Class

Responsible for managing employees and providing reusable operations using predefined delegates.

```csharp
public class EmployeeServices
{
    private readonly List<clsEmployee> _employees =
        new List<clsEmployee>();

    // Task 1 - Add Employee
    public bool AddEmployee(clsEmployee employee)
    {
        if (employee == null)
            return false;

        if (_employees.Any(e =>
            e.EmployeeID == employee.EmployeeID))
            return false;

        _employees.Add(employee);
        return true;
    }

    // Task 1 - Delete Employee
    public bool DeleteEmployee(int ID)
    {
        clsEmployee employee = _employees
            .FirstOrDefault(e => e.EmployeeID == ID);

        if (employee == null)
            return false;

        _employees.Remove(employee);
        return true;
    }

    // Task 1 - Print All Employees
    public void PrintAllEmployees()
    {
        foreach (clsEmployee employee in _employees)
        {
            Console.WriteLine(
                $"{employee.EmployeeID} - {employee.Name}");
        }
    }

    // Task 1 - Print Selected Employees
    public static void PrintEmployees(
        List<clsEmployee> employees)
    {
        foreach (clsEmployee employee in employees)
        {
            Console.WriteLine(
                $"{employee.EmployeeID} - {employee.Name}");
        }
    }

    // Task 2 - Find Employees Using Predicate
    public List<clsEmployee> FindEmployees(
        Predicate<clsEmployee> Condition)
    {
        List<clsEmployee> Result =
            new List<clsEmployee>();

        foreach (clsEmployee emp in _employees)
        {
            if (Condition(emp))
                Result.Add(emp);
        }

        return Result;
    }

    // Task 3 - Process Employees Using Action
    public void ProcessEmployee(
        Action<clsEmployee> Operation)
    {
        foreach (clsEmployee e in _employees)
        {
            Operation(e);
        }
    }

    // Task 4 - Calculate Total Using Func
    public decimal CalculateTotal(
        Func<clsEmployee, decimal> Calculation)
    {
        return CalculateTotal(Calculation, _employees);
    }

    // Task 4 - Calculate Total for a Specific Collection
    public decimal CalculateTotal(
        Func<clsEmployee, decimal> Calculation,
        List<clsEmployee> employees)
    {
        decimal Total = 0;

        foreach (clsEmployee e in employees)
        {
            Total += Calculation(e);
        }

        return Total;
    }
}
```

---

## 3. Program.cs – Testing the Implementation

### Helper Methods

These methods will be passed to the service through delegates.

```csharp
static public void PrintEmployeeName(clsEmployee employee)
{
    Console.WriteLine(
        $"Employee's name is {employee.Name}");
}

static public void PrintEmployeeSalary(clsEmployee employee)
{
    Console.WriteLine(
        $"Employee's Salary is {employee.Salary}");
}

static public void IncreaseEmployeeSalary(clsEmployee employee)
{
    employee.Salary *= 1.1m;
}

static public decimal MonthlySalary(clsEmployee employee)
{
    return employee.Salary;
}

static public decimal MonthlySalaryWithBonus(clsEmployee employee)
{
    // Calculate salary with a 10% bonus without modifying it.
    return employee.Salary * 1.1m;
}
```

### Task 1 – Employee Management

Create an EmployeeServices object and add employees to the collection.

```csharp
EmployeeServices service = new EmployeeServices();

service.AddEmployee(new clsEmployee {
    EmployeeID = 1, Name = "Fareed",
    Salary = 1360, Department = "IT"
});

service.AddEmployee(new clsEmployee {
    EmployeeID = 2, Name = "Ali",
    Salary = 1560, Department = "Marketing"
});

service.AddEmployee(new clsEmployee {
    EmployeeID = 3, Name = "Reem",
    Salary = 2460, Department = "Engineering"
});

service.AddEmployee(new clsEmployee {
    EmployeeID = 4, Name = "John",
    Salary = 3000, Department = "IT"
});

service.AddEmployee(new clsEmployee {
    EmployeeID = 5, Name = "Mia",
    Salary = 4400, Department = "Marketing"
});

service.AddEmployee(new clsEmployee {
    EmployeeID = 6, Name = "David",
    Salary = 2600, Department = "HR"
});

// Display all employees.
service.PrintAllEmployees();
```

### Task 2 – Filtering Employees Using Predicate

Find employees based on different conditions.

```csharp
// Find employees belonging to IT.
List<clsEmployee> res1 =
    service.FindEmployees(e => e.Department == "IT");

Console.WriteLine("\nEmployees belonging to IT Department");
EmployeeServices.PrintEmployees(res1);


// Find employees with salaries between 1500 and 3000.
List<clsEmployee> res2 =
    service.FindEmployees(
        e => e.Salary >= 1500 && e.Salary <= 3000);

Console.WriteLine("\nEmployees with salaries between 1500 and 3000");
EmployeeServices.PrintEmployees(res2);


// Find employees with salaries greater than 2000.
List<clsEmployee> res3 =
    service.FindEmployees(e => e.Salary > 2000);

Console.WriteLine("\nEmployees with salaries greater than 2000");
EmployeeServices.PrintEmployees(res3);
```

### Task 3 – Processing Employees Using Action

Pass different methods to the same service method.

```csharp
// Print employee names.
service.ProcessEmployee(PrintEmployeeName);

// Print employee salaries.
service.ProcessEmployee(PrintEmployeeSalary);

// Increase all employee salaries by 10%.
service.ProcessEmployee(IncreaseEmployeeSalary);
```

### Task 4 – Calculating Values Using Func

Calculate different salary values using the same service method.

```csharp
// Calculate total monthly salaries.
decimal TotalSalaries =
    service.CalculateTotal(MonthlySalary);

// Calculate total monthly salaries with a 10% bonus.
decimal TotalSalariesWithBonus =
    service.CalculateTotal(MonthlySalaryWithBonus);

// Calculate total annual salaries.
decimal TotalAnnualSalaries = TotalSalaries * 12;

Console.WriteLine(
    "Total Monthly Salaries: " + TotalSalaries);

Console.WriteLine(
    "Total Annual Salaries: " + TotalAnnualSalaries);

Console.WriteLine(
    "Total Monthly Salaries With 10% Bonus: "
    + TotalSalariesWithBonus);
```

### Task 5 – Generating a Report for Filtered Employees

Combine `Predicate<T>` and `Func<T, TResult>` to generate a report for employees belonging to a specific department.

```csharp
// Find IT employees.
List<clsEmployee> ITEmployees =
    service.FindEmployees(e => e.Department == "IT");

// Calculate total monthly salaries for IT employees.
decimal MonthlySalariesForITEmployees =
    service.CalculateTotal(MonthlySalary, ITEmployees);

// Display the report.
EmployeeServices.PrintEmployees(ITEmployees);

Console.WriteLine(
    "Total Monthly Salaries For IT Employees: "
    + MonthlySalariesForITEmployees);
```

---

## Final Result

This implementation demonstrates how three predefined delegates can be used to create reusable methods:

- `Predicate<clsEmployee>` – Employee filtering.
- `Action<clsEmployee>` – Employee processing.
- `Func<clsEmployee, decimal>` – Salary calculations.

It also demonstrates method overloading to support calculations on both the complete employee collection and filtered employee collections.