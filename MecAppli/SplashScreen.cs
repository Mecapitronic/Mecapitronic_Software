using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Space_Name_Mecapitronic
{
    public partial class SplashScreen : Form
    {
        public SplashScreen()
        {
            InitializeComponent();
            this.Visible = true;
            this.Enabled = true;
        }

        private void timerClose_Tick(object sender, EventArgs e)
        {
            this.Visible = false;
            this.timerClose.Stop();
        }
    }
}
