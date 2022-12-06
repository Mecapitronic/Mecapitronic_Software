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

namespace Space_Name_Mecapitronic
{
    public class Robot : UserControl
    {
        #region----------------------------------------- Attributs
        private float _angle = 0.0F;
        private Image _baseImage;
        private Bitmap _firstBitmap;
        private Brush _firstBrush;
        private Radar _radar;
        private Boolean _ismovable;
        private float _opacity;
        private int isdragging;
        private int isrotating;
        private int firstx;
        private int firsty;
        private float firstrot;
        //private ToolTip _tooltip;
        private int MAX_RADAR;
        private bool initialized=false;
        private int tolerance;
        #endregion

        #region ----------------------------------------- Constructeur
        public Robot()
        {
            this.LocationChanged += new System.EventHandler(this._LocationChanged);
            this.SizeChanged += new System.EventHandler(this._SizeChanged);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this._Paint);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this._MouseDown);
            this.MouseHover += new System.EventHandler(this._MouseHover);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this._MouseMove);
            this.MouseUp += new System.Windows.Forms.MouseEventHandler(this._MouseUp);

            this.PreviewKeyDown += new PreviewKeyDownEventHandler(this._PreviewKeyDown);

            /*
            System.Windows.Forms.ContextMenu contextMenu1;
            contextMenu1 = new System.Windows.Forms.ContextMenu();
            System.Windows.Forms.MenuItem menuItem1;
            menuItem1 = new System.Windows.Forms.MenuItem();
            System.Windows.Forms.MenuItem menuItem2;
            menuItem2 = new System.Windows.Forms.MenuItem();
            System.Windows.Forms.MenuItem menuItem3;
            menuItem3 = new System.Windows.Forms.MenuItem();

            contextMenu1.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] { menuItem1, menuItem2, menuItem3 });
            menuItem1.Index = 0;
            menuItem1.Text = "New";
            menuItem2.Index = 1;
            menuItem2.Text = "Feature";
            menuItem3.Index = 2;
            menuItem3.Text = "Soon";

            this.ContextMenu = contextMenu1;
            */
            /*
            // Create the ToolTip and associate with the Form container.
            _tooltip = new ToolTip();

            // Set up the delays for the ToolTip.
            _tooltip.AutoPopDelay = 5000;
            _tooltip.InitialDelay = 200;
            _tooltip.ReshowDelay = 500;
            // Force the ToolTip text to be displayed whether or not the form is active.
            _tooltip.ShowAlways = false;

            // Set up the ToolTip text
            _tooltip.SetToolTip(this, "Wait for it...");*/
        }
        #endregion

        #region ----------------------------------------- Accesseurs
        public float Angle
        {
            get { return _angle; }
            set { _angle = value; }
        }
        public Boolean IsMovable
        {
            get { return _ismovable; }
            set { _ismovable = value; }
        }
        public Control SetParent
        {
            get { return this.Parent; }
            set { this.Parent = value; }
        }
        public Radar radar
        {
            get { return _radar; }
            set { _radar = value; }
        }
        public float ImageOpacity
        {
            get { return _opacity; }
            set { _opacity = value; }
        }
        public int X
        {
            get { return this.Left + this.Width / 2; }
            set { this.Left = value - this.Width / 2; }
        }
        public int Y
        {
            get { return this.Parent.Height - this.Top - this.Height / 2; }
            set { this.Top = this.Parent.Height - value - this.Height / 2; }
        }
        public int Tolerance
        {
            get { return tolerance; }
            set { tolerance = value; }
        }
        #endregion

        #region ----------------------------------------- Public Méthodes
        public void Init(Control Parent, Bitmap baseImage, Brush brsh, int start_X, int start_Y, float start_angle)
        {
            this.SetParent = Parent;
            //this.BackColor = Color.Transparent;
            _firstBitmap = baseImage;
            _firstBrush = brsh;
            Bitmap b = new Bitmap(this.Height, this.Width);
            using (Graphics g = Graphics.FromImage(b))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.CompositingQuality = CompositingQuality.HighQuality;
                g.InterpolationMode = InterpolationMode.Bicubic;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.AntiAlias;
                g.Clear(Color.Transparent);
                if (brsh != null)
                {
                    Pen pen = new Pen(brsh, 10.0f);
                    g.DrawEllipse(pen, 0, 0, this.Height, this.Width);
                    pen.Dispose();
                }
            }
            this.BackgroundImage = b;

            System.Drawing.Drawing2D.GraphicsPath gp = new System.Drawing.Drawing2D.GraphicsPath();
            gp.AddEllipse(0, 0, this.Height, this.Width);
            Region rg = new Region(gp);
            this.Region = rg;
            //Bitmap bit;
            if (baseImage != null)
            {
                //bit = new System.Drawing.Bitmap(baseImage, this.Height, this.Width);
                //SetOpacity(ref bit, _opacity);
                _baseImage = new System.Drawing.Bitmap(baseImage, this.Height, this.Width);

            }
            else
            {
                //bit = new Bitmap(this.Height, this.Width);
            }
            
            this.X = start_X;
            this.Y = start_Y;


            if (_radar == null)
            {
                MAX_RADAR = 250;
                _radar = new Radar(MAX_RADAR);
            }
            _radar.Center = new PointF(this.Top + this.Height / 2, this.Left + this.Width / 2);
            _radar.Angle = start_angle;

            _angle = start_angle;
            initialized = true;
        }
        #endregion

        #region ----------------------------------------- Private Méthodes
        private void SetOpacity(ref Bitmap image, float opacity)
        {
            float opc = opacity / 100;
            for (int w = 0; w < image.Width; w++)
            {
                for (int h = 0; h < image.Height; h++)
                {
                    Color c = image.GetPixel(w, h);
                    if (c != Color.Transparent) /*<- it only change colours different than transparency color.*/
                    {
                        Color newC = Color.FromArgb((int)(c.A * opc), (int)(c.R * opc), (int)(c.G * opc), (int)(c.B * opc)); /*<- this gives real opacity.*/
                        image.SetPixel(w, h, newC);
                    }
                }
            }
        }

        private void _SizeChanged(object sender, EventArgs e)
        {
            if(this.BackgroundImageLayout == ImageLayout.Zoom)
                this.Init(SetParent, _firstBitmap, _firstBrush, X, Y, Angle);
        }

        private void _MouseUp(object sender, MouseEventArgs e)
        {
            this.BringToFront();
            isdragging = 0;
            isrotating = 0;
        }

        private void _MouseDown(object sender, MouseEventArgs e)
        {
            this.BringToFront();
            if (_ismovable)
            {
                if (e.Button == System.Windows.Forms.MouseButtons.Left && Control.ModifierKeys == Keys.Control)
                {

                    isrotating = 1;
                    firstx = e.X;
                    firsty = e.Y;
                    firstrot = _angle;
                }
                else if(e.Button == System.Windows.Forms.MouseButtons.Left)
                {
                    isdragging = 1;
                    firstx = e.X;
                    firsty = e.Y;
                }
            }
        }

        private void _MouseMove(object sender, MouseEventArgs e)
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
                if(firstrot - (e.X - firstx) < min)
                {
                    _angle = min;
                }
                else if(firstrot - (e.X - firstx) > max)
                {
                    _angle = max;
                }
                else
                {
                    _angle = (firstrot - (e.X - firstx));
                }

                _radar.Angle = _angle;
                //this.Parent.Update();
                //Call the Paint event when the app will be iddle
                //this.Invalidate();
                //Call the Paint Event IMMEDIATLY to redraw the control
                //this.Refresh();
                //Update = invalidate then refresh control
                //this.Update();
                this.Refresh();
            }
            
        }

        private void _Paint(object sender, PaintEventArgs e)
        {
            if (_baseImage != null)
            {
                e.Graphics.TranslateTransform(-this.Width / 2F, -this.Height / 2F);
                e.Graphics.RotateTransform(-_angle, System.Drawing.Drawing2D.MatrixOrder.Append);
                e.Graphics.TranslateTransform(this.Width / 2F, this.Height / 2F, System.Drawing.Drawing2D.MatrixOrder.Append);
                e.Graphics.DrawImage(_baseImage, (this.Width - _baseImage.Width) / 2F, (this.Height - _baseImage.Height) / 2F);
            }
        }

        private void _LocationChanged(object sender, EventArgs e)
        {
            if (_radar != null)
            {
                _radar.X = this.Top + this.Height / 2;
                _radar.Y = this.Left + this.Width / 2;
            }
        }

        private void _MouseHover(object sender, EventArgs e)
        {
            this.Focus();
            this.BringToFront();
            //_UpdateToolTip();
        }

        private void _PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.NumPad0:
                    this.Angle -= 1;
                    break;

                case Keys.NumPad1:
                    this.Angle += 1;
                    break;

                case Keys.Up:
                    this.Top -= 1;
                    break;

                case Keys.Down:
                    this.Top += 1;
                    break;

                case Keys.Left:
                    this.Left -= 1;
                    break;

                case Keys.Right:
                    this.Left += 1;
                    break;

                default:
                    break;
            }
            this.Refresh();
        }
        /*
        private void _UpdateToolTip()
        {
            if (initialized)
            {
                _tooltip.SetToolTip(this, "X: " + pixel2mm( this.X) +
                                    "\n" + "Y: " + pixel2mm(this.Y) +
                                    "\n" + "Ang: " + this._angle);
            }
        }
        */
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

