namespace Inheritance
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Animal crocodile = new Crocodile()
            {
                Name = "Anton",
                Age = 3,
                BiteForce = 20
            };

            //crocodile.MakeSound();

            //((Crocodile)crocodile).MakeSound();

            Dog dog = crocodile as Dog;
            
            if (dog == null) 
            {
                Console.WriteLine("This is not a dog!");
            }
        }
    }
}