using System.Security.Cryptography.X509Certificates;
//Julia Kaspersson SUT25 Lab4_OOP
namespace Labb4_OOP_Generic_Collections
{
    internal class Program
    {
        static void Main(string[] args)
        
        {

            //restaurant header
            Restaurant Ichigo = new Restaurant();
            Console.WriteLine("-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-");
            Console.WriteLine("-*-*-*-*-*-*-RESTAURANG ICHIGO-*-*-*-*-*-*-");
            Console.WriteLine("-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-\n");
            Console.WriteLine(" __   ___.--'_`.     .'_`--.___   __\r\n ( _`.'. -   'o` )   ( 'o`   - .`.'_ )\r\n _\\.'_'      _.-'     `-._      `_`./_\r\n( \\`. )    //\\`         '/\\\\    ( .'/ )\r\n \\_`-'`---'\\\\__,       ,__//`---'`-'_/\r\n  \\`        `-\\         /-'        '/\r\n   `                               '   ");
            Console.WriteLine("-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-");

            //adds 4 dishes to menu
            MenuItem Mochi = new MenuItem(1, "Mochi", 50);
            Ichigo.AddToMenu(Mochi);

            MenuItem Daifuku = new MenuItem(2, "Daifuku", 65);
            Ichigo.AddToMenu(Daifuku);

            MenuItem Okonomiyaki = new MenuItem(3, "Okonomiyaki", 100);
            Ichigo.AddToMenu(Okonomiyaki);

            MenuItem Matcha = new MenuItem(4, "Matcha", 45);
            Ichigo.AddToMenu(Matcha);


            //prints out menu
            Ichigo.ShowMenu();

            //creates 3 orders with at least 2 dishes in each and adds to queue
            //order 1: matcha + mochi, table 5

            List<MenuItem> order1Items = new List<MenuItem>
            {
                Matcha,
                Mochi
            };

            Console.WriteLine("-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-");
            Order order1 = new Order(order1Items, 5);

            Ichigo.CreateOrder(order1);

            //order 2: matcha + okonomiyaki + mochi, table 9
            List<MenuItem> order2Items = new List<MenuItem>
            {
                Matcha,
                Okonomiyaki,
                Mochi
            };

            Order order2 = new Order(order2Items, 9);
            Ichigo.CreateOrder(order2);

            //order 3: daifuku + matcha, table 11
            List<MenuItem> order3Items = new List<MenuItem>
            {
                Daifuku,
                Matcha
            };

            Order order3 = new Order(order3Items, 11);
            Ichigo.CreateOrder(order3);



            //shows all active orders
            Ichigo.ShowOrders();

            //shows every order in queue
            Ichigo.ShowOrderCount();

            //shows next order in queue
            Ichigo.ShowNextOrder();

            //handle order
            Ichigo.HandleOrder();

            Console.ReadLine();

        }
    }
}
