namespace inventory_mangment_system
{


    internal class Program
    {
        static string[,] inventory = new string[100, 3];
        static int productcounter = 0;
        static void Main(string[] args)
        {
            //Add product
            //update product
            //view product(id, name, price, quantity)
            //delete product
            //Exit
            Console.WriteLine("Welcome to the Inventory Management System");
            while (true)
            {


                string[] options = { "Add product", "Update product", "View product", "Delete product", "Exit" };
                for (int i = 0; i < options.Length; i++)
                {
                    Console.WriteLine($"{i + 1}. {options[i]}");
                }
                Console.WriteLine("Please select an option (1-5):");
                int option = Convert.ToInt32(Console.ReadLine());
                switch (option)
                {
                    case 1:
                        AddProduct();
                        Console.WriteLine("Add product selected");

                        break;
                    case 2:
                        UpdateProduct();
                        Console.WriteLine("Update product selected");
                        break;
                    case 3:
                        ViewProduct();
                        Console.WriteLine("View product selected");
                        break;
                    case 4:
                        DeleteProduct();
                        Console.WriteLine("Delete product selected");
                        break;
                    case 5:
                        Environment.Exit(0);
                        break;
                    default:
                        Console.WriteLine("Invalid option selected");
                        break;
                }
            }

        }
        static void AddProduct()
        {
            Console.WriteLine("Enter product name:");
            string name = Console.ReadLine();
            Console.WriteLine("Enter product price:");
            decimal price = Convert.ToDecimal(Console.ReadLine());
            Console.WriteLine("Enter product quantity:");
            int quantity = Convert.ToInt32(Console.ReadLine());
            //Add product
            inventory[productcounter, 0] = name;
            inventory[productcounter, 1] = price.ToString();
            inventory[productcounter, 2] = quantity.ToString();
            productcounter++;
        }
        static void UpdateProduct()
        {
            Console.WriteLine("Enter product id:");
            int productId = Convert.ToInt32(Console.ReadLine());

            if (productId < 0 || productId >= productcounter)
            {
                Console.WriteLine("Product not found.");
                return;
            }

            Console.WriteLine("Enter new product name:");
            string name = Console.ReadLine();
            Console.WriteLine("Enter new product price:");
            decimal price = Convert.ToDecimal(Console.ReadLine());
            Console.WriteLine("Enter new product quantity:");
            int quantity = Convert.ToInt32(Console.ReadLine());

            inventory[productId, 0] = name;
            inventory[productId, 1] = price.ToString();
            inventory[productId, 2] = quantity.ToString();

            Console.WriteLine("Product updated successfully.");
        }

        static void DeleteProduct()
        {
            Console.WriteLine("Enter product id:");
            int productId = Convert.ToInt32(Console.ReadLine());

            if (productId < 0 || productId >= productcounter)
            {
                Console.WriteLine("Product not found.");
                return;
            }


            for (int i = productId; i < productcounter - 1; i++)
            {
                inventory[i, 0] = inventory[i + 1, 0];
                inventory[i, 1] = inventory[i + 1, 1];
                inventory[i, 2] = inventory[i + 1, 2];
            }

            inventory[productcounter - 1, 0] = null;
            inventory[productcounter - 1, 1] = null;
            inventory[productcounter - 1, 2] = null;
            productcounter--;

            Console.WriteLine("Product deleted successfully.");
        
        }
            static void ViewProduct()
            {
                Console.WriteLine("Enter product id:");
                int id = Convert.ToInt32(Console.ReadLine());
                if (id < 0 || id >= productcounter)
                {
                    Console.WriteLine("Invalid product id.");
                    return;
                }
                Console.WriteLine($"Product ID: {id}");
                Console.WriteLine($"Name: {inventory[id, 0]}");
                Console.WriteLine($"Price: {inventory[id, 1]}");
                Console.WriteLine($"Quantity: {inventory[id, 2]}");
            }
        }
    }

