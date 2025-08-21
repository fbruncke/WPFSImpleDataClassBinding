using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace WPFSImpleDataClassBinding
{
    public class Car : INotifyPropertyChanged
    {
        #region constructors
        public Car()
        { }

        public Car(int Wheels)
        {
            this.Wheels = Wheels;
        }
        #endregion

        #region getters/setters
        private int wheels =4;

        public int Wheels
        {
            get { return wheels; }
            set
            {
                wheels = value;
                //CalcBMI();
                propertyIsChanged();

            }
        } 

        private String brand;

        public String Brand 
        {
            get { return brand; }
            set { brand = value;
                propertyIsChanged();
            }
        }



        private void CalcBMI()
        {
            this.BMIVal = wheels + 10;
        }

        private int bMIVal;

        public int BMIVal
        {
            get { return bMIVal; }
            set {             
                
                bMIVal = value; }
        }
        #endregion


        public event PropertyChangedEventHandler PropertyChanged;

        private void propertyIsChanged([CallerMemberName] string memberName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(memberName));
        }

    }
}
