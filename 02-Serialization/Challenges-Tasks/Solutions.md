
## Challenge 1 --- JSON & XML & Binary Serialization for Product

```csharp
 Product product1 = new Product {
    ID = 1,
    Name = "laptop",
    Price = 120,
    Quantity = 5,
    IsAvailable = true
};

Product product2 = new Product {
    ID = 2,
    Name = "Phone",
    Price = 100,
    Quantity = 0,
    IsAvailable = false
};

Product product3 = new Product {
    ID = 3,
    Name = "Microwave",
    Price = 75,
    Quantity = 12,
    IsAvailable = true
};


List<Product> Products = new List<Product>();

Products.Add(product1);
Products.Add(product2);
Products.Add(product3);

// Json Serialization
string JSON = ProductService.SerializeListOfProductsJSON(Products);
FileService.StoreTextInFile("Products.json", JSON);
ProductService.PrintJsonText(JSON);


// Json Deserialization
string StoredJSON = FileService.ReadTextFromFile("Products.json");
List<Product> DeserializedProducts = ProductService.DeserializeListOfProductsJSON(StoredJSON);
ProductService.PrintProducts(DeserializedProducts);


// XML Serialization
string XML = ProductService.SerializeListOfProductsXML(Products);
FileService.StoreTextInFile("Products.xml", XML);
ProductService.PrintXMLText(XML);

// XML Deserialization
string StoredXML = FileService.ReadTextFromFile("Products.xml");
List<Product> DeserializedProductsXML = ProductService.DeserializeListOfProductsXML(StoredXML);
ProductService.PrintProducts(DeserializedProductsXML);



// Binary Serialization
byte[] binaryData = ProductService.SerializeListOfProductsBinary(Products);
FileService.SaveBytes("Products.cbor", binaryData);
ProductService.PrintBinary(binaryData);


// Binary Deserialization
byte[] loadedData = FileService.ReadBytes("Products.cbor");
List<Product> deserializedProducts = ProductService.DeserializeListOfProductsBinary(loadedData);
ProductService.PrintProducts(deserializedProducts);




// This is how to Serialize and Deserialize one Product to Binary

var product = new Product {
    ID = 1,
    Name = "Mouse",
    Price = 15.50m,
    Quantity = 3,
    IsAvailable = true
};

byte[] bytes = ProductService.SerializeProductBinary(product);    // object -> bytes
File.WriteAllBytes("product.bin", bytes);    // bytes -> file
ProductService.PrintBinary(bytes);

byte[] saved = File.ReadAllBytes("product.bin");  // file -> bytes
Product copy = ProductService.DeserializeProductBinary(saved);         // bytes -> object

Console.WriteLine(copy.Name);                // Mouse

```




## Challenge 2 --- JSON & XML & Binary Serialization for student

```csharp
Student student1 = new Student {
    Id = 1,
    Name = "John",
    Grade = 3
};

Student student2 = new Student {
    Id = 2,
    Name = "Mia",
    Grade = 9
};

Student student3 = new Student {
    Id = 3,
    Name = "Haya",
    Grade = 2
};

Student student4 = new Student {
    Id = 4,
    Name = "Rami",
    Grade = 10
};

Student student5 = new Student {
    Id = 5,
    Name = "Sarah",
    Grade = 10
};

List<Student> Students = new List<Student>();

Students.Add(student1);
Students.Add(student2);
Students.Add(student3);
Students.Add(student4);
Students.Add(student5);


// JSON
StudentService.SerializeStudentsToJSON(Students, "Students.json");

List<Student> DeserializedStudentsJson = StudentService.DeserializeStudentsFromJSON("Students.json");
StudentService.PrintStudents(DeserializedStudentsJson);



// XML Serialize & Deserialize
StudentService.SerializeStudentsToXML(Students, "Students.xml");

List<Student> DeserializedStudents = StudentService.DeSerializeStudentsFromXML("Students.xml");
StudentService.PrintStudents(DeserializedStudents);


// Binary Serialize & Deserialize
StudentService.SerializeStudentsToBinary(Students, "Students.bin");

List<Student> DeserializedStudentsBinary = StudentService.DeserializeStudentsFromBinary("Students.bin");
StudentService.PrintStudents(DeserializedStudentsBinary);

```
