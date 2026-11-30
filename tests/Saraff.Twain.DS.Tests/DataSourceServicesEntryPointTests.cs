using System;
using System.Collections;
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

        [Fact]
        public void CloseHandlerKeepsDsmEntry() {
            var _services=(DataSourceServices)Activator.CreateInstance(typeof(DataSourceServices), true);
            var _callback=new DataSourceServices._DsmCallback((origin, dest, dg, dat, msg, arg) => TwRC.Success);
            var _appId=TwainTest.CreateAppIdentity(7);
            var _register=typeof(DataSourceServices).GetMethod("_RegisterDsmEntry", BindingFlags.Instance|BindingFlags.NonPublic);
            var _close=typeof(DataSourceServices).GetMethod("_CloseHandler", BindingFlags.Instance|BindingFlags.NonPublic);
            var _dsmEntries=(IDictionary)typeof(DataSourceServices).GetField("_dsmEntries", BindingFlags.Instance|BindingFlags.NonPublic).GetValue(_services);

            _register.Invoke(_services, new object[] { _appId, Marshal.GetFunctionPointerForDelegate(_callback) });
            _close.Invoke(_services, new object[] { 7u });

            Assert.True(_dsmEntries.Contains(7u), "A DS close must not unregister the DSM entry point.");
            GC.KeepAlive(_callback);
        }

        [Fact]
        public void CloseDsFindsHandlerWhenApplicationIdChanges() {
            var _services=(DataSourceServices)Activator.CreateInstance(typeof(DataSourceServices), true);
            var _openId=TwainTest.CreateAppIdentity(7);
            var _closeId=TwainTest.CreateAppIdentity(0);
            var _handlerType=typeof(DataSourceServices).GetNestedType("HandlerIdentity", BindingFlags.NonPublic);
            var _ctor=_handlerType.GetConstructor(BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic, null, new[] { typeof(TwIdentity), typeof(TwIdentity), typeof(IDataSource) }, null);
            var _handler=_ctor.Invoke(new object[] { _openId, _openId, TwainTest.CreateDataSource<TestImageDataSource>() });
            var _handlers=(IDictionary)typeof(DataSourceServices).GetField("_handlers", BindingFlags.Instance|BindingFlags.NonPublic).GetValue(_services);
            _handlers.Add(7u, _handler);

            var _find=typeof(DataSourceServices).GetMethod("_FindHandlerKey", BindingFlags.Instance|BindingFlags.NonPublic);
            Assert.Equal((uint?)7u, (uint?)_find.Invoke(_services, new object[] { _closeId }));

            var _close=typeof(DataSourceServices).GetMethod("_CloseHandler", BindingFlags.Instance|BindingFlags.NonPublic);
            _close.Invoke(_services, new object[] { 7u });
            Assert.Empty(_handlers);
        }
    }
}
