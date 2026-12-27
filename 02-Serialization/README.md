# Understanding Serialization in C#

> A practical introduction to serialization, deserialization,
> application state, memory, and common data formats.


## 🚀 Before You Start

Not familiar with **Serialization in C#**? No worries! Here's how to get started:

1. **Start with the basics:** Read [this article](YOUR_ARTICLE_LINK) to understand the fundamentals of serialization and how it works in C#.

2. **Explore the implementation:** Head over to the `Serialization` folder. You'll find a console application containing a `README.md` file and practical implementations of the three serialization formats:
   - XML Serialization
   - JSON Serialization
   - Binary Serialization

3. **Practice and apply:** Once you've understood the concepts and explored the examples, you're ready to move on to the challenges and tasks.

**Already familiar with serialization?**

If you already have a solid understanding of the concept, feel free to skip the introduction and jump straight into the challenges!

**Happy Coding!** 💻






## 1. What is serialization?

Serialization is the process of converting an object or a group of
objects into a representation that can be stored or transmitted.

In a C# application, an object normally exists in the application's
memory (RAM). Other applications cannot directly access that in-memory
object just because it exists in your process. If you want to save its
data to a file or send it across a network, you need to represent the
data in a suitable format.

For example, a C# object:

``` csharp
var product = new Product
{
    Id = 10,
    Name = "Laptop",
    Price = 1200m
};
```

could be serialized to JSON:

``` json
{
  "id": 10,
  "name": "Laptop",
  "price": 1200
}
```

The object and the JSON contain the same logical information, but they
are different representations.

### Deserialization

Deserialization is the reverse process: reading serialized data and
reconstructing an object from it.

``` text
C# object -- serialize --> JSON text
C# object <-- deserialize -- JSON text
```

Serialization does not automatically save data to a file or database. It
converts the data. Your application must then decide where to write or
send the result.

## 2. Why do we use serialization?

Common reasons include:

-   **Persisting data:** Save information to a file so it can be loaded
    later.
-   **Communicating between applications:** Send data through HTTP APIs,
    message queues, or other network protocols.
-   **Interoperability:** Exchange data between applications written in
    different programming languages.
-   **Storing application settings:** Preserve preferences such as
    theme, language, or notification settings.
-   **Caching and messaging:** Store or transfer data in a format that
    another component can read.

## 3. Understanding memory, state, and persistence

These terms are related, but they do not mean the same thing.

### Memory (RAM)

When a program is running, its objects and other working data are held
in memory allocated to that process.

For example:

``` csharp
var player = new Player
{
    Name = "Alex",
    Level = 5,
    Score = 850
};
```

The `player` variable refers to an object that exists in the
application's memory. This is useful because the program can read and
update it quickly.

Ordinary application memory is temporary. When the process exits, its
in-memory objects are no longer available. If the information must
survive an application restart, the application needs to save it
somewhere durable.

### State

An application's **state** is the information that describes its current
condition at a particular moment.

Examples:

-   A game's current level, score, and inventory.
-   A shopping cart's selected products and quantities.
-   A user's application preferences.
-   The current status of an order in a business system.

State can change while the application runs. If a player earns points,
the score changes; that updated score is part of the new state.

### Saving state (persistence)

Saving state means preserving the information that describes the
application's current condition so it can be recovered later.

A common workflow is:

1.  The application keeps its current objects in memory.
2.  It serializes the relevant state into a format such as JSON.
3.  It writes the serialized data to a file, database, or another
    storage system.
4.  Later, the application reads the saved data.
5.  It deserializes that data and restores the relevant objects.

``` text
                 APPLICATION RUNNING
              Objects and state in RAM
                         |
                         | Serialize
                         v
                  JSON representation
                         |
                         | Write to storage
                         v
                   Save file / database

Later:

                   Save file / database
                         |
                         | Read
                         v
                  JSON representation
                         |
                         | Deserialize
                         v
              Objects restored in RAM
```

**Important:** Serialization is not the same as persistence.
Serialization creates a representation; persistence is the act of
storing data so it remains available. You often use serialization as one
step in a persistence workflow.

Also, you do not necessarily save every object in memory. You choose the
data that is meaningful and safe to restore. Runtime resources such as
open database connections, file handles, and UI controls are generally
recreated rather than serialized.

## 4. A real example: saving and restoring a game

Imagine a small game. A player can finish a level, earn points, close
the game, and continue later.

The player's current progress is the game's state. We can serialize that
state to a JSON file.

### Step 1: Define the state model

``` csharp
public class GameState
{
    public string PlayerName { get; set; } = "";
    public int Level { get; set; }
    public int Score { get; set; }
    public List<string> Inventory { get; set; } = new();
}
```

### Step 2: Create the current state in memory

``` csharp
var currentGame = new GameState
{
    PlayerName = "Alex",
    Level = 5,
    Score = 850,
    Inventory = new List<string>
    {
        "Sword",
        "Health Potion"
    }
};
```

At this point, `currentGame` is an object in the running application's
memory. If the application closes without saving this progress, the
object will not be available the next time the program starts.

### Step 3: Serialize and save the state

This example uses the built-in `System.Text.Json` library.

``` csharp
using System.Text.Json;

string json = JsonSerializer.Serialize(
    currentGame,
    new JsonSerializerOptions { WriteIndented = true }
);

File.WriteAllText("savegame.json", json);
```

The file `savegame.json` now contains a readable representation of the
player's progress:

``` json
{
  "PlayerName": "Alex",
  "Level": 5,
  "Score": 850,
  "Inventory": [
    "Sword",
    "Health Potion"
  ]
}
```

### Step 4: Load and deserialize the saved state

When the game starts again:

``` csharp
string json = File.ReadAllText("savegame.json");

GameState? restoredGame =
    JsonSerializer.Deserialize<GameState>(json);

if (restoredGame is not null)
{
    Console.WriteLine($"Welcome back, {restoredGame.PlayerName}!");
    Console.WriteLine($"Level: {restoredGame.Level}");
    Console.WriteLine($"Score: {restoredGame.Score}");
}
```

The application has created a new `GameState` object in memory using the
information from the file. It has restored the saved data, not the
original object or its exact memory location.

> For a production application, also handle missing files, invalid JSON,
> incompatible save-file versions, and file access errors. Avoid loading
> untrusted serialized data without appropriate validation.

## 5. Common serialization formats

JSON, XML, and binary formats are common choices. They are formats or
approaches for representing data; they are not the only possible
serialization technologies.

### JSON --- JavaScript Object Notation

JSON is a text-based data format built around objects (name/value
pairs), arrays, and values such as strings, numbers, booleans, and
`null`.

``` json
{
  "id": 10,
  "name": "Laptop",
  "price": 1200
}
```

-   Human-readable and generally compact.
-   Widely used by REST APIs, web apps, mobile apps, and configuration
    files.
-   Supported by many programming languages.

### XML --- Extensible Markup Language

XML is a text-based markup format that represents data using nested
elements and attributes.

``` xml
<Product Id="10">
    <Name>Laptop</Name>
    <Price>1200</Price>
</Product>
```

-   Human-readable, with explicit opening and closing tags.
-   Supports attributes, namespaces, and schema validation (for example,
    XSD).
-   Common in SOAP services, enterprise integrations, and some
    configuration/document formats.

### Binary serialization

Binary serialization represents data as bytes rather than as directly
readable text. "Binary" is a broad category, not one universal format.
The exact structure and compatibility depend on the chosen serializer or
protocol.

A short illustrative byte sequence might look like:

``` text
01001000 01100001 00110101 ...
```

This is only an illustration, not the actual output of a particular
serializer.

Examples of modern binary formats include:

-   **Protocol Buffers (Protobuf):** A schema-based format often used
    with gRPC and service-to-service communication.
-   **MessagePack:** A compact binary format with a data model similar
    to JSON.

Binary formats can reduce message size and improve processing efficiency
in some scenarios, but the result depends on the format, data, and
workload.

**C# security note:** Do not use the legacy `.NET` `BinaryFormatter` for
new development. It is insecure and has been disabled/removed from
supported use in modern .NET versions. Prefer `System.Text.Json` for
ordinary JSON needs, or a well-supported format such as Protobuf or
MessagePack when binary encoding is appropriate.

## 6. JSON vs XML vs binary

  -----------------------------------------------------------------------
  Feature           JSON              XML               Binary formats
  ----------------- ----------------- ----------------- -----------------
  Representation    Text              Text              Bytes

  Human-readable    Yes               Yes               Usually not
                                                        directly

  Typical structure Objects and       Elements and      Depends on format
                    arrays            attributes        

  Typical use       REST APIs and web SOAP and          Efficient service
                    apps              integrations      communication and
                                                        messaging

  Compatibility     Broad language    Broad language    Depends on the
                    support           support           format and
                                                        schema/protocol
  -----------------------------------------------------------------------

There is no format that is best for every situation. Choose based on
interoperability, existing system requirements, schema needs, message
size, performance, and tooling.

## 7. Using JSON serialization in modern C

.NET includes `System.Text.Json`, which provides `JsonSerializer` for
serializing and deserializing JSON.

``` csharp
using System.Text.Json;

// Object -> JSON
string json = JsonSerializer.Serialize(product);

// JSON -> object
Product? restoredProduct =
    JsonSerializer.Deserialize<Product>(json);
```

ASP.NET Core commonly uses JSON to format request and response bodies
for web APIs. The framework handles much of this serialization
automatically when an API action returns an object.

## 8. Key takeaways

-   An **object** is an instance of a type that exists in the running
    application's memory.
-   **Memory (RAM)** holds the application's current working data while
    the process runs.
-   **State** describes the application's condition at a particular
    moment.
-   **Serialization** converts objects or state into a format that can
    be stored or transmitted.
-   **Deserialization** reconstructs objects from that representation.
-   **Persistence** means storing data so it can be recovered later.
-   JSON and XML are text-based formats; binary formats represent data
    as bytes.
-   Serialization does not automatically save data to a database or
    file. Your application must perform that storage operation.

## 9. Further learning

Suggested next topics:

1.  `System.Text.Json` and `JsonSerializer`.
2.  Serialization of nested objects and collections.
3.  `JsonSerializerOptions` and JSON attributes.
4.  Handling JSON request and response bodies in ASP.NET Core.
5.  DTOs and deciding which data an API should expose.
6.  Schema evolution, validation, and versioning.
7.  Protobuf and MessagePack when binary formats are useful.

------------------------------------------------------------------------

*Learning note: Serialization is the bridge between in-memory objects
and data representations that can be stored or exchanged.*
