using System;
using System.Runtime.InteropServices;
using UnityEngine;

public class GpuUsage
{
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
    [StructLayout(LayoutKind.Sequential)]
    private struct Utilization
    {
        public uint gpu;
        public uint memory;
    }

    [DllImport("nvml.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern int nvmlInit_v2();

    [DllImport("nvml.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern int nvmlDeviceGetCount_v2(out uint count);

    [DllImport("nvml.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern int nvmlDeviceGetHandleByIndex_v2(uint index, out IntPtr device);

    [DllImport("nvml.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern int nvmlDeviceGetUtilizationRates(IntPtr device, out Utilization usage);

    [DllImport("nvml.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern int nvmlShutdown();

    private bool ready;
    private IntPtr device;
#endif

    public void Open()
    {
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
        if (SystemInfo.graphicsDeviceVendorID != 0x10de)
            return;

        try
        {
            ready = nvmlInit_v2() == 0;
            if (ready && nvmlDeviceGetCount_v2(out uint count) == 0 && count == 1)
                nvmlDeviceGetHandleByIndex_v2(0, out device);
        }
        catch (DllNotFoundException) { }
        catch (EntryPointNotFoundException) { }
        catch (BadImageFormatException) { }
#endif
    }

    public bool TryRead(out uint percent)
    {
        percent = 0;
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
        try
        {
            if (device != IntPtr.Zero && nvmlDeviceGetUtilizationRates(device, out Utilization usage) == 0 && usage.gpu <= 100)
            {
                percent = usage.gpu;
                return true;
            }
        }
        catch (EntryPointNotFoundException)
        {
            device = IntPtr.Zero;
        }
#endif
        return false;
    }

    public void Close()
    {
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
        if (ready)
            nvmlShutdown();
        ready = false;
        device = IntPtr.Zero;
#endif
    }
}
