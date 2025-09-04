using System;
using System.Collections.Generic;

namespace CreatureExample
{
    // Base class
    public class Creature
    {
        public string Name { get; set; }
        public string Type { get; set; }
        public int Health { get; set; }
        public int Strength { get; set; }

        public Creature(string name, string type, int health, int strength)
        {
            Name = name;
            Type = type;
            Health = health;
            Strength = strength;
        }

        public virtual void Attack()
        {
            Random rand = new Random();
            int attackUnits = rand.Next(0, Strength);
            Console.WriteLine($"{Name} attacks with {attackUnits} units of strength");
            Strength -= attackUnits;
        }

        public void TakeDamage(int damage)
        {
            Health -= damage;
            Console.WriteLine($"{Name} takes {damage} damage. Remaining health: {Health}");
        }

        public virtual void IncreaseHealth(int amount)
        {
            Health += amount;
            Console.WriteLine($"{Name}'s health increased by {amount}. New health: {Health}");
        }
        public void DisplayInfo()
        {
            Console.WriteLine($"Name: {Name}, Type: {Type}, Health: {Health}, Strength: {Strength}");
        }
    }

 
    class Program
    {
        static void Main()
        {
            Creature? creature = null;
            int selection = Menu();
            while (selection != 6)
            {
                string input;
                switch (selection)
                {
                    case 1:
                        Console.Write("Creature name: ");
                        string name = ValidateString(Console.ReadLine());
                        Console.Write("Creature type: ");
                        string type = ValidateString(Console.ReadLine());
                        Console.Write("Creature health (1-99): ");
                        input = Console.ReadLine();
                        int health;
                        while (!int.TryParse(input, out health) || health < 0 || health > 100)
                        {
                            Console.Write("Invalid input. Please enter a non-negative integer for health that is less than 100: ");
                            input = Console.ReadLine();
                        }
                        Console.Write("Creature strength (1-49): ");
                        input = Console.ReadLine();
                        int strength;
                        while (!int.TryParse(input, out strength) || strength < 0 || strength > 50)
                        {
                            Console.Write("Invalid input. Please enter a non-negative integer for strength that is less than 50: ");
                            input = Console.ReadLine();
                        }
                        creature = new Creature(name, type, health, strength);
                        break;

                    case 2:
                        if (creature == null )
                        {
                            Console.WriteLine("No creature created yet.");
                            break;
                        }
                        else 
                        {
                            creature.Attack();
                            break;
                        }

                    case 3:
                        if (creature == null)
                        {
                            Console.WriteLine("No creature created yet.");
                            break;
                        }
                        Console.Write("Enter damage amount: ");
                        input = Console.ReadLine();
                        int damage;
                        while (!int.TryParse(input, out damage) || damage < 0)
                        {
                            Console.Write("Invalid input. Please enter a non-negative integer for damage: ");
                            input = Console.ReadLine();
                        }
                        creature.TakeDamage(damage);
                        break;
                    case 4:
                        if (creature == null)
                        {
                            Console.WriteLine("No creature created yet.");
                            break;
                        }
                        Console.Write("Enter health increase amount: ");
                        input = Console.ReadLine();
                        int increase;
                        while (!int.TryParse(input, out increase) || increase < 0)
                        {
                            Console.Write("Invalid input. Please enter a non-negative integer for health increase: ");
                            input = Console.ReadLine();
                        }
                        creature.IncreaseHealth(increase);
                        break;
                    case 5:
                        Console.Clear();
                        if (creature == null)
                        {
                            Console.WriteLine("No creature created yet.");
                            break;
                        }
                        creature.DisplayInfo();
                        break;
                    default:
                        Console.WriteLine("Invalid selection.");
                        break;
                }
                selection = Menu();
            }

        }
        static int Menu()
        {
            Console.WriteLine("Menu:");
            Console.WriteLine("1. Create Creature");
            Console.WriteLine("2. Attack");
            Console.WriteLine("3. Take Damage");
            Console.WriteLine("4. Increase Health");
            Console.WriteLine("5. Display Info");
            Console.WriteLine("6. Exit");
            Console.Write("Choose an option: ");
            string choice = Console.ReadLine();
            int result;
            while (!int.TryParse(choice, out result) || result < 1 || result > 6)
            {
                Console.Write("Invalid input. Please enter a number between 1 and 6: ");
                choice = Console.ReadLine();
            }
            return result;
        }
        static string ValidateString(string input)
        {
            while (string.IsNullOrWhiteSpace(input))
            {
                Console.Write("Input cannot be empty. Please enter a valid string: ");
                input = Console.ReadLine();
            }
            return input;
        }
    }
}
