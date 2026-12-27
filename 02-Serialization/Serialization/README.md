# Serialization Practice — JSON and XML

This repository is a learning project focused on understanding serialization and deserialization in C#.

The current implementation focuses on **JSON and XML**. It establishes the foundation for converting C# objects into serialized data and reconstructing objects from that data.

**Binary serialization will be explored later.**

## Project Structure

```text
Serialization/
│
├── Properties/
├── References/
├── App.config
├── FileService.cs
├── Product.cs
├── ProductService.cs
└── Program.cs
```

## What Each File Does

### 1. Product.cs

Defines the `Product` model and its properties:

- Id
- Name
- Price
- Quantity
- IsAvailable

It represents the data that will be serialized and deserialized.

### 2. ProductService.cs

Contains the serialization and deserialization logic for product data.

Currently supports:

- JSON serialization and deserialization.
- XML serialization and deserialization.

The goal is to keep serialization logic separate from file-storage operations.

### 3. FileService.cs

Responsible for file operations, such as:

- Saving serialized text into files.
- Reading text from files.

This separation allows serialization logic to work independently of how or where data is stored.

### 4. Program.cs

The entry point of the application.

It is responsible for:

- Creating sample products.
- Calling serialization methods.
- Saving and reading files.
- Calling deserialization methods.
- Testing the results.

---

## Why Use StringReader Instead of StreamReader?

During XML deserialization, we use `StringReader` when the XML content is already available as a string.

Example:

```csharp
public static List<Product> DeserializeProductsXML(string xml)
{
    XmlSerializer serializer =
        new XmlSerializer(typeof(List<Product>));

    using (StringReader reader = new StringReader(xml))
    {
        return (List<Product>)serializer.Deserialize(reader);
    }
}
```

`StringReader` allows `XmlSerializer` to read XML text directly from an in-memory string without opening or depending on a file.

### StringReader vs. StreamReader

| StringReader                                              | StreamReader                                                             |
| --------------------------------------------------------- | ------------------------------------------------------------------------ |
| Reads characters from a string in memory.                 | Reads characters from a stream.                                          |
| Does not open or access a file.                           | Commonly used to read text files.                                        |
| Useful when XML content is already available as a string. | Useful when XML needs to be read directly from a file or another stream. |

### Example Using FileService

```csharp
string xml = FileService.ReadText(filePath);

List<Product> products =
    ProductService.DeserializeProductsXML(xml);
```

The workflow is:

1. `FileService` reads the file and returns its contents as a string.
2. `StringReader` makes that string readable by `XmlSerializer`.
3. `XmlSerializer` reconstructs the `Product` objects.

Alternatively, if we want to deserialize directly from a file, we can use `StreamReader`:

```csharp
using (StreamReader reader = new StreamReader(filePath))
{
    return (List<Product>)serializer.Deserialize(reader);
}
```

Both approaches are valid. The choice depends on where the XML content comes from.

**In short:**

- Use `StringReader` when you already have a string.
- Use `StreamReader` when you want to read text from a stream, such as a file.

---

## Current Scope and Future Work

This project currently establishes the foundation for:

- JSON serialization and deserialization.
- XML serialization and deserialization.
- Separating serialization logic from file-storage operations.
- Understanding in-memory data versus file-based data.

### Future Work

- Implement binary serialization using a modern binary serialization format.
- Explore the differences between JSON, XML, and binary serialization.
- Improve error handling and validation.
- Compare serialization performance and file sizes.

**Note:** Binary serialization has not been implemented yet. It is planned for a later stage.

The main goal is to understand how different formats represent data, how C# objects are reconstructed, and how to organize these responsibilities in a clean and reusable way.
