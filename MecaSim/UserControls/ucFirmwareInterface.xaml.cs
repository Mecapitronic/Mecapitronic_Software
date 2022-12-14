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

namespace MecaSim.UserControls
{
    /// <summary>
    /// Logique d'interaction pour ucFirmwareInterface.xaml
    /// </summary>
    public partial class ucFirmwareInterface : UserControl
    {
        public ucFirmwareInterface()
        {
            InitializeComponent();
        }

        private void OnOff_Checked(object sender, RoutedEventArgs e)
        {
            MecaSim.Classes.FirmwareRobot.InitDsPIC();
        }

        private void OnOff_Unchecked(object sender, RoutedEventArgs e)
        {
            
        }

        private void Start_Checked(object sender, RoutedEventArgs e)
        {
            
        }

        private void Start_Unchecked(object sender, RoutedEventArgs e)
        {
            
        }
    }
}
