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
    /// Logique d'interaction pour ucVertex.xaml
    /// </summary>
    public partial class ucVertex : UserControl, INotifyPropertyChanged
    {
        public static readonly int MAX_VERTEX = 32;
        public static int IDhover = -1;
        private bool[] adjacency;
        private string adjacencyStr= "";

        #region INotifyPropertyChanged members
        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion

        public ucVertex()
        {
            InitializeComponent();
            myVertex.DataContext = this;
            adjacency = new bool[MAX_VERTEX];
        }

        private int id = 0;
        public int ID
        {
            get { return id; }
            set { id = value; text.Text = value.ToString(); OnPropertyChanged("ID"); }
        }

        private int zIndex = 0;
        public int ZIndex
        {
            get { return zIndex; }
            set { zIndex = value; Canvas.SetZIndex(this, zIndex); OnPropertyChanged("ZIndex"); }
        }

        #region MapCoordinates
        private double _x = 0;
        public double Xpixel
        {
            get { return _x; }
            set
            {
                _x = value;
                Canvas.SetLeft(this, Xpixel);
                OnPropertyChanged("Xpixel");
                OnPropertyChanged("Xmm");
            }
        }
        public double Xmm
        {
            get
            {
                return (Xpixel + (int)this.Width / 2) * GlobalFunctions.PixelToMM();
            }
            set
            {
                Xpixel = value * GlobalFunctions.MMToPixel() - (int)this.Width / 2;
                OnPropertyChanged("Xmm");
            }
        }

        private double _y = 0;
        public double Ypixel
        {
            get { return _y; }
            set
            {
                _y = value;
                Canvas.SetTop(this, Ypixel);
                OnPropertyChanged("Ypixel");
                OnPropertyChanged("Ymm");
            }
        }
        public double Ymm
        {
            get
            {
                return (((Canvas)this.Parent).Height - Ypixel - (int)this.Width / 2) * GlobalFunctions.PixelToMM();
            }
            set
            {
                Ypixel = ((Canvas)this.Parent).Height - ((value * GlobalFunctions.MMToPixel()) + (int)this.Width / 2);
                OnPropertyChanged("Ymm");
            }
        }
        #endregion

        private void myVertex_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if(ucVertex.IDhover == id)
                ucVertex.IDhover = -1;
            else
                ucVertex.IDhover = id;
        }

        private void myVertex_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (ucVertex.IDhover == 255)
                ucVertex.IDhover = -1;
            else
                ucVertex.IDhover = 255;
        }

        public void UpdateAdjacency(ulong adjacency)
        {
            for (int i = 0; i < MAX_VERTEX; i++)
            {
                this.adjacency[i] = false;
            }

            char[] ch = Convert.ToString((long)adjacency, 2).ToCharArray();
            adjacencyStr = Convert.ToString((long)adjacency, 2);

            for (int i = 0; i < ch.Length; i++)
            {
                this.adjacency[i] = ch[ch.Length - i - 1] == '1';
            }
        }

        public bool IsAdjacentTo(int id)
        {
            return adjacency[id];
        }
        

        public string GetAdjacency()
        {
            return adjacencyStr;
        }
    }
}
