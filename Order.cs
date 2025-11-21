using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb4_OOP_Generic_Collections
{
    internal class Order
    {
        //in this class we use private fields
        static int orderIdCounter = 1;
        private int _orderId;
        private List<MenuItem> _orderItems;
        private int _tableNumber;

        public Order(List<MenuItem> orderItems, int tableNumber)
        {
            //automatic creation of id
            _orderId = orderIdCounter;
            orderIdCounter++;
            _orderItems = orderItems;
            _tableNumber = tableNumber;
        }

        //public properties because of private fields 
        public int OrderId => _orderId;
        public int TableNumber => _tableNumber;
        public List<MenuItem> OrderItems => _orderItems;

        public decimal CalculateTotal()
        {
            decimal sum = 0;
            foreach (var item in _orderItems)
            {
                sum += item.Price;
            }
            return sum;
        }

        public void PrintOrder()
        {
            Console.WriteLine($"Order {_orderId}:");
            foreach (var item in _orderItems)
            {
                Console.WriteLine($"1 st {item.Name}");
            }

            Console.WriteLine($"Summa: {CalculateTotal():0.00} kr");
            Console.WriteLine($"Till bord nummer {TableNumber}\n");
        }
    }
}
