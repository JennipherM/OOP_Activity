using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Activity
{
    internal class Animal
    {
        private string name;
        private string species;
        private string description;
        private string noise;


        public Animal()
        {
            name = "Unknown";
            species = "None Specified";
            noise = "Awoo";
        }

        public Animal(string mySpecies)
        {
            species = mySpecies;
            noise = "Awoo";
        }

        public Animal(string mySpecies, string myName)
        {
            species = mySpecies;
            name = myName;
            noise = "Awoo";
        }
        public Animal(string mySpecies, string myName, string myNoise)
        {
            species = mySpecies;
            name = myName;
            noise = myNoise;
        }

        public string Species
        {
            get { return species; }
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public void makeNoise()
        {
            Console.WriteLine(noise);
        }
    }
}
