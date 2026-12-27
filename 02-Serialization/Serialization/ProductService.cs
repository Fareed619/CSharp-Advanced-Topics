using System;
using System.Collections.Generic;
using System.Formats.Cbor;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Serialization {
    public class ProductService {

        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions {
            WriteIndented = true
        };


        // JSON Serialize & Deserialize 
        static public string SerializeProductJSON(Product product) {

            string json = JsonSerializer.Serialize(product, JsonOptions);

            return json;
        }

        static public Product DeserializeProductJSON(string JSON) {

            Product product = JsonSerializer.Deserialize<Product>(JSON);

            if (product != null) {
                return product;
            }

            return null;

        }

        static public string SerializeListOfProductsJSON(List<Product> products) {

            string json = JsonSerializer.Serialize(products, JsonOptions);

            return json;
        }

        static public List<Product> DeserializeListOfProductsJSON(string JSON) {

            List<Product> products = JsonSerializer.Deserialize<List<Product>>(JSON);

            if (products != null) {
                return products;
            }

            return null;

        }




        // XML Serialize & Deserialize
        static public string SerializeProductXML(Product product) {

            XmlSerializer serializer = new XmlSerializer(typeof(Product));

            using (StringWriter writer = new StringWriter()) {

                serializer.Serialize(writer, product);

                return writer.ToString(); // returns  XML string 
            }
        }

        static public Product DeserializeProductXML(string xml) {

            XmlSerializer serializer = new XmlSerializer(typeof(Product));

            using (StringReader reader = new StringReader(xml)) {

                return (Product)serializer.Deserialize(reader);
            }

        }

        static public string SerializeListOfProductsXML(List<Product> products) {

            XmlSerializer serializer = new XmlSerializer(typeof(List<Product>));

            using (StringWriter writer = new StringWriter()) {

                serializer.Serialize(writer, products);
                return writer.ToString();
            }
        }

        static public List<Product> DeserializeListOfProductsXML(string xml) {

            XmlSerializer serializer = new XmlSerializer(typeof(List<Product>));

            using (StringReader reader = new StringReader(xml)) {

                return (List<Product>)serializer.Deserialize(reader);
            }

        }



        // Binary Serialize & Deserialize

        public static byte[] SerializeProductBinary(Product product) {

            var writer = new CborWriter();          // 1. Get an empty "box"

            writer.WriteStartArray(5);              // 2. Say "5 items are coming"
            writer.WriteInt32(product.ID);          // 3. Put them in, one by one
            writer.WriteTextString(product.Name ?? string.Empty);
            writer.WriteDecimal(product.Price);
            writer.WriteInt32(product.Quantity);
            writer.WriteBoolean(product.IsAvailable);
            writer.WriteEndArray();                 // 4. Close the box

            return writer.Encode();                 // 5. Get the bytes
        }

        public static byte[] SerializeListOfProductsBinary(List<Product> products) {

            var writer = new CborWriter();
            writer.WriteStartArray(products.Count);

            foreach (Product product in products) {
                writer.WriteStartArray(5);
                writer.WriteInt32(product.ID);
                writer.WriteTextString(product.Name ?? string.Empty);
                writer.WriteDecimal(product.Price);
                writer.WriteInt32(product.Quantity);
                writer.WriteBoolean(product.IsAvailable);
                writer.WriteEndArray();
            }

            writer.WriteEndArray();
            return writer.Encode();
        }

        public static List<Product> DeserializeListOfProductsBinary(byte[] data) {

            var reader = new CborReader(data);
            var products = new List<Product>();

            reader.ReadStartArray();
            while (reader.PeekState() != CborReaderState.EndArray) {
                if (reader.ReadStartArray() != 5)
                    throw new InvalidDataException("Expected 5 fields per product.");

                products.Add(new Product {
                    ID = reader.ReadInt32(),
                    Name = reader.ReadTextString(),
                    Price = reader.ReadDecimal(),
                    Quantity = reader.ReadInt32(),
                    IsAvailable = reader.ReadBoolean()
                });
                reader.ReadEndArray();
            }
            reader.ReadEndArray();

            if (reader.BytesRemaining != 0)
                throw new InvalidDataException("Unexpected data after the product list.");

            return products;
        }

        public static Product DeserializeProductBinary(byte[] data) {

            var reader = new CborReader(data);      // 1. Take the box

            reader.ReadStartArray();                // 2. Open it

            var product = new Product               // 3. Take items out in the SAME order
            {
                ID = reader.ReadInt32(),
                Name = reader.ReadTextString(),
                Price = reader.ReadDecimal(),
                Quantity = reader.ReadInt32(),
                IsAvailable = reader.ReadBoolean()
            };

            reader.ReadEndArray();                  // 4. Check nothing is left inside

            return product;
        }






        // Print Methods
        static public void PrintProducts(List<Product> products) {

            foreach (Product p in products) {

                if (p == null) {
                    Console.WriteLine($"Product is null");
                    return;
                }


                Console.WriteLine($"Product {p.ID}");
                Console.WriteLine($"Name: {p.Name}, Price: {p.Price}, Quantity: {p.Quantity}");

            }
        }

        static public void PrintJsonText(string Json) {
            Console.WriteLine("\nJson Format \n" + Json);
        }

        static public void PrintXMLText(string XML) {
            Console.WriteLine("\nXML Format \n" + XML);
        }

        static public void PrintBinary(byte[] binaryData) {
            Console.WriteLine("\nBinary Format");

            foreach (byte b in binaryData) {
                Console.Write(Convert.ToString(b, 2).PadLeft(8, '0') + " ");
            }
            Console.WriteLine("\n");

        }



    }
}
