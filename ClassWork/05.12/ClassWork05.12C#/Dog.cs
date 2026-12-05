namespace Inheritance
{
    internal class Dog : Animal
    {
        public string Breed {  get; set; }

        public Dog() { }

        public Dog(string name , int age, string breed) :base(name , age) 
        {
            Breed = breed;
        }

        public override void MakeSound()
        {
            Console.WriteLine("Baar");
        }


        public override string ToString()
        {
            return $"{_id} { base.ToString()} {Breed}";
        }
    }
}
