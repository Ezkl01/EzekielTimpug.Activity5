using System;

namespace HierarchicalMenuApp
{
    class Program
    {
        static void Main(string[] args)
        {
            char choice = ' ';
            bool exit = false;

            // Loop for the main menu
            while (!exit)
            {
                // Display the main menu
                Console.WriteLine();
                Console.WriteLine("Welcome to the Computer Hardware Menu!");
                Console.WriteLine();
                Console.WriteLine("Please choose a category:");
                Console.WriteLine("a. CPU");
                Console.WriteLine("b. Memory (RAM)");
                Console.WriteLine("c. Storage");
                Console.WriteLine("d. Exit");   

                // Get user input
                choice = char.ToLower(Console.ReadKey().KeyChar);
                Console.WriteLine(); // Move to the next line

                // Process the main menu selection
                if (choice == 'a')
                {
                    // CPU Submenu
                    Console.WriteLine("CPU Options:");
                    Console.WriteLine();
                    Console.WriteLine("a. Intel");
                    Console.WriteLine("b. AMD");
                    Console.WriteLine("c. Back to main menu");

                    // Get user input
                    choice = char.ToLower(Console.ReadKey().KeyChar);
                    Console.WriteLine(); // Move to the next line

                    if (choice == 'a')
                    {
                        Console.WriteLine();
                        Console.WriteLine("You chose Intel CPUs.");
                        Console.WriteLine();
                    }
                    else if (choice == 'b')
                    {
                        Console.WriteLine();
                        Console.WriteLine("You chose AMD CPUs.");
                        Console.WriteLine();
                    }
                    else if (choice == 'c')
                    {
                        // Return to the main menu
                        continue;
                    }
                    else
                    {
                        Console.WriteLine();
                        Console.WriteLine("Invalid selection, please try again.");
                        Console.WriteLine();
                    }
                }
                else if (choice == 'b')
                {
                    // Memory Submenu
                    Console.WriteLine();
                    Console.WriteLine("Memory (RAM) Options:");
                    Console.WriteLine();
                    Console.WriteLine("a. DDR4");
                    Console.WriteLine("b. DDR5");
                    Console.WriteLine("c. Back to main menu");

                    // Get user input
                    choice = char.ToLower(Console.ReadKey().KeyChar);
                    Console.WriteLine(); // Move to the next line

                    if (choice == 'a')
                    {
                        Console.WriteLine();
                        Console.WriteLine("You chose DDR4 RAM.");
                        Console.WriteLine();
                    }
                    else if (choice == 'b')
                    {
                        Console.WriteLine();
                        Console.WriteLine("You chose DDR5 RAM.");
                        Console.WriteLine();
                    }
                    else if (choice == 'c')
                    {
                        // Return to the main menu
                        continue;
                    }
                    else
                    {
                        Console.WriteLine();
                        Console.WriteLine("Invalid selection, please try again.");
                        Console.WriteLine();
                    }
                }
                else if (choice == 'c')
                {
                    // Storage Submenu
                    Console.WriteLine();
                    Console.WriteLine("Storage Options:");
                    Console.WriteLine();
                    Console.WriteLine("a. HDD");
                    Console.WriteLine("b. SSD");
                    Console.WriteLine("c. Back to main menu");

                    // Get user input
                    choice = char.ToLower(Console.ReadKey().KeyChar);
                    Console.WriteLine(); // Move to the next line

                    if (choice == 'a')
                    {
                        Console.WriteLine();
                        Console.WriteLine("You chose HDD storage.");
                        Console.WriteLine();
                    }
                    else if (choice == 'b')
                    {
                        Console.WriteLine();
                        Console.WriteLine("You chose SSD storage.");
                        Console.WriteLine();
                    }
                    else if (choice == 'c')
                    {
                        // Return to the main menu
                        continue;
                    }
                    else
                    {
                        Console.WriteLine();
                        Console.WriteLine("Invalid selection, please try again.");
                        Console.WriteLine();
                    }
                }
                else if (choice == 'd')
                {
                    // Exit the program
                    Console.WriteLine();
                    Console.WriteLine("Exiting the program...");
                    Console.WriteLine();
                    exit = true;
                }
                else
                {
                    // Invalid input, repeat the loop
                    Console.WriteLine();
                    Console.WriteLine("Invalid selection, please try again.");
                    Console.WriteLine();
                }
            }
        }
    }
}
