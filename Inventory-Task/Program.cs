namespace ConsoleApp22
{
    internal class Program
    {
        static void Main(string[] args)
        {
           
            static void Main(string[] args)
            {
                
                Inventory<Product> products = new Inventory<Product>();

                Product p1 = new Product("Phone", 1200);
                Product p2 = new Product("Laptop", 2500);
                Product p3 = new Product("Tablet", 800);

                products.AddItem(p1);
                products.AddItem(p2);
                products.AddItem(p3);

                products.RemoveItem(p2);

                Console.WriteLine("Products:");
                products.GetAllItems();

                Console.WriteLine("Tapılan:");
                Console.WriteLine(products.FindByIndex(0));

                Console.WriteLine("----------------");

               
                Inventory<User> users = new Inventory<User>();

                User u1 = new User("Ali", 20);
                User u2 = new User("Veli", 25);
                User u3 = new User("Aysel", 22);

                users.AddItem(u1);
                users.AddItem(u2);
                users.AddItem(u3);

                Console.WriteLine("Users:");
                users.GetAllItems();

                Console.WriteLine("Tapılan:");
                Console.WriteLine(users.FindByIndex(1));
            }
        }
    }
    }

