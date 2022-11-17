using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Design;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Windows.Forms;
using Space_Name_Mecapitronic.Properties;
//using System.Linq;
//using System.Text;

namespace Space_Name_Mecapitronic
{


    public class Radar
    {
        #region Private Fields

        bool _enable;
        // the diameter of the radar
        int _size;
        //The center of the radar
        PointF _center;
        //The angle of the radar
        float _angle = 0;
        // the base image of the radar
        // this saves time/cycles, b/c we only have to draw the
        // background of the radar once (and update it as necessary)
        Image _baseImage;
        // the final rendered image of the radar
        Image _outputImage;
        // the azimuth of the radar
        //int _az = 0;
        // some internally used points for drawing the fade
        // of the radar scanline
        PointF _pt = new PointF(0F, 0F);
        PointF _pt2 = new PointF(1F, 1F);
        PointF _pt3 = new PointF(2F, 2F);
        // how the scanline knows when to move
        Timer t;
        // do draw the scanline or not to draw the scanline?
        bool _scanLine = false;
        // do draw the classic background or not ?
        bool _background = false;
        //do draw the edge of raddar or not ?
        //bool _edge = false;
        // colors to use in drawing the image
        Color _topColor = Color.FromArgb(0, 120, 0);
        Color _bottomColor = Color.FromArgb(0, 40, 0);
        Color _lineColor = Color.FromArgb(0, 0, 0);
        Color _itemColor = Color.FromArgb(0, 0, 0);
        // list of items to draw on the radar
        List<RadarItem> _itemList = new List<RadarItem>();

        #endregion

        #region Constructor

        public Radar(int diameter)
        {
            _enable = false;
            // set the diameter of the control
            // this influences the size of the output image
            _size = diameter;
            //Set the center of the radar
            _center = new PointF(_size / 2, _size / 2);

            //load the saved colors
            if (Settings.Default.Line_Color != null)
                _lineColor = Settings.Default.Line_Color;
            else
                _lineColor = Color.FromArgb(0, 255, 0);
            if (Settings.Default.Item_Color != null)
                _itemColor = Settings.Default.Item_Color;
            else
                _itemColor = Color.FromArgb(20, 100, 40);

            _outputImage = null;
            // create the base image
            //CreateBaseImage();
            // create the export image
            //Draw();
            // set up the default timer intervals
            // the timer is used for the scanline drawing
            // it is also disabled by default
            t = new Timer();
            t.Tick += new EventHandler(t_Tick);
            t.Interval = 50;
            t.Enabled = true;
            t.Start();
        }

        public Radar(int diameter, PointF p)
        {
            _enable = false;  
            // set the diameter of the control
            // this influences the size of the output image
            _size = diameter;
            //Set the center of the radar
            _center = p;
            //load the saved colors
            if (Settings.Default.Line_Color != null)
                _lineColor = Settings.Default.Line_Color;
            else
                _lineColor = Color.FromArgb(0, 255, 0);
            if (Settings.Default.Item_Color != null)
                _itemColor = Settings.Default.Item_Color;
            else
                _itemColor = Color.FromArgb(20, 100, 40);

            _outputImage = null;
            // create the base image
            //CreateBaseImage();
            // create the export image
            //Draw();
            // set up the default timer intervals
            // the timer is used for the scanline drawing
            // it is also disabled by default

            t = new Timer();
            t.Tick += new EventHandler(t_Tick);
            t.Interval = 50;
            t.Enabled = true;
            t.Start();

        }

        #endregion

        #region Public Field Accessor/Mutators

        public bool Enable
        {
            get
            {
                return _enable;
            }
            set
            {
                _enable = value;
            }
        }
        public int Size
        {
            get
            {
                return _size;
            }
            set
            {
                if (value > 0)
                {
                    _size = value;
                    foreach (var item in ItemList)
                    {
                        item.max_Elevation = value;
                    }
                }
                //Draw();
            }
        }

        public PointF Center
        {
            get
            {
                return _center;
            }
            set
            {
                _center = value;
                //Draw();
            }
        }

        public float X
        {
            get
            {
                return _center.X;
            }
            set
            {
                _center.X = value;
            }
        }
        public float Y
        {
            get
            {
                return _center.Y;
            }
            set
            {
                _center.Y = value;
            }
        }

        public float Angle
        {
            get
            {
                return _angle;
            }
            set
            {
                _angle = -value;
                UpdateItems();
                //Draw();
            }
        }
        public Image DrawImage
        {
            get
            {
                return _baseImage;
            }
            set
            {
                _baseImage = value;
                //Draw();
            }
        }

        public int DrawScanInterval
        {
            get
            {
                return t.Interval;
            }
            set
            {
                // update the timer interval
                if (value > 0)
                    t.Interval = value;
            }
        }

        public bool DrawBackground
        {
            get
            {
                return _background;
            }
            set
            {
                _background = value;
                // if the user turns off the background, redraw the image
                //if (!_background)
                //   Draw();
            }
        }

        public bool DrawScanLine
        {
            get
            {
                return _scanLine;
            }
            set
            {
                _scanLine = value;
                // turn the timer on/off
                //t.Enabled = _scanLine;
                // if the user turns off the scanline, redraw the image
                //if (!_scanLine)
                //    Draw();
            }
        }
        public Color CustomGradientColorTop
        {
            get
            {
                return _topColor;
            }
            set
            {
                _topColor = value;
                // update the base image
                //CreateBaseImage();
                // update the output image
                //Draw();
            }
        }

        public Color CustomGradientColorBottom
        {
            get
            {
                return _bottomColor;
            }
            set
            {
                _bottomColor = value;
                // update the base image
                //CreateBaseImage();
                // update the output image
                //Draw();
            }
        }

        public Color CustomLineColor
        {
            get
            {
                return _lineColor;
            }
            set
            {
                _lineColor = value;
                // update the base image
                //CreateBaseImage();
                // update the output image
                //Draw();
            }
        }


        public Color CustomItemColor
        {
            get
            {
                return _itemColor;
            }
            set
            {
                _itemColor = value;
                // update the base image
                //CreateBaseImage();
                // update the output image
                //Draw();
            }
        }

        public Image Image
        {
            get
            {
                return _outputImage;
            }
        }

        public List<RadarItem> ItemList
        {
            get { return _itemList; }
            set { }
        }


        #endregion

        #region Private Functions

        /// <summary>
        /// Creates the base radar image
        /// </summary>
        void CreateBaseImage()
        {
            if (_background)
            {
                // create the drawing objects
                Image i = new Bitmap(_size, _size);//,PixelFormat.DontCare);
                Graphics g = Graphics.FromImage(i);
                Pen p = new Pen(_lineColor);
                // set a couple of graphics properties to make the
                // output image look nice
                g.CompositingQuality = CompositingQuality.HighQuality;
                g.InterpolationMode = InterpolationMode.Bicubic;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.AntiAlias;
                // draw the background of the radar
                //g.FillEllipse(new LinearGradientBrush(new Point((int)(_size / 2), 0), new Point((int)(_size / 2), _size - 1), _topColor, _bottomColor), 0, 0, _size - 1, _size - 1);
                // draw the outer ring (0° elevation)
                g.DrawEllipse(p, 0, 0, _size - 1, _size - 1);
                // draw the inner ring (60° elevation)
                int interval = _size / 3;
                g.DrawEllipse(p, (_size - interval) / 2, (_size - interval) / 2, interval, interval);
                // draw the middle ring (30° elevation)
                interval *= 2;
                g.DrawEllipse(p, (_size - interval) / 2, (_size - interval) / 2, interval, interval);
                // draw the x and y axis lines
                g.DrawLine(p, new Point(0, (int)(_size / 2)), new Point(_size - 1, (int)(_size / 2)));
                g.DrawLine(p, new Point((int)(_size / 2), 0), new Point((int)(_size / 2), _size - 1));
                // release the graphics object
                g.Dispose();
                // update the base image
                _baseImage = i;
                p.Dispose();
            }
            else
            {
                Image i = new Bitmap(_size, _size);
                Graphics g = Graphics.FromImage(i);
                g.CompositingQuality = CompositingQuality.HighQuality;
                g.InterpolationMode = InterpolationMode.Bicubic;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.AntiAlias;
                g.Dispose();
                // update the base image
                _baseImage = i;

            }
        }
        /*
        /// <summary>
        /// Draws the output image and fire the event caller for ImageUpdate
        /// </summary>
        void Draw()
        {
            // create a copy of the base image to draw on
            Image i = (Image)_baseImage.Clone();
            // create the circular path for clipping the output
            Graphics g = Graphics.FromImage(i);


            g.TranslateTransform(-_center.X, -_center.Y);
            g.RotateTransform(_angle, System.Drawing.Drawing2D.MatrixOrder.Append);
            g.TranslateTransform(_center.X, _center.Y, System.Drawing.Drawing2D.MatrixOrder.Append);


            if (_background)
            {
                GraphicsPath path = new GraphicsPath();
                path.FillMode = FillMode.Winding;
                path.AddEllipse(-1F, -1F, (float)(_size + 1), (float)(_size + 1));
                // clip the output image to the circular shape
                g.Clip = new Region(path);
                // set a couple of graphics properties to make the
                // output image look nice
                g.CompositingQuality = CompositingQuality.HighQuality;
                g.InterpolationMode = InterpolationMode.Bicubic;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.AntiAlias;
            }
            // draw each RadarItem in the list
            foreach (RadarItem item in _itemList)
            {
                item.DrawItem(this, g);
            }
            // if the scanline is on, draw it
            if (_scanLine)
            {
                // create the fade path and gradient
                GraphicsPath gp = new GraphicsPath(FillMode.Winding);
                gp.AddLine(new PointF((float)(_center.X), (float)(_center.Y)), _pt2);
                gp.AddCurve(new PointF[] { _pt2, _pt3, _pt });
                gp.AddLine(_pt, new PointF((float)(_center.X), (float)(_center.Y)));
                PathGradientBrush pgb = new PathGradientBrush(gp);
                pgb.CenterPoint = _pt;
                pgb.CenterColor = Color.FromArgb(128, _lineColor);
                pgb.SurroundColors = new Color[] { Color.Empty };
                // draw the fade path
                g.FillPath(pgb, gp);
                // draw the scanline
                g.DrawLine(new Pen(_lineColor), new PointF((float)(_center.X), (float)(_center.Y)), _pt);
            }
            // draw the outer ring once more
            // this gives the control a clearly defined edge, good for the UI
            if (_edge)
            {
                Pen p = new Pen(_lineColor, 3);
                g.DrawEllipse(p, _center.X - _size / 2, _center.Y - _size / 2, _size - 1, _size - 1);
                // draw the x and y axis lines
                g.DrawLine(p,
                    new Point((int)(_center.X - _size / 2), (int)(_center.Y)),
                    new Point((int)(_center.X + _size / 2), (int)(_center.Y)));
                g.DrawLine(p,
                    new Point((int)(_center.X), (int)(_center.Y - _size / 2)),
                    new Point((int)(_center.X), (int)(_center.Y + _size / 2)));
            }

            // release the graphics object
            g.Dispose();

            // call the event caller
            OnImageUpdate(i);

            _outputImage = i;
        }
        */
        void UpdateItems()
        {
            // draw each RadarItem in the list
            foreach (RadarItem item in _itemList)
            {
                item.UpdateItem(this);
            }
        }
        #endregion

        #region Public Functions

        public Boolean AzEl2XY(int azimuth, int elevation, out double x, out double y)
        {
            // rotate coords... 90deg W = 180deg trig
            double angle_deg = (double)azimuth;

            // turn into radians
            //angle *= 0.0174532925d;
            double angle_rad = angle_deg * Math.PI / 180;

            double r;//, x, y;

            // determine the lngth of the radius
            //r = (double)_size * 0.5d;
            //r -= (r * (double)elevation / 90);
            r = (double)elevation;

            //x = (((double)_size * 0.5d) + (r * Math.Cos(angle)));
            //y = (((double)_size * 0.5d) + (r * Math.Sin(angle)));

            x = (_center.X - r * Math.Cos(angle_rad));
            y = (_center.Y + r * Math.Sin(angle_rad));

            //return new PointF((float)x, (float)y);
            return true;
        }

        public Boolean ID_Exist(int ID)
        {
            foreach (var tmp in _itemList)
            {
                if (tmp.ID == ID)
                {
                    return true;
                }
            }
            return false;
        }

        public RadarItem GetRadarItemByID(int ID)
        {
            foreach (var item in _itemList)
            {
                if (item.ID == ID)
                {
                    return item;
                }
            }
            return null;
        }

        public void AddItem(RadarItem item)
        {
            bool bFlag = true;

            for (int i = 0; i < _itemList.Count; i++)
            {
                if (_itemList[i].ID == item.ID)
                {
                    _itemList[i] = item;
                    bFlag = false;
                }
            }

            if (bFlag)
                _itemList.Add(item);

            //Draw();
            UpdateItems();

        }

        public void SubItem(RadarItem item)
        {
            for (int i = 0; i < _itemList.Count; i++)
            {
                if (_itemList[i].ID == item.ID)
                {
                    _itemList[i].Size=0;
                    _itemList.RemoveAt(i);
                }
            }
            UpdateItems();
            //Draw();
        }

        #endregion

        #region Event Handlers

        void t_Tick(object sender, EventArgs e)
        {
            // increment the azimuth
            //_az++;

            // reset the azimuth if needed
            // if not, this will cause an OverflowException
            //if (_az >= 360)
            //    _az = 0;

            // update the fade path coordinates
            //_pt = AzEl2XY(_az, _size/2);
            //_pt2 = AzEl2XY(_az - 20, _size/2);
            //_pt3 = AzEl2XY(_az - 10, _size/2);

            // redraw the output image
            //Draw();
            UpdateItems();
        }

        #endregion

        #region Outgoing Event Code

        /// <summary>
        /// Event caller for the ImageUpdate event
        /// </summary>
        /// <param name="i"></param>
        private void OnImageUpdate(Image i)
        {
            if (ImageUpdate != null)
                ImageUpdate(this, new ImageUpdateEventArgs(i));
        }

        /// <summary>
        /// Event fired when the output image is redrawn
        /// </summary>
        public event ImageUpdateHandler ImageUpdate;

        #endregion
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="b"></param>
    public delegate void ImageUpdateHandler(object sender, ImageUpdateEventArgs e);

    /// <summary>
    /// 
    /// </summary>
    public class ImageUpdateEventArgs : EventArgs
    {
        Image _image;

        public Image Image
        {
            get
            {
                return _image;
            }
        }

        public ImageUpdateEventArgs(Image i)
        {
            _image = i;
        }
    }
}
