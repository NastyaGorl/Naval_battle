using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nacclegovania
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dog dog = new Dog("Bobik", "maltipu");
            dog.Eat();
            dog.Bark();
        }
    }
    class Animal 
    {
        public string Name;
        public Animal(string name) 
        {
            Name = name;
            Console.WriteLine("Class Animal constructor with parametr");
        }
        public void Eat() 
        {
            Console.WriteLine($"{Name} ест");
        }
    }
    class Dog : Animal 
    {
        public string Breed;
        public Dog(string name, string breed) : base(name) 
        {
            Console.WriteLine("Class Dog constructor");
        }
        public void Bark() 
        {
            Console.WriteLine($"{Name} гавкает");
        }
    }
}
