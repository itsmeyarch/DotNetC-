namespace Inheritance
{
    internal class Animal
    {
        private static int _nextId = 0;

        protected readonly int _id;

        public string Name { get; set; }
        public int Age { get; set; }

        public Animal()
        {
            _id = _nextId++;
        }

        public Animal(string name, int age) { Name = name; Age = age; _id = _nextId++; }

        public void MakeSound()
        {

            Console.WriteLine("Abstract animal makes abstract sound");
        }

        public override string ToString()
        {
            return $"{Name} {Age}";
        }
    }
}