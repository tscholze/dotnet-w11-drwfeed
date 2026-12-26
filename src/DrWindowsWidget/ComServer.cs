using System.Runtime.InteropServices;
using Microsoft.Windows.Widgets.Providers;
using WinRT;

namespace DrWindowsWidget;

/// <summary>Meldet den Provider als COM-Klasse an, über die das Widgetboard ihn aufruft.</summary>
internal static class ComServer
{
    private const uint ClsctxLocalServer = 0x4;
    private const uint RegclsMultipleUse = 0x1;

    public static uint Register(Guid classId, IWidgetProvider provider)
    {
        Marshal.ThrowExceptionForHR(CoRegisterClassObject(
            classId, new ProviderFactory(provider), ClsctxLocalServer, RegclsMultipleUse, out var cookie));
        return cookie;
    }

    public static void Revoke(uint cookie) => CoRevokeClassObject(cookie);

    [DllImport("ole32.dll")]
    private static extern int CoRegisterClassObject(
        [MarshalAs(UnmanagedType.LPStruct)] Guid classId,
        [MarshalAs(UnmanagedType.IUnknown)] object factory,
        uint context,
        uint flags,
        out uint cookie);

    [DllImport("ole32.dll")]
    private static extern int CoRevokeClassObject(uint cookie);

    [ComImport, InterfaceType(ComInterfaceType.InterfaceIsIUnknown), Guid("00000001-0000-0000-C000-000000000046")]
    private interface IClassFactory
    {
        [PreserveSig]
        int CreateInstance(IntPtr outer, ref Guid interfaceId, out IntPtr result);

        [PreserveSig]
        int LockServer(bool isLocked);
    }

    [ComVisible(true)]
    private sealed class ProviderFactory(IWidgetProvider provider) : IClassFactory
    {
        private const int ClassENoAggregation = unchecked((int)0x80040110);

        public int CreateInstance(IntPtr outer, ref Guid interfaceId, out IntPtr result)
        {
            result = IntPtr.Zero;
            if (outer != IntPtr.Zero)
            {
                return ClassENoAggregation;
            }

            var unknown = MarshalInspectable<IWidgetProvider>.FromManaged(provider);
            try
            {
                return Marshal.QueryInterface(unknown, in interfaceId, out result);
            }
            finally
            {
                Marshal.Release(unknown);
            }
        }

        public int LockServer(bool isLocked) => 0;
    }
}
