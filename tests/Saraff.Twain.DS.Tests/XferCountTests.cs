using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Xunit;

namespace Saraff.Twain.DS.Tests {

    /// <summary>
    /// Covers the ICAP_XFERCOUNT = -1 handling: the indeterminate pending-transfer state,
    /// DAT_PENDINGXFERS reporting and the EndOfXfers()/Reset() transitions.
    /// </summary>
    public sealed class XferCountTests {

        private sealed class TestAudioDataSource:AudioDataSource {
        }

        private sealed class TestInstanceFactory:Saraff.Twain.DS.IoC.IInstanceFactory {
            private readonly DataSource _ds;

            public TestInstanceFactory(DataSource ds) {
                this._ds=ds;
            }

            public object CreateInstance(Type type, params Saraff.Twain.DS.IoC.CtorCallback[] args) {
                var _instance=Activator.CreateInstance(type, true);
                if(_instance is DataSourceCapability _cap) {
                    _cap.DataSource=this._ds;
                }
                return _instance;
            }

            public T CreateInstance<T>(params Saraff.Twain.DS.IoC.CtorCallback[] args) where T:class {
                return (T)this.CreateInstance(typeof(T), args);
            }
        }

        private static DataSourceCapability CreateXferCountCapability() {
            var _type=typeof(DataSource).Assembly.GetType("Saraff.Twain.DS.Capabilities.XferCountDataSourceCapability", true);
            return (DataSourceCapability)Activator.CreateInstance(_type, true);
        }

        private static TwIdentity CreateAppIdentity() {
            return (TwIdentity)Activator.CreateInstance(typeof(TwIdentity), true);
        }

        private static TestAudioDataSource CreateDataSource() {
            var _ds=new TestAudioDataSource();
            _ds.Factory=new TestInstanceFactory(_ds);
            return _ds;
        }

        private static void SetState(DataSource ds, DataSourceState state) {
            typeof(DataSource).GetProperty("State", BindingFlags.Instance|BindingFlags.NonPublic).SetValue(ds, state);
        }

        private static DataSourceState GetState(DataSource ds) {
            return (DataSourceState)typeof(DataSource).GetProperty("State", BindingFlags.Instance|BindingFlags.NonPublic).GetValue(ds);
        }

        private static ushort PendingXfersCall(DataSource ds, TwIdentity appId, TwMSG msg) {
            var _ptr=Marshal.AllocHGlobal(8);
            try {
                var _rc=ds.ProcessRequest(appId, TwDG.Control, TwDAT.PendingXfers, msg, _ptr);
                Assert.Equal(TwRC.Success, _rc);
                return (ushort)Marshal.ReadInt16(_ptr);
            } finally {
                Marshal.FreeHGlobal(_ptr);
            }
        }

        [Fact]
        public void Capability_DefaultIsMinusOne() {
            var _cap=CreateXferCountCapability();

            Assert.Equal((short)-1, (short)_cap.Value);
        }

        [Fact]
        public void Capability_AcceptsIndeterminateAndPositiveValues() {
            var _cap=CreateXferCountCapability();

            _cap.Value=(short)-1;
            Assert.Equal((short)-1, (short)_cap.Value);

            _cap.Value=(short)5;
            Assert.Equal((short)5, (short)_cap.Value);
        }

        [Fact]
        public void Capability_RejectsZeroAndValuesBelowMinusOne_WithoutChangingCurrent() {
            var _cap=CreateXferCountCapability();
            _cap.Value=(short)3;

            Assert.Throws<DataSourceException>(() => _cap.Value=(short)0);
            Assert.Throws<DataSourceException>(() => _cap.Value=(short)-2);
            Assert.Equal((short)3, (short)_cap.Value);
        }

        [Fact]
        public void FinitePendingXfers_DecrementsAndLeavesStateWhenExhausted() {
            var _ds=CreateDataSource();
            var _appId=CreateAppIdentity();
            var _env=_ds.XferEnvironment;
            _env.PendingXfersIndeterminate=false;
            _env.PendingXfers=2;
            SetState(_ds, DataSourceState.Ready|DataSourceState.Transferring);

            Assert.Equal((ushort)1, PendingXfersCall(_ds, _appId, TwMSG.EndXfer));
            Assert.False(_env.PendingXfersIndeterminate);
            Assert.True((GetState(_ds)&DataSourceState.Ready)!=0);
            Assert.True((GetState(_ds)&DataSourceState.Transferring)==0);

            Assert.Equal((ushort)0, PendingXfersCall(_ds, _appId, TwMSG.EndXfer));
            Assert.True((GetState(_ds)&DataSourceState.Ready)==0);
            Assert.True((GetState(_ds)&DataSourceState.Transferring)==0);
        }

        [Fact]
        public void IndeterminatePendingXfers_IsReportedAsFFFFAndNotDecremented() {
            var _ds=CreateDataSource();
            var _appId=CreateAppIdentity();
            var _env=_ds.XferEnvironment;
            _env.PendingXfersIndeterminate=true;
            _env.PendingXfers=0;
            SetState(_ds, DataSourceState.Ready|DataSourceState.Transferring);

            Assert.Equal((ushort)0xFFFF, PendingXfersCall(_ds, _appId, TwMSG.EndXfer));
            Assert.True(_env.PendingXfersIndeterminate);
            Assert.Equal((ushort)0, _env.PendingXfers);
            Assert.True((GetState(_ds)&DataSourceState.Ready)!=0);
            Assert.True((GetState(_ds)&DataSourceState.Transferring)==0);

            Assert.Equal((ushort)0xFFFF, PendingXfersCall(_ds, _appId, TwMSG.Get));
        }

        [Fact]
        public void EndOfXfers_ClearsIndeterminateState() {
            var _ds=CreateDataSource();
            var _env=_ds.XferEnvironment;
            _env.PendingXfersIndeterminate=true;
            _env.PendingXfers=0;
            SetState(_ds, DataSourceState.Ready|DataSourceState.Transferring);

            typeof(DataSource).GetMethod("EndOfXfers", BindingFlags.Instance|BindingFlags.NonPublic).Invoke(_ds, null);

            Assert.False(_env.PendingXfersIndeterminate);
            Assert.Equal((ushort)0, _env.PendingXfers);
            Assert.True((GetState(_ds)&DataSourceState.Ready)==0);
            Assert.True((GetState(_ds)&DataSourceState.Transferring)==0);
        }

        [Fact]
        public void Reset_ClearsIndeterminateState() {
            var _ds=CreateDataSource();
            var _appId=CreateAppIdentity();
            var _env=_ds.XferEnvironment;
            _env.PendingXfersIndeterminate=true;
            _env.PendingXfers=0;
            SetState(_ds, DataSourceState.Ready);

            Assert.Equal((ushort)0, PendingXfersCall(_ds, _appId, TwMSG.Reset));
            Assert.False(_env.PendingXfersIndeterminate);
            Assert.True((GetState(_ds)&DataSourceState.Ready)==0);
        }
    }
}

