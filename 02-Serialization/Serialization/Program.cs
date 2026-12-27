using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Json;
using System.Text.Json;
using System.Xml.Linq;
using System.Xml.Serialization;


namespace Serialization {

    internal class Program {


        static void Main(string[] args) {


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



            // Serialization
            byte[] binaryData = ProductService.SerializeListOfProductsBinary(Products);
            FileService.SaveBytes("Products.cbor", binaryData);
            ProductService.PrintBinary(binaryData);


            // Deserialization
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

        }
    }
}
