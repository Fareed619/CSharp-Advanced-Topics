using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Serialization.Challenge_4__Classes {
    public class OrderService {


        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions {
            WriteIndented = true,
        };


        static public string SerializeIntoJSON(Order order) {

            return JsonSerializer.Serialize<Order>(order, JsonOptions);
        }

        static public Order DeserializeFromJSON(string json) {

            return JsonSerializer.Deserialize<Order>(json, JsonOptions);
        }


        static public string SerializeIntoXML(Order order) {

            XmlSerializer serializer = new XmlSerializer(typeof(Order));

            using (StringWriter writer = new StringWriter()) {

                serializer.Serialize(writer, order);

                return writer.ToString();
            }
        }

        static public Order DeserializeFromXML(string xml) {

            XmlSerializer serializer = new XmlSerializer(typeof(Order));

            using (StringReader reader = new StringReader(xml)) {

                return (Order)serializer.Deserialize(reader);

            }
        }



        static public void PrintOrderInfo(Order order) {

            Console.WriteLine($"\nOrder ID : {order.OrderID}");
            Console.WriteLine($"Date     : {order.OrderDate}");
            Console.WriteLine($"Customer Name : {order.Customer.Name}");

            Console.WriteLine("*** Order Items ****\n");

            foreach (OrderItem item in order.OrderItems) {

                Console.WriteLine($"Product ID   : {item.ProductID}");
                Console.WriteLine($"Product Name : {item.ProductName}");
                Console.WriteLine($"Unit Price   : {item.UnitPrice}");
                Console.WriteLine($"Unit Quantity: {item.Quantity}\n");
            }



        }
    }
}
