
## Challenge 1 --- JSON Serialization Basics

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
```