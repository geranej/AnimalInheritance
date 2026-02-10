using System;

namespace Inheritance
{

    // base Class 
    class Animal
    {
        private string name; // only accessible within this class
        protected string type; //accessible from derived classes
        public string color;  // accessible from any class

        public void setName(string name)
        {
            this.name = name;
        }
        public virtual string getName()
        {
            return this.name;
        }
        public void setType(string type)
        {
            this.type = type;
        }
        public virtual string getType()
        {
            return this.type;
        }
    }

   class Fish : Animal
    {
        public string? species;
        public string? habitat;
        protected double length;
        public void setLength(double length)
        {
            this.length = length;
        }
        public virtual double getLength()
        {
            return length;
        }
        public override string getName()
        {
            return base.getName();
        }

        public override string getType()
        {
            return type;
        }

    }

    class Program
    {
        static void Main(string[] args)
        {
            Animal fred = new Animal();
            fred.setName("Fred");
            fred.setType("Bear");
            fred.color = "Brown";

            Fish freewilly = new Fish();
            freewilly.setName("Liberated William");
            freewilly.setType("kind of Whale I think.");
            freewilly.color = "Blue";
            freewilly.habitat = "Saltwater Ocean";
            freewilly.species = "Orca Whale";
            freewilly.setLength(12.51);

            Console.WriteLine($"My name is {fred.getName()}. I am a {fred.color} {fred.getType()}.");
            Console.WriteLine();
            Console.WriteLine($"My name is {freewilly.getName()}. \n " +
             $"I am a {freewilly.getType()}, specifically a {freewilly.color} {freewilly.species}." +
             $" \n I live in a {freewilly.habitat}, and I am {freewilly.getLength()} meters long.");
        }

    }
}

