namespace Space_Name_Mecapitronic
{
    partial class Form_Graph
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            this.myChart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.testToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.button_AddChart = new System.Windows.Forms.Button();
            this.panel_Control = new System.Windows.Forms.Panel();
            this.label_EndGraph = new System.Windows.Forms.Label();
            this.textBox_EndGraph = new System.Windows.Forms.TextBox();
            this.textBox_YMin = new System.Windows.Forms.TextBox();
            this.textBox_YMax = new System.Windows.Forms.TextBox();
            this.textBox_StartGraph = new System.Windows.Forms.TextBox();
            this.label_ErrorName = new System.Windows.Forms.Label();
            this.label_Count = new System.Windows.Forms.Label();
            this.listBox_Chart = new System.Windows.Forms.ListBox();
            this.textBox_AddChart = new System.Windows.Forms.TextBox();
            this.button_DelChart = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.myChart)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.panel_Control.SuspendLayout();
            this.SuspendLayout();
            // 
            // myChart
            // 
            this.myChart.ContextMenuStrip = this.contextMenuStrip1;
            this.myChart.Dock = System.Windows.Forms.DockStyle.Fill;
            legend1.Name = "Legend";
            this.myChart.Legends.Add(legend1);
            this.myChart.Location = new System.Drawing.Point(0, 0);
            this.myChart.Margin = new System.Windows.Forms.Padding(4);
            this.myChart.Name = "myChart";
            this.myChart.Size = new System.Drawing.Size(871, 457);
            this.myChart.TabIndex = 0;
            this.myChart.Text = "chart1";
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.testToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(109, 30);
            // 
            // testToolStripMenuItem
            // 
            this.testToolStripMenuItem.Name = "testToolStripMenuItem";
            this.testToolStripMenuItem.Size = new System.Drawing.Size(108, 26);
            this.testToolStripMenuItem.Text = "test";
            // 
            // button_AddChart
            // 
            this.button_AddChart.Location = new System.Drawing.Point(17, 42);
            this.button_AddChart.Margin = new System.Windows.Forms.Padding(4);
            this.button_AddChart.Name = "button_AddChart";
            this.button_AddChart.Size = new System.Drawing.Size(133, 28);
            this.button_AddChart.TabIndex = 1;
            this.button_AddChart.Text = "Ajouter Graph";
            this.button_AddChart.UseVisualStyleBackColor = true;
            this.button_AddChart.Click += new System.EventHandler(this.buttonAddChart_Click);
            // 
            // panel_Control
            // 
            this.panel_Control.Controls.Add(this.label_EndGraph);
            this.panel_Control.Controls.Add(this.textBox_EndGraph);
            this.panel_Control.Controls.Add(this.textBox_YMin);
            this.panel_Control.Controls.Add(this.textBox_YMax);
            this.panel_Control.Controls.Add(this.textBox_StartGraph);
            this.panel_Control.Controls.Add(this.label_ErrorName);
            this.panel_Control.Controls.Add(this.label_Count);
            this.panel_Control.Controls.Add(this.listBox_Chart);
            this.panel_Control.Controls.Add(this.textBox_AddChart);
            this.panel_Control.Controls.Add(this.button_DelChart);
            this.panel_Control.Controls.Add(this.button_AddChart);
            this.panel_Control.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel_Control.Location = new System.Drawing.Point(0, 457);
            this.panel_Control.Margin = new System.Windows.Forms.Padding(4);
            this.panel_Control.Name = "panel_Control";
            this.panel_Control.Size = new System.Drawing.Size(871, 135);
            this.panel_Control.TabIndex = 2;
            // 
            // label_EndGraph
            // 
            this.label_EndGraph.AutoSize = true;
            this.label_EndGraph.Location = new System.Drawing.Point(785, 37);
            this.label_EndGraph.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_EndGraph.Name = "label_EndGraph";
            this.label_EndGraph.Size = new System.Drawing.Size(46, 17);
            this.label_EndGraph.TabIndex = 7;
            this.label_EndGraph.Text = "label1";
            // 
            // textBox_EndGraph
            // 
            this.textBox_EndGraph.Location = new System.Drawing.Point(699, 57);
            this.textBox_EndGraph.Margin = new System.Windows.Forms.Padding(4);
            this.textBox_EndGraph.Name = "textBox_EndGraph";
            this.textBox_EndGraph.Size = new System.Drawing.Size(132, 22);
            this.textBox_EndGraph.TabIndex = 6;
            this.textBox_EndGraph.Text = "0";
            this.textBox_EndGraph.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.textBox_EndGraph_PreviewKeyDown);
            // 
            // textBox_YMin
            // 
            this.textBox_YMin.Location = new System.Drawing.Point(560, 98);
            this.textBox_YMin.Margin = new System.Windows.Forms.Padding(4);
            this.textBox_YMin.Name = "textBox_YMin";
            this.textBox_YMin.Size = new System.Drawing.Size(132, 22);
            this.textBox_YMin.TabIndex = 6;
            this.textBox_YMin.Text = "0";
            this.textBox_YMin.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.textBox_YMin_PreviewKeyDown);
            // 
            // textBox_YMax
            // 
            this.textBox_YMax.Location = new System.Drawing.Point(560, 9);
            this.textBox_YMax.Margin = new System.Windows.Forms.Padding(4);
            this.textBox_YMax.Name = "textBox_YMax";
            this.textBox_YMax.Size = new System.Drawing.Size(132, 22);
            this.textBox_YMax.TabIndex = 6;
            this.textBox_YMax.Text = "0";
            this.textBox_YMax.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.textBox_YMax_PreviewKeyDown);
            // 
            // textBox_StartGraph
            // 
            this.textBox_StartGraph.Location = new System.Drawing.Point(429, 57);
            this.textBox_StartGraph.Margin = new System.Windows.Forms.Padding(4);
            this.textBox_StartGraph.Name = "textBox_StartGraph";
            this.textBox_StartGraph.Size = new System.Drawing.Size(132, 22);
            this.textBox_StartGraph.TabIndex = 6;
            this.textBox_StartGraph.Text = "0";
            this.textBox_StartGraph.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.textBox_StartGraph_PreviewKeyDown);
            // 
            // label_ErrorName
            // 
            this.label_ErrorName.AutoSize = true;
            this.label_ErrorName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_ErrorName.ForeColor = System.Drawing.Color.Red;
            this.label_ErrorName.Location = new System.Drawing.Point(16, 74);
            this.label_ErrorName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_ErrorName.Name = "label_ErrorName";
            this.label_ErrorName.Size = new System.Drawing.Size(47, 20);
            this.label_ErrorName.TabIndex = 5;
            this.label_ErrorName.Text = "Error";
            // 
            // label_Count
            // 
            this.label_Count.AutoSize = true;
            this.label_Count.Location = new System.Drawing.Point(33, 107);
            this.label_Count.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_Count.Name = "label_Count";
            this.label_Count.Size = new System.Drawing.Size(83, 17);
            this.label_Count.TabIndex = 5;
            this.label_Count.Text = "Chart Count";
            // 
            // listBox_Chart
            // 
            this.listBox_Chart.FormattingEnabled = true;
            this.listBox_Chart.ItemHeight = 16;
            this.listBox_Chart.Location = new System.Drawing.Point(232, 9);
            this.listBox_Chart.Margin = new System.Windows.Forms.Padding(4);
            this.listBox_Chart.Name = "listBox_Chart";
            this.listBox_Chart.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
            this.listBox_Chart.Size = new System.Drawing.Size(159, 84);
            this.listBox_Chart.TabIndex = 4;
            this.listBox_Chart.SelectedIndexChanged += new System.EventHandler(this.listBox_Chart_SelectedIndexChanged);
            // 
            // textBox_AddChart
            // 
            this.textBox_AddChart.Location = new System.Drawing.Point(17, 9);
            this.textBox_AddChart.Margin = new System.Windows.Forms.Padding(4);
            this.textBox_AddChart.Name = "textBox_AddChart";
            this.textBox_AddChart.Size = new System.Drawing.Size(132, 22);
            this.textBox_AddChart.TabIndex = 3;
            this.textBox_AddChart.TextChanged += new System.EventHandler(this.textBoxAddChart_TextChanged);
            // 
            // button_DelChart
            // 
            this.button_DelChart.Location = new System.Drawing.Point(232, 101);
            this.button_DelChart.Margin = new System.Windows.Forms.Padding(4);
            this.button_DelChart.Name = "button_DelChart";
            this.button_DelChart.Size = new System.Drawing.Size(160, 28);
            this.button_DelChart.TabIndex = 1;
            this.button_DelChart.Text = "Supprimer Graph";
            this.button_DelChart.UseVisualStyleBackColor = true;
            this.button_DelChart.Click += new System.EventHandler(this.buttonDelChart_Click);
            // 
            // Form_Graph
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(871, 592);
            this.Controls.Add(this.myChart);
            this.Controls.Add(this.panel_Control);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form_Graph";
            this.Text = "FormGraph";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormGraph_FormClosing);
            this.Load += new System.EventHandler(this.FormGraph_Load);
            ((System.ComponentModel.ISupportInitialize)(this.myChart)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.panel_Control.ResumeLayout(false);
            this.panel_Control.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataVisualization.Charting.Chart myChart;
        private System.Windows.Forms.Button button_AddChart;
        private System.Windows.Forms.Panel panel_Control;
        private System.Windows.Forms.TextBox textBox_AddChart;
        private System.Windows.Forms.ListBox listBox_Chart;
        private System.Windows.Forms.Button button_DelChart;
        private System.Windows.Forms.Label label_Count;
        private System.Windows.Forms.Label label_ErrorName;
        private System.Windows.Forms.TextBox textBox_EndGraph;
        private System.Windows.Forms.TextBox textBox_StartGraph;
        private System.Windows.Forms.Label label_EndGraph;
        private System.Windows.Forms.TextBox textBox_YMax;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem testToolStripMenuItem;
        private System.Windows.Forms.TextBox textBox_YMin;
    }
}