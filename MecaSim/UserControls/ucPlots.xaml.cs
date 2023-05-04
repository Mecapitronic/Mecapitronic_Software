using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace MecaSim.UserControls
{
    /// <summary>
    /// Interaction logic for ucPlots.xaml
    /// </summary>
    public partial class ucPlots : UserControl, INotifyPropertyChanged
    {
        #region INotifyPropertyChanged members
        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion

        public Dictionary<String, ScottPlot.WpfPlot> wpfPlotList;
        public Dictionary<String,int> wpfPlotCountX;
        private DispatcherTimer _renderTimer;

        public ucPlots()
        {
            InitializeComponent();
            
            wpfPlot1.Plot.AddSignal(ScottPlot.DataGen.Sin(51, 2), color: System.Drawing.Color.Blue);
            wpfPlot2.Plot.AddSignal(ScottPlot.DataGen.Cos(51, 2), color: System.Drawing.Color.Red);
            wpfPlot3.Plot.AddSignal(ScottPlot.DataGen.Cos(51, 2), color: System.Drawing.Color.Yellow);
            wpfPlot4.Plot.AddSignal(ScottPlot.DataGen.Cos(51, 2), color: System.Drawing.Color.Green);
            wpfPlot5.Plot.AddSignal(ScottPlot.DataGen.Cos(51, 2), color: System.Drawing.Color.Orange);
            wpfPlot6.Plot.AddSignal(ScottPlot.DataGen.Cos(51, 2), color: System.Drawing.Color.Violet);
            
            wpfPlotList = new Dictionary<string, ScottPlot.WpfPlot>();
            wpfPlotList.Add("Position1", wpfPlot1);
            wpfPlotList.Add("Vitesse1", wpfPlot2);
            wpfPlotList.Add("Acceleration1", wpfPlot3);
            wpfPlotList.Add("Position2", wpfPlot4);
            wpfPlotList.Add("Vitesse2", wpfPlot5);
            wpfPlotList.Add("Acceleration2", wpfPlot6);

            wpfPlotCountX = new Dictionary<string, int>();
            wpfPlotCountX.Add("Position1", 0);
            wpfPlotCountX.Add("Vitesse1", 0);
            wpfPlotCountX.Add("Acceleration1", 0);
            wpfPlotCountX.Add("Position2", 0);
            wpfPlotCountX.Add("Vitesse2", 0);
            wpfPlotCountX.Add("Acceleration2", 0);


            // create a separate timer to update the GUI
            _renderTimer = new DispatcherTimer();
            _renderTimer.Interval = TimeSpan.FromMilliseconds(100);
            _renderTimer.Tick += Render;
            //_renderTimer.Start();

            /*
            foreach (var plot in wpfPlotList)
            {
                plot.Value.Plot.Title(plot.Key);
                plot.Value.Refresh();
                foreach (var plot2 in wpfPlotList)
                {
                    plot.Value.Configuration.AddLinkedControl(plot2.Value); // update plot 1 when plot 2 changes
                }
            }
            */
            wpfPlot1.Configuration.AddLinkedControl(wpfPlot4);
            wpfPlot4.Configuration.AddLinkedControl(wpfPlot1);

            wpfPlot2.Configuration.AddLinkedControl(wpfPlot5);
            wpfPlot5.Configuration.AddLinkedControl(wpfPlot2);

            wpfPlot3.Configuration.AddLinkedControl(wpfPlot6);
            wpfPlot6.Configuration.AddLinkedControl(wpfPlot3);
        }

        void Render(object sender, EventArgs e)
        {
            foreach (var plot in wpfPlotList)
            {
                plot.Value.Refresh();
                plot.Value.Plot.AxisAuto();
            }
        }

        public bool plotting = false;
        private void StartPlotting_Click(object sender, RoutedEventArgs e)
        {

            foreach (var plot in wpfPlotList)
            {
                plot.Value.Plot.Clear();
            }
            plotting = true;
            _renderTimer?.Start();

        }

        private void StopPlotting_Click(object sender, RoutedEventArgs e)
        {
            plotting = false;
            _renderTimer?.Stop();
        }

        public void addPoint(string plotName, double p)
        {
            if(plotting)
                wpfPlotList[plotName].Plot.AddPoint(wpfPlotCountX[plotName]++, p);

            while (wpfPlotList[plotName].Plot.GetPlottables().Length > 100)
                wpfPlotList[plotName].Plot.RemoveAt(0);

           //wpfPlotList[plotName].Plot.AxisAuto();
        }
    }
}
