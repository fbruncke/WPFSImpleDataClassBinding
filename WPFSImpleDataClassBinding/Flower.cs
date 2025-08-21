using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WPFSImpleDataClassBinding
{
    class Flower : Bindable
    {
        private double height;

        public double Heigth
        {
            get { return height; }
            set { height = value;
                propertyIsChanged();
            }
        }

    }
}
