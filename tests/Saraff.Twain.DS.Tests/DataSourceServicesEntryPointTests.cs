using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Xunit;

namespace Saraff.Twain.DS.Tests {

    /// <summary>
    /// Regression coverage for re-opening a Source after the Source Manager unloads
    /// and reloads it inside the same process.
    /// </summary>
    public sealed class DataSourceServicesEntryPointTests {

        [Fact]
        public void EntryPointSetCanBeRepeatedForTheSameApplication() {
            var _services=(DataSourceServices)Activator.CreateInstance(typeof(DataSourceServices), true);
            var _callback=new DataSourceServices._DsmCallback((origin, dest, dg, dat, msg, arg) => TwRC.Success);
            var _method=typeof(DataSourceServices).GetMethod("_RegisterDsmEntry", BindingFlags.Instance|BindingFlags.NonPublic);
            var _appId=TwainTest.CreateAppIdentity(42);

            var _pointer=Marshal.GetFunctionPointerForDelegate(_callback);

            _method.Invoke(_services, new object[] { _appId, _pointer });
            _method.Invoke(_services, new object[] { _appId, _pointer });
            GC.KeepAlive(_callback);
        }
    }
}
