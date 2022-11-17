namespace Space_Name_Mecapitronic
{
    partial class Form_Config_COM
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
            this.button_Reset = new System.Windows.Forms.Button();
            this.button_Cancel = new System.Windows.Forms.Button();
            this.button_OK = new System.Windows.Forms.Button();
            this.button_Add = new System.Windows.Forms.Button();
            this.button_Delete = new System.Windows.Forms.Button();
            this.panel_control = new System.Windows.Forms.Panel();
            this.button_help = new System.Windows.Forms.Button();
            this.flowLayoutPanel_fields = new System.Windows.Forms.FlowLayoutPanel();
            this.panel_control.SuspendLayout();
            this.SuspendLayout();
            // 
            // button_Reset
            // 
            this.button_Reset.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.button_Reset.Dock = System.Windows.Forms.DockStyle.Top;
            this.button_Reset.Location = new System.Drawing.Point(0, 100);
            this.button_Reset.Name = "button_Reset";
            this.button_Reset.Size = new System.Drawing.Size(60, 50);
            this.button_Reset.TabIndex = 2;
            this.button_Reset.Text = "Reset";
            this.button_Reset.UseVisualStyleBackColor = false;
            this.button_Reset.Click += new System.EventHandler(this.button_Reset_Click);
            // 
            // button_Cancel
            // 
            this.button_Cancel.BackColor = System.Drawing.Color.Red;
            this.button_Cancel.Dock = System.Windows.Forms.DockStyle.Top;
            this.button_Cancel.Location = new System.Drawing.Point(0, 200);
            this.button_Cancel.Name = "button_Cancel";
            this.button_Cancel.Size = new System.Drawing.Size(60, 50);
            this.button_Cancel.TabIndex = 1;
            this.button_Cancel.Text = "Annuler";
            this.button_Cancel.UseVisualStyleBackColor = false;
            this.button_Cancel.Click += new System.EventHandler(this.button_Cancel_Click);
            // 
            // button_OK
            // 
            this.button_OK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.button_OK.Dock = System.Windows.Forms.DockStyle.Top;
            this.button_OK.Location = new System.Drawing.Point(0, 150);
            this.button_OK.Name = "button_OK";
            this.button_OK.Size = new System.Drawing.Size(60, 50);
            this.button_OK.TabIndex = 0;
            this.button_OK.Text = "Valider";
            this.button_OK.UseVisualStyleBackColor = false;
            this.button_OK.Click += new System.EventHandler(this.button_Validate_Click);
            // 
            // button_Add
            // 
            this.button_Add.AutoSize = true;
            this.button_Add.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.button_Add.Dock = System.Windows.Forms.DockStyle.Top;
            this.button_Add.Location = new System.Drawing.Point(0, 0);
            this.button_Add.Name = "button_Add";
            this.button_Add.Size = new System.Drawing.Size(60, 50);
            this.button_Add.TabIndex = 2;
            this.button_Add.Text = "Ajout";
            this.button_Add.UseVisualStyleBackColor = false;
            this.button_Add.Click += new System.EventHandler(this.button_Ajouter_Click);
            // 
            // button_Delete
            // 
            this.button_Delete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.button_Delete.Dock = System.Windows.Forms.DockStyle.Top;
            this.button_Delete.Location = new System.Drawing.Point(0, 50);
            this.button_Delete.Name = "button_Delete";
            this.button_Delete.Size = new System.Drawing.Size(60, 50);
            this.button_Delete.TabIndex = 1;
            this.button_Delete.Text = "Suppr";
            this.button_Delete.UseVisualStyleBackColor = false;
            this.button_Delete.Click += new System.EventHandler(this.button_Delete_Click);
            // 
            // panel_control
            // 
            this.panel_control.AutoSize = true;
            this.panel_control.Controls.Add(this.button_help);
            this.panel_control.Controls.Add(this.button_Cancel);
            this.panel_control.Controls.Add(this.button_OK);
            this.panel_control.Controls.Add(this.button_Reset);
            this.panel_control.Controls.Add(this.button_Delete);
            this.panel_control.Controls.Add(this.button_Add);
            this.panel_control.Location = new System.Drawing.Point(282, 0);
            this.panel_control.MinimumSize = new System.Drawing.Size(60, 300);
            this.panel_control.Name = "panel_control";
            this.panel_control.Size = new System.Drawing.Size(60, 302);
            this.panel_control.TabIndex = 3;
            // 
            // button_help
            // 
            this.button_help.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.button_help.Dock = System.Windows.Forms.DockStyle.Top;
            this.button_help.Location = new System.Drawing.Point(0, 250);
            this.button_help.Name = "button_help";
            this.button_help.Size = new System.Drawing.Size(60, 50);
            this.button_help.TabIndex = 3;
            this.button_help.Text = "Help";
            this.button_help.UseVisualStyleBackColor = false;
            this.button_help.Visible = false;
            this.button_help.Click += new System.EventHandler(this.button_help_Click);
            // 
            // flowLayoutPanel_fields
            // 
            this.flowLayoutPanel_fields.AutoScroll = true;
            this.flowLayoutPanel_fields.AutoSize = true;
            this.flowLayoutPanel_fields.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowLayoutPanel_fields.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.flowLayoutPanel_fields.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowLayoutPanel_fields.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowLayoutPanel_fields.Location = new System.Drawing.Point(0, 0);
            this.flowLayoutPanel_fields.MaximumSize = new System.Drawing.Size(270, 700);
            this.flowLayoutPanel_fields.MinimumSize = new System.Drawing.Size(270, 31);
            this.flowLayoutPanel_fields.Name = "flowLayoutPanel_fields";
            this.flowLayoutPanel_fields.Size = new System.Drawing.Size(270, 31);
            this.flowLayoutPanel_fields.TabIndex = 6;
            this.flowLayoutPanel_fields.WrapContents = false;
            // 
            // Form_Config_COM
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(386, 335);
            this.Controls.Add(this.flowLayoutPanel_fields);
            this.Controls.Add(this.panel_control);
            this.Name = "Form_Config_COM";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Configuration COM";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormConfig_COM_FormClosing);
            this.Load += new System.EventHandler(this.FormConfig_COM_Load);
            this.panel_control.ResumeLayout(false);
            this.panel_control.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button_OK;
        private System.Windows.Forms.Button button_Cancel;
        private System.Windows.Forms.Button button_Add;
        private System.Windows.Forms.Button button_Delete;
        private System.Windows.Forms.Button button_Reset;
        private System.Windows.Forms.Panel panel_control;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel_fields;
        private System.Windows.Forms.Button button_help;
    }
}