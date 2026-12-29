using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Serialization.Challenge_4__Classes {

    [Serializable]
    public class Order {

        public int OrderID { get; set; }
        public DateTime OrderDate { get; set; }
        public Customer Customer { get; set; }
        public List<OrderItem> OrderItems { get; set; }


        public Order(int orderID, DateTime orderDate, Customer customer, List<OrderItem> orderItems) {

            this.OrderID = orderID;
            this.OrderDate = orderDate;
            this.Customer = customer;
            this.OrderItems = orderItems;
        }

        public Order() {

        }
    }
}
