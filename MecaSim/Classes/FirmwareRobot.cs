using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;

using int8 = System.SByte;
using int16 = System.Int16;
using int32 = System.Int32;
using float32 = System.Single;
using uint8 = System.Byte;
using uint16 = System.UInt16;
using uint32 = System.UInt32;
using boolean = System.Boolean;
using uint64 = System.UInt64;
using int64 = System.Int64;

namespace MecaSim.Classes
{
    // 64 vertex max
    using t_adjacency = System.UInt64;

    public static class FirmwareRobot
    {
        public const string DLL = "Firmware.dll";

        #region Structures
        [StructLayout(LayoutKind.Sequential)]
        public unsafe struct t_point
        {
            public int32 x;
            public int32 y;
        }

        [StructLayout(LayoutKind.Sequential)]
        public unsafe struct t_vertex
        {
            public t_point point;
            public t_adjacency adjacency;
            public t_adjacency adjacency_init;
        }

        [StructLayout(LayoutKind.Sequential)]
        public unsafe struct t_segment
        {
            public t_point p1;
            public t_point p2;
            public float32 a;
            public int32 b;
        }

        [StructLayout(LayoutKind.Sequential)]
        public unsafe struct t_circle
        {
            public t_point p;
            public uint16 r;
        }

        [StructLayout(LayoutKind.Sequential)]
        public unsafe struct t_motion
        {
            public int32 position;
            public int16 velocity;
            public int16 acceleration;
        }

        [StructLayout(LayoutKind.Sequential)]
        public unsafe struct t_robot
        {
            public t_point step;   // position in step
            public t_point mm;     // position in millimeter
            public float32 rad;    // orientation in radian
            public float32 deg;    // orientation in degree
            public t_motion lin;   // linear motion in step
            public t_motion ang;   // angular motion in step
        }
        #endregion

        #region Methodes
        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)] public static extern int Firmware();
        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)] public static extern void AbortFirmware();
        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)] public static extern void InitMap();
        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)] public static extern void InitDsPIC();
        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)] public static extern int IndexUart();
        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)] public static extern void MessageUart(int index, StringBuilder strBuffer);
        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)] public static extern t_segment GetSegment(int index);
        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)] public static extern t_circle GetCircle(int index);
        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)] public static extern t_vertex GetVertex(int index);
        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)] public static extern t_circle GetObstacle(int index);
        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)] public static extern t_circle GetFalseObstacle(int index);
        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)] public static extern void GetLCDText(short line, StringBuilder strBuffer);
        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)] public static extern boolean Get_START();
        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)] public static extern void Set_START(boolean state);
        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)] public static extern boolean Get_SELECT();
        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)] public static extern void Set_SELECT(boolean state);
        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)] public static extern boolean Get_PIN_1();
        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)] public static extern void Set_PIN_1(boolean state);
        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)] public static extern void Send_UART(StringBuilder strBuffer);
        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)] public static extern t_robot Get_Robot();
        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)] public static extern int CurrentTime();
        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)] public static extern int CurrentAction(int index, StringBuilder strBuffer);

        #endregion
    }
}
