using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Space_Name_Mecapitronic.Properties;
using t_adjacency = System.UInt64;
using System.Collections;
using System.Diagnostics;

namespace Space_Name_Mecapitronic
{
    class Vertex : PictureBox
    {
        public static int IDclicked = -1;
        public static int IDhover = -1;
        public static Boolean doubleClick = false;
        public static readonly int MAX_SEGMENT = 3;
        public static readonly int MAX_CIRCLE = 24;
        public static readonly int MAX_VERTEX = 32;
        public static readonly int MAX_OBSTACLE = 10;
        public static readonly int MAX_FALSE_OBSTACLE = 6;

        

        #region----------------------------------------- Attributs
        private Brush firstBrush;
        //private ToolTip tooltip;
        private bool initialized = false;
        private FirmwareRobot.t_segment segment;
        private FirmwareRobot.t_circle circle;
        private FirmwareRobot.t_vertex vertex;
        //0=segment 1=circle 2=vertex 
        private int type;
        private bool[] adjacency;
        private int id;
        private Label lbl_ID;
        private Label lbl_Pos;
        #endregion

        #region ----------------------------------------- Constructeur
        /// <summary>
        /// Type: 0=segment, 1=circle, 2=vertex
        /// </summary>
        /// <param name="type"></param>
        /// <param name="size"></param>
        public Vertex(int type, int size)
        {
            this.Location = new System.Drawing.Point(0, 0);
            this.Name = "Vertex";
            this.Size = new System.Drawing.Size(size, size);
            this.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.vertex.point.x = 0;
            this.vertex.point.y = 0;
            this.vertex.adjacency = 0;
            this.vertex.adjacency_init = 0;
            this.adjacency = new bool[MAX_VERTEX];
            this.circle.p.x = 0;
            this.circle.p.y = 0;
            this.circle.r = 0;
            this.segment.a = 0;
            this.segment.b = 0;
            this.segment.p1.x = 0;
            this.segment.p1.y = 0;
            this.segment.p2.x = 0;
            this.segment.p2.y = 0;
            this.type = type;

            if (type == 2)
            {   
                this.Visible = true;
                //this.BackColor = System.Drawing.Color.Transparent;
            }
            else
            {
                this.Visible = false;
            }
            if (type == 2)
            {
                lbl_ID = new System.Windows.Forms.Label();
                lbl_ID.AutoSize = true;
                lbl_ID.Font = new System.Drawing.Font("Microsoft Sans Serif", 6F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                lbl_ID.Name = "lbl_ID";
                lbl_ID.Size = new System.Drawing.Size(10, 10);
                //lbl_ID.BackColor = Color.White;
                lbl_ID.ForeColor = Color.Red;
                lbl_ID.Text = "";

                lbl_Pos = new System.Windows.Forms.Label();
                lbl_Pos.AutoSize = true;
                lbl_Pos.Font = new System.Drawing.Font("Microsoft Sans Serif", 6F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                lbl_Pos.Name = "lbl_Pos";
                lbl_Pos.Size = new System.Drawing.Size(10, 10);
                lbl_Pos.BackColor = Color.White;
                lbl_Pos.ForeColor = Color.Black;
                lbl_Pos.Text = "";

                this.lbl_ID.MouseHover += new System.EventHandler(this._MouseHover);
                this.lbl_ID.MouseLeave += new EventHandler(this._MouseLeave);
                this.lbl_ID.DoubleClick += new EventHandler(this._DoubleClick);
                this.lbl_ID.Click += new EventHandler(this._Click);
            }

            this.SizeChanged += new System.EventHandler(this._SizeChanged);
            //this.MouseDown += new System.Windows.Forms.MouseEventHandler(this._MouseDown);
            //this.MouseUp += new System.Windows.Forms.MouseEventHandler(this._MouseUp);
            //this.MouseHover += new System.EventHandler(this._MouseHover);
            //this.MouseLeave += new EventHandler(this._MouseLeave);
            //this.DoubleClick += new EventHandler(this._DoubleClick);
            //this.Click += new EventHandler(this._Click);
            if (type == 2)
            {
                this.LocationChanged += new EventHandler(this._LocationChanged);
            }
            /*
            // Create the ToolTip and associate with the Form container.
            tooltip = new ToolTip();

            // Set up the delays for the ToolTip.
            tooltip.AutoPopDelay = 5000;
            tooltip.InitialDelay = 500;
            tooltip.ReshowDelay = 500;
            // Force the ToolTip text to be displayed whether or not the form is active.
            tooltip.ShowAlways = false;

            // Set up the ToolTip text
            tooltip.SetToolTip(this, "Wait for it...");
            */
            
        }

        #endregion

        #region ----------------------------------------- Accesseurs
        public Control SetParent
        {
            get { return this.Parent; }
            set { this.Parent = value; }
        }
        public int X
        {
            get { return this.Left + this.Width / 2; }
            set { this.Left = value - this.Width / 2;  }
        }
        public int Y
        {
            get { return this.Parent.Height - this.Top - this.Height / 2; }
            set { this.Top = this.Parent.Height - value - this.Height / 2; }
        }
        public FirmwareRobot.t_vertex SetVertex
        {
            set
            {
                this.vertex = value;
                
                UpdateAdjacency();
                
                this.X = mm2pixel(value.point.x);
                this.Y = mm2pixel(value.point.y);
            }
        }
        public FirmwareRobot.t_circle SetCircle
        {
            set
            {
                this.circle = value;
                this.Size = new Size(mm2pixel(value.r*2), mm2pixel(value.r*2));
                this.X = mm2pixel(value.p.x);
                this.Y = mm2pixel(value.p.y);
            }
        }
        public FirmwareRobot.t_segment SetSegment
        {
            set
            {
                this.segment = value;
            }  
        }
        public int SetMargin
        {
            set
            {
                if (this.type == 1 && initialized)
                {
                    this.Size = new Size(mm2pixel((this.circle.r + value) * 2), mm2pixel((this.circle.r + value) * 2));
                    this.X = mm2pixel(this.circle.p.x);
                    this.Y = mm2pixel(this.circle.p.y);
                }
            }
        }
        public FirmwareRobot.t_point getSegmentP1
        {
            get
            {
                return this.segment.p1;
            }
        }
        public FirmwareRobot.t_point getSegmentP2
        {
            get
            {
                return this.segment.p2;
            }
        }
        public int getRadius
        {
            get
            {
                return this.circle.r;
            }
        }
        public int ID
        {
            get { return this.id; }
            set { this.id = value; }
        }
        #endregion

        #region ----------------------------------------- Public Méthodes
        public void Init(Control Parent, Brush brsh, int start_X, int start_Y, int ID)
        {
            this.SetParent = Parent;
            //this.BackColor = Color.Transparent;
            firstBrush = brsh;
            /*Bitmap b = new Bitmap(this.Height, this.Width);
            using (Graphics g = Graphics.FromImage(b))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.CompositingQuality = CompositingQuality.HighQuality;
                g.InterpolationMode = InterpolationMode.Bicubic;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.AntiAlias;
                g.Clear(Color.Transparent);
                g.FillRectangle(brsh, new Rectangle(0, 0, b.Width, b.Height));
            }
            this.Image = b;
            */
            /*
            System.Drawing.Drawing2D.GraphicsPath gp = new System.Drawing.Drawing2D.GraphicsPath();
            gp.AddEllipse(0, 0, this.Height, this.Width);
            Region rg = new Region(gp);
            this.Region = rg;
            */
            if (type == 2)
            {
                this.lbl_ID.Parent = Parent;
                this.lbl_Pos.Parent = Parent;
            }
            this.X = start_X;
            this.Y = start_Y;
            this.id = ID;
            initialized = true;
            
        }

        public bool Is_AdjacentTo(int id)
        {
            return adjacency[id];
        }
        #endregion

        public void UpdateAdjacency()
        {
            for (int i = 0; i < MAX_VERTEX; i++)
            {
                this.adjacency[i] = false;
            }

            char[] ch = Convert.ToString((long)(this.vertex.adjacency), 2).ToCharArray();

            for (int i = 0; i < ch.Length; i++)
            {
                this.adjacency[i] = ch[ch.Length - i - 1] == '1';
            }
        }

        #region ----------------------------------------- Private Méthodes
        private void _SizeChanged(object sender, EventArgs e)
        {
            if (this.SizeMode == PictureBoxSizeMode.Zoom)
                this.Init(SetParent, firstBrush, X, Y, id);
        }
        
        private void _MouseUp(object sender, MouseEventArgs e)
        {
            //this.BringToFront();
        }

        private void _MouseDown(object sender, MouseEventArgs e)
        {
            //this.BringToFront();
        }

        private void _MouseHover(object sender, EventArgs e)
        {
            //this.Focus();
            //this.BringToFront();
            if (this.type == 2)
            {
                Vertex.IDhover = this.id;
            }
            //_UpdateToolTip();
            
        }

        private void _MouseLeave(object sender, EventArgs e)
        {
            if (this.type == 2)
            {
                Vertex.IDhover = -1;
            }
        }

        private void _DoubleClick(object sender, EventArgs e)
        {
            Vertex.doubleClick = !Vertex.doubleClick;
        }

        private void _LocationChanged(object sender, EventArgs e)
        {
            this.lbl_ID.Text = this.ID.ToString();
            this.lbl_ID.Top = this.Top;
            this.lbl_ID.Left = this.Left;

            this.lbl_Pos.Text = pixel2mm(this.X).ToString() + "," + pixel2mm(this.Y).ToString();
            this.lbl_Pos.Top = this.Top+10;
            this.lbl_Pos.Left = this.Left-this.lbl_Pos.Width/2+this.Width/2;
            
            this.lbl_ID.BringToFront();
            this.lbl_Pos.BringToFront();
        
        }
        /*
        private void _UpdateToolTip()
        {
            if (initialized)
            {
                tooltip.SetToolTip(this,
                    "" + "Type: " + ((this.type == 0) ? ("Segment") : ((this.type == 1) ? ("Circle") : ((this.type == 2) ? ("Vertex") : ("?")))) +
                    "\n" + "ID: " + this.id +
                    "\n" + "X: " + pixel2mm(this.X) +
                    "\n" + "Y: " + pixel2mm(this.Y));
            }
        }
        */
        private void _Click(object sender, EventArgs e)
        {
            if (this.type == 2)
            {
                if (Vertex.IDclicked != this.id)
                    Vertex.IDclicked = this.id;
                else
                    Vertex.IDclicked = -1;
            }
        }

        private int pixel2mm(int pixel)
        {
            double _tmp = pixel;
            _tmp = _tmp * 3000 / Parent.Width;
            return (int)_tmp;
        }

        private int mm2pixel(int mm)
        {
            double _tmp = mm * Parent.Width / 3000;
            return (int)_tmp;
        }


        #endregion

    }
}

