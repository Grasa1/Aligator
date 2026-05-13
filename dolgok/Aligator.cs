using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dolgok
{
    public class Aligator
    {
        public string name { get; set; }
        public int age { get; set; }
        public double length { get; set; }
        public string color { get; set; }
        public string species { get; set; }
        public double weight { get; set; }
        public int foodLevel { get; set; }


        public Aligator()
        {

        }
        public Aligator(string name, int age, double length, string color, string species, double weight, int foodLevel)
        {
            this.name = name;
            this.age = age;
            this.length = length;
            this.color = color;
            this.species = species;
            this.weight = weight;
            this.foodLevel = foodLevel;
        }
        public Aligator(string[] data)
        {
            this.name = data[0];
            this.age = int.Parse(data[1]);
            this.length = double.Parse(data[2]);
            this.color = data[3];
            this.species = data[4];
            this.weight = double.Parse(data[5]);
            this.foodLevel = int.Parse(data[6]);

        }
        public override string ToString()
        {
            return $"Name: {name} | age: {age} | length: {length} | color: {color} | species: {species} | weight: {weight} |foodlevel: {foodLevel}";
        } 
        public void Adopt(string name) 
        {
        
        }
        public int Fight(Aligator opponent)
        {
            
        }
        public void Feed()
        {

        }
    }
}
