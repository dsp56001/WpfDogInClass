using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using WpfDog.Models;

namespace WpfDog.ViewModels
{
    public class DogViewModel : INotifyPropertyChanged
    {

        Dog dog;

        public DogViewModel(Dog d) 
        { 
            this.dog = d;
        }

        public string Age
        {
            get
            {
                return dog.Age.ToString();
            }
        }

        public string Weight
        {
            get
            {
                return dog.Weight.ToString();
            }
        }

        public string About
        {
            get { return this.dog.About(); }
        }

        public string Name
        {
            get
            {
                return dog.Name;
            }
            set
            {
                if (Name != value)
                {
                    dog.Name = value;
                    //OLD way
                    //RaisePropertyChanged("Name");
                    //New way PropertyName is optional
                    RaisePropertyChanged();

                    //Also update About?
                    RaisePropertyChanged("About");

                }

                
            }

           
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void RaisePropertyChanged([CallerMemberName] string propertyName = "")
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
}
