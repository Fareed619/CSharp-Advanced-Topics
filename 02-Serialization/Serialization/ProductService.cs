using System;
using System.Collections.Generic;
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



    }
}
