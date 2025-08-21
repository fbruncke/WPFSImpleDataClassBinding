using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WPFSImpleDataClassBinding
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Car m_Car = new Car();
        private Flower _Flower = new Flower();


        public MainWindow()
        {
            _Flower.Heigth = 100;
            this.DataContext = _Flower;

            //this.DataContext = m_Car;
            InitializeComponent();
            
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

            _Flower.Heigth = 200;
            //m_Car.Wheels = m_Car.Wheels + 1;

            //lbNotBound.Content = m_Car.Wheels;
        }
    }
}
