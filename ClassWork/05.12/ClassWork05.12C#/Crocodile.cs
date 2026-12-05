namespace Inheritance
{
    internal class Crocodile : Animal
    {
        public double BiteForce { get; set; }

        public Crocodile() { }

        public Crocodile(string name , int age , double biteforce ) : base(name,age)
        {
            BiteForce = biteforce;
        }

        public override void MakeSound()
        {
            Console.WriteLine("Raaaaaar");
        }

        public override string ToString()
        {
            return $"{base.ToString()} {BiteForce} N";
        }
    }
}
