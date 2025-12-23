using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace comhost
{
    [GeneratedComInterface]
    [Guid("43B09661-DE23-42D7-AE13-26EA7823D9D3")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    public partial interface IFoo
    {
        void Spin();
    }

    [GeneratedComClass]
    [Guid("D15A236E-95F2-4774-8872-428353F3B991")]
    public partial class Foo : IFoo
    {
        public void Spin()
        {
        }
    }
}
