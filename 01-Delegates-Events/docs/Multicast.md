## Multicast Delegates vs. Separate Delegate Instances

A delegate instance can reference one method or multiple methods. There are two common ways to organize delegate instances.

### 1. One Multicast Delegate Instance

A single delegate instance can maintain an invocation list containing multiple methods.

```csharp
public delegate void MyDelegate(int number);

static void Method1(int number)
{
    Console.WriteLine($"Method 1: {number}");
}

static void Method2(int number)
{
    Console.WriteLine($"Method 2: {number}");
}

static void Method3(int number)
{
    Console.WriteLine($"Method 3: {number}");
}

// Create one delegate instance
MyDelegate d1 = Method1;

// Subscribe additional methods
d1 += Method2;
d1 += Method3;

// Invoke all subscribed methods
d1(10);
```

**Memory representation:**

```text
          d1
          |
          v
   +----------------------+
   | Delegate Instance    |
   |----------------------|
   | Invocation List      |
   |                      |
   |  1. Method1()        |
   |  2. Method2()        |
   |  3. Method3()        |
   +----------------------+
             |
             v
       Invoke d1(10)
             |
       +-----+-----+
       |     |     |
       v     v     v
     M1()  M2()  M3()
```

- Only one delegate variable is used.
- Its invocation list contains multiple method entries.
- Invoking the delegate executes all methods synchronously in subscription order.

### 2. Separate Delegate Instances

We can also create an independent delegate instance for each method.

```csharp
public delegate void MyDelegate(int number);

// Create separate delegate instances
MyDelegate d1 = Method1;
MyDelegate d2 = Method2;
MyDelegate d3 = Method3;

// Invoke each delegate independently
d1(10);
d2(10);
d3(10);
```

**Memory representation:**

```text
   d1                 d2                 d3
   |                  |                  |
   v                  v                  v
+----------+       +----------+       +----------+
| Delegate |       | Delegate |       | Delegate |
| Instance |       | Instance |       | Instance |
|----------|       |----------|       |----------|
| Method1  |       | Method2  |       | Method3  |
+----------+       +----------+       +----------+
```

- Each variable references its own delegate instance.
- Each instance maintains its own invocation list.
- Each delegate can be invoked independently.

### Key Differences

| Feature | Multicast Delegate | Separate Instances |
|---|---|---|
| Delegate variables | One | Multiple |
| Delegate instances | One | Multiple |
| Invocation list | Multiple methods | Usually one method each |
| Invocation | All methods together | Independently |

**Important:** Using `+=` combines delegates into a multicast delegate. It does not mean that you manually create a separate delegate instance for every subscribed method.

This mechanism is fundamental to understanding C# events and the Publisher–Subscriber design pattern.