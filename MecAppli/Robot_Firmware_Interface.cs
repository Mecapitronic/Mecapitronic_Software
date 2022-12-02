using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace Space_Name_Mecapitronic
{
    
    public partial class Robot_Firmware_Interface : UserControl
    {
        public bool Running = false;

        public Robot_Firmware_Interface()
        {
            InitializeComponent();
        } 

        private void timer_maj_composant_Tick(object sender, EventArgs e)
        {
            StringBuilder text;
            int capacity = 128;
            text = new StringBuilder(capacity);
            FirmwareRobot.GetLCDText(0, text);
            if(text.Length>0)
                Ligne_1.Text = text.ToString(0,20); 
            
            text = new StringBuilder(capacity);
            FirmwareRobot.GetLCDText(1, text);
            if (text.Length > 0)
                Ligne_2.Text = text.ToString(0, 20);

            text = new StringBuilder(capacity);
            FirmwareRobot.GetLCDText(2, text);
            if (text.Length > 0)
                Ligne_3.Text = text.ToString(0, 20);

            text = new StringBuilder(capacity);
            FirmwareRobot.GetLCDText(3, text);
            if (text.Length > 0)
                Ligne_4.Text = text.ToString(0, 20);

            int time = FirmwareRobot.CurrentTime();

            label_CurrentTime.Text = ((int)(time/1000)).ToString() + " " + (time-((int)(time/1000))*1000).ToString() + " ms";

            text = new StringBuilder(capacity);
            FirmwareRobot.CurrentAction(0, text);

            label_CurrentAction.Text = "Current Action : " + (FirmwareRobot.CurrentAction(0, text)).ToString();
        }
        
        int FirmwareReturn = -1;
        Thread threadFirmware;
        private void pictureBox_START_PILOT_Click(object sender, EventArgs e)
        {
            if (File.Exists(FirmwareRobot.DLL))
            {
                if (!Running)
                {
                    ClearLCD();
                    //Initialise the dsPIC INPUT/OUTPUT
                    FirmwareRobot.InitDsPIC();
                    //This does not start the Pilot
                    threadFirmware = new Thread(new ThreadStart(FirmwarePILOT));
                    threadFirmware.Name = "threadFirmwarePILOT";
                    threadFirmware.Start();
                    //FirmwareReturn should be 0
                    Thread.Sleep(1);
                    Running = true;
                    pictureBox_START_PILOT.Image = Properties.Resources.ON;
                    //pictureBox_START_PILOT.Enabled = true;
                    //button_START_PILOT.Enabled = true;
                    button_START_PILOT.Visible = true;

                    timer_maj_composant.Start();
                }
                else
                {
                    //Stop all thread
                    FirmwareRobot.AbortFirmware();
                    pictureBox_SELECT.Image = Properties.Resources.LEFT;
                    pictureBox_SWITCH.Image = Properties.Resources.LEFT;
                }
            }
        }
        private void FirmwarePILOT()
        {
            FirmwareReturn = FirmwareRobot.Firmware();
            //When Firmware return, it has been stopped by user or by end of pilot
            timer_maj_composant.Stop();
            Running = false;

            MethodInvoker pictureStart = delegate
            {
                pictureBox_START_PILOT.Image = Properties.Resources.OFF;
            };
            pictureBox_START_PILOT.BeginInvoke(pictureStart);

            MethodInvoker buttonStart = delegate
            {
                //button_START_PILOT.Enabled = false;
                button_START_PILOT.Visible = false;
                //button_START_PILOT.BackColor = Color.LawnGreen;
            };
            button_START_PILOT.BeginInvoke(buttonStart);
            
        }

        private void pictureBox_SELECT_Click(object sender, EventArgs e)
        {
            FirmwareRobot.Set_SELECT(!FirmwareRobot.Get_SELECT());
            if (FirmwareRobot.Get_SELECT())
                pictureBox_SELECT.Image = Properties.Resources.RIGHT;
            else
                pictureBox_SELECT.Image = Properties.Resources.LEFT;
        }
        private void pictureBox_SWITCH_Click(object sender, EventArgs e)
        {
            FirmwareRobot.Set_PIN_1(!FirmwareRobot.Get_PIN_1());
            if (FirmwareRobot.Get_PIN_1())
                pictureBox_SWITCH.Image = Properties.Resources.RIGHT;
            else
                pictureBox_SWITCH.Image = Properties.Resources.LEFT;
        }
        private void button_START_PILOT_Click(object sender, EventArgs e)
        {
            
            if (FirmwareRobot.Get_START() == false)
            {
                FirmwareRobot.Set_START(true);
                //button_START_PILOT.Text = "Click to Pause";
                //button_START_PILOT.BackColor = Color.DarkOrange;
                button_START_PILOT.Visible = false;
            }
            else
            {
                button_START_PILOT.BackColor = Color.LawnGreen;
                //button_START_PILOT.Text = "Click to ReStart";
            }
        }

        private void ClearLCD()
        {
            Ligne_1.Text = "";
            Ligne_2.Text = "";
            Ligne_3.Text = "";
            Ligne_4.Text = "";

        }

        private void checkBox_ShowConsole_CheckedChanged(object sender, EventArgs e)
        {
            if(this.checkBox_ShowConsole.CheckState == CheckState.Checked)
            {
                this.checkBox_ShowConsole.Enabled = false;
                //FirmwareRobot.ShowConsole();
            }
        }

    }
}
