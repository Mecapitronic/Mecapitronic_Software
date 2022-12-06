using System.IO.Ports;
using Space_Name_Mecapitronic.Properties;
namespace Space_Name_Mecapitronic
{
    partial class Form_Mecapi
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_Mecapi));
            this.label_A_Robot = new System.Windows.Forms.Label();
            this.label_Aide1 = new System.Windows.Forms.Label();
            this.label_Aide2 = new System.Windows.Forms.Label();
            this.textBox_A_Robot = new System.Windows.Forms.TextBox();
            this.textBox_Y_Robot = new System.Windows.Forms.TextBox();
            this.textBox_X_Robot = new System.Windows.Forms.TextBox();
            this.label_X_Robot = new System.Windows.Forms.Label();
            this.label_Y_Robot = new System.Windows.Forms.Label();
            this.textBox_Mouse = new System.Windows.Forms.TextBox();
            this.label_diametre_robot = new System.Windows.Forms.Label();
            this.textBox_diametre_robot = new System.Windows.Forms.TextBox();
            this.textBox_RX = new System.Windows.Forms.TextBox();
            this.button_close_uart = new System.Windows.Forms.Button();
            this.button_clear_RX = new System.Windows.Forms.Button();
            this.button_open_uart = new System.Windows.Forms.Button();
            this.comboBox_bps = new System.Windows.Forms.ComboBox();
            this.label_bps = new System.Windows.Forms.Label();
            this.button_clear_TX = new System.Windows.Forms.Button();
            this.label_RX = new System.Windows.Forms.Label();
            this.label_Port_Serie = new System.Windows.Forms.Label();
            this.label_TX = new System.Windows.Forms.Label();
            this.textBox_TX = new System.Windows.Forms.TextBox();
            this.button_Update_TX = new System.Windows.Forms.Button();
            this.colorDialog1 = new System.Windows.Forms.ColorDialog();
            this.menu_Principal = new System.Windows.Forms.MenuStrip();
            this.menu_Fichier = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItem_Save = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItem_Quit = new System.Windows.Forms.ToolStripMenuItem();
            this.menu_Affichage = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItem_COM = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItem_MAP_Param = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItem_MAP = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItem_Virtual = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItemSplashScreen = new System.Windows.Forms.ToolStripMenuItem();
            this.menu_Config = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItem_RadarColor = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItem_LineColor = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuItemDatasCOM = new System.Windows.Forms.ToolStripMenuItem();
            this.menu_BuildFirmware = new System.Windows.Forms.ToolStripMenuItem();
            this.menu_Help = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem4 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem5 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem6 = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItem_About = new System.Windows.Forms.ToolStripMenuItem();
            this.panel_Robot = new System.Windows.Forms.Panel();
            this.button_MAJVisiGraph = new System.Windows.Forms.Button();
            this.button_VisiGraph = new System.Windows.Forms.Button();
            this.button_sharp_enable = new System.Windows.Forms.Button();
            this.button_sharp_IO = new System.Windows.Forms.Button();
            this.label_angl = new System.Windows.Forms.Label();
            this.label_dist = new System.Windows.Forms.Label();
            this.comboBox_Map = new System.Windows.Forms.ComboBox();
            this.textBox_marge_robot = new System.Windows.Forms.TextBox();
            this.buttonGraph = new System.Windows.Forms.Button();
            this.label_tolerance_robot = new System.Windows.Forms.Label();
            this.pictureBox_Repere = new System.Windows.Forms.PictureBox();
            this.timer_update_robot = new System.Windows.Forms.Timer(this.components);
            this.panel_Com = new System.Windows.Forms.Panel();
            this.label_Timer_Manual_Receive = new System.Windows.Forms.Label();
            this.textBox_Timer_Manual_Receive = new System.Windows.Forms.TextBox();
            this.textBox_ServerPort = new System.Windows.Forms.TextBox();
            this.textBox_ServerAddress = new System.Windows.Forms.TextBox();
            this.button_ClientSocket = new System.Windows.Forms.Button();
            this.checkBox_Parity = new System.Windows.Forms.CheckBox();
            this.button_Manual_Receive = new System.Windows.Forms.Button();
            this.label_erreurConnexion = new System.Windows.Forms.Label();
            this.label_erreurData = new System.Windows.Forms.Label();
            this.label_trackBar_Data = new System.Windows.Forms.Label();
            this.label_trackBar_Value = new System.Windows.Forms.Label();
            this.label_trackBar_Max = new System.Windows.Forms.Label();
            this.label_trackBar_End = new System.Windows.Forms.Label();
            this.label_trackBar_Start = new System.Windows.Forms.Label();
            this.label_byte_to_read = new System.Windows.Forms.Label();
            this.trackBar_log = new System.Windows.Forms.TrackBar();
            this.label_Socket = new System.Windows.Forms.Label();
            this.comboBox_Port_Serie = new System.Windows.Forms.ComboBox();
            this.menu_Log = new System.Windows.Forms.MenuStrip();
            this.menuItem_Record = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItem_Ouvrir = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItem_Start = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItem_Stop = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItem_Delete = new System.Windows.Forms.ToolStripMenuItem();
            this.timer_transmit_uart = new System.Windows.Forms.Timer(this.components);
            this.timer_manual_receive = new System.Windows.Forms.Timer(this.components);
            this.pictureBox_Map = new System.Windows.Forms.PictureBox();
            this.ucTerrain1 = new Space_Name_Mecapitronic.ucTerrain();
            this.Robot_1 = new Space_Name_Mecapitronic.Robot();
            this.Pf_End = new Space_Name_Mecapitronic.Robot();
            this.Robot_2 = new Space_Name_Mecapitronic.Robot();
            this.Pf_Start = new Space_Name_Mecapitronic.Robot();
            this.robot_Interface = new Space_Name_Mecapitronic.Robot_Firmware_Interface();
            this.menu_Principal.SuspendLayout();
            this.panel_Robot.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Repere)).BeginInit();
            this.panel_Com.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar_log)).BeginInit();
            this.menu_Log.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Map)).BeginInit();
            this.SuspendLayout();
            // 
            // label_A_Robot
            // 
            this.label_A_Robot.AutoSize = true;
            this.label_A_Robot.Location = new System.Drawing.Point(8, 95);
            this.label_A_Robot.Name = "label_A_Robot";
            this.label_A_Robot.Size = new System.Drawing.Size(41, 13);
            this.label_A_Robot.TabIndex = 157;
            this.label_A_Robot.Text = "A robot";
            // 
            // label_Aide1
            // 
            this.label_Aide1.AutoSize = true;
            this.label_Aide1.Location = new System.Drawing.Point(3, 149);
            this.label_Aide1.Name = "label_Aide1";
            this.label_Aide1.Size = new System.Drawing.Size(133, 13);
            this.label_Aide1.TabIndex = 158;
            this.label_Aide1.Text = "Clic Gauche pour déplacer";
            // 
            // label_Aide2
            // 
            this.label_Aide2.AutoSize = true;
            this.label_Aide2.Location = new System.Drawing.Point(3, 163);
            this.label_Aide2.Name = "label_Aide2";
            this.label_Aide2.Size = new System.Drawing.Size(152, 13);
            this.label_Aide2.TabIndex = 158;
            this.label_Aide2.Text = "Ctrl + Clic Gauche pour tourner";
            // 
            // textBox_A_Robot
            // 
            this.textBox_A_Robot.Enabled = false;
            this.textBox_A_Robot.Location = new System.Drawing.Point(6, 111);
            this.textBox_A_Robot.Name = "textBox_A_Robot";
            this.textBox_A_Robot.Size = new System.Drawing.Size(43, 20);
            this.textBox_A_Robot.TabIndex = 161;
            this.textBox_A_Robot.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.textBox_A_Robot_PreviewKeyDown);
            // 
            // textBox_Y_Robot
            // 
            this.textBox_Y_Robot.Enabled = false;
            this.textBox_Y_Robot.Location = new System.Drawing.Point(6, 71);
            this.textBox_Y_Robot.Name = "textBox_Y_Robot";
            this.textBox_Y_Robot.Size = new System.Drawing.Size(43, 20);
            this.textBox_Y_Robot.TabIndex = 161;
            this.textBox_Y_Robot.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.textBox_Y_Robot_PreviewKeyDown);
            // 
            // textBox_X_Robot
            // 
            this.textBox_X_Robot.Enabled = false;
            this.textBox_X_Robot.Location = new System.Drawing.Point(6, 26);
            this.textBox_X_Robot.Name = "textBox_X_Robot";
            this.textBox_X_Robot.Size = new System.Drawing.Size(43, 20);
            this.textBox_X_Robot.TabIndex = 161;
            this.textBox_X_Robot.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.textBox_X_Robot_PreviewKeyDown);
            // 
            // label_X_Robot
            // 
            this.label_X_Robot.AutoSize = true;
            this.label_X_Robot.Location = new System.Drawing.Point(8, 10);
            this.label_X_Robot.Name = "label_X_Robot";
            this.label_X_Robot.Size = new System.Drawing.Size(41, 13);
            this.label_X_Robot.TabIndex = 138;
            this.label_X_Robot.Text = "X robot";
            // 
            // label_Y_Robot
            // 
            this.label_Y_Robot.AutoSize = true;
            this.label_Y_Robot.Location = new System.Drawing.Point(8, 53);
            this.label_Y_Robot.Name = "label_Y_Robot";
            this.label_Y_Robot.Size = new System.Drawing.Size(41, 13);
            this.label_Y_Robot.TabIndex = 139;
            this.label_Y_Robot.Text = "Y robot";
            // 
            // textBox_Mouse
            // 
            this.textBox_Mouse.Location = new System.Drawing.Point(6, 189);
            this.textBox_Mouse.Name = "textBox_Mouse";
            this.textBox_Mouse.Size = new System.Drawing.Size(128, 20);
            this.textBox_Mouse.TabIndex = 161;
            this.textBox_Mouse.Text = "0";
            // 
            // label_diametre_robot
            // 
            this.label_diametre_robot.AutoSize = true;
            this.label_diametre_robot.Location = new System.Drawing.Point(62, 10);
            this.label_diametre_robot.Name = "label_diametre_robot";
            this.label_diametre_robot.Size = new System.Drawing.Size(76, 13);
            this.label_diametre_robot.TabIndex = 138;
            this.label_diametre_robot.Text = "Diamètre robot";
            // 
            // textBox_diametre_robot
            // 
            this.textBox_diametre_robot.Location = new System.Drawing.Point(74, 26);
            this.textBox_diametre_robot.Name = "textBox_diametre_robot";
            this.textBox_diametre_robot.Size = new System.Drawing.Size(43, 20);
            this.textBox_diametre_robot.TabIndex = 161;
            this.textBox_diametre_robot.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.textBox_diametre_robot_PreviewKeyDown);
            // 
            // textBox_RX
            // 
            this.textBox_RX.Location = new System.Drawing.Point(12, 292);
            this.textBox_RX.Multiline = true;
            this.textBox_RX.Name = "textBox_RX";
            this.textBox_RX.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBox_RX.Size = new System.Drawing.Size(193, 104);
            this.textBox_RX.TabIndex = 146;
            // 
            // button_close_uart
            // 
            this.button_close_uart.Enabled = false;
            this.button_close_uart.Location = new System.Drawing.Point(237, 20);
            this.button_close_uart.Name = "button_close_uart";
            this.button_close_uart.Size = new System.Drawing.Size(65, 31);
            this.button_close_uart.TabIndex = 142;
            this.button_close_uart.Text = "Close Uart";
            this.button_close_uart.UseVisualStyleBackColor = true;
            this.button_close_uart.Click += new System.EventHandler(this.button_close_uart_Click);
            // 
            // button_clear_RX
            // 
            this.button_clear_RX.Location = new System.Drawing.Point(212, 355);
            this.button_clear_RX.Name = "button_clear_RX";
            this.button_clear_RX.Size = new System.Drawing.Size(90, 40);
            this.button_clear_RX.TabIndex = 147;
            this.button_clear_RX.Text = "Clear RX";
            this.button_clear_RX.UseVisualStyleBackColor = true;
            this.button_clear_RX.Click += new System.EventHandler(this.button_clear_RX_Click);
            // 
            // button_open_uart
            // 
            this.button_open_uart.Enabled = false;
            this.button_open_uart.Location = new System.Drawing.Point(166, 20);
            this.button_open_uart.Name = "button_open_uart";
            this.button_open_uart.Size = new System.Drawing.Size(65, 31);
            this.button_open_uart.TabIndex = 141;
            this.button_open_uart.Text = "Open Uart";
            this.button_open_uart.UseVisualStyleBackColor = true;
            this.button_open_uart.Click += new System.EventHandler(this.button_open_uart_Click);
            // 
            // comboBox_bps
            // 
            this.comboBox_bps.FormattingEnabled = true;
            this.comboBox_bps.Items.AddRange(new object[] {
            "2400",
            "4800",
            "9600",
            "19200",
            "38400",
            "115200",
            "125000",
            "250000"});
            this.comboBox_bps.Location = new System.Drawing.Point(97, 26);
            this.comboBox_bps.Name = "comboBox_bps";
            this.comboBox_bps.Size = new System.Drawing.Size(65, 21);
            this.comboBox_bps.TabIndex = 145;
            this.comboBox_bps.Text = "125000";
            // 
            // label_bps
            // 
            this.label_bps.AutoSize = true;
            this.label_bps.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.label_bps.Location = new System.Drawing.Point(93, 3);
            this.label_bps.Name = "label_bps";
            this.label_bps.Size = new System.Drawing.Size(44, 20);
            this.label_bps.TabIndex = 144;
            this.label_bps.Text = "Bit/s";
            // 
            // button_clear_TX
            // 
            this.button_clear_TX.Location = new System.Drawing.Point(212, 182);
            this.button_clear_TX.Name = "button_clear_TX";
            this.button_clear_TX.Size = new System.Drawing.Size(90, 36);
            this.button_clear_TX.TabIndex = 149;
            this.button_clear_TX.Text = "Clear TX";
            this.button_clear_TX.UseVisualStyleBackColor = true;
            this.button_clear_TX.Click += new System.EventHandler(this.button_clear_TX_Click);
            // 
            // label_RX
            // 
            this.label_RX.AutoSize = true;
            this.label_RX.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.label_RX.Location = new System.Drawing.Point(12, 266);
            this.label_RX.Name = "label_RX";
            this.label_RX.Size = new System.Drawing.Size(84, 20);
            this.label_RX.TabIndex = 151;
            this.label_RX.Text = "Réception";
            // 
            // label_Port_Serie
            // 
            this.label_Port_Serie.AutoSize = true;
            this.label_Port_Serie.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.label_Port_Serie.Location = new System.Drawing.Point(3, 3);
            this.label_Port_Serie.Name = "label_Port_Serie";
            this.label_Port_Serie.Size = new System.Drawing.Size(84, 20);
            this.label_Port_Serie.TabIndex = 140;
            this.label_Port_Serie.Text = "Port Série";
            // 
            // label_TX
            // 
            this.label_TX.AutoSize = true;
            this.label_TX.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.label_TX.Location = new System.Drawing.Point(12, 126);
            this.label_TX.Name = "label_TX";
            this.label_TX.Size = new System.Drawing.Size(110, 20);
            this.label_TX.TabIndex = 152;
            this.label_TX.Text = "Transmission";
            // 
            // textBox_TX
            // 
            this.textBox_TX.Location = new System.Drawing.Point(12, 154);
            this.textBox_TX.Multiline = true;
            this.textBox_TX.Name = "textBox_TX";
            this.textBox_TX.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBox_TX.Size = new System.Drawing.Size(193, 102);
            this.textBox_TX.TabIndex = 148;
            // 
            // button_Update_TX
            // 
            this.button_Update_TX.Enabled = false;
            this.button_Update_TX.Location = new System.Drawing.Point(212, 141);
            this.button_Update_TX.Name = "button_Update_TX";
            this.button_Update_TX.Size = new System.Drawing.Size(90, 35);
            this.button_Update_TX.TabIndex = 150;
            this.button_Update_TX.Text = "Transmit";
            this.button_Update_TX.UseVisualStyleBackColor = true;
            this.button_Update_TX.Click += new System.EventHandler(this.button_Update_TX_Click);
            // 
            // menu_Principal
            // 
            this.menu_Principal.Dock = System.Windows.Forms.DockStyle.None;
            this.menu_Principal.GripStyle = System.Windows.Forms.ToolStripGripStyle.Visible;
            this.menu_Principal.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menu_Principal.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menu_Fichier,
            this.menu_Affichage,
            this.menu_Config,
            this.menu_BuildFirmware,
            this.menu_Help});
            this.menu_Principal.Location = new System.Drawing.Point(0, 0);
            this.menu_Principal.Name = "menu_Principal";
            this.menu_Principal.Size = new System.Drawing.Size(376, 24);
            this.menu_Principal.Stretch = false;
            this.menu_Principal.TabIndex = 167;
            this.menu_Principal.Text = "menuStrip1";
            // 
            // menu_Fichier
            // 
            this.menu_Fichier.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuItem_Save,
            this.menuItem_Quit});
            this.menu_Fichier.Name = "menu_Fichier";
            this.menu_Fichier.Size = new System.Drawing.Size(54, 20);
            this.menu_Fichier.Text = "Fichier";
            // 
            // menuItem_Save
            // 
            this.menuItem_Save.Name = "menuItem_Save";
            this.menuItem_Save.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
            this.menuItem_Save.Size = new System.Drawing.Size(218, 22);
            this.menuItem_Save.Text = "Sauvegarder Config";
            this.menuItem_Save.Click += new System.EventHandler(this.menuItem_Save_Click);
            // 
            // menuItem_Quit
            // 
            this.menuItem_Quit.Name = "menuItem_Quit";
            this.menuItem_Quit.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.F4)));
            this.menuItem_Quit.Size = new System.Drawing.Size(218, 22);
            this.menuItem_Quit.Text = "Quitter";
            this.menuItem_Quit.Click += new System.EventHandler(this.menuItem_Quit_Click);
            // 
            // menu_Affichage
            // 
            this.menu_Affichage.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuItem_COM,
            this.menuItem_MAP_Param,
            this.menuItem_MAP,
            this.menuItem_Virtual,
            this.menuItemSplashScreen});
            this.menu_Affichage.Name = "menu_Affichage";
            this.menu_Affichage.Size = new System.Drawing.Size(70, 20);
            this.menu_Affichage.Text = "Affichage";
            // 
            // menuItem_COM
            // 
            this.menuItem_COM.Checked = true;
            this.menuItem_COM.CheckState = System.Windows.Forms.CheckState.Checked;
            this.menuItem_COM.Name = "menuItem_COM";
            this.menuItem_COM.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.D1)));
            this.menuItem_COM.Size = new System.Drawing.Size(185, 22);
            this.menuItem_COM.Text = "Com Série";
            this.menuItem_COM.Click += new System.EventHandler(this.menuItem_COM_Click);
            // 
            // menuItem_MAP_Param
            // 
            this.menuItem_MAP_Param.Checked = true;
            this.menuItem_MAP_Param.CheckState = System.Windows.Forms.CheckState.Checked;
            this.menuItem_MAP_Param.Name = "menuItem_MAP_Param";
            this.menuItem_MAP_Param.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.D2)));
            this.menuItem_MAP_Param.Size = new System.Drawing.Size(185, 22);
            this.menuItem_MAP_Param.Text = "Param terrain";
            this.menuItem_MAP_Param.Click += new System.EventHandler(this.menuItem_MAP_Param_Click);
            // 
            // menuItem_MAP
            // 
            this.menuItem_MAP.Checked = true;
            this.menuItem_MAP.CheckState = System.Windows.Forms.CheckState.Checked;
            this.menuItem_MAP.Name = "menuItem_MAP";
            this.menuItem_MAP.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.D3)));
            this.menuItem_MAP.Size = new System.Drawing.Size(185, 22);
            this.menuItem_MAP.Text = "Map terrain";
            this.menuItem_MAP.Click += new System.EventHandler(this.menuItem_MAP_Click);
            // 
            // menuItem_Virtual
            // 
            this.menuItem_Virtual.Name = "menuItem_Virtual";
            this.menuItem_Virtual.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.D4)));
            this.menuItem_Virtual.Size = new System.Drawing.Size(185, 22);
            this.menuItem_Virtual.Text = "Virtual Robot";
            this.menuItem_Virtual.Click += new System.EventHandler(this.menuItem_Virtual_Click);
            // 
            // menuItemSplashScreen
            // 
            this.menuItemSplashScreen.Checked = true;
            this.menuItemSplashScreen.CheckState = System.Windows.Forms.CheckState.Checked;
            this.menuItemSplashScreen.Name = "menuItemSplashScreen";
            this.menuItemSplashScreen.Size = new System.Drawing.Size(185, 22);
            this.menuItemSplashScreen.Text = "Splash Screen";
            this.menuItemSplashScreen.Click += new System.EventHandler(this.menuItemSplashScreen_Click);
            // 
            // menu_Config
            // 
            this.menu_Config.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuItem_RadarColor,
            this.menuItem_LineColor,
            this.MenuItemDatasCOM});
            this.menu_Config.Name = "menu_Config";
            this.menu_Config.Size = new System.Drawing.Size(93, 20);
            this.menu_Config.Text = "Configuration";
            // 
            // menuItem_RadarColor
            // 
            this.menuItem_RadarColor.Name = "menuItem_RadarColor";
            this.menuItem_RadarColor.Size = new System.Drawing.Size(193, 22);
            this.menuItem_RadarColor.Text = "Couleur objets radar";
            this.menuItem_RadarColor.Click += new System.EventHandler(this.menuItem_RadarColor_Click);
            // 
            // menuItem_LineColor
            // 
            this.menuItem_LineColor.Name = "menuItem_LineColor";
            this.menuItem_LineColor.Size = new System.Drawing.Size(193, 22);
            this.menuItem_LineColor.Text = "Couleur lignes radar";
            this.menuItem_LineColor.Click += new System.EventHandler(this.menuItem_LineColor_Click);
            // 
            // MenuItemDatasCOM
            // 
            this.MenuItemDatasCOM.Name = "MenuItemDatasCOM";
            this.MenuItemDatasCOM.Size = new System.Drawing.Size(193, 22);
            this.MenuItemDatasCOM.Text = "Datas Communication";
            this.MenuItemDatasCOM.Click += new System.EventHandler(this.MenuItemDatasCOM_Click);
            // 
            // menu_BuildFirmware
            // 
            this.menu_BuildFirmware.Name = "menu_BuildFirmware";
            this.menu_BuildFirmware.Size = new System.Drawing.Size(104, 20);
            this.menu_BuildFirmware.Text = "Build Firmware !";
            this.menu_BuildFirmware.Click += new System.EventHandler(this.menu_BuildFirmware_Click);
            // 
            // menu_Help
            // 
            this.menu_Help.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem1,
            this.toolStripMenuItem3,
            this.toolStripMenuItem4,
            this.toolStripMenuItem5,
            this.toolStripMenuItem6,
            this.menuItem_About});
            this.menu_Help.Name = "menu_Help";
            this.menu_Help.Size = new System.Drawing.Size(43, 20);
            this.menu_Help.Text = "Aide";
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(306, 22);
            this.toolStripMenuItem1.Text = "VC Redist 2010";
            // 
            // toolStripMenuItem3
            // 
            this.toolStripMenuItem3.Name = "toolStripMenuItem3";
            this.toolStripMenuItem3.Size = new System.Drawing.Size(306, 22);
            this.toolStripMenuItem3.Text = "VC Redist 2015";
            this.toolStripMenuItem3.Visible = false;
            this.toolStripMenuItem3.Click += new System.EventHandler(this.toolStripMenuItem3_Click);
            // 
            // toolStripMenuItem4
            // 
            this.toolStripMenuItem4.Name = "toolStripMenuItem4";
            this.toolStripMenuItem4.Size = new System.Drawing.Size(306, 22);
            this.toolStripMenuItem4.Text = ".Net Framework 4.0 Client (Win 7 only)";
            // 
            // toolStripMenuItem5
            // 
            this.toolStripMenuItem5.Name = "toolStripMenuItem5";
            this.toolStripMenuItem5.Size = new System.Drawing.Size(306, 22);
            this.toolStripMenuItem5.Text = ".Net Framework 4.5.1 (Win 7 only)";
            // 
            // toolStripMenuItem6
            // 
            this.toolStripMenuItem6.Name = "toolStripMenuItem6";
            this.toolStripMenuItem6.Size = new System.Drawing.Size(306, 22);
            this.toolStripMenuItem6.Text = "Build Tools C++ 2015 (inclus le win 8.1 SDK) ";
            // 
            // menuItem_About
            // 
            this.menuItem_About.Name = "menuItem_About";
            this.menuItem_About.Size = new System.Drawing.Size(306, 22);
            this.menuItem_About.Text = "A propos";
            this.menuItem_About.Click += new System.EventHandler(this.menuItem_About_Click);
            // 
            // panel_Robot
            // 
            this.panel_Robot.Controls.Add(this.button_MAJVisiGraph);
            this.panel_Robot.Controls.Add(this.button_VisiGraph);
            this.panel_Robot.Controls.Add(this.button_sharp_enable);
            this.panel_Robot.Controls.Add(this.button_sharp_IO);
            this.panel_Robot.Controls.Add(this.label_angl);
            this.panel_Robot.Controls.Add(this.label_dist);
            this.panel_Robot.Controls.Add(this.comboBox_Map);
            this.panel_Robot.Controls.Add(this.label_X_Robot);
            this.panel_Robot.Controls.Add(this.textBox_X_Robot);
            this.panel_Robot.Controls.Add(this.textBox_marge_robot);
            this.panel_Robot.Controls.Add(this.textBox_diametre_robot);
            this.panel_Robot.Controls.Add(this.label_Aide2);
            this.panel_Robot.Controls.Add(this.label_Y_Robot);
            this.panel_Robot.Controls.Add(this.buttonGraph);
            this.panel_Robot.Controls.Add(this.label_Aide1);
            this.panel_Robot.Controls.Add(this.textBox_Y_Robot);
            this.panel_Robot.Controls.Add(this.label_tolerance_robot);
            this.panel_Robot.Controls.Add(this.label_A_Robot);
            this.panel_Robot.Controls.Add(this.label_diametre_robot);
            this.panel_Robot.Controls.Add(this.textBox_Mouse);
            this.panel_Robot.Controls.Add(this.textBox_A_Robot);
            this.panel_Robot.Controls.Add(this.pictureBox_Repere);
            this.panel_Robot.Location = new System.Drawing.Point(310, 25);
            this.panel_Robot.Name = "panel_Robot";
            this.panel_Robot.Size = new System.Drawing.Size(154, 559);
            this.panel_Robot.TabIndex = 169;
            // 
            // button_MAJVisiGraph
            // 
            this.button_MAJVisiGraph.Location = new System.Drawing.Point(20, 466);
            this.button_MAJVisiGraph.Name = "button_MAJVisiGraph";
            this.button_MAJVisiGraph.Size = new System.Drawing.Size(112, 24);
            this.button_MAJVisiGraph.TabIndex = 177;
            this.button_MAJVisiGraph.Text = "MAJ Visi Graph OFF";
            this.button_MAJVisiGraph.UseVisualStyleBackColor = true;
            this.button_MAJVisiGraph.Click += new System.EventHandler(this.button_MAJVisiGraph_Click);
            // 
            // button_VisiGraph
            // 
            this.button_VisiGraph.Location = new System.Drawing.Point(20, 437);
            this.button_VisiGraph.Name = "button_VisiGraph";
            this.button_VisiGraph.Size = new System.Drawing.Size(112, 24);
            this.button_VisiGraph.TabIndex = 177;
            this.button_VisiGraph.Text = "Visibility Graph OFF";
            this.button_VisiGraph.UseVisualStyleBackColor = true;
            this.button_VisiGraph.Click += new System.EventHandler(this.button_VisiGraph_Click);
            // 
            // button_sharp_enable
            // 
            this.button_sharp_enable.Location = new System.Drawing.Point(20, 407);
            this.button_sharp_enable.Name = "button_sharp_enable";
            this.button_sharp_enable.Size = new System.Drawing.Size(94, 24);
            this.button_sharp_enable.TabIndex = 176;
            this.button_sharp_enable.Text = "Sharp Disable";
            this.button_sharp_enable.UseVisualStyleBackColor = true;
            this.button_sharp_enable.Click += new System.EventHandler(this.button_sharp_enable_Click);
            // 
            // button_sharp_IO
            // 
            this.button_sharp_IO.Location = new System.Drawing.Point(20, 381);
            this.button_sharp_IO.Name = "button_sharp_IO";
            this.button_sharp_IO.Size = new System.Drawing.Size(94, 24);
            this.button_sharp_IO.TabIndex = 176;
            this.button_sharp_IO.Text = "Sharp Exported";
            this.button_sharp_IO.UseVisualStyleBackColor = true;
            this.button_sharp_IO.Click += new System.EventHandler(this.button_sharp_IO_Click);
            // 
            // label_angl
            // 
            this.label_angl.AutoSize = true;
            this.label_angl.Location = new System.Drawing.Point(8, 238);
            this.label_angl.Name = "label_angl";
            this.label_angl.Size = new System.Drawing.Size(35, 13);
            this.label_angl.TabIndex = 175;
            this.label_angl.Text = "label1";
            // 
            // label_dist
            // 
            this.label_dist.AutoSize = true;
            this.label_dist.Location = new System.Drawing.Point(8, 215);
            this.label_dist.Name = "label_dist";
            this.label_dist.Size = new System.Drawing.Size(35, 13);
            this.label_dist.TabIndex = 175;
            this.label_dist.Text = "label1";
            // 
            // comboBox_Map
            // 
            this.comboBox_Map.FormattingEnabled = true;
            this.comboBox_Map.Items.AddRange(new object[] {
            "terrain",
            "terrain_grid",
            "terrain_cls",
            "terrain_cls_grid",
            "terrain_2015",
            "terrain_2015_grid",
            "terrain_2017",
            "terrain_2017_grid",
            "terrain_2023",
            "terrain_2023_2"});
            this.comboBox_Map.Location = new System.Drawing.Point(6, 355);
            this.comboBox_Map.Name = "comboBox_Map";
            this.comboBox_Map.Size = new System.Drawing.Size(135, 21);
            this.comboBox_Map.TabIndex = 174;
            this.comboBox_Map.Text = "Select the map";
            this.comboBox_Map.SelectedIndexChanged += new System.EventHandler(this.comboBox_Map_SelectedIndexChanged);
            // 
            // textBox_marge_robot
            // 
            this.textBox_marge_robot.Location = new System.Drawing.Point(74, 71);
            this.textBox_marge_robot.Name = "textBox_marge_robot";
            this.textBox_marge_robot.Size = new System.Drawing.Size(43, 20);
            this.textBox_marge_robot.TabIndex = 161;
            this.textBox_marge_robot.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.textBox_marge_robot_PreviewKeyDown);
            // 
            // buttonGraph
            // 
            this.buttonGraph.Location = new System.Drawing.Point(20, 514);
            this.buttonGraph.Name = "buttonGraph";
            this.buttonGraph.Size = new System.Drawing.Size(112, 24);
            this.buttonGraph.TabIndex = 169;
            this.buttonGraph.Text = "Graphiques";
            this.buttonGraph.UseVisualStyleBackColor = true;
            this.buttonGraph.Click += new System.EventHandler(this.buttonGraph_Click);
            // 
            // label_tolerance_robot
            // 
            this.label_tolerance_robot.AutoSize = true;
            this.label_tolerance_robot.Location = new System.Drawing.Point(62, 54);
            this.label_tolerance_robot.Name = "label_tolerance_robot";
            this.label_tolerance_robot.Size = new System.Drawing.Size(82, 13);
            this.label_tolerance_robot.TabIndex = 138;
            this.label_tolerance_robot.Text = "Tolerance robot";
            // 
            // pictureBox_Repere
            // 
            this.pictureBox_Repere.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox_Repere.Image")));
            this.pictureBox_Repere.Location = new System.Drawing.Point(6, 259);
            this.pictureBox_Repere.Name = "pictureBox_Repere";
            this.pictureBox_Repere.Size = new System.Drawing.Size(90, 90);
            this.pictureBox_Repere.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox_Repere.TabIndex = 163;
            this.pictureBox_Repere.TabStop = false;
            // 
            // timer_update_robot
            // 
            this.timer_update_robot.Interval = 30;
            this.timer_update_robot.Tick += new System.EventHandler(this.timer_update_robot_Tick);
            // 
            // panel_Com
            // 
            this.panel_Com.Controls.Add(this.label_Timer_Manual_Receive);
            this.panel_Com.Controls.Add(this.textBox_Timer_Manual_Receive);
            this.panel_Com.Controls.Add(this.textBox_ServerPort);
            this.panel_Com.Controls.Add(this.textBox_ServerAddress);
            this.panel_Com.Controls.Add(this.button_ClientSocket);
            this.panel_Com.Controls.Add(this.checkBox_Parity);
            this.panel_Com.Controls.Add(this.button_Manual_Receive);
            this.panel_Com.Controls.Add(this.label_erreurConnexion);
            this.panel_Com.Controls.Add(this.label_erreurData);
            this.panel_Com.Controls.Add(this.label_trackBar_Data);
            this.panel_Com.Controls.Add(this.label_trackBar_Value);
            this.panel_Com.Controls.Add(this.label_trackBar_Max);
            this.panel_Com.Controls.Add(this.label_trackBar_End);
            this.panel_Com.Controls.Add(this.label_trackBar_Start);
            this.panel_Com.Controls.Add(this.label_byte_to_read);
            this.panel_Com.Controls.Add(this.trackBar_log);
            this.panel_Com.Controls.Add(this.button_Update_TX);
            this.panel_Com.Controls.Add(this.textBox_TX);
            this.panel_Com.Controls.Add(this.label_Socket);
            this.panel_Com.Controls.Add(this.label_Port_Serie);
            this.panel_Com.Controls.Add(this.label_TX);
            this.panel_Com.Controls.Add(this.label_RX);
            this.panel_Com.Controls.Add(this.label_bps);
            this.panel_Com.Controls.Add(this.button_clear_RX);
            this.panel_Com.Controls.Add(this.comboBox_Port_Serie);
            this.panel_Com.Controls.Add(this.comboBox_bps);
            this.panel_Com.Controls.Add(this.button_clear_TX);
            this.panel_Com.Controls.Add(this.button_open_uart);
            this.panel_Com.Controls.Add(this.textBox_RX);
            this.panel_Com.Controls.Add(this.button_close_uart);
            this.panel_Com.Location = new System.Drawing.Point(0, 25);
            this.panel_Com.Name = "panel_Com";
            this.panel_Com.Size = new System.Drawing.Size(309, 559);
            this.panel_Com.TabIndex = 171;
            // 
            // label_Timer_Manual_Receive
            // 
            this.label_Timer_Manual_Receive.AutoSize = true;
            this.label_Timer_Manual_Receive.Location = new System.Drawing.Point(236, 333);
            this.label_Timer_Manual_Receive.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label_Timer_Manual_Receive.Name = "label_Timer_Manual_Receive";
            this.label_Timer_Manual_Receive.Size = new System.Drawing.Size(69, 13);
            this.label_Timer_Manual_Receive.TabIndex = 180;
            this.label_Timer_Manual_Receive.Text = "millisecondes";
            // 
            // textBox_Timer_Manual_Receive
            // 
            this.textBox_Timer_Manual_Receive.Location = new System.Drawing.Point(208, 331);
            this.textBox_Timer_Manual_Receive.Margin = new System.Windows.Forms.Padding(2);
            this.textBox_Timer_Manual_Receive.Name = "textBox_Timer_Manual_Receive";
            this.textBox_Timer_Manual_Receive.Size = new System.Drawing.Size(27, 20);
            this.textBox_Timer_Manual_Receive.TabIndex = 179;
            this.textBox_Timer_Manual_Receive.Text = "50";
            this.textBox_Timer_Manual_Receive.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.textBox_Timer_Manual_Receive_PreviewKeyDown);
            // 
            // textBox_ServerPort
            // 
            this.textBox_ServerPort.Location = new System.Drawing.Point(102, 84);
            this.textBox_ServerPort.Name = "textBox_ServerPort";
            this.textBox_ServerPort.Size = new System.Drawing.Size(40, 20);
            this.textBox_ServerPort.TabIndex = 178;
            this.textBox_ServerPort.Text = "9000";
            this.textBox_ServerPort.Visible = false;
            // 
            // textBox_ServerAddress
            // 
            this.textBox_ServerAddress.Location = new System.Drawing.Point(7, 84);
            this.textBox_ServerAddress.Name = "textBox_ServerAddress";
            this.textBox_ServerAddress.Size = new System.Drawing.Size(89, 20);
            this.textBox_ServerAddress.TabIndex = 178;
            this.textBox_ServerAddress.Text = "192.168.1.39";
            this.textBox_ServerAddress.Visible = false;
            // 
            // button_ClientSocket
            // 
            this.button_ClientSocket.Enabled = false;
            this.button_ClientSocket.Location = new System.Drawing.Point(166, 72);
            this.button_ClientSocket.Name = "button_ClientSocket";
            this.button_ClientSocket.Size = new System.Drawing.Size(130, 31);
            this.button_ClientSocket.TabIndex = 177;
            this.button_ClientSocket.Text = "Connect to RPi";
            this.button_ClientSocket.UseVisualStyleBackColor = true;
            this.button_ClientSocket.Visible = false;
            this.button_ClientSocket.Click += new System.EventHandler(this.button_ClientSocket_Click);
            // 
            // checkBox_Parity
            // 
            this.checkBox_Parity.AutoSize = true;
            this.checkBox_Parity.Checked = true;
            this.checkBox_Parity.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBox_Parity.Location = new System.Drawing.Point(97, 48);
            this.checkBox_Parity.Name = "checkBox_Parity";
            this.checkBox_Parity.Size = new System.Drawing.Size(53, 17);
            this.checkBox_Parity.TabIndex = 174;
            this.checkBox_Parity.Text = "Parité";
            this.checkBox_Parity.UseVisualStyleBackColor = true;
            // 
            // button_Manual_Receive
            // 
            this.button_Manual_Receive.Location = new System.Drawing.Point(212, 292);
            this.button_Manual_Receive.Name = "button_Manual_Receive";
            this.button_Manual_Receive.Size = new System.Drawing.Size(90, 38);
            this.button_Manual_Receive.TabIndex = 173;
            this.button_Manual_Receive.Text = "Manual Receive";
            this.button_Manual_Receive.UseVisualStyleBackColor = true;
            this.button_Manual_Receive.Click += new System.EventHandler(this.button_Manual_Receive_Click);
            // 
            // label_erreurConnexion
            // 
            this.label_erreurConnexion.AutoSize = true;
            this.label_erreurConnexion.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label_erreurConnexion.ForeColor = System.Drawing.Color.Red;
            this.label_erreurConnexion.Location = new System.Drawing.Point(8, 107);
            this.label_erreurConnexion.Name = "label_erreurConnexion";
            this.label_erreurConnexion.Size = new System.Drawing.Size(170, 17);
            this.label_erreurConnexion.TabIndex = 172;
            this.label_erreurConnexion.Text = "Erreur de connexion : ";
            this.label_erreurConnexion.Visible = false;
            this.label_erreurConnexion.DoubleClick += new System.EventHandler(this.label_erreur_data_DoubleClick);
            // 
            // label_erreurData
            // 
            this.label_erreurData.AutoSize = true;
            this.label_erreurData.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label_erreurData.ForeColor = System.Drawing.Color.Red;
            this.label_erreurData.Location = new System.Drawing.Point(3, 493);
            this.label_erreurData.Name = "label_erreurData";
            this.label_erreurData.Size = new System.Drawing.Size(129, 17);
            this.label_erreurData.TabIndex = 172;
            this.label_erreurData.Text = "Erreur de data : ";
            this.label_erreurData.Visible = false;
            this.label_erreurData.DoubleClick += new System.EventHandler(this.label_erreur_data_DoubleClick);
            // 
            // label_trackBar_Data
            // 
            this.label_trackBar_Data.AutoSize = true;
            this.label_trackBar_Data.Location = new System.Drawing.Point(9, 471);
            this.label_trackBar_Data.Name = "label_trackBar_Data";
            this.label_trackBar_Data.Size = new System.Drawing.Size(67, 13);
            this.label_trackBar_Data.TabIndex = 171;
            this.label_trackBar_Data.Text = "Current Data";
            // 
            // label_trackBar_Value
            // 
            this.label_trackBar_Value.AutoSize = true;
            this.label_trackBar_Value.Location = new System.Drawing.Point(70, 424);
            this.label_trackBar_Value.Name = "label_trackBar_Value";
            this.label_trackBar_Value.Size = new System.Drawing.Size(71, 13);
            this.label_trackBar_Value.TabIndex = 171;
            this.label_trackBar_Value.Text = "Current Value";
            // 
            // label_trackBar_Max
            // 
            this.label_trackBar_Max.AutoSize = true;
            this.label_trackBar_Max.Location = new System.Drawing.Point(228, 410);
            this.label_trackBar_Max.Name = "label_trackBar_Max";
            this.label_trackBar_Max.Size = new System.Drawing.Size(27, 13);
            this.label_trackBar_Max.TabIndex = 171;
            this.label_trackBar_Max.Text = "Max";
            // 
            // label_trackBar_End
            // 
            this.label_trackBar_End.AutoSize = true;
            this.label_trackBar_End.Location = new System.Drawing.Point(228, 423);
            this.label_trackBar_End.Name = "label_trackBar_End";
            this.label_trackBar_End.Size = new System.Drawing.Size(26, 13);
            this.label_trackBar_End.TabIndex = 171;
            this.label_trackBar_End.Text = "End";
            // 
            // label_trackBar_Start
            // 
            this.label_trackBar_Start.AutoSize = true;
            this.label_trackBar_Start.Location = new System.Drawing.Point(13, 425);
            this.label_trackBar_Start.Name = "label_trackBar_Start";
            this.label_trackBar_Start.Size = new System.Drawing.Size(29, 13);
            this.label_trackBar_Start.TabIndex = 171;
            this.label_trackBar_Start.Text = "Start";
            // 
            // label_byte_to_read
            // 
            this.label_byte_to_read.AutoSize = true;
            this.label_byte_to_read.Location = new System.Drawing.Point(214, 250);
            this.label_byte_to_read.Name = "label_byte_to_read";
            this.label_byte_to_read.Size = new System.Drawing.Size(73, 13);
            this.label_byte_to_read.TabIndex = 170;
            this.label_byte_to_read.Text = "Byte to read : ";
            // 
            // trackBar_log
            // 
            this.trackBar_log.AutoSize = false;
            this.trackBar_log.Location = new System.Drawing.Point(12, 441);
            this.trackBar_log.Name = "trackBar_log";
            this.trackBar_log.Size = new System.Drawing.Size(290, 42);
            this.trackBar_log.TabIndex = 1;
            this.trackBar_log.ValueChanged += new System.EventHandler(this.trackBar_log_ValueChanged);
            // 
            // label_Socket
            // 
            this.label_Socket.AutoSize = true;
            this.label_Socket.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.label_Socket.Location = new System.Drawing.Point(3, 60);
            this.label_Socket.Name = "label_Socket";
            this.label_Socket.Size = new System.Drawing.Size(98, 20);
            this.label_Socket.TabIndex = 140;
            this.label_Socket.Text = "Socket TCP";
            this.label_Socket.Visible = false;
            // 
            // comboBox_Port_Serie
            // 
            this.comboBox_Port_Serie.FormattingEnabled = true;
            this.comboBox_Port_Serie.Items.AddRange(new object[] {
            "COM11"});
            this.comboBox_Port_Serie.Location = new System.Drawing.Point(7, 26);
            this.comboBox_Port_Serie.Name = "comboBox_Port_Serie";
            this.comboBox_Port_Serie.Size = new System.Drawing.Size(80, 21);
            this.comboBox_Port_Serie.TabIndex = 145;
            this.comboBox_Port_Serie.Text = "Select Port";
            this.comboBox_Port_Serie.SelectedIndexChanged += new System.EventHandler(this.comboBox_Port_Serie_SelectedIndexChanged);
            this.comboBox_Port_Serie.Click += new System.EventHandler(this.comboBox_Port_Serie_Click);
            // 
            // menu_Log
            // 
            this.menu_Log.Dock = System.Windows.Forms.DockStyle.None;
            this.menu_Log.GripStyle = System.Windows.Forms.ToolStripGripStyle.Visible;
            this.menu_Log.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menu_Log.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuItem_Record,
            this.menuItem_Ouvrir,
            this.menuItem_Start,
            this.menuItem_Stop,
            this.menuItem_Delete});
            this.menu_Log.Location = new System.Drawing.Point(375, 0);
            this.menu_Log.Name = "menu_Log";
            this.menu_Log.Size = new System.Drawing.Size(406, 28);
            this.menu_Log.TabIndex = 173;
            this.menu_Log.Text = "menuStrip1";
            // 
            // menuItem_Record
            // 
            this.menuItem_Record.AccessibleRole = System.Windows.Forms.AccessibleRole.CheckButton;
            this.menuItem_Record.Image = ((System.Drawing.Image)(resources.GetObject("menuItem_Record.Image")));
            this.menuItem_Record.Name = "menuItem_Record";
            this.menuItem_Record.Size = new System.Drawing.Size(76, 24);
            this.menuItem_Record.Text = "Record";
            this.menuItem_Record.Click += new System.EventHandler(this.menuItem_Record_Click);
            // 
            // menuItem_Ouvrir
            // 
            this.menuItem_Ouvrir.Image = ((System.Drawing.Image)(resources.GetObject("menuItem_Ouvrir.Image")));
            this.menuItem_Ouvrir.Name = "menuItem_Ouvrir";
            this.menuItem_Ouvrir.Size = new System.Drawing.Size(92, 24);
            this.menuItem_Ouvrir.Text = "Ouvrir log";
            this.menuItem_Ouvrir.Click += new System.EventHandler(this.menuItem_Ouvrir_Click);
            // 
            // menuItem_Start
            // 
            this.menuItem_Start.Image = ((System.Drawing.Image)(resources.GetObject("menuItem_Start.Image")));
            this.menuItem_Start.Name = "menuItem_Start";
            this.menuItem_Start.Size = new System.Drawing.Size(63, 24);
            this.menuItem_Start.Text = "Start";
            this.menuItem_Start.Click += new System.EventHandler(this.menuItem_Start_Click);
            // 
            // menuItem_Stop
            // 
            this.menuItem_Stop.Enabled = false;
            this.menuItem_Stop.Image = ((System.Drawing.Image)(resources.GetObject("menuItem_Stop.Image")));
            this.menuItem_Stop.Name = "menuItem_Stop";
            this.menuItem_Stop.Size = new System.Drawing.Size(63, 24);
            this.menuItem_Stop.Text = "Stop";
            this.menuItem_Stop.Click += new System.EventHandler(this.menuItem_Stop_Click);
            // 
            // menuItem_Delete
            // 
            this.menuItem_Delete.Image = ((System.Drawing.Image)(resources.GetObject("menuItem_Delete.Image")));
            this.menuItem_Delete.Name = "menuItem_Delete";
            this.menuItem_Delete.Size = new System.Drawing.Size(100, 24);
            this.menuItem_Delete.Text = "Delete Logs";
            this.menuItem_Delete.Click += new System.EventHandler(this.menuItem_Delete_Click);
            // 
            // timer_transmit_uart
            // 
            this.timer_transmit_uart.Enabled = true;
            this.timer_transmit_uart.Interval = 50;
            this.timer_transmit_uart.Tick += new System.EventHandler(this.timer_transmit_uart_Tick);
            // 
            // timer_manual_receive
            // 
            this.timer_manual_receive.Tick += new System.EventHandler(this.timer_manual_receive_Tick);
            // 
            // pictureBox_Map
            // 
            this.pictureBox_Map.Location = new System.Drawing.Point(466, 25);
            this.pictureBox_Map.Margin = new System.Windows.Forms.Padding(0);
            this.pictureBox_Map.Name = "pictureBox_Map";
            this.pictureBox_Map.Size = new System.Drawing.Size(563, 400);
            this.pictureBox_Map.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox_Map.TabIndex = 155;
            this.pictureBox_Map.TabStop = false;
            this.pictureBox_Map.Paint += new System.Windows.Forms.PaintEventHandler(this.pictureBox_Map_Paint);
            this.pictureBox_Map.DoubleClick += new System.EventHandler(this.pictureBox_Map_DoubleClick);
            this.pictureBox_Map.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pictureBox_Map_MouseMove);
            // 
            // ucTerrain1
            // 
            this.ucTerrain1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ucTerrain1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("ucTerrain1.BackgroundImage")));
            this.ucTerrain1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ucTerrain1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ucTerrain1.Location = new System.Drawing.Point(500, 51);
            this.ucTerrain1.Margin = new System.Windows.Forms.Padding(0);
            this.ucTerrain1.Name = "ucTerrain1";
            this.ucTerrain1.Size = new System.Drawing.Size(386, 533);
            this.ucTerrain1.TabIndex = 177;
            // 
            // Robot_1
            // 
            this.Robot_1.Angle = 0F;
            this.Robot_1.BackColor = System.Drawing.Color.Transparent;
            this.Robot_1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("Robot_1.BackgroundImage")));
            this.Robot_1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.Robot_1.ImageOpacity = 100F;
            this.Robot_1.IsMovable = true;
            this.Robot_1.Location = new System.Drawing.Point(594, -208);
            this.Robot_1.Name = "Robot_1";
            this.Robot_1.SetParent = this;
            this.Robot_1.Size = new System.Drawing.Size(60, 65);
            this.Robot_1.TabIndex = 174;
            this.Robot_1.TabStop = false;
            this.Robot_1.Tolerance = 0;
            this.Robot_1.X = 624;
            this.Robot_1.Y = 811;
            // 
            // Pf_End
            // 
            this.Pf_End.Angle = 0F;
            this.Pf_End.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("Pf_End.BackgroundImage")));
            this.Pf_End.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.Pf_End.ImageOpacity = 100F;
            this.Pf_End.IsMovable = false;
            this.Pf_End.Location = new System.Drawing.Point(-4, -6008);
            this.Pf_End.Name = "Pf_End";
            this.Pf_End.SetParent = this;
            this.Pf_End.Size = new System.Drawing.Size(8, 8);
            this.Pf_End.TabIndex = 176;
            this.Pf_End.TabStop = false;
            this.Pf_End.Tolerance = 0;
            this.Pf_End.X = 0;
            this.Pf_End.Y = 6639;
            // 
            // Robot_2
            // 
            this.Robot_2.Angle = 0F;
            this.Robot_2.BackColor = System.Drawing.Color.Transparent;
            this.Robot_2.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("Robot_2.BackgroundImage")));
            this.Robot_2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.Robot_2.ImageOpacity = 50F;
            this.Robot_2.IsMovable = true;
            this.Robot_2.Location = new System.Drawing.Point(500, -240);
            this.Robot_2.Name = "Robot_2";
            this.Robot_2.SetParent = this;
            this.Robot_2.Size = new System.Drawing.Size(60, 65);
            this.Robot_2.TabIndex = 175;
            this.Robot_2.TabStop = false;
            this.Robot_2.Tolerance = 0;
            this.Robot_2.X = 530;
            this.Robot_2.Y = 843;
            // 
            // Pf_Start
            // 
            this.Pf_Start.Angle = 0F;
            this.Pf_Start.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("Pf_Start.BackgroundImage")));
            this.Pf_Start.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.Pf_Start.ImageOpacity = 100F;
            this.Pf_Start.IsMovable = false;
            this.Pf_Start.Location = new System.Drawing.Point(-4, -6008);
            this.Pf_Start.Name = "Pf_Start";
            this.Pf_Start.SetParent = this;
            this.Pf_Start.Size = new System.Drawing.Size(8, 8);
            this.Pf_Start.TabIndex = 176;
            this.Pf_Start.TabStop = false;
            this.Pf_Start.Tolerance = 0;
            this.Pf_Start.X = 0;
            this.Pf_Start.Y = 6639;
            // 
            // robot_Interface
            // 
            this.robot_Interface.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.robot_Interface.Location = new System.Drawing.Point(1034, 25);
            this.robot_Interface.Margin = new System.Windows.Forms.Padding(4);
            this.robot_Interface.Name = "robot_Interface";
            this.robot_Interface.Size = new System.Drawing.Size(215, 524);
            this.robot_Interface.TabIndex = 170;
            this.robot_Interface.Visible = false;
            // 
            // Form_Mecapi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(1257, 596);
            this.Controls.Add(this.ucTerrain1);
            this.Controls.Add(this.Robot_1);
            this.Controls.Add(this.Pf_End);
            this.Controls.Add(this.Robot_2);
            this.Controls.Add(this.Pf_Start);
            this.Controls.Add(this.pictureBox_Map);
            this.Controls.Add(this.robot_Interface);
            this.Controls.Add(this.panel_Robot);
            this.Controls.Add(this.menu_Principal);
            this.Controls.Add(this.menu_Log);
            this.Controls.Add(this.panel_Com);
            this.DoubleBuffered = true;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menu_Principal;
            this.Name = "Form_Mecapi";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MecAppli";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form_Mecapi_FormClosing);
            this.Load += new System.EventHandler(this.Form_Mecapi_Load);
            this.menu_Principal.ResumeLayout(false);
            this.menu_Principal.PerformLayout();
            this.panel_Robot.ResumeLayout(false);
            this.panel_Robot.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Repere)).EndInit();
            this.panel_Com.ResumeLayout(false);
            this.panel_Com.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar_log)).EndInit();
            this.menu_Log.ResumeLayout(false);
            this.menu_Log.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Map)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label_A_Robot;
        private System.Windows.Forms.PictureBox pictureBox_Map;
        private System.Windows.Forms.Label label_Aide1;
        private System.Windows.Forms.Label label_Aide2;
        private System.Windows.Forms.TextBox textBox_A_Robot;
        private System.Windows.Forms.TextBox textBox_Y_Robot;
        private System.Windows.Forms.TextBox textBox_X_Robot;
        private System.Windows.Forms.Label label_X_Robot;
        private System.Windows.Forms.Label label_Y_Robot;
        private System.Windows.Forms.PictureBox pictureBox_Repere;
        private System.Windows.Forms.TextBox textBox_RX;
        private System.Windows.Forms.Label label_TX;
        private System.Windows.Forms.Label label_Port_Serie;
        private System.Windows.Forms.Label label_RX;
        private System.Windows.Forms.Button button_clear_TX;
        private System.Windows.Forms.Label label_bps;
        private System.Windows.Forms.ComboBox comboBox_bps;
        private System.Windows.Forms.Button button_open_uart;
        private System.Windows.Forms.Button button_clear_RX;
        private System.Windows.Forms.Button button_close_uart;
        private System.Windows.Forms.Label label_diametre_robot;
        private System.Windows.Forms.TextBox textBox_diametre_robot;
        private System.Windows.Forms.ColorDialog colorDialog1;
        private System.Windows.Forms.TextBox textBox_Mouse;
        private System.Windows.Forms.TextBox textBox_TX;
        private System.Windows.Forms.MenuStrip menu_Principal;
        private System.Windows.Forms.ToolStripMenuItem menu_Affichage;
        private System.Windows.Forms.ToolStripMenuItem menuItem_COM;
        private System.Windows.Forms.ToolStripMenuItem menuItem_MAP;
        private System.Windows.Forms.ToolStripMenuItem menu_Fichier;
        private System.Windows.Forms.ToolStripMenuItem menuItem_Save;
        private System.Windows.Forms.ToolStripMenuItem menuItem_Quit;
        private System.Windows.Forms.ToolStripMenuItem menu_Help;
        private System.Windows.Forms.ToolStripMenuItem menuItem_About;
        private System.Windows.Forms.Button button_Update_TX;
        private System.Windows.Forms.Panel panel_Robot;
        private System.Windows.Forms.Timer timer_update_robot;
        private Robot_Firmware_Interface robot_Interface;
        private System.Windows.Forms.Button buttonGraph;
        private System.Windows.Forms.ToolStripMenuItem menuItem_Virtual;
        private System.Windows.Forms.ToolStripMenuItem menuItem_MAP_Param;
        private System.Windows.Forms.Panel panel_Com;
        private System.Windows.Forms.ComboBox comboBox_Port_Serie;
        private System.Windows.Forms.ToolStripMenuItem menu_Config;
        private System.Windows.Forms.ToolStripMenuItem menuItem_RadarColor;
        private System.Windows.Forms.ToolStripMenuItem menuItem_LineColor;
        private System.Windows.Forms.TrackBar trackBar_log;
        private System.Windows.Forms.MenuStrip menu_Log;
        private System.Windows.Forms.ToolStripMenuItem menuItem_Start;
        private System.Windows.Forms.ToolStripMenuItem menuItem_Record;
        private System.Windows.Forms.ToolStripMenuItem menuItem_Stop;
        private System.Windows.Forms.ToolStripMenuItem menuItem_Delete;
        private System.Windows.Forms.ToolStripMenuItem menuItem_Ouvrir;
        private System.Windows.Forms.ComboBox comboBox_Map;
        private Robot Robot_1;
        private Robot Robot_2;
        private System.Windows.Forms.Label label_byte_to_read;
        private System.Windows.Forms.Label label_trackBar_Max;
        private System.Windows.Forms.Label label_trackBar_End;
        private System.Windows.Forms.Label label_trackBar_Start;
        private System.Windows.Forms.Label label_trackBar_Value;
        private System.Windows.Forms.Label label_trackBar_Data;
        private System.Windows.Forms.Label label_erreurData;
        private System.Windows.Forms.Label label_dist;
        private System.Windows.Forms.Label label_angl;
        private System.Windows.Forms.Button button_Manual_Receive;
        private Robot Pf_End;
        private Robot Pf_Start;
        private System.Windows.Forms.Button button_sharp_IO;
        private System.Windows.Forms.Timer timer_transmit_uart;
        private System.Windows.Forms.CheckBox checkBox_Parity;
        private System.Windows.Forms.Button button_ClientSocket;
        private System.Windows.Forms.ToolStripMenuItem MenuItemDatasCOM;
        private System.Windows.Forms.TextBox textBox_ServerAddress;
        private System.Windows.Forms.Label label_Socket;
        private System.Windows.Forms.TextBox textBox_ServerPort;
        private System.Windows.Forms.Label label_erreurConnexion;
        private System.Windows.Forms.Button button_sharp_enable;
        private System.Windows.Forms.ToolStripMenuItem menu_BuildFirmware;
        private System.Windows.Forms.Timer timer_manual_receive;
        private System.Windows.Forms.Label label_Timer_Manual_Receive;
        private System.Windows.Forms.TextBox textBox_Timer_Manual_Receive;
        private System.Windows.Forms.Button button_VisiGraph;
        private System.Windows.Forms.TextBox textBox_marge_robot;
        private System.Windows.Forms.Label label_tolerance_robot;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem3;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem4;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem5;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem6;
        private System.Windows.Forms.Button button_MAJVisiGraph;
        private System.Windows.Forms.ToolStripMenuItem menuItemSplashScreen;
        private ucTerrain ucTerrain1;
    }
}

