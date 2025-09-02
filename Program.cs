namespace OOP_Activity
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter animal name: ");
            string animalName = Console.ReadLine();

            Console.WriteLine("Enter animal species: ");
            string animalSpecies = Console.ReadLine();

            Console.WriteLine("Enter animal noise: ");
            string animalNoise = Console.ReadLine();




            Animal newAnim2 = new Animal(animalSpecies, animalName, animalNoise);
            Console.WriteLine($"Name of animal is: {newAnim2.Name}");
            newAnim2.makeNoise();
        }
    }
}
