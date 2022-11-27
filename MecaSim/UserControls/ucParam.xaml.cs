using System;
using System.Collections.Generic;
using System.ComponentModel;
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
    /// Logique d'interaction pour UserControl1.xaml
    /// </summary>
    public partial class ucParam : UserControl, INotifyPropertyChanged
    {
        #region INotifyPropertyChanged members
        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(String info)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(info));
            }
        }
        #endregion

        #region Public Properties
        public static readonly DependencyProperty ValeurProperty =
              DependencyProperty.Register("Valeur", typeof(int), typeof(ucParam));
        public int Valeur
        {
            get { return (int)GetValue(ValeurProperty); }
            set { SetValue(ValeurProperty, value); }
        }

        public static readonly DependencyProperty TxtAvantProperty =
              DependencyProperty.Register("TxtAvant", typeof(string), typeof(ucParam));
        public string TxtAvant
        {
            get { return (string)GetValue(TxtAvantProperty); }           
            set { SetValue(TxtAvantProperty, value); }
        }

        public static readonly DependencyProperty TxtApresProperty =
              DependencyProperty.Register("TxtApres", typeof(string), typeof(ucParam));
        public string TxtApres
        {
            get { return (string)GetValue(TxtApresProperty); }
            set { SetValue(TxtApresProperty, value); }
        }

        public static readonly DependencyProperty TxtAvantTopProperty =
              DependencyProperty.Register("TxtAvantTop", typeof(bool), typeof(ucParam), new PropertyMetadata(false));
        public bool TxtAvantTop
        {
            get { return (bool)GetValue(TxtAvantTopProperty); }
            set { SetValue(TxtAvantTopProperty, value); }
        }
        #endregion

        public ucParam()
        {
            InitializeComponent();
            //Déclaration du DataContext
            spParam.DataContext = this;
        }
    }
}
