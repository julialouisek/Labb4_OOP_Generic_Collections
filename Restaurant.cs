using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb4_OOP_Generic_Collections
{
    internal class Restaurant
    {
        List<MenuItem> Menu = new List<MenuItem>();

        Queue<Order> orderQueue = new Queue<Order>();

        public void AddToMenu(MenuItem menuItem)
        {
            Menu.Add(menuItem);
            Console.WriteLine($"{menuItem.Name} har lagts till i menyn.");
        }

        public void ShowMenu()
        {
            Console.WriteLine("-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-\n");
            Console.WriteLine("Meny:\n");
            foreach (var item in Menu)
            {
                Console.WriteLine($"{item.ToString()}");
            }


        }

        //add order to queue
        public void CreateOrder(Order order)
        {
            orderQueue.Enqueue(order); // enqueue = add order to the back of the queue (FIFO) = first in first out
            Console.WriteLine($"Beställning nr {order.OrderId} har lagts till.");
        }

        //handle (remove) first order in queue
        public void HandleOrder()
        {
            if (orderQueue.Count == 0)
            {
                Console.WriteLine("Det finns inga väntande ordrar i kön just nu.");
                return;
            }

            Order handleOrder = orderQueue.Dequeue();
            Console.WriteLine($"Order {handleOrder.OrderId} färdig.");
        }

        //show orders in queue
        public void ShowOrders()
        {
            Console.WriteLine("-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-\n");
            Console.WriteLine("Aktuella beställningar:");

            if (orderQueue.Count == 0)
            {
                Console.WriteLine("Det finns inga aktuella beställningar.");
                return;
            }
            foreach (Order order in orderQueue)
            {
                order.PrintOrder();
            }
        }

        //show next order (without removing)
        public void ShowNextOrder()
        {
            if (orderQueue.Count == 0)
            {
                Console.WriteLine("Det finns inga väntande ordrar i kön just nu.");
                return;
            }

            Console.WriteLine("Nästa order i kön:");
            Order nextOrder = orderQueue.Peek(); //shows first order without removing
            nextOrder.PrintOrder();
        }

        public void ShowOrderCount()
        {
            Console.WriteLine($"Det är {orderQueue.Count} ordrar i kön.\n");
        }
    }
}
