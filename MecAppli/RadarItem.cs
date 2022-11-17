
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;

using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Space_Name_Mecapitronic
{



    public class RadarItem
    {
        #region Private Fields

        int _id;
        int _type;
        int _azimuth;
        int _elevation;
        int _size;
        int _angle;
        DateTime _created = DateTime.Now;
        //System.Windows.Forms.PictureBox _picbox;
        //System.Windows.Forms.Label _lbl;
        int _max_elevation;
        #endregion

        

        #region Constructor

        /// <summary>
        /// Definion of RadarItem. This is used to create a RadarItem.
        /// 
        /// Unique id, type 1=circle 2=square 3=triangle
        /// </summary>
        public RadarItem(int id, int type, int size, int az, int el, int max_el, System.Windows.Forms.Control parent, Color color)
        {
            _id = id;
            _type = type;
            _size = size;
            _azimuth = az;
            _elevation = el;
            _max_elevation = max_el;
            _angle = _azimuth;
            /*
            _picbox = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(_picbox)).BeginInit();
            //_picbox.BackColor = System.Drawing.Color.Transparent;
            //_picbox.Cursor = System.Windows.Forms.Cursors.NoMove2D;
            _picbox.Margin = new System.Windows.Forms.Padding(0);
            _picbox.Name = "_picbox";
            _picbox.Size = new System.Drawing.Size(_size, _size);
            //_picbox.Size = new System.Drawing.Size(500, 500);
            //_picbox.TabIndex = id;
            _picbox.TabStop = false;
            _picbox.Parent = parent;
            _picbox.Paint += new System.Windows.Forms.PaintEventHandler(_Paint);
            ((System.ComponentModel.ISupportInitialize)(_picbox)).EndInit();
            _picbox.Visible = false;
            */
            ColorItem(color);

            /*
            GraphicsPath graphicPath = new GraphicsPath();
            PointF[] square = { new PointF(0, _size / 2 + 10), new PointF(0, _size / 2), new PointF(_size, _size / 2), new PointF(_size, _size / 2 + 10) };
            graphicPath.AddPolygon(square);
            _picbox.Region = new Region(graphicPath);
            */
            /*
            _lbl = new System.Windows.Forms.Label();
            _lbl.AutoSize = true;
            _lbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 6F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            _lbl.Name = "_lbl";
            _lbl.Size = new System.Drawing.Size(41, 13);
            _lbl.BackColor = Color.Transparent;
            //_lbl.TabIndex = 138;
            _lbl.Text = "";
            _lbl.Parent = parent;*/
        }
        /// <summary>
        /// Unique ID for each RadarItem
        /// 
        /// This is used to update existing RadarItems on the Radar
        /// </summary>

        #endregion

        #region Public Field Accessor/Mutators

        /// <summary>
        /// Unique ID for each RadarItem
        /// 
        /// This is used to update existing RadarItems on the Radar
        /// </summary>
        public int ID
        {
            get
            {
                return _id;
            }
        }

        /// <summary>
        /// Type for RadarItem
        /// 
        ///  1=circle 2=sqaure 3=triangle
        /// </summary>
        public int Type
        {
            get
            {
                return _type;
            }
        }

        /// <summary>
        /// The Azimuth on which to display the RadarItem
        /// 
        /// Logically, the range of values is [0,359], but any
        /// valid integer will be resolved to the correct value
        /// </summary>
        public int Azimuth
        {
            get
            {
                return _azimuth;
            }
            set
            {
                _azimuth = value;
                while (_azimuth < -360)
                {
                    _azimuth += 360;
                }
                if (_azimuth >= 360)
                    _azimuth = _azimuth % 360;
            }
        }

        /// <summary>
        /// The Elevation on the Radar of the RadarItem
        /// The range of values is [0,infinite]
        /// </summary>
        public int Elevation
        {
            get
            {
                return _elevation;
            }
            set
            {
                _elevation = value;
                if(_elevation > _max_elevation)
                    _elevation = _max_elevation;
                if (_elevation < 10)
                    _elevation = 10;
            }
        }
        
        /// <summary>
        /// The Size of the RadarItem
        /// </summary>
        public int Size
        {
            get
            {
                return _size;
            }
            set
            {
                _size = value;
                if(_size==0)
                {
                    //_picbox.Image = null;
                }
            }
        }

        public int max_Elevation
        {
            get
            {
                return _max_elevation;
            }
            set
            {
                _max_elevation = value;
            }
        }
        /// <summary>
        /// The DateTime for when the RadarItem was created
        /// </summary>
        public DateTime Created
        {
            get
            {
                return _created;
            }
        }
        /*
        public Point Location
        {
            get
            {
                return _picbox.Location;
            }
            set
            {
            }
        }
        */

        #endregion

        #region Public Methodes
        /*
        /// <summary>
        /// Specifies how to draw the RadarItem
        /// </summary>
        /// <param name="g"></param>
        public void DrawItem(Radar radar, Graphics g)
        {
            PointF cp = radar.AzEl2XY(_azimuth, _elevation);
            PointF topLeft = new PointF(cp.X - ((float)_size / 2), cp.Y - ((float)_size / 2));
            switch (_type)
            {
                case 2:

                    g.FillRectangle(new SolidBrush(radar.CustomItemColor), new RectangleF(topLeft, new SizeF((float)_size, (float)_size)));
                    break;

                case 3:
                    PointF p1 = new PointF(((float)topLeft.X + ((float)_size / 2F)), (float)topLeft.Y);
                    PointF p2 = new PointF((float)topLeft.X, (float)topLeft.Y + (float)_size);
                    PointF p3 = new PointF((float)topLeft.X + (float)_size, (float)topLeft.Y + (float)_size);
                    GraphicsPath gp = new GraphicsPath(FillMode.Winding);
                    gp.AddPolygon(new PointF[] { p1, p2, p3 });
                    g.FillPath(new SolidBrush(radar.CustomItemColor), gp);
                    break;

                default://1
                    g.FillEllipse(new SolidBrush(radar.CustomItemColor), new RectangleF(topLeft, new SizeF((float)_size, (float)_size)));                    
                    break;
            }
        }
        */
        /// <summary>
        /// Specifies how to draw the RadarItem
        /// </summary>
        /// <param name="g"></param>
        public void UpdateItem(Radar radar)
        {
            double x, y;
            _angle = -(_azimuth - (int)radar.Angle-90);
            radar.AzEl2XY(_angle, _elevation, out x, out y);
            /*
            _picbox.Top = (int)(x - ((float)_size / 2));
            _picbox.Left = (int)(y - ((float)_size / 2));

            _picbox.BringToFront();
            _picbox.Refresh();*/
            /*
            _lbl.ForeColor = radar.CustomItemColor;
            _lbl.Text = (_elevation * 3000 / _lbl.Parent.Width).ToString();
            _lbl.BringToFront();*/
        }

        public void ColorItem(Color color)
        {/*
            Bitmap b = new Bitmap(this._picbox.ClientSize.Width, this._picbox.ClientSize.Height);
            Graphics g = Graphics.FromImage(b);
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.CompositingQuality = CompositingQuality.HighQuality;
                g.InterpolationMode = InterpolationMode.Bicubic;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
                //g.Clear(Color.Transparent);
                g.FillRectangle(new SolidBrush(color), new Rectangle(0, 0, _size, _size));
            }
            this._picbox.Image = b;*/
        }

        #endregion

        #region Overrides
        private void _Paint(object sender, PaintEventArgs e)
        {
            _size = _elevation / 30;
            //_picbox.Size = new Size(_size, _size);
            /*
            if (_picbox.Image != null)
            {
                GraphicsPath graphicPath = new GraphicsPath();
                
                
                switch (_type)
                {
                    case 1:
                        graphicPath.AddEllipse(0, 0, _size, _size);
                        break;
                    case 2:
                        PointF[] square = { new PointF(0, _size / 2 + 10), new PointF(0, _size / 2), new PointF(_size, _size / 2), new PointF(_size, _size / 2 + 10) };
                        graphicPath.AddPolygon(square);
                        break;
                    case 3:
                        //PointF[] triangle = { new PointF(el / 2, el / 2), new PointF(el / 2, el * 2 / 5), new PointF(el * 2 / 5, el * 2 / 5), new PointF(el * 2 / 5, el / 2) };
                        //gp.AddPolygon(triangle);
                        break;
                    case 4:
                        graphicPath.AddRectangle(new Rectangle(0, 0, _size, _size));
                        break;
                    default:
                        break;
                }
                Region region = new Region(graphicPath);
                Matrix transformMatrix = new Matrix();

                transformMatrix.Translate(-_picbox.Width / 2F, -_picbox.Height / 2F);
                transformMatrix.RotateAt(_angle, new Point(0, 0), System.Drawing.Drawing2D.MatrixOrder.Append);
                transformMatrix.Translate(_picbox.Width / 2F, _picbox.Height / 2F, System.Drawing.Drawing2D.MatrixOrder.Append);
                
                region.Transform(transformMatrix);

                _picbox.Region = region;
                //_picbox.BringToFront();
            }*/
        }

        #endregion

    }
}
