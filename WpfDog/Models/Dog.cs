using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfDog.Models
{
    public class Dog
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public int Weight { get; set; }

        public string Sound { get; set; }

        public Dog() {
            this.Age = 1;
            this.Weight = 2;
            this.Name = "Fido";
            this.Sound = "Woof!";
        }   

        public string Bark()
        {
            return this.Sound;
        }

        public string About()
        {
            return $"{this.Name} is {this.Age} years old and weighs {this.Weight}. Its bark sound like {this.Bark()}";

        }


    }
}
