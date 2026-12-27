# C# Delegates – Understanding the Fundamentals

## 1. What Is a Delegate?

A **delegate** is a type-safe reference to a method. It allows us to store methods in variables, pass methods as parameters, and invoke methods indirectly.

A delegate defines a contract that specifies:
- The method's return type.
- The number of parameters.
- The type of each parameter.

Any method matching this signature can be assigned to the delegate.

### Defining a Custom Delegate

```csharp
public delegate void MyDelegate(int number);
```

What does this declaration create?

- `MyDelegate` is a **delegate type**, not an object.
- The compiler generates a concrete delegate type.
- This type derives from `MulticastDelegate`.
- It defines the signature that compatible methods must follow.

Think of it like defining a class: first, we define the type, then we create instances of that type.

---

## 2. Delegate Type vs. Delegate Instance vs. Reference

Let's examine the following code:

```csharp
public delegate void MyDelegate(int number);

public static void Method1(int number)
{
    Console.WriteLine(number);
}

MyDelegate d1 = Method1;
```

Understanding each part:

| Element | Meaning |
|---|---|
| `MyDelegate` | Delegate type |
| `d1` | Variable holding a reference |
| `Method1` | Method assigned to the delegate |
| Delegate instance | Object created by the runtime |

### Memory Representation

Conceptually, the variable holds a reference to a delegate object.

```text
             STACK (Conceptual)
        ┌────────────────────────┐
        │                        │
        │    d1                  │
        │    ┌───────────────┐   │
        │    │ Reference     │───┼──────────┐
        │    └───────────────┘   │          │
        │                        │          │
        └────────────────────────┘          │
                                            │
                                            ▼
                 HEAP (Conceptual)
        ┌───────────────────────────────┐
        │       Delegate Object         │
        │                               │
        │   Target: null                │
        │                               │
        │   Method: Method1             │
        │                               │
        └───────────────────────────────┘
```

**Important:**

A delegate instance conceptually maintains two important pieces of information:

1. **Target:** A reference to the object containing the method. It is `null` for static methods.
2. **Method:** Identifies the method to be invoked.

For instance methods, the delegate needs both the target object and the method.

Actual memory allocation and representation are managed by the .NET runtime.

---

## 3. Different Ways to Create a Delegate Instance

Using the same delegate type, there are several ways to create and initialize a delegate instance.

### Way 1: Direct Method Assignment

```csharp
MyDelegate d1 = Method1;
```

This is called **method group conversion**.

The compiler creates the necessary delegate instance automatically.

### Way 2: Using the `new` Keyword

```csharp
MyDelegate d1 = new MyDelegate(Method1);
```

Here, we explicitly construct a delegate instance using its constructor.

Both approaches are functionally equivalent.

### Way 3: Using a Lambda Expression

```csharp
MyDelegate d1 = (number) =>
{
    Console.WriteLine(number);
};
```

A lambda expression allows us to define an anonymous function and assign it to a delegate.

The compiler generates the necessary method representation and delegate instance.

### Way 4: Using an Anonymous Method

```csharp
MyDelegate d1 = delegate(int number)
{
    Console.WriteLine(number);
};
```

This is another way to define an anonymous function.

It is an older syntax that can be used instead of lambda expressions.

### Summary

All four approaches create or obtain a delegate instance compatible with `MyDelegate`.

---

# 4. Predefined Delegate Types in .NET

.NET already provides several predefined delegate types, so we don't always need to declare custom delegates.

The most commonly used ones are:

- `Action`
- `Func`
- `Predicate`
- `EventHandler`

**Important:** These are delegate types, just like our custom `MyDelegate`. They are not delegate objects themselves.

## A. Action

`Action` represents a method that returns `void`.

Example:

```csharp
Action<int> d1 = Method1;
```

Equivalent custom delegate:

```csharp
public delegate void MyDelegate(int number);
```

Different variations:

```csharp
Action d1;                  // void Method()
Action<int> d2;             // void Method(int)
Action<int, string> d3;     // void Method(int, string)
Action<int, string, bool> d4;
```

**Key points:**
- Supports methods returning `void`.
- Supports up to 16 input parameters.
- Does not specify a return type because it is always `void`.

## B. Func

`Func` represents a method that returns a value.

Example:

```csharp
Func<int, int> d1 = Square;

public static int Square(int number)
{
    return number * number;
}
```

Equivalent custom delegate:

```csharp
public delegate int MyDelegate(int number);
```

Different variations:

```csharp
Func<int> d1;                   // int Method()
Func<int, string> d2;           // string Method(int)
Func<int, string, bool> d3;     // bool Method(int, string)
```

**Important:** The last generic type parameter represents the return type.

For example:

```csharp
Func<int, string, bool>
```

Means:

```csharp
bool Method(int number, string text);
```

Func supports up to 16 input parameters plus its return type.

## C. Predicate

`Predicate<T>` represents a method that accepts one parameter and returns `bool`.

Example:

```csharp
Predicate<int> d1 = IsPositive;

public static bool IsPositive(int number)
{
    return number > 0;
}
```

Equivalent custom delegate:

```csharp
public delegate bool MyDelegate(int number);
```

**Key points:**
- Accepts exactly one input parameter.
- Always returns `bool`.
- Commonly used for filtering and checking conditions.

## D. EventHandler

`EventHandler` is a predefined delegate type commonly used with the .NET event pattern.

Its signature is:

```csharp
void Method(object sender, EventArgs e);
```

Example:

```csharp
public static void HandleEvent(object sender, EventArgs e)
{
    Console.WriteLine("Something happened!");
}

EventHandler d1 = HandleEvent;
```

There is also a generic version:

```csharp
EventHandler<MyEventArgs> d1;
```

This allows us to provide custom event arguments.

Example:

```csharp
public class MyEventArgs : EventArgs
{
    public int ID { get; set; }
}
```

**Important:** `EventHandler` is a delegate type, not an event itself. We can use it to declare an event:

```csharp
public event EventHandler SomethingHappened;
```

---

# 5. Comparing Predefined Delegate Types

| Delegate Type | Method Signature | Return Type |
|---|---|---|
| Custom | Defined by us | Any |
| Action | `void Method()` | void |
| Action<T> | `void Method(T)` | void |
| Func<T> | `T Method()` | T |
| Func<T, R> | `R Method(T)` | R |
| Predicate<T> | `bool Method(T)` | bool |
| EventHandler | `void Method(object, EventArgs)` | void |
| EventHandler<T> | `void Method(object, T)` | void |

---

# 6. What Happens in Memory When Using Different Delegate Types?

Consider:

```csharp
public delegate void MyDelegate(int number);

public static void Method1(int number)
{
    Console.WriteLine(number);
}

MyDelegate d1 = Method1;
Action<int> d2 = Method1;
```

What happens here?

- `MyDelegate` is a custom delegate type.
- `Action<int>` is a predefined delegate type.
- `d1` and `d2` are variables holding references to compatible delegate instances.
- Both delegate instances refer to the same method, `Method1`.

### Conceptual Memory Representation

```text
                  STACK
        ┌─────────────────────────┐
        │                         │
        │  d1                     │
        │  MyDelegate             │
        │  ┌───────────────────┐  │
        │  │ Reference         │──┼────────────┐
        │  └───────────────────┘  │            │
        │                         │            │
        │  d2                     │            │
        │  Action<int>            │            │
        │  ┌───────────────────┐  │            │
        │  │ Reference         │──┼───────┐    │
        │  └───────────────────┘  │       │    │
        │                         │       │    │
        └─────────────────────────┘       │    │
                                          │    │
                  HEAP                    │    │
                                          ▼    ▼
        ┌───────────────────┐  ┌───────────────────┐
        │ Delegate Object 1 │  │ Delegate Object 2 │
        │                   │  │                   │
        │ Target: null      │  │ Target: null      │
        │ Method: Method1   │  │ Method: Method1   │
        └───────────────────┘  └───────────────────┘
```

**Important:**

The two variables have different delegate types, even though they refer to the same method.

This is a conceptual illustration. The runtime may optimize or cache delegate instances, so separate allocations are not guaranteed in every case.

---

# 7. Understanding the Delegate Class Hierarchy

.NET provides two important base classes:

- `System.Delegate`
- `System.MulticastDelegate`

Their inheritance relationship:

```text
             System.Object
                   |
                   ▼
            System.Delegate
                   |
                   ▼
        System.MulticastDelegate
                   |
          ┌────────┼───────────┐
          |        |           |
          ▼        ▼           ▼
      MyDelegate  Action     Func
                   |
              Predicate
```

More accurately, `MyDelegate`, `Action`, `Func`, `Predicate`, and `EventHandler` are concrete delegate types that derive from `MulticastDelegate`.

### Important Notes

- `Delegate` is the base class for delegate types.
- `MulticastDelegate` derives from `Delegate`.
- Concrete delegate types are generated by the compiler or provided by .NET.
- You cannot directly instantiate `Delegate` or `MulticastDelegate` using `new`.
- C# delegate types support multicast behavior, meaning one delegate instance can maintain an invocation list containing multiple methods.

---

# 8. Important Concepts to Remember

1. **Delegate type:** Defines the signature of compatible methods.
2. **Delegate instance:** An object that represents one or more methods.
3. **Delegate variable:** Holds a reference to a delegate instance.
4. **Target:** Identifies the object containing an instance method.
5. **Method:** Identifies the method to invoke.
6. **Invocation list:** Contains the entries representing the methods associated with a multicast delegate.
7. **Action:** Predefined delegate for methods returning `void`.
8. **Func:** Predefined delegate for methods returning a value.
9. **Predicate:** Predefined delegate for methods returning `bool`.
10. **EventHandler:** Predefined delegate commonly used with .NET events.

**Final takeaway:**

A custom delegate and a predefined delegate are fundamentally the same concept: both are delegate types. The difference is that predefined delegates save us from declaring our own delegate types when a suitable signature already exists.