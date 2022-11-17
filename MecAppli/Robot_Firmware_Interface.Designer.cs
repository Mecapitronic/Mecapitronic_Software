namespace Space_Name_Mecapitronic
{
    partial class Robot_Firmware_Interface
    {
        /// <summary> 
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur de composants

        /// <summary> 
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas 
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.timer_maj_composant = new System.Windows.Forms.Timer(this.components);
            this.Ligne_4 = new System.Windows.Forms.Label();
            this.Ligne_3 = new System.Windows.Forms.Label();
            this.Ligne_2 = new System.Windows.Forms.Label();
            this.Ligne_1 = new System.Windows.Forms.Label();
            this.panel_lcd = new System.Windows.Forms.Panel();
            this.pictureBox_START_PILOT = new System.Windows.Forms.PictureBox();
            this.pictureBox_SELECT = new System.Windows.Forms.PictureBox();
            this.pictureBox_SWITCH = new System.Windows.Forms.PictureBox();
            this.button_START_PILOT = new System.Windows.Forms.Button();
            this.label_SELECT = new System.Windows.Forms.Label();
            this.checkBox_ShowConsole = new System.Windows.Forms.CheckBox();
            this.label_CurrentTime = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label_CurrentAction = new System.Windows.Forms.Label();
            this.panel_lcd.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_START_PILOT)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_SELECT)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_SWITCH)).BeginInit();
            this.SuspendLayout();
            // 
            // timer_maj_composant
            // 
            this.timer_maj_composant.Tick += new System.EventHandler(this.timer_maj_composant_Tick);
            // 
            // Ligne_4
            // 
            this.Ligne_4.AutoSize = true;
            this.Ligne_4.BackColor = System.Drawing.Color.Green;
            this.Ligne_4.Dock = System.Windows.Forms.DockStyle.Top;
            this.Ligne_4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.Ligne_4.ForeColor = System.Drawing.Color.GreenYellow;
            this.Ligne_4.Location = new System.Drawing.Point(5, 65);
            this.Ligne_4.Margin = new System.Windows.Forms.Padding(0);
            this.Ligne_4.Name = "Ligne_4";
            this.Ligne_4.Size = new System.Drawing.Size(203, 20);
            this.Ligne_4.TabIndex = 11;
            this.Ligne_4.Text = "0123456789ABCDEFGHIJ";
            this.Ligne_4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Ligne_3
            // 
            this.Ligne_3.AutoSize = true;
            this.Ligne_3.BackColor = System.Drawing.Color.Green;
            this.Ligne_3.Dock = System.Windows.Forms.DockStyle.Top;
            this.Ligne_3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.Ligne_3.ForeColor = System.Drawing.Color.GreenYellow;
            this.Ligne_3.Location = new System.Drawing.Point(5, 45);
            this.Ligne_3.Margin = new System.Windows.Forms.Padding(0);
            this.Ligne_3.Name = "Ligne_3";
            this.Ligne_3.Size = new System.Drawing.Size(203, 20);
            this.Ligne_3.TabIndex = 10;
            this.Ligne_3.Text = "0123456789ABCDEFGHIJ";
            this.Ligne_3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Ligne_2
            // 
            this.Ligne_2.AutoSize = true;
            this.Ligne_2.BackColor = System.Drawing.Color.Green;
            this.Ligne_2.Dock = System.Windows.Forms.DockStyle.Top;
            this.Ligne_2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.Ligne_2.ForeColor = System.Drawing.Color.GreenYellow;
            this.Ligne_2.Location = new System.Drawing.Point(5, 25);
            this.Ligne_2.Margin = new System.Windows.Forms.Padding(0);
            this.Ligne_2.Name = "Ligne_2";
            this.Ligne_2.Size = new System.Drawing.Size(203, 20);
            this.Ligne_2.TabIndex = 9;
            this.Ligne_2.Text = "0123456789ABCDEFGHIJ";
            this.Ligne_2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Ligne_1
            // 
            this.Ligne_1.AutoSize = true;
            this.Ligne_1.BackColor = System.Drawing.Color.Green;
            this.Ligne_1.Dock = System.Windows.Forms.DockStyle.Top;
            this.Ligne_1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Ligne_1.ForeColor = System.Drawing.Color.GreenYellow;
            this.Ligne_1.Location = new System.Drawing.Point(5, 5);
            this.Ligne_1.Margin = new System.Windows.Forms.Padding(0);
            this.Ligne_1.Name = "Ligne_1";
            this.Ligne_1.Size = new System.Drawing.Size(203, 20);
            this.Ligne_1.TabIndex = 8;
            this.Ligne_1.Text = "0123456789ABCDEFGHIJ";
            this.Ligne_1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel_lcd
            // 
            this.panel_lcd.BackColor = System.Drawing.Color.Green;
            this.panel_lcd.Controls.Add(this.Ligne_4);
            this.panel_lcd.Controls.Add(this.Ligne_3);
            this.panel_lcd.Controls.Add(this.Ligne_2);
            this.panel_lcd.Controls.Add(this.Ligne_1);
            this.panel_lcd.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.panel_lcd.ForeColor = System.Drawing.Color.GreenYellow;
            this.panel_lcd.Location = new System.Drawing.Point(3, 4);
            this.panel_lcd.Name = "panel_lcd";
            this.panel_lcd.Padding = new System.Windows.Forms.Padding(5);
            this.panel_lcd.Size = new System.Drawing.Size(197, 96);
            this.panel_lcd.TabIndex = 12;
            // 
            // pictureBox_START_PILOT
            // 
            this.pictureBox_START_PILOT.Image = global::Space_Name_Mecapitronic.Properties.Resources.OFF;
            this.pictureBox_START_PILOT.Location = new System.Drawing.Point(11, 106);
            this.pictureBox_START_PILOT.Name = "pictureBox_START_PILOT";
            this.pictureBox_START_PILOT.Size = new System.Drawing.Size(101, 41);
            this.pictureBox_START_PILOT.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox_START_PILOT.TabIndex = 13;
            this.pictureBox_START_PILOT.TabStop = false;
            this.pictureBox_START_PILOT.Click += new System.EventHandler(this.pictureBox_START_PILOT_Click);
            // 
            // pictureBox_SELECT
            // 
            this.pictureBox_SELECT.Image = global::Space_Name_Mecapitronic.Properties.Resources.LEFT;
            this.pictureBox_SELECT.Location = new System.Drawing.Point(10, 214);
            this.pictureBox_SELECT.Name = "pictureBox_SELECT";
            this.pictureBox_SELECT.Size = new System.Drawing.Size(80, 35);
            this.pictureBox_SELECT.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox_SELECT.TabIndex = 13;
            this.pictureBox_SELECT.TabStop = false;
            this.pictureBox_SELECT.Click += new System.EventHandler(this.pictureBox_SELECT_Click);
            // 
            // pictureBox_SWITCH
            // 
            this.pictureBox_SWITCH.Image = global::Space_Name_Mecapitronic.Properties.Resources.LEFT;
            this.pictureBox_SWITCH.Location = new System.Drawing.Point(105, 214);
            this.pictureBox_SWITCH.Name = "pictureBox_SWITCH";
            this.pictureBox_SWITCH.Size = new System.Drawing.Size(80, 35);
            this.pictureBox_SWITCH.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox_SWITCH.TabIndex = 13;
            this.pictureBox_SWITCH.TabStop = false;
            this.pictureBox_SWITCH.Click += new System.EventHandler(this.pictureBox_SWITCH_Click);
            // 
            // button_START_PILOT
            // 
            this.button_START_PILOT.BackColor = System.Drawing.Color.LawnGreen;
            this.button_START_PILOT.Location = new System.Drawing.Point(118, 106);
            this.button_START_PILOT.Name = "button_START_PILOT";
            this.button_START_PILOT.Size = new System.Drawing.Size(82, 41);
            this.button_START_PILOT.TabIndex = 14;
            this.button_START_PILOT.Text = "Click to Start";
            this.button_START_PILOT.UseVisualStyleBackColor = false;
            this.button_START_PILOT.Visible = false;
            this.button_START_PILOT.Click += new System.EventHandler(this.button_START_PILOT_Click);
            // 
            // label_SELECT
            // 
            this.label_SELECT.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label_SELECT.Location = new System.Drawing.Point(12, 150);
            this.label_SELECT.Name = "label_SELECT";
            this.label_SELECT.Size = new System.Drawing.Size(100, 23);
            this.label_SELECT.TabIndex = 15;
            this.label_SELECT.Text = "   0             1";
            // 
            // checkBox_ShowConsole
            // 
            this.checkBox_ShowConsole.AutoSize = true;
            this.checkBox_ShowConsole.Location = new System.Drawing.Point(12, 176);
            this.checkBox_ShowConsole.Margin = new System.Windows.Forms.Padding(2);
            this.checkBox_ShowConsole.Name = "checkBox_ShowConsole";
            this.checkBox_ShowConsole.Size = new System.Drawing.Size(94, 17);
            this.checkBox_ShowConsole.TabIndex = 16;
            this.checkBox_ShowConsole.Text = "Show Console";
            this.checkBox_ShowConsole.UseVisualStyleBackColor = true;
            this.checkBox_ShowConsole.Visible = false;
            this.checkBox_ShowConsole.CheckedChanged += new System.EventHandler(this.checkBox_ShowConsole_CheckedChanged);
            // 
            // label_CurrentTime
            // 
            this.label_CurrentTime.AutoSize = true;
            this.label_CurrentTime.Location = new System.Drawing.Point(118, 176);
            this.label_CurrentTime.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label_CurrentTime.Name = "label_CurrentTime";
            this.label_CurrentTime.Size = new System.Drawing.Size(67, 13);
            this.label_CurrentTime.TabIndex = 17;
            this.label_CurrentTime.Text = "Current Time";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 198);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(92, 13);
            this.label1.TabIndex = 18;
            this.label1.Text = "JAUNE     BLEUE";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(120, 198);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 13);
            this.label2.TabIndex = 18;
            this.label2.Text = "SWITCH ";
            // 
            // panel1
            // 
            this.panel1.Location = new System.Drawing.Point(3, 277);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(197, 386);
            this.panel1.TabIndex = 19;
            // 
            // label_CurrentAction
            // 
            this.label_CurrentAction.AutoSize = true;
            this.label_CurrentAction.Location = new System.Drawing.Point(2, 261);
            this.label_CurrentAction.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label_CurrentAction.Name = "label_CurrentAction";
            this.label_CurrentAction.Size = new System.Drawing.Size(83, 13);
            this.label_CurrentAction.TabIndex = 17;
            this.label_CurrentAction.Text = "Current Action : ";
            // 
            // Robot_Firmware_Interface
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label_CurrentAction);
            this.Controls.Add(this.label_CurrentTime);
            this.Controls.Add(this.checkBox_ShowConsole);
            this.Controls.Add(this.label_SELECT);
            this.Controls.Add(this.button_START_PILOT);
            this.Controls.Add(this.pictureBox_SWITCH);
            this.Controls.Add(this.pictureBox_SELECT);
            this.Controls.Add(this.pictureBox_START_PILOT);
            this.Controls.Add(this.panel_lcd);
            this.Name = "Robot_Firmware_Interface";
            this.Size = new System.Drawing.Size(204, 744);
            this.panel_lcd.ResumeLayout(false);
            this.panel_lcd.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_START_PILOT)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_SELECT)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_SWITCH)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Timer timer_maj_composant;
        private System.Windows.Forms.Label Ligne_4;
        private System.Windows.Forms.Label Ligne_3;
        private System.Windows.Forms.Label Ligne_2;
        private System.Windows.Forms.Label Ligne_1;
        private System.Windows.Forms.Panel panel_lcd;
        private System.Windows.Forms.PictureBox pictureBox_START_PILOT;
        private System.Windows.Forms.PictureBox pictureBox_SELECT;
        private System.Windows.Forms.Button button_START_PILOT;
        private System.Windows.Forms.Label label_SELECT;
        private System.Windows.Forms.CheckBox checkBox_ShowConsole;
        private System.Windows.Forms.Label label_CurrentTime;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox pictureBox_SWITCH;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label_CurrentAction;
    }
}
