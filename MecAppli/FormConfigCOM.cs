using System;
using System.Collections.Generic;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Space_Name_Mecapitronic.Properties;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Collections.Specialized;

namespace Space_Name_Mecapitronic
{
    public partial class Form_Config_COM : Form
    {
        private List<SerialData> _serialDataList;

        public Form_Config_COM()
        {
            InitializeComponent();
            this.Visible = true;
            this.Visible = false;
        }

        public List<SerialData> SerialDataList
        {
            get { return _serialDataList; }
            set { }
        }

        private void button_Validate_Click(object sender, EventArgs e)
        {
            Settings.Default.List_Serial_Data_Index = new Int32[_serialDataList.Count];
            Settings.Default.List_Serial_Data_Valid = new Boolean[_serialDataList.Count];
            for (int i = 0; i < _serialDataList.Count; i++)
            {
                Settings.Default.List_Serial_Data_Index[i] = _serialDataList[i].SelectedIndex;
                Settings.Default.List_Serial_Data_Valid[i] = _serialDataList[i].ValidData;
            }
            Settings.Default.Save();
            this.Close();
        }

        private void button_Cancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormConfig_COM_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            this.Visible = false;
        }

        private void FormConfig_COM_Load(object sender, EventArgs e)
        {
            _serialDataList = new List<SerialData>();
            int length = 0;
            if (Settings.Default.List_Serial_Data_Valid.Length == Settings.Default.List_Serial_Data_Index.Length)
                length = Settings.Default.List_Serial_Data_Valid.Length;
            else
                length = Math.Min(Settings.Default.List_Serial_Data_Valid.Length, Settings.Default.List_Serial_Data_Index.Length);

            for (int i = 0; i < length; i++)
            {
                _serialDataList.Add(new SerialData(Settings.Default.List_Serial_Data_Index[i], Settings.Default.List_Serial_Data_Valid[i]));
            }
            for (int i = 0; i < _serialDataList.Count; i++)
            {
                Ajouter_Champ(i);
            }
        }

        private void Ajouter_Champ(int index)
        {
            ComboBox comboBox_temp = new ComboBox();
            comboBox_temp.FormattingEnabled = true;
            bool bNew = false;
            if (_serialDataList.Count <= index)
            { bNew = true; }

            comboBox_temp.Items.AddRange(SerialData.ListItem);
            comboBox_temp.Location = new Point(4, 15);
            comboBox_temp.Name = index.ToString();
            comboBox_temp.Size = new Size(150, 20);
            comboBox_temp.TabIndex = 3 + index * 2;
            comboBox_temp.Text = "Type";
            if (!bNew)
                comboBox_temp.SelectedIndex = _serialDataList[index].SelectedIndex;
            else
                comboBox_temp.SelectedIndex = -1;
            comboBox_temp.SelectedIndexChanged += new System.EventHandler(this.comboBox_SelectedIndexChanged);

            /*
            TextBox textBox_temp = new TextBox();
            textBox_temp.Location = new Point(106, 15);
            textBox_temp.Name = "textBox_Champ_" + index.ToString();
            textBox_temp.Size = new Size(130, 20);
            textBox_temp.TabIndex = 4 + index * 2;
            if (_list_name.Count > index)
                textBox_temp.Text = _list_name[index];
            else
                textBox_temp.Text = "Saisir un nom";
            */
            CheckBox checkBox_temp = new CheckBox();
            checkBox_temp.AutoSize = true;
            checkBox_temp.Location = new Point(166, 18);
            checkBox_temp.Name = index.ToString();
            checkBox_temp.Size = new Size(80, 20);
            checkBox_temp.TabIndex = 4 + index * 2;
            checkBox_temp.Text = "Valider";
            checkBox_temp.UseVisualStyleBackColor = true;
            if (!bNew)
                checkBox_temp.Checked = _serialDataList[index].ValidData;
            else
                checkBox_temp.Checked = true;
            checkBox_temp.CheckedChanged += new System.EventHandler(this.checkBox_CheckedChanged);

            if (checkBox_temp.Checked)
                comboBox_temp.Enabled = true;
            else
                comboBox_temp.Enabled = false;

            GroupBox groupBox_temp = new GroupBox();
            //groupBox_temp.Controls.Add(textBox_temp);
            groupBox_temp.Controls.Add(checkBox_temp);
            groupBox_temp.Controls.Add(comboBox_temp);
            groupBox_temp.Location = new Point(3, 3);
            groupBox_temp.Name = "groupBox_field";
            groupBox_temp.Size = new Size(240, 40);
            groupBox_temp.TabIndex = 7;
            groupBox_temp.TabStop = false;
            groupBox_temp.Text = "Champ " + index.ToString();

            this.flowLayoutPanel_fields.Controls.Add(groupBox_temp);
            if (bNew)
                _serialDataList.Add(new SerialData(-1, true));
        }

        private void Supprimer_Champ(int index)
        {
            this.flowLayoutPanel_fields.Controls.RemoveAt(index);
            _serialDataList.RemoveAt(index);
        }


        private void button_Ajouter_Click(object sender, EventArgs e)
        {
            Ajouter_Champ(_serialDataList.Count);
        }


        private void button_Reset_Click(object sender, EventArgs e)
        {
            this.Controls.Clear();
            InitializeComponent();
            _serialDataList = new List<SerialData>();
        }

        private void button_Delete_Click(object sender, EventArgs e)
        {
            if(_serialDataList.Count>0)
                Supprimer_Champ(_serialDataList.Count-1);
        }

        private void button_help_Click(object sender, EventArgs e)
        {
            
        }

        private void comboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index;
            Int32.TryParse(((ComboBox)sender).Name, out index);
            _serialDataList[index].SelectedIndex = ((ComboBox)sender).SelectedIndex;
        }

        private void checkBox_CheckedChanged(object sender, EventArgs e)
        {
            int index;
            Int32.TryParse(((CheckBox)sender).Name, out index);
            _serialDataList[index].ValidData = ((CheckBox)sender).Checked;
            Control[] ctrl = ((CheckBox)sender).Parent.Controls.Find(((CheckBox)sender).Name, true);
            if (((CheckBox)sender).Checked)
                ctrl[1].Enabled = true;
            else
                ctrl[1].Enabled = false;
        }

    }
}
