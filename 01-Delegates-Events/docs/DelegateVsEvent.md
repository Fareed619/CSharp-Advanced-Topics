# C# Delegates vs Events

A practical guide to understanding the relationship and differences between Delegates and Events in C#.

## 📌 Table of Contents

1. [Introduction](#1-introduction)
2. [Understanding the Relationship](#2-understanding-the-relationship)
3. [Delegates: Direct Method References](#3-delegates-direct-method-references)
4. [Events: Controlled Notifications](#4-events-controlled-notifications)
5. [The Main Differences](#5-the-main-differences)
6. [Action and EventHandler](#6-action-and-eventhandler)
7. [Real-World Example: Warehouse Inventory](#7-real-world-example-warehouse-inventory)
8. [Memory Representation](#8-memory-representation)
9. [Testing Your Understanding](#9-testing-your-understanding)
10. [Final Summary](#10-final-summary)

---

# 1. Introduction

At first, Delegates and Events might seem like the same thing because both can be used to reference multiple methods and execute them.

For example:

```csharp
public delegate void NotifyDelegate(string message);

public event NotifyDelegate Notify;
```

Here, we have a delegate and an event.

But what is the actual difference?

The most important thing to understand is:

- **Delegate:** Defines a type that represents references to methods with a particular signature.
- **Event:** Provides a controlled mechanism for subscribing to and receiving notifications when something happens.

An event is built on top of a delegate.

It does not replace the delegate. Instead, it uses a delegate type to determine which methods can subscribe to it.

# 2. Understanding the Relationship

Think of the relationship like this:

```text
             DELEGATE
                |
                | Defines the method signature
                |
                v
              EVENT
                |
                | Uses the delegate type
                |
                v
       Controls subscriptions
       and notification access
```

An event needs a delegate type because it needs to know:

- What return type the subscribed methods should have.
- What parameters those methods should accept.

For example:

```csharp
public delegate void NotifyDelegate(string message);

public class Publisher
{
    public event NotifyDelegate Notify;
}
```

The delegate defines the contract.

The event uses that contract to manage subscriptions.

# 3. Delegates: Direct Method References

Let's start with a simple example.

```csharp
public delegate void NotifyDelegate(string message);

public class Publisher
{
    public NotifyDelegate Notify;
}
```

We can subscribe multiple methods:

```csharp
Publisher publisher = new Publisher();

publisher.Notify += SendEmail;
publisher.Notify += SendSMS;
```

And invoke them:

```csharp
publisher.Notify?.Invoke("Hello Subscribers!");
```

Both methods will execute.

## What makes this possible?

The important point is that `Notify` is a public delegate field.

External objects have access to the delegate itself.

Therefore, they can:

```csharp
// Subscribe
publisher.Notify += SendEmail;

// Unsubscribe
publisher.Notify -= SendEmail;

// Replace the entire invocation list
publisher.Notify = SendSMS;

// Remove all subscribers
publisher.Notify = null;

// Invoke directly
publisher.Notify?.Invoke("Hello");
```

This gives external objects considerable control over the delegate.

### Delegate visualization

```text
             Publisher
                 |
                 |
          Notify Delegate
                 |
          Invocation List
                 |
          +------+------+
          |             |
          v             v
       SendEmail      SendSMS
          |             |
          v             v
       Execute        Execute
```

A delegate can hold references to multiple methods through its invocation list.

# 4. Events: Controlled Notifications

Now let's change only one thing.

Instead of declaring a public delegate field, we declare an event.

```csharp
public delegate void NotifyDelegate(string message);

public class Publisher
{
    public event NotifyDelegate Notify;
}
```

Notice the difference:

```csharp
public NotifyDelegate Notify;
```

versus:

```csharp
public event NotifyDelegate Notify;
```

We added the `event` keyword.

Now external objects can subscribe and unsubscribe:

```csharp
Publisher publisher = new Publisher();

publisher.Notify += SendEmail;
publisher.Notify += SendSMS;

publisher.Notify -= SendEmail;
```

But they cannot directly perform the following operations:

```csharp
// ERROR: Cannot replace the event externally
publisher.Notify = SendEmail;

// ERROR: Cannot clear the event externally
publisher.Notify = null;

// ERROR: Cannot invoke the event externally
publisher.Notify?.Invoke("Hello");
```

Why?

Because an event restricts external access to its underlying delegate.

External objects can only use the event's subscription interface.

**Only the class that declares the event can raise it.**

For example:

```csharp
public class Publisher
{
    public event NotifyDelegate Notify;

    public void SendNotification(string message)
    {
        Notify?.Invoke(message);
    }
}
```

Now the publisher controls when notifications happen.

### Event visualization

```text
             Publisher
                 |
                 |
            Notify Event
                 |
          Subscription Access
                 |
          +------+------+
          |             |
          v             v
       SendEmail      SendSMS
          |             |
          +------+------+
                 |
                 v
          Publisher raises
              the event
                 |
                 v
          All subscribers
              execute
```

The publisher is responsible for raising the event, while subscribers decide whether they want to receive notifications.

# 5. The Main Differences

Let's compare both approaches side by side.

| Operation | Delegate Field | Event |
|---|---|---|
| Subscribe (`+=`) | Yes | Yes |
| Unsubscribe (`-=`) | Yes | Yes |
| Replace (`=`) | Yes, if accessible | No, externally |
| Clear (`= null`) | Yes, if accessible | No, externally |
| Invoke directly | Yes, if accessible | No, externally |
| Multicast | Yes | Yes |

## Why does this matter?

Imagine you are developing a large application.

You create a class responsible for monitoring inventory.

Other classes need to receive notifications when stock becomes low.

Would you want those classes to be able to:

- Delete every other subscriber?
- Replace the notification mechanism?
- Raise notifications themselves?

Probably not.

You want the publisher to control its own notification mechanism.

This is one of the main reasons we use events instead of exposing public delegate fields.

# 6. Action and EventHandler

This is another important point that can cause confusion.

`Action`, `Func`, and `EventHandler` are predefined delegate types.

They are NOT events.

They can be used to declare either a delegate field or an event.

For example:

### Using Action

```csharp
// Delegate field
public Action<int> SelectedLicense;

// Event
public event Action<int> SelectedLicense;
```

### Using EventHandler

```csharp
// Delegate field
public EventHandler LicenseSelected;

// Event
public event EventHandler LicenseSelected;
```

### Using a custom delegate

```csharp
public delegate void MyDelegate(int ID);

// Delegate field
public MyDelegate SelectedLicense;

// Event
public event MyDelegate SelectedLicense;
```

The important distinction:

```text
Action<int>       = Delegate type
EventHandler      = Delegate type
MyDelegate        = Custom delegate type

event             = C# keyword
```

The delegate type determines the method signature.

The `event` keyword controls how other objects interact with it.

# 7. Real-World Example: Warehouse Inventory

Let's imagine a warehouse inventory management system.

A warehouse contains thousands of products.

Every time the stock quantity changes, the warehouse checks whether a product has reached a critical stock level.

For example:

- Product: Laptop
- Current quantity: 5
- Minimum required quantity: 10

The warehouse must notify other parts of the application.

Possible subscribers:

1. Email Service: Sends an email to the warehouse manager.
2. SMS Service: Sends an SMS notification.
3. Logging Service: Records the stock warning.

The warehouse should not be responsible for implementing all these services.

It should simply announce that something happened.

## Publisher

```csharp
public delegate void StockNotification(string productName);

public class Warehouse
{
    public event StockNotification LowStock;

    public void CheckStock(string productName, int quantity)
    {
        if (quantity < 10)
        {
            LowStock?.Invoke(productName);
        }
    }
}
```

## Subscribers

```csharp
public class NotificationServices
{
    public void SendEmail(string productName)
    {
        Console.WriteLine(
            $"Email sent: {productName} stock is low.");
    }

    public void SendSMS(string productName)
    {
        Console.WriteLine(
            $"SMS sent: {productName} stock is low.");
    }

    public void WriteLog(string productName)
    {
        Console.WriteLine(
            $"Log recorded: {productName} stock is low.");
    }
}
```

## Main Program

```csharp
Warehouse warehouse = new Warehouse();

NotificationServices services = new NotificationServices();

// Subscribe
warehouse.LowStock += services.SendEmail;
warehouse.LowStock += services.SendSMS;
warehouse.LowStock += services.WriteLog;

// Check inventory
warehouse.CheckStock("Laptop", 5);
```

## Expected Output

```text
Email sent: Laptop stock is low.
SMS sent: Laptop stock is low.
Log recorded: Laptop stock is low.
```

## Understanding the Publisher-Subscriber Pattern

```text
                 WAREHOUSE
                 Publisher
                     |
                     |
              LowStock Event
                     |
             Raises Notification
                     |
          +----------+----------+
          |          |          |
          v          v          v
       Email       SMS        Logging
       Service     Service     Service
       Subscriber  Subscriber  Subscriber
```

### Why is this design useful?

The warehouse does not need to know:

- How emails are sent.
- How SMS messages are delivered.
- How logs are stored.

It only needs to announce that a product has reached a critical stock level.

We can add a new subscriber in the future without changing the warehouse's notification logic.

This is one of the benefits of loose coupling.

# 8. Memory Representation

Let's visualize the relationship between the event, its delegate, and its subscribers.

Consider:

```csharp
public event StockNotification LowStock;

warehouse.LowStock += services.SendEmail;
warehouse.LowStock += services.SendSMS;
```

A simplified conceptual representation:

```text
              HEAP MEMORY
       +-------------------------+
       |       Warehouse         |
       |                         |
       |  LowStock (Event)       |
       |          |              |
       +----------|--------------+
                  |
                  v
          Delegate Invocation List
          +----------------------+
          | Target: services     |
          | Method: SendEmail    |
          +----------------------+
          | Target: services     |
          | Method: SendSMS      |
          +----------------------+
```

Important notes:

- A field-like event has a compiler-generated backing delegate field.
- The backing delegate maintains the invocation list.
- Each invocation-list entry represents a method and its target (for instance methods).
- Static methods do not require an instance target.
- The event controls external access to this backing delegate.

This is a conceptual representation, not an exact diagram of the CLR's internal memory layout.

# 9. Testing Your Understanding

Consider the following class:

```csharp
public class Publisher
{
    public Action<int> MyDelegate;

    public event Action<int> MyEvent;

    public void Raise()
    {
        MyDelegate?.Invoke(10);
        MyEvent?.Invoke(10);
    }
}
```

Imagine another class receives a reference to this Publisher object.

Which operations can it perform?

| Operation | MyDelegate | MyEvent |
|---|---|---|
| Subscribe | Yes | Yes |
| Unsubscribe | Yes | Yes |
| Replace | Yes | No |
| Clear | Yes | No |
| Invoke | Yes | No |

### Test yourself

1. Can an external class subscribe to `MyDelegate`?
2. Can an external class replace `MyDelegate` with another method?
3. Can an external class invoke `MyEvent` directly?
4. Can an external class unsubscribe from `MyEvent`?

Answers:

1. Yes.
2. Yes.
3. No.
4. Yes.

# 10. Final Summary

The most important concepts to remember:

**Delegate**
- Defines a method signature.
- Can reference one or multiple methods.
- Can be invoked directly if accessible.
- Can be exposed as a public field, giving external objects control over it.

**Event**
- Uses a delegate type.
- Provides a controlled subscription mechanism.
- Allows external objects to subscribe and unsubscribe.
- Prevents external objects from directly invoking or replacing the event.
- Allows the declaring class to control when notifications are raised.

### The relationship in one sentence

A delegate defines which methods can be called, while an event provides a controlled way for other objects to subscribe to notifications.

---

## Technologies

- C#
- .NET
- Delegates
- Events
- Publisher-Subscriber Design Pattern
- Object-Oriented Programming

## Purpose of This Repository

This repository serves as a practical reference for understanding the relationship between delegates and events in C#.

The examples focus on how both mechanisms work, why events are built on top of delegates, and why events are useful for designing loosely coupled applications.

**Learning is not just about knowing how to use something, but understanding why it exists and when to use it.**