# C# Static vs Instance Delegates and Events

Understanding the difference between class-level and object-level delegates and events in C#.

## Table of Contents

1. Introduction
2. Understanding Instance Events
3. Understanding Static Events
4. Real-World Example: Product Inventory
5. Comparing Both Approaches
6. Memory Representation
7. Static Delegates vs Instance Delegates
8. Static Events vs Instance Events
9. Memory Management and Unsubscription
10. Final Summary

---

# 1. Introduction

When working with delegates and events in C#, we need to understand another important distinction:

**Should a delegate or event belong to an individual object, or should it be shared by the entire class?**

C# provides two possibilities:

- **Instance Delegate / Event:** Belongs to an individual object.
- **Static Delegate / Event:** Belongs to the class itself and is shared among its instances.

This distinction affects how we subscribe, invoke, and manage notifications.

# 2. Understanding Instance Events

An instance event belongs to a specific object.

Every time we create a new object, it gets its own independent event and invocation list.

## Example

```csharp
public class Product
{
    public event Action<Product> ProductAdded;

    public void AddNewProduct()
    {
        // Add product logic...

        ProductAdded?.Invoke(this);
    }
}
```

Now create multiple products:

```csharp
Product product1 = new Product();
Product product2 = new Product();
Product product3 = new Product();
```

Subscribe to only the first product:

```csharp
product1.ProductAdded += NotifyCustomers;
product1.ProductAdded += NotifyEmployees;
```

What happens?

Only `product1` has subscribers.

Calling:

```csharp
product1.AddNewProduct();
product2.AddNewProduct();
product3.AddNewProduct();
```

Only the first product raises notifications to the subscribed methods.

## Instance Event Visualization

```text
             Product Class
                  |
       +----------+----------+
       |          |          |
       v          v          v
    Product1   Product2   Product3
       |          |          |
       v          v          v
     Event      Event      Event
       |          |          |
       v          v          v
   Subscribers   Empty      Empty
       |
   +---+---+
   |       |
   v       v
 Email    SMS
```

Each object owns its own event subscription mechanism.

## When should we use instance events?

When the event represents something that happens to a particular object.

Examples:

- A specific product's price changes.
- A specific product's quantity is updated.
- A specific employee's information changes.
- A specific order changes its status.

# 3. Understanding Static Events

A static event belongs to the class rather than individual objects.

All instances of the class share the same static event and its invocation list.

Let's modify our previous example.

```csharp
public class Product
{
    public static event Action<Product> ProductAdded;

    public void AddNewProduct()
    {
        // Add product logic...

        ProductAdded?.Invoke(this);
    }
}
```

Notice the `static` keyword.

Now subscribe through the class name:

```csharp
Product.ProductAdded += NotifyCustomers;
Product.ProductAdded += NotifyEmployees;
```

We don't need to subscribe to each individual product.

Now:

```csharp
product1.AddNewProduct();
product2.AddNewProduct();
product3.AddNewProduct();
```

All three objects raise the same static event.

The same subscribers receive notifications regardless of which product instance raises the event.

## Static Event Visualization

```text
              Product Class
                   |
                   |
           Static ProductAdded
                   |
            Shared Event List
                   |
              +----+----+
              |         |
              v         v
           Notify     Notify
          Customers  Employees
                   ^
                   |
          +--------+--------+
          |        |        |
          v        v        v
       Product1 Product2 Product3
          |        |        |
          +--------+--------+
                   |
             Raise Same Event
```

**Important:** Static event does not mean static sender.

When `product2` raises the event:

```csharp
ProductAdded?.Invoke(this);
```

The `sender` or `Product` argument can still identify `product2`.

The event is shared, but the object raising it is still an individual instance.

# 4. Real-World Example: Product Inventory

Imagine we are building a warehouse inventory application.

The system manages hundreds of products.

Whenever a new product is added, the application needs to:

- Notify customers.
- Notify employees.
- Record the operation in the log.

We want all product additions to trigger the same notification mechanism.

## Product Class

```csharp
public class Product
{
    public int ProductID { get; set; }
    public string ProductName { get; set; }

    public static event Action<object, Product> ProductAdded;

    public Product(int id, string name)
    {
        ProductID = id;
        ProductName = name;
    }

    public void AddNewProduct()
    {
        // Database insertion would happen here.

        Console.WriteLine($"{ProductName} added successfully.");

        ProductAdded?.Invoke(this, this);
    }
}
```

## Subscriber Methods

```csharp
public class Program
{
    static public void NotifyCustomersProductAdded(
        object sender, Product product)
    {
        Console.WriteLine(
            $"Customers informed: {product.ProductName}");
    }

    static public void NotifyEmployeesProductAdded(
        object sender, Product product)
    {
        Console.WriteLine(
            $"Employees informed: {product.ProductName}");
    }
}
```

## Main Method

```csharp
static void Main(string[] args)
{
    Product product1 = new Product(1, "BMW");
    Product product2 = new Product(2, "Audi");
    Product product3 = new Product(3, "Toyota");
    Product product4 = new Product(4, "Jaguar");

    // Subscribe once to the class-level event.
    Product.ProductAdded += NotifyCustomersProductAdded;
    Product.ProductAdded += NotifyEmployeesProductAdded;

    // All objects raise the same event.
    product1.AddNewProduct();
    product2.AddNewProduct();
    product3.AddNewProduct();
    product4.AddNewProduct();
}
```

## Expected Output

```text
BMW added successfully.
Customers informed: BMW
Employees informed: BMW

Audi added successfully.
Customers informed: Audi
Employees informed: Audi

Toyota added successfully.
Customers informed: Toyota
Employees informed: Toyota

Jaguar added successfully.
Customers informed: Jaguar
Employees informed: Jaguar
```

Notice that we subscribed only once!

Every product instance shares the same static event.

# 5. Comparing Both Approaches

| Feature | Instance Event | Static Event |
|---|---|---|
| Belongs to | Object | Class |
| Number of event instances | One per object | One per class |
| Subscription | Through object | Through class |
| Invocation list | Independent per object | Shared |
| Subscribers | Can differ per object | Shared across instances |
| Typical use | Object-specific notifications | Class-wide notifications |

## The Main Difference

```text
INSTANCE EVENT

Product1 --> Event1 --> Subscribers1
Product2 --> Event2 --> Subscribers2
Product3 --> Event3 --> Subscribers3


STATIC EVENT

Product1 ----+
Product2 ----+----> Shared Event --> Subscribers
Product3 ----+
```

# 6. Memory Representation

This is one of the most important parts of understanding the difference.

Let's visualize what happens in memory.

## A. Instance Event Memory

Consider:

```csharp
Product product1 = new Product(1, "BMW");
Product product2 = new Product(2, "Audi");

product1.ProductAdded += NotifyCustomers;
product2.ProductAdded += NotifyEmployees;
```

Conceptually:

```text
              STACK / REFERENCES
              +----------------+
              | product1       |
              | product2       |
              +-------+--------+
                      |
             +--------+--------+
             |                 |
             v                 v

                  HEAP
        +----------------+  +----------------+
        | Product1       |  | Product2       |
        | BMW            |  | Audi           |
        |                |  |                |
        | Event          |  | Event          |
        |      |         |  |      |         |
        +------|---------+  +------|---------+
               |                   |
               v                   v
        Invocation List      Invocation List
               |                   |
               v                   v
        NotifyCustomers     NotifyEmployees
```

Each product instance has its own backing delegate field for its instance event.

Therefore, each object has an independent invocation list.

## B. Static Event Memory

Consider:

```csharp
Product.ProductAdded += NotifyCustomers;
Product.ProductAdded += NotifyEmployees;
```

Conceptually:

```text
              STACK / REFERENCES
              +----------------+
              | product1       |
              | product2       |
              | product3       |
              +-------+--------+
                      |
             +--------+--------+
             |        |        |
             v        v        v

                    HEAP
          +-----------+  +-----------+  +-----------+
          | Product1  |  | Product2  |  | Product3  |
          | BMW       |  | Audi      |  | Toyota    |
          +-----------+  +-----------+  +-----------+


                  TYPE / STATIC STORAGE
             +---------------------------+
             | Product Class             |
             |                           |
             | Static ProductAdded Event |
             |             |             |
             +-------------|-------------+
                           |
                           v
                   Shared Delegate
                           |
                    Invocation List
                           |
                    +------+------+
                    |             |
                    v             v
              NotifyCustomers  NotifyEmployees
```

Important points:

1. The static event has one shared backing delegate field for the class.
2. The event's invocation list is shared by all instances.
3. Creating more Product objects does not create additional copies of the static event.
4. Every instance can raise the shared event.

These diagrams are conceptual representations of C# object and static-member relationships, not exact CLR memory layouts.

# 7. Static Delegates vs Instance Delegates

The same ownership distinction applies to delegates.

## Instance Delegate

```csharp
public class Product
{
    public Action<Product> ProductHandler;
}
```

Every object gets its own delegate field.

```csharp
product1.ProductHandler += NotifyCustomers;
product2.ProductHandler += NotifyEmployees;
```

The subscriptions are independent.

## Static Delegate

```csharp
public class Product
{
    public static Action<Product> ProductHandler;
}
```

All objects share the same delegate field.

```csharp
Product.ProductHandler += NotifyCustomers;
Product.ProductHandler += NotifyEmployees;
```

Any object can invoke the shared delegate:

```csharp
Product.ProductHandler?.Invoke(product1);
```

Remember: A static delegate field is not an event. External code can replace it, clear it, or invoke it if it has access.

# 8. Static Events vs Instance Events

There is another important architectural consideration.

A global business operation does not necessarily mean that we must use a static event.

For example, consider an `InventoryManager` class.

```csharp
public class InventoryManager
{
    public event Action<Product> ProductAdded;

    public void AddProduct(Product product)
    {
        // Perform insertion and business logic...

        ProductAdded?.Invoke(product);
    }
}
```

Now we have one manager responsible for inventory operations.

```csharp
InventoryManager manager = new InventoryManager();

manager.ProductAdded += NotifyCustomers;
manager.ProductAdded += NotifyEmployees;

manager.AddProduct(product1);
manager.AddProduct(product2);
manager.AddProduct(product3);
```

Notice something important:

We still use an instance event, but we only need one manager object.

This is often a good design because the inventory manager owns the global inventory operation and its notifications.

### Three possible designs

| Design | Ownership |
|---|---|
| Product instance event | Each product |
| Product static event | Product class |
| InventoryManager instance event | Inventory manager |

Choose based on which object should own the notification responsibility.

# 9. Memory Management and Unsubscription

Static events require special attention.

Why?

Because static members have a long lifetime, typically for the lifetime of their loaded type.

Suppose we subscribe an object instance:

```csharp
Product.ProductAdded += subscriber.Notify;
```

The static event's invocation list holds a reference to the subscriber's instance method.

Conceptually:

```text
        Static Product Event
                 |
                 v
          Invocation List
                 |
                 v
          Subscriber Object
                 |
                 v
             Heap Object
```

Even if we remove all our other references to the subscriber, the static event can keep it reachable.

This can prevent garbage collection.

When the subscriber is no longer needed, unsubscribe:

```csharp
Product.ProductAdded -= subscriber.Notify;
```

For this reason, always consider the lifetime of subscribers when using static events.

# 10. Final Summary

## Instance

- Belongs to an individual object.
- Each object has its own delegate field or event backing field.
- Each object can have different subscribers.
- Useful for object-specific notifications.

## Static

- Belongs to the class.
- Shared by all instances.
- Has one shared delegate field or event backing field.
- Useful when the class itself should expose a shared notification mechanism.
- Requires attention to subscriber lifetime and unsubscription.

## The Most Important Thing to Remember

```text
INSTANCE = Every object has its own subscription list.

STATIC   = All objects share the same subscription list.
```

And one final architectural lesson:

**Do not choose static simply because an action is global. Choose static when the notification mechanism itself should belong to the class. A dedicated manager instance can also coordinate global operations using an ordinary instance event.**

---

## Technologies

- C#
- .NET
- Delegates
- Events
- Static Members
- Instance Members
- Publisher-Subscriber Design Pattern
- Memory Management
- Object-Oriented Programming

## Repository Purpose

This repository demonstrates the difference between static and instance delegates and events, using practical C# examples and memory representations.

The objective is to understand how ownership, subscriptions, and invocation lists change depending on whether a member belongs to an object or to its class.