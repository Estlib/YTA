using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace YTA.Controllers
{
    //rewrite this in duplicate for linux envs
    public class ShellThumbnail
    {
        //shell image interface
        [ComImport] //says this is a com component
        [Guid("BCC18B79-BA16-442F-80C4-8A59C30C463B")] //which one
        [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] //whats the interface like
        private interface IShellItemImageFactory
        {
            void GetImage(Size size, int flags, out IntPtr bitmap);
        } //property

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)] //windows component - get image from path
        private static extern int SHCreateItemFromParsingName(
            string path,
            IntPtr context,
            ref Guid guid,
            out IShellItemImageFactory shellImageFactory
            );
        [DllImport("gdi32.dll")] //windows component, unlock file resource
        private static extern bool DeleteObject(IntPtr handle);

        public static Bitmap GetThumbnail(string filepath)
        {
            Guid guid = typeof(IShellItemImageFactory).GUID;

            //marshal bridges calls from programs internal memory to operating system code that your program doesnot know.
            Marshal.ThrowExceptionForHR
            (
                //var factory is instantiated here
                SHCreateItemFromParsingName(filepath, IntPtr.Zero, ref guid, out var factory)
            );

            IntPtr bitmap = IntPtr.Zero;

            //get thumb
            factory.GetImage(new Size(256, 256), 0x08, out bitmap);

            //conversion
            try
            {
                factory.GetImage(new Size(256, 256), 0x08, out bitmap);
                return Image.FromHbitmap(bitmap);
            }
            //sans catch
            finally
            {
                if (bitmap != IntPtr.Zero)
                {
                    DeleteObject(bitmap);
                }
                Marshal.ReleaseComObject(factory); //release file back to windows
            }
        }
    }
}
