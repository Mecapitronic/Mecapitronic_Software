using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Space_Name_Mecapitronic.Properties;

namespace Space_Name_Mecapitronic
{
    public class SerialData
    {
        #region Private Fields

        private static object[] _list_item = {
            "Robot X (mm)",
            "Robot Y (mm)",
            "Robot Angle (deg)",
            "Start X,Y (mm)",
            "End X,Y (mm)" ,
            "Sharp -45° (mm)",
            "Sharp 0° (mm)",
            "Sharp 45° (mm)",
            "Path Point X,Y,X,Y (mm)",
            "Path ID 1,2,3,..."};

        private bool _valid;
        private int _selected_index;
        #endregion


        #region Constructor

        public SerialData(int type, bool valid)
        {
            _valid = valid;
            _selected_index = type;
        }
        #endregion


        #region Public Field Accessor/Mutators
        public bool ValidData
        {
            get { return _valid; }
            set { _valid = value; }
        }

        public int SelectedIndex
        {
            get { return _selected_index; }
            set { _selected_index = value; }
        }

        public static object[] ListItem
        {
            get { return _list_item; }
            set { }
        }
        #endregion


        #region Private Functions

        #endregion


        #region Public Functions

        #endregion



    }
}
