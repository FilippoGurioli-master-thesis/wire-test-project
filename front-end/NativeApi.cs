using System.Runtime.InteropServices;
using Generated;
using Google.Protobuf;

public static class NativeBackend
{
    private const string LibraryName = "backend";

    [DllImport(
        LibraryName,
        EntryPoint = "process_dinosaur",
        CallingConvention = CallingConvention.Cdecl
    )]
    private static extern void ProcessDinosaur(IntPtr data, int length);

    public static void ProcessDinosaur(Dinosaur dinosaur)
    {
        byte[] bytes = dinosaur.ToByteArray();
        unsafe
        {
            fixed (byte* p = bytes)
            {
                NativeBackend.ProcessDinosaur((IntPtr)p, bytes.Length);
            }
        }
    }
}
