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
using System.IO;
using System.IO.Ports;

namespace MecaSim.UserControls
{
    /// <summary>
    /// Logique d'interaction pour ucSerialCom.xaml
    /// </summary>
    public partial class ucSerialCom : UserControl
    {
        private SerialPort _portSerie;
        public ucSerialCom()
        {
            InitializeComponent();
            _portSerie = new SerialPort();
        }
    }
}
