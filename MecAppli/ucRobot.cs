using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Space_Name_Mecapitronic.Properties;

namespace Space_Name_Mecapitronic
{
    public partial class ucRobot : UserControl
    {

        #region----------------------------------------- Attributs
        private float _angle = 0.0F;
        private Image _baseImage;
        private Bitmap _firstBitmap;
        private Brush _firstBrush;
        private Radar _radar;
        //private Boolean _ismovable = true;
        private float _opacity;
        private int isdragging;
        private int isrotating;
        private int firstx;
        private int firsty;
        private float firstrot;
        private int MAX_RADAR;
        private bool initialized = false;
        private int tolerance;
        #endregion

        public ucRobot()
        {
            InitializeComponent();
            Initialisation(Resources.robot_3, 940, 250, 45);
        }

        public void Initialisation(Bitmap baseImage, int start_X, int start_Y, float start_angle)
        {
            _firstBitmap = baseImage;
            Bitmap b = new Bitmap(this.Height, this.Width);
            using (Graphics g = Graphics.FromImage(b))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.CompositingQuality = CompositingQuality.HighQuality;
                g.InterpolationMode = InterpolationMode.Bicubic;
                g.TextRenderingHint = TextRenderingHint.AntiAlias;
                g.Clear(Color.Transparent);
            }
            this.BackgroundImage = b;

            GraphicsPath gp = new GraphicsPath();
            gp.AddEllipse(0, 0, this.Height, this.Width);
            Region rg = new Region(gp);
            this.Region = rg;

            if (baseImage != null)
            {
                _baseImage = new Bitmap(baseImage, this.Height, this.Width);
            }
            else
            {
                //_baseImage = new Bitmap(this.Height, this.Width);
            }
            initialized = true;
        }

        #region Event
        private void ucRobot_MouseDown(object sender, MouseEventArgs e)
        {
            //if (_ismovable)
            //{
            if (e.Button == System.Windows.Forms.MouseButtons.Left && Control.ModifierKeys == Keys.Control)
            {

                isrotating = 1;
                firstx = e.X;
                firsty = e.Y;
                firstrot = _angle;
            }
            else if (e.Button == System.Windows.Forms.MouseButtons.Left)
            {
                isdragging = 1;
                firstx = e.X;
                firsty = e.Y;
            }
            //}
            Console.WriteLine("ucRobot_MouseDown");
        }

        private void ucRobot_MouseMove(object sender, MouseEventArgs e)
        {
            int height = this.Parent.Size.Height;
            int width = this.Parent.Size.Width;
            if (isdragging == 1)
            {
                if (this.Top + (e.Y - firsty) < 0)
                {
                    this.Top = 0;//these are the limits of dragging
                }
                else if (this.Top + (e.Y - firsty) > 0 + height - this.Height)
                {
                    this.Top = 0 + height - this.Height;//these are the limits of dragging
                }
                else
                {
                    this.Top = this.Top + (e.Y - firsty);
                }

                if (this.Left + (e.X - firstx) < 0)
                {
                    this.Left = 0;//these are the limits of dragging
                }
                else if (this.Left + (e.X - firstx) > 0 + width - this.Width)
                {
                    this.Left = 0 + width - this.Width;//these are the limits of dragging
                }
                else
                {
                    this.Left = this.Left + (e.X - firstx);
                }

            }
            if (isrotating == 1)
            {
                int min = -180;
                int max = 180;
                if (firstrot - (e.X - firstx) < min)
                {
                    _angle = min;
                }
                else if (firstrot - (e.X - firstx) > max)
                {
                    _angle = max;
                }
                else
                {
                    _angle = (firstrot - (e.X - firstx));
                }

                //_radar.Angle = _angle;
                this.Refresh();
            }
            Console.WriteLine("ucRobot_MouseMove");
        }

        private void ucRobot_MouseUp(object sender, MouseEventArgs e)
        {
            isdragging = 0;
            isrotating = 0;
            Console.WriteLine("ucRobot_MouseUp");
        }

        private void ucRobot_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            //Pen pen = new Pen(Brushes.Navy, 5);
            //g.DrawEllipse(pen, 0, 0, this.Width, this.Height);
            //g.DrawRectangle(pen, this.Width / 5, this.Height / 5, 3 * this.Height / 5, 3 * this.Height / 5);
            //pen.Dispose();

            if (_baseImage != null)
            {
                g.TranslateTransform(-this.Width / 2F, -this.Height / 2F);
                g.RotateTransform(-_angle, System.Drawing.Drawing2D.MatrixOrder.Append);
                g.TranslateTransform(this.Width / 2F, this.Height / 2F, System.Drawing.Drawing2D.MatrixOrder.Append);
                e.Graphics.DrawImage(_baseImage, (this.Width - _baseImage.Width) / 2F, (this.Height - _baseImage.Height) / 2F);
            }

        }

        private void ucRobot_LocationChanged(object sender, EventArgs e)
        {
            if (_radar != null)
            {
                _radar.X = this.Top + this.Height / 2;
                _radar.Y = this.Left + this.Width / 2;
            }
        }
        #endregion

        #region ----------------------------------------- Accesseurs
        public float Angle
        {
            get { return _angle; }
            set { _angle = value; }
        }
        /*
        public Boolean IsMovable
        {
            get { return _ismovable; }
            set { _ismovable = value; }
        }*/
        public Radar radar
        {
            get { return _radar; }
            set { _radar = value; }
        }
        public float ImageOpacity
        {
            get { return _opacity; }
            set { _opacity = value; }
        }/*
        public int X
        {
            get { return this.Left + this.Width / 2; }
            set { this.Left = value - this.Width / 2; }
        }
        public int Y
        {
            get { return this.Parent.Height - this.Top - this.Height / 2; }
            set { this.Top = this.Parent.Height - value - this.Height / 2; }
        }*/
        public int Tolerance
        {
            get { return tolerance; }
            set { tolerance = value; }
        }
        #endregion

        private void ucRobot_SizeChanged(object sender, EventArgs e)
        {
            if (this.BackgroundImageLayout == ImageLayout.Zoom)
                this.Initialisation(_firstBitmap, 50, 50, 0);

        }
    }
}
