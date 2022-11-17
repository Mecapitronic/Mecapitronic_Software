using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Space_Name_Mecapitronic.Properties;

namespace Space_Name_Mecapitronic
{
    public partial class Form_Graph : Form
    {
        public Boolean Enable;

        public Form_Graph()
        {
            InitializeComponent();
            this.Visible = true;
            this.Visible = false;
            Enable = false;
        }

        private void FormGraph_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            this.Visible = false;
        }

        public void add_Point(int point, string chart, string serie)
        {
            serie = chart + " - " + serie;
            if(myChart.ChartAreas.IsUniqueName(chart))
            {
                Ajouter_Graph(chart);
                listBox_Chart.Items.Add(chart);
            }

            if(myChart.Series.IsUniqueName(serie))
            {
                Ajouter_Serie(chart, serie);
            }

            myChart.Series.FindByName(serie).Points.Add(point);

            myChart.ChartAreas.FindByName(chart).RecalculateAxesScale();

            //label_EndGraph.Text = myChart.ChartAreas[0].AxisX.Maximum.ToString();
        }
        
        private void buttonAddChart_Click(object sender, EventArgs e)
        {
            if (textBox_AddChart.Text == "")
            {
                label_ErrorName.Text = "Le nom est vide !";
            }
            else
            {
                if( !this.myChart.ChartAreas.IsUniqueName(textBox_AddChart.Text) )
                {
                    label_ErrorName.Text = "Le nom exist déjà !";
                }
                else
                {
                    Ajouter_Graph(textBox_AddChart.Text);
                    label_Count.Text = listBox_Chart.Items.Count.ToString();
                    label_ErrorName.Text = "";
                }
            }
        }

        private void Ajouter_Graph(string name)
        {
            ChartArea chartAreaTmp = new ChartArea();
            chartAreaTmp.Name = name;
            chartAreaTmp.AxisX.Title = name;
            chartAreaTmp.AxisX.IsStartedFromZero = false;
            this.myChart.ChartAreas.Add(chartAreaTmp);
        }

        private void Ajouter_Serie(string chart, string name)
        {
            Series seriesTmp = new Series();
            seriesTmp.ChartArea = chart;
            seriesTmp.ChartType = SeriesChartType.Line;
            seriesTmp.Legend = "Legend";
            seriesTmp.Name = name;
            this.myChart.Series.Add(seriesTmp);
        }

        private void Supprimer_Graph(int index)
        {
            if (index != -1)
            {
                List<Series> serieToRemove = new List<Series>();
                foreach (var serie in myChart.Series)
                {
                    if(serie.ChartArea==myChart.ChartAreas.ElementAt(index).Name)
                    {
                        serieToRemove.Add(serie);
                    }
                }
                foreach (var serie in serieToRemove)
                {
                    myChart.Series.Remove(serie);
                }

                myChart.ChartAreas.RemoveAt(index);
                listBox_Chart.Items.RemoveAt(index);
                if(listBox_Chart.Items.Count != 0)
                    listBox_Chart.SetSelected(0, true);
            }
        }



        private void FormGraph_Load(object sender, EventArgs e)
        {
            label_Count.Text = listBox_Chart.Items.Count.ToString();
            label_ErrorName.Text = "";
        }

        private void buttonDelChart_Click(object sender, EventArgs e)
        {
            Supprimer_Graph(listBox_Chart.SelectedIndex);
            label_Count.Text = listBox_Chart.Items.Count.ToString();
        }

        private void textBoxAddChart_TextChanged(object sender, EventArgs e)
        {
            label_ErrorName.Text = "";
        }

        private void textBox_StartGraph_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && textBox_StartGraph.Text != "")
            {
                int min=0;
                int.TryParse(textBox_StartGraph.Text, out min);

                if (listBox_Chart.SelectedItems.Count == 1)
                {
                    myChart.ChartAreas[listBox_Chart.SelectedIndex].AxisX.Minimum = min;
                }
                else
                {
                    foreach (var ch in myChart.ChartAreas)
                    {
                        ch.AxisX.Minimum = min;
                    }
                }
            }
        }

        private void textBox_EndGraph_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                int max = 0;  
                if (textBox_EndGraph.Text != "")
                {
                    int.TryParse(textBox_EndGraph.Text, out max);

                    if (listBox_Chart.SelectedItems.Count == 1)
                    {
                        myChart.ChartAreas[listBox_Chart.SelectedIndex].AxisX.Maximum = max;
                    }
                    else
                    {
                        foreach (var ch in myChart.ChartAreas)
                        {
                            ch.AxisX.Maximum = max;
                        }
                    }
                }
                else
                {
                    if (listBox_Chart.SelectedItems.Count == 1)
                    {
                        myChart.ChartAreas[listBox_Chart.SelectedIndex].AxisX.MaximumAutoSize = 100;
                    }
                    else
                    {
                        foreach (var ch in myChart.ChartAreas)
                        {
                            ch.AxisX.Maximum = max;
                        }
                    }
                }
            }
        }

        private void textBox_YMax_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                int max = 0;
                if (textBox_YMax.Text != "")
                {
                    int.TryParse(textBox_YMax.Text, out max);

                    if (listBox_Chart.SelectedItems.Count == 1)
                    {
                        myChart.ChartAreas[listBox_Chart.SelectedIndex].AxisY.Maximum = max;
                    }
                    else
                    {
                        foreach (var ch in myChart.ChartAreas)
                        {
                            ch.AxisY.Maximum = max;
                        }
                    }
                }
                else
                {
                    if (listBox_Chart.SelectedItems.Count == 1)
                    {
                        myChart.ChartAreas[listBox_Chart.SelectedIndex].AxisY.MaximumAutoSize = 100;
                    }
                    else
                    {
                        foreach (var ch in myChart.ChartAreas)
                        {
                            ch.AxisY.Maximum = max;
                        }
                    }
                }
            }
        }

        private void textBox_YMin_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                int min = 0;
                if (textBox_YMin.Text != "")
                {
                    int.TryParse(textBox_YMin.Text, out min);

                    if (listBox_Chart.SelectedItems.Count == 1)
                    {
                        myChart.ChartAreas[listBox_Chart.SelectedIndex].AxisY.Minimum = min;
                    }
                    else
                    {
                        foreach (var ch in myChart.ChartAreas)
                        {
                            ch.AxisY.Minimum = min;
                        }
                    }
                }
                else
                {
                    if (listBox_Chart.SelectedItems.Count == 1)
                    {
                        myChart.ChartAreas[listBox_Chart.SelectedIndex].AxisY.Minimum = 0;
                    }
                    else
                    {
                        foreach (var ch in myChart.ChartAreas)
                        {
                            ch.AxisY.Minimum = min;
                        }
                    }
                }
            }
        }

        private void listBox_Chart_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox_Chart.SelectedItems.Count == 1)
            {


            }
            else
            {


            }
        }
    }
}
