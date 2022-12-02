//#define DynamicLibrary

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.IO;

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


namespace Space_Name_Mecapitronic
{
    // 64 vertex max
    using t_adjacency = System.UInt64;


    public static class FirmwareRobot
    {
        //public const string DLL = "..\\Firmware\\Output\\Firmware.dll";
        //public const string DLL = "..\\Mecapitronic_Firmware\\Debug\\Firmware.dll";
        public const string DLL = @"Firmware.dll";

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

#if DynamicLibrary

        #region UnmanagedFunctionPointer
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate void voidF();
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate int intF();
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate void voidFintStr(int i, StringBuilder str);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate t_segment segmentFint(int i);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate t_circle circleFint(int i);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate t_vertex vertexFint(int i);
        #endregion

        #region LibrairyMethods Load/Unload
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool FreeLibrary(IntPtr hModule);
        [DllImport("kernel32.dll")]
        public static extern IntPtr GetProcAddress(IntPtr hModule, string procedureName);
        [DllImport("kernel32.dll")]
        public static extern IntPtr LoadLibrary(string dllToLoad);

        public static bool DynamicLibrary()
        {
            return true;
        }
        
        public static void UnloadImportedDll()
        {
            bool found = false;
            do
            {
                found = false;
                foreach (System.Diagnostics.ProcessModule mod in System.Diagnostics.Process.GetCurrentProcess().Modules)
                {
                    if (mod.ModuleName == DLL)
                    {
                        FreeLibrary(mod.BaseAddress);
                        found = true;
                    }

                }
            } while (found);
            //in case dll was loaded multiple time, we need to unload all the instance
        }

        private static IntPtr pDll;

        public static void LoadImportedDll()
        {
            DirectoryInfo dirInfo = Directory.GetParent(DLL);
            string pathDLL = dirInfo.FullName + "\\" + DLL;
            pDll = LoadLibrary(pathDLL);
            string str = Marshal.GetLastWin32Error().ToString();

            IntPtr pAddressOfFunctionToCall;
            if (pDll != IntPtr.Zero)
            {
                //pAddressOfFunctionToCall = GetProcAddress(pDll, "ShowConsole");
                //_ShowConsole = (voidF)Marshal.GetDelegateForFunctionPointer(pAddressOfFunctionToCall, typeof(voidF));

                pAddressOfFunctionToCall = GetProcAddress(pDll, "Firmware");
                _Firmware = (intF)Marshal.GetDelegateForFunctionPointer(pAddressOfFunctionToCall, typeof(intF));

                pAddressOfFunctionToCall = GetProcAddress(pDll, "AbortFirmware");
                _AbortFirmware = (voidF)Marshal.GetDelegateForFunctionPointer(pAddressOfFunctionToCall, typeof(voidF));

                pAddressOfFunctionToCall = GetProcAddress(pDll, "InitMap");
                _InitMap = (voidF)Marshal.GetDelegateForFunctionPointer(pAddressOfFunctionToCall, typeof(voidF));

                pAddressOfFunctionToCall = GetProcAddress(pDll, "InitDsPIC");
                _InitDsPIC = (voidF)Marshal.GetDelegateForFunctionPointer(pAddressOfFunctionToCall, typeof(voidF));

                pAddressOfFunctionToCall = GetProcAddress(pDll, "IndexUart");
                _IndexUart = (intF)Marshal.GetDelegateForFunctionPointer(pAddressOfFunctionToCall, typeof(intF));

                pAddressOfFunctionToCall = GetProcAddress(pDll, "MessageUart");
                _MessageUart = (voidFintStr)Marshal.GetDelegateForFunctionPointer(pAddressOfFunctionToCall, typeof(voidFintStr));

                pAddressOfFunctionToCall = GetProcAddress(pDll, "GetSegment");
                _GetSegment = (segmentFint)Marshal.GetDelegateForFunctionPointer(pAddressOfFunctionToCall, typeof(segmentFint));
                pAddressOfFunctionToCall = GetProcAddress(pDll, "GetCircle");
                _GetCircle = (circleFint)Marshal.GetDelegateForFunctionPointer(pAddressOfFunctionToCall, typeof(circleFint));
                pAddressOfFunctionToCall = GetProcAddress(pDll, "GetVertex");
                _GetVertex = (vertexFint)Marshal.GetDelegateForFunctionPointer(pAddressOfFunctionToCall, typeof(vertexFint));

                pAddressOfFunctionToCall = GetProcAddress(pDll, "GetLCDText");
                _GetLCDText = (voidFintStr)Marshal.GetDelegateForFunctionPointer(pAddressOfFunctionToCall, typeof(voidFintStr));

                pAddressOfFunctionToCall = GetProcAddress(pDll, "CurrentTime");
                _CurrentTime = (intF)Marshal.GetDelegateForFunctionPointer(pAddressOfFunctionToCall, typeof(intF));
            }
        }
        #endregion

        #region Methods
        private static voidF _InitMap;
        public static void InitMap()
        {
            _InitMap();
        }

        //private static voidF _ShowConsole;
        //public static void ShowConsole()
        //{
        //    _ShowConsole();
        //}


        private static intF _Firmware;
        public static int Firmware()
        {
            return _Firmware();
        }

        private static voidF _AbortFirmware;
        public static void AbortFirmware()
        {
            if (pDll != IntPtr.Zero)
                _AbortFirmware();
        }

        private static voidF _InitDsPIC;
        public static void InitDsPIC()
        {
            _InitDsPIC();
        }

        private static intF _IndexUart;
        public static int IndexUart()
        {
            return _IndexUart();
        }

        private static voidFintStr _MessageUart;
        public static void MessageUart(int index, StringBuilder strBuffer)
        {
            _MessageUart(index, strBuffer);
        }

        private static segmentFint _GetSegment;
        public static t_segment GetSegment(int index)
        {
            return _GetSegment(index);
        }

        private static circleFint _GetCircle;
        public static t_circle GetCircle(int index)
        {
            return _GetCircle(index);
        }

        private static vertexFint _GetVertex;
        public static t_vertex GetVertex(int index)
        {
            return _GetVertex(index);
        }

        private static voidFintStr _GetLCDText;
        public static void GetLCDText(short line, StringBuilder strBuffer)
        {
            _GetLCDText(line, strBuffer);
        }

        private static intF _CurrentTime;
        public static int CurrentTime()
        {
            return _CurrentTime();
        }
        #endregion

#else

        public static void UnloadImportedDll()
        {
        }
        public static void LoadImportedDll()
        {
        }
        public static bool DynamicLibrary()
        {
            return false;
        }
        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        public static extern int Firmware();
        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        public static extern void AbortFirmware();

        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        public static extern void InitMap();
        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        public static extern void InitDsPIC();

        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        public static extern int IndexUart();
        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        public static extern void MessageUart(int index, StringBuilder strBuffer);

        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        public static extern t_segment GetSegment(int index);
        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        public static extern t_circle GetCircle(int index);
        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        public static extern t_vertex GetVertex(int index);

        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        public static extern t_circle GetObstacle(int index);
        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        public static extern t_circle GetFalseObstacle(int index);

        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        public static extern void GetLCDText(short line, StringBuilder strBuffer);
        
        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        public static extern boolean Get_START();
        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        public static extern void Set_START(boolean state);

        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        public static extern boolean Get_SELECT();
        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        public static extern void Set_SELECT(boolean state);

        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        public static extern boolean Get_PIN_1();
        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        public static extern void Set_PIN_1(boolean state);

        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        public static extern void Send_UART(StringBuilder strBuffer);

        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        public static extern t_robot Get_Robot();
        
        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        public static extern int CurrentTime();

        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        public static extern int CurrentAction(int index, StringBuilder strBuffer);
#endif


        //public static void Update_Passability(int x, int y);

        
        


        //public static void SetSharp(int ID, int distance);


    }
}
