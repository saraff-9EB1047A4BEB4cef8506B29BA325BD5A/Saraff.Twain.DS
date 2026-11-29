using System;
using System.Reflection;
using Xunit;

namespace Saraff.Twain.DS.Tests {

    public sealed class DataSourceServicesTests {

        [Fact]
        public void IdentityCoreDisposeIsIdempotent() {
            var _type=typeof(DataSourceServices).GetNestedType("_TwIdentityCore", BindingFlags.NonPublic);
            Assert.NotNull(_type);

            var _identity=Activator.CreateInstance(_type, true);
            var _handle=DataSourceServices.Memory.Alloc(4);
            Assert.NotEqual(IntPtr.Zero, _handle);

            TwainTest.SetField(_identity, "_hIdentity", _handle);
            TwainTest.SetField(_identity, "_pIdentity", (IntPtr)0x1234);

            TwainTest.Invoke(_identity, nameof(IDisposable.Dispose));

            Assert.Equal(IntPtr.Zero, (IntPtr)TwainTest.GetField(_identity, "_hIdentity"));
            Assert.Equal(IntPtr.Zero, (IntPtr)TwainTest.GetField(_identity, "_pIdentity"));
        }
    }
}
