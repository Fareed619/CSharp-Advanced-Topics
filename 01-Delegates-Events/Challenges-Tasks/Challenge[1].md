# Challenge 01 — Employee Notification System

**Difficulty:** Beginner  
**Topic:** Custom Delegates & Multicast Delegates

## 1. Problem Description

Imagine you are developing an employee management application. Whenever an important action happens in the system, such as adding, updating, or deleting an employee, different parts of the application may need to be notified.

For example, when a new employee is added:

- The Email Service should send an email notification.
- The SMS Service should send an SMS notification.
- The Logger Service should record the operation.

The challenge is to build a simple notification system where multiple independent services can receive the same notification without the main application needing to know how each service works.

## 2. Requirements

### Task 1 — Create the Employee Class

Create an `Employee` class containing the following properties:

- `EmployeeID`
- `Name`
- `Salary`

### Task 2 — Define a Custom Delegate

Define a custom delegate that accepts:

- An `Employee` object.
- A notification message (`string`).

The delegate should have a `void` return type.

### Task 3 — Implement Notification Services

Create three separate notification methods:

| Method | Responsibility |
|---|---|
| `SendEmailNotification()` | Simulates sending an email. |
| `SendSMSNotification()` | Simulates sending an SMS. |
| `LogNotification()` | Records the notification in the application log. |

All three methods must match the custom delegate's signature.

### Task 4 — Implement a Multicast Delegate

Create a single delegate instance and subscribe all three notification methods to it.

When the delegate is invoked, all subscribed methods should execute.

### Task 5 — Test the Implementation

Create an employee and invoke the multicast delegate with a message indicating that the employee has been added.

## 3. Expected Output

```text
========== Notification System ==========

[EMAIL] Employee John has been added.
[SMS] Employee John has been added.
[LOG] Employee John has been added.

=========================================
```

*The output is illustrative. Your implementation may use a different employee name or notification message.*

## 4. Rules & Constraints

1. Use a custom delegate. Do not use predefined delegates such as `Action`, `Func`, or `EventHandler`.
2. Use one multicast delegate instance to subscribe all three methods.
3. Do not use C# events in this challenge.
4. Keep notification methods outside the `Employee` class.
5. Organize your implementation into separate classes where appropriate.
6. Do not implement actual email or SMS functionality; console output is sufficient.

## 5. Learning Objectives

After completing this challenge, you should be able to:

- Define and instantiate a custom delegate.
- Understand how methods are assigned to delegate instances.
- Subscribe multiple methods to one delegate instance.
- Understand multicast delegate invocation.
- Understand how delegates can connect independent classes.
- Apply separation of responsibilities in a simple real-world scenario.




# ------------------- Go and Solve the chanllenge before checking the solution ----------------------



# 5. Solution — Employee Notification System

## 5.1 Implementation

The solution uses a custom delegate to allow different notification services to subscribe to employee operations.

The `EmployeeServices` class is responsible for managing employees and notifying subscribers whenever an employee is successfully added.

### 1. Employee Class

Represents an employee in the system.

```csharp
public class clsEmployee
{
    public int EmployeeID { get; set; }
    public string Name { get; set; }
    public decimal Salary { get; set; }
}
```

### 2. EmployeeServices Class

This class manages the employee collection and exposes a notification event.

A custom delegate defines the notification method signature. Multiple methods can subscribe to the event using the same delegate type.

```csharp
public class EmployeeServices
{
    private readonly List<clsEmployee> _employees =
        new List<clsEmployee>();

    public delegate void NotificationDelegate(
        clsEmployee employee, string message);

    public event NotificationDelegate Notification;

    public bool AddEmployee(clsEmployee employee)
    {
        if (employee == null)
            return false;

        if (_employees.Any(e =>
            e.EmployeeID == employee.EmployeeID))
            return false;

        _employees.Add(employee);

        Notification?.Invoke(
            employee, "has been added.");

        return true;
    }

    public bool DeleteEmployee(int ID)
    {
        clsEmployee employee = _employees
            .FirstOrDefault(e => e.EmployeeID == ID);

        if (employee == null)
            return false;

        _employees.Remove(employee);
        return true;
    }

    public void PrintAllEmployees()
    {
        if (_employees.Count == 0)
        {
            Console.WriteLine("No Employees");
            return;
        }

        Console.WriteLine("****** Employees *******");

        foreach (clsEmployee employee in _employees)
        {
            Console.WriteLine(
                $"Employee ID     : {employee.EmployeeID}");

            Console.WriteLine(
                $"Employee Name   : {employee.Name}");

            Console.WriteLine(
                $"Employee Salary : {employee.Salary}");

            Console.WriteLine();
        }
    }
}
```

### 3. Notification Methods

These methods represent independent notification services.

Each method has the same signature as the custom delegate, allowing it to subscribe to the notification event.

```csharp
public static void SendSMSNotification(
    clsEmployee employee, string message)
{
    Console.WriteLine(
        $"[SMS] {employee.Name} {message}");
}

public static void SendEmailNotification(
    clsEmployee employee, string message)
{
    Console.WriteLine(
        $"[Email] {employee.Name} {message}");
}

public static void LogNotification(
    clsEmployee employee, string message)
{
    Console.WriteLine(
        $"[Logger] {employee.Name} {message}");
}
```

### 4. Main Method

Subscribe all notification methods to the same event instance.

Whenever `AddEmployee()` is called successfully, all subscribed methods are invoked.

```csharp
static void Main(string[] args)
{
    EmployeeServices service = new EmployeeServices();

    service.Notification += SendSMSNotification;
    service.Notification += SendEmailNotification;
    service.Notification += LogNotification;

    service.AddEmployee(new clsEmployee
    {
        EmployeeID = 1,
        Name = "Fareed",
        Salary = 1360
    });

    service.AddEmployee(new clsEmployee
    {
        EmployeeID = 2,
        Name = "Ali",
        Salary = 1560
    });

    service.PrintAllEmployees();
}
```

## 5.2 Expected Output

```text
[SMS] Fareed has been added.
[Email] Fareed has been added.
[Logger] Fareed has been added.

[SMS] Ali has been added.
[Email] Ali has been added.
[Logger] Ali has been added.

****** Employees *******

Employee ID     : 1
Employee Name   : Fareed
Employee Salary : 1360

Employee ID     : 2
Employee Name   : Ali
Employee Salary : 1560
```

## 5.3 Key Concepts Learned

### Custom Delegates

A custom delegate defines a method signature that other methods must follow to be assigned to its instances.

### Multicast Delegates

A single delegate instance can reference multiple methods through its invocation list.

When invoked, all subscribed methods execute in their subscription order.

### Delegates as a Communication Mechanism

`EmployeeServices` doesn't need to know anything about email, SMS, or logging implementations.

It simply invokes the notification delegate/event, leaving the actual notification work to subscribers.

### Separation of Responsibilities

Employee management and notification functionality are separated into independent responsibilities.

This makes the application easier to extend without modifying the employee management logic.

### Events vs Public Delegate Fields

Using an event instead of a public delegate field protects the notification mechanism.

External classes can subscribe and unsubscribe using `+=` and `-=`, but cannot directly replace the invocation list or invoke the event.

## 5.4 Improvements Over the Initial Implementation

The original implementation used a public static employee collection and a public delegate field.

The improved implementation introduces the following changes:

| Original implementation | Improved implementation |
|---|---|
| Public static employee list | Private instance collection |
| Public delegate field | Public event |
| Multiple parameters for adding employees | Accepts an Employee object |
| `float` salary | `decimal` salary |
| Direct collection modification | Uses `FirstOrDefault()` before removal |
| No duplicate ID validation | Checks for duplicate employee IDs |

These improvements provide better encapsulation, safer event subscriptions, and clearer responsibilities.