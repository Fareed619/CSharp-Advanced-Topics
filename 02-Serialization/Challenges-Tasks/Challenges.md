# C# Serialization Challenges

## Challenge 1 --- JSON & XML & Binary Serialization for Product

**Scenario:** You're developing an inventory system. You need to save
product information into a JSON file.

**Requirements**

1.  Create a `Product` class.
2.  Add the following properties:
    -   `Id`
    -   `Name`
    -   `Price`
    -   `Quantity`
    -   `IsAvailable`
3.  Create at least three `Product` objects.
4.  Store them in a `List<Product>`.
5.  Serialize & Deserialize the list using JSON.
6.  Serialize & Deserialize the list using XML.
7.  Serialize & Deserialize the list using Binary.
8.  Display XML And JSON String + Binary Format in the console After Serialization. ( You now may assume that you have to use StringReader/StringWriter instead of StreamReader/StreamWriter with XML).
9.  Display all products in the console After Deserialization.

------------------------------------------------------------------------

## Challenge 2 --- JSON & XML & Binary Serialization for Student

**Scenario:** You're building a student management system. You need to
store student records in an XML file so they can be loaded later.

**Requirements**

1.  Create a `Student` class.
2.  Add the following properties:
    -   `Id`
    -   `Name`
    -   `Grade`
3.  Create at least five `Student` objects.
4.  Store them in a collection.
5.  Serialize & Deserialize the list using JSON.
6.  Serialize & Deserialize the list using XML.
7.  Serialize & Deserialize the list using Binary.
8.  Don't Display XML And JSON String + Binary Format in the console After Serialization.
9.  Deserialize the XML back into a collection of students.
10. Display all students in the console After Deserialization.

------------------------------------------------------------------------

## Challenge 3 --- JSON Serialization with Persistent State

**Scenario:** You're developing a simple banking application. The
application should remember an account's information even after it is
closed.

**Requirements**

1.  Create a `BankAccount` class.
2.  Add the following properties:
    -   `AccountNumber`
    -   `AccountHolderName`
    -   `Balance`
3.  Add methods to:
    -   Deposit money.
    -   Withdraw money.
4.  Prevent withdrawals when the requested amount exceeds the available
    balance.
5.  Create a `BankAccount` object.
6.  Serialize the account into JSON.
7.  Save the JSON into `account.json`.
8.  When the application starts, check whether `account.json` exists.
9.  If the file exists, read and deserialize it into a `BankAccount`
    object.
10. If the file does not exist, create a new account.
11. After every successful deposit or withdrawal, save the updated
    account information.
12. Close and restart the application to verify that the balance is
    preserved.

------------------------------------------------------------------------

## Challenge 4 --- Nested Objects with JSON and XML

**Scenario:** You're developing an e-commerce application. An order
contains customer information and multiple products. You need to
serialize the complete order.

**Requirements**

1.  Create a `Customer` class with:
    -   `Id`
    -   `Name`
2.  Create an `OrderItem` class with:
    -   `ProductId`
    -   `ProductName`
    -   `Quantity`
    -   `UnitPrice`
3.  Create an `Order` class with:
    -   `OrderId`
    -   `OrderDate`
    -   A `Customer` object.
    -   A collection of `OrderItem` objects.
4.  Create an order containing one customer and at least two order
    items.
5.  Calculate the total order price.
6.  Serialize the complete order into JSON.
7.  Save the JSON into `order.json`.
8.  Serialize the same order into XML.
9.  Save the XML into `order.xml`.
10. Read and deserialize both files.
11. Display the order details and verify that the nested objects and
    collections are restored correctly.

------------------------------------------------------------------------

## Challenge 5 --- Converting XML to JSON and JSON to XML

**Scenario:** You're working with two systems. One system exchanges
customer information using XML, while the other system uses JSON. You
need to convert data between the two formats.

**Requirements**

1.  Create a `Customer` class.
2.  Add the following properties:
    -   `Id`
    -   `Name`
    -   `Email`
3.  Create at least three customer objects.
4.  Store them in a collection.
5.  Serialize the collection into XML.
6.  Save the XML into `customers.xml`.
7.  Read `customers.xml`.
8.  Deserialize the XML into a collection of `Customer` objects.
9.  Serialize the customer collection into JSON.
10. Save the JSON into `customers.json`.
11. Read `customers.json`.
12. Deserialize the JSON back into a collection of `Customer` objects.
13. Serialize the collection into XML again.
14. Save the final XML into `customers-export.xml`.
15. Verify that the customer information remains unchanged throughout
    the conversion process.

------------------------------------------------------------------------

## Challenge 6 --- Persistent Inventory Management System

**Scenario:** You're developing a small inventory management
application. The application should manage products and persist its data
using JSON, while also supporting XML export.

**Requirements**

1.  Create a `Product` class.
2.  Add the following properties:
    -   `Id`
    -   `Name`
    -   `Category`
    -   `Price`
    -   `Quantity`
3.  Create an inventory collection using `List<Product>`.
4.  Implement the following operations:
    -   Add a product.
    -   Update an existing product.
    -   Delete a product.
    -   Display all products.
    -   Search for products by name.
    -   Search for products by category.
5.  Validate product information:
    -   Price must be greater than zero.
    -   Quantity cannot be negative.
    -   Product name cannot be empty.
6.  Serialize the inventory collection into JSON.
7.  Save the JSON into `inventory.json`.
8.  Load the inventory from `inventory.json` when the application
    starts.
9.  Export the inventory collection into XML.
10. Save the XML into `inventory.xml`.
11. Handle cases where the files do not exist.
12. Handle invalid or corrupted JSON and XML files.
13. Organize the application so that inventory operations and
    file-storage responsibilities are separated.
