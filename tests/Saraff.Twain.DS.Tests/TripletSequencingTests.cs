using System;
using System.Linq;
using System.Runtime.InteropServices;
using Xunit;

namespace Saraff.Twain.DS.Tests {

    /// <summary>
    /// TWAIN 2.4 state-machine and capability triplet rules:
    /// MSG_GET/GETCURRENT/GETDEFAULT/SET/RESET/QUERYSUPPORT/RESETALL and the
    /// enabled/ready/transferring state restrictions.
    /// </summary>
    public sealed class TripletSequencingTests {

        [Fact]
        public void EnableDsMovesSourceToEnabledStateAndDisableDsReturnsToState4() {
            var _ds=TwainTest.CreateDataSource<TestAudioDataSource>();
            var _appId=TwainTest.CreateAppIdentity(1);
            var _ui=TwainTest.CreateUserInterface(false, false, IntPtr.Zero);
            try {
                Assert.Equal(TwRC.Success, _ds.ProcessRequest(_appId, TwDG.Control, TwDAT.UserInterface, TwMSG.EnableDS, _ui));
                Assert.True((TwainTest.GetState(_ds)&DataSourceState.Enabled)!=0);

                var _ex=Assert.Throws<DataSourceException>(() => _ds.ProcessRequest(_appId, TwDG.Control, TwDAT.UserInterface, TwMSG.EnableDS, _ui));
                Assert.Equal(TwCC.SeqError, _ex.ConditionCode);

                Assert.Equal(TwRC.Success, _ds.ProcessRequest(_appId, TwDG.Control, TwDAT.UserInterface, TwMSG.DisableDS, _ui));
                Assert.True((TwainTest.GetState(_ds)&DataSourceState.Enabled)==0);

                _ex=Assert.Throws<DataSourceException>(() => _ds.ProcessRequest(_appId, TwDG.Control, TwDAT.UserInterface, TwMSG.DisableDS, _ui));
                Assert.Equal(TwCC.SeqError, _ex.ConditionCode);
            } finally {
                Marshal.FreeHGlobal(_ui);
            }
        }

        [Fact]
        public void QuerySupportReportsDeclaredOperations() {
            var _ds=TwainTest.CreateDataSource<TestAudioDataSource>();
            var _appId=TwainTest.CreateAppIdentity(1);

            Assert.Equal(
                TwQC.Get|TwQC.GetCurrent|TwQC.GetDefault|TwQC.Set|TwQC.Reset,
                CapabilityAssert.QuerySupport(_ds, _appId, TwCap.XferCount));
            Assert.Equal(TwQC.Get|TwQC.GetCurrent|TwQC.GetDefault, CapabilityAssert.QuerySupport(_ds, _appId, TwCap.DeviceOnline));
            Assert.Equal(TwQC.Get|TwQC.GetCurrent|TwQC.GetDefault, CapabilityAssert.QuerySupport(_ds, _appId, TwCap.SupportedCaps));
            Assert.Equal((TwQC)0, CapabilityAssert.QuerySupport(_ds, _appId, TwCap.Brightness));
        }

        [Fact]
        public void GetUnsupportedCapabilityReturnsCapUnsupported() {
            var _ds=TwainTest.CreateDataSource<TestAudioDataSource>();
            var _appId=TwainTest.CreateAppIdentity(1);
            TwOn _conType;
            object _value;

            var _ex=Assert.Throws<DataSourceException>(() => CapabilityAssert.Get(_ds, _appId, TwCap.Brightness, TwMSG.Get, out _conType, out _value));
            Assert.Equal(TwRC.Failure, _ex.ReturnCode);
            Assert.Equal(TwCC.CapUnsupported, _ex.ConditionCode);
        }

        [Fact]
        public void SetOnCapabilityWithoutSetOperationReturnsCapBadOperation() {
            var _ds=TwainTest.CreateDataSource<TestAudioDataSource>();
            var _appId=TwainTest.CreateAppIdentity(1);

            var _ex=Assert.Throws<DataSourceException>(() => CapabilityAssert.SetOne(_ds, _appId, TwCap.UIControllable, TwType.Bool, 1));
            Assert.Equal(TwRC.Failure, _ex.ReturnCode);
            Assert.Equal(TwCC.CapBadOperation, _ex.ConditionCode);
        }

        [Fact]
        public void ResetAndSetAreRejectedWhileSourceIsEnabled() {
            var _ds=TwainTest.CreateDataSource<TestAudioDataSource>();
            var _appId=TwainTest.CreateAppIdentity(1);
            TwainTest.SetState(_ds, DataSourceState.Enabled);

            using(var _request=CapabilityRequest.Create(TwCap.XferCount)) {
                var _ex=Assert.Throws<DataSourceException>(() => _request.Send(_ds, _appId, TwMSG.Set));
                Assert.Equal(TwCC.SeqError, _ex.ConditionCode);
            }

            using(var _request=CapabilityRequest.Create(TwCap.XferCount)) {
                var _ex=Assert.Throws<DataSourceException>(() => _request.Send(_ds, _appId, TwMSG.Reset));
                Assert.Equal(TwCC.SeqError, _ex.ConditionCode);
            }
        }

        [Fact]
        public void XferCountGetReturnsRangeAndGetCurrentDefaultReturnMinusOne() {
            var _ds=TwainTest.CreateDataSource<TestAudioDataSource>();
            var _appId=TwainTest.CreateAppIdentity(1);

            TwOn _conType;
            object _value;
            Assert.Equal(TwRC.Success, CapabilityAssert.Get(_ds, _appId, TwCap.XferCount, TwMSG.Get, out _conType, out _value));
            Assert.Equal(TwOn.Range, _conType);
            Assert.Equal(TwType.Int16, (TwType)TwainTest.GetField(_value, "ItemType"));
            Assert.Equal((short)-1, (short)(uint)TwainTest.GetField(_value, "MinValue"));
            Assert.Equal((short)short.MaxValue, (short)(uint)TwainTest.GetField(_value, "MaxValue"));
            Assert.Equal((short)1, (short)(uint)TwainTest.GetField(_value, "StepSize"));
            Assert.Equal((short)-1, (short)(uint)TwainTest.GetField(_value, "DefaultValue"));
            Assert.Equal((short)-1, (short)(uint)TwainTest.GetField(_value, "CurrentValue"));

            Assert.Equal(TwRC.Success, CapabilityAssert.Get(_ds, _appId, TwCap.XferCount, TwMSG.GetCurrent, out _conType, out _value));
            Assert.Equal(TwOn.One, _conType);
            Assert.Equal(TwType.Int16, (TwType)TwainTest.GetField(_value, "ItemType"));
            Assert.Equal((short)-1, (short)(uint)TwainTest.GetField(_value, "Item"));

            Assert.Equal(TwRC.Success, CapabilityAssert.Get(_ds, _appId, TwCap.XferCount, TwMSG.GetDefault, out _conType, out _value));
            Assert.Equal(TwOn.One, _conType);
            Assert.Equal((short)-1, (short)(uint)TwainTest.GetField(_value, "Item"));
        }

        [Fact]
        public void XferCountSetAcceptsIndeterminateAndPositiveValuesAndRejectsInvalidValues() {
            var _ds=TwainTest.CreateDataSource<TestAudioDataSource>();
            var _appId=TwainTest.CreateAppIdentity(1);

            Assert.Equal(TwRC.Success, CapabilityAssert.SetOne(_ds, _appId, TwCap.XferCount, TwType.Int16, 0x0005));
            Assert.Equal((short)5, (short)TwainTest.GetProperty(_ds[TwCap.XferCount], "Value"));

            Assert.Equal(TwRC.Success, CapabilityAssert.SetOne(_ds, _appId, TwCap.XferCount, TwType.Int16, 0xFFFF));
            Assert.Equal((short)-1, (short)TwainTest.GetProperty(_ds[TwCap.XferCount], "Value"));

            var _ex=Assert.Throws<DataSourceException>(() => CapabilityAssert.SetOne(_ds, _appId, TwCap.XferCount, TwType.Int16, 0));
            Assert.Equal(TwRC.Failure, _ex.ReturnCode);
            Assert.Equal(TwCC.BadValue, _ex.ConditionCode);
            Assert.Equal((short)-1, (short)TwainTest.GetProperty(_ds[TwCap.XferCount], "Value"));
        }

        [Fact]
        public void EnumCapabilityGetReturnsEnumerationWithIndexes() {
            var _ds=TwainTest.CreateDataSource<TestAudioDataSource>();
            var _appId=TwainTest.CreateAppIdentity(1);

            TwOn _conType;
            object _value;
            Assert.Equal(TwRC.Success, CapabilityAssert.Get(_ds, _appId, TwCap.DeviceOnline, TwMSG.Get, out _conType, out _value));
            Assert.Equal(TwOn.Enum, _conType);
            Assert.Equal(TwType.Bool, (TwType)TwainTest.GetProperty(_value, "ItemType"));
            Assert.Equal(new object[] { true, false }, (object[])TwainTest.GetProperty(_value, "Items"));
            Assert.Equal(0, (int)TwainTest.GetProperty(_value, "CurrentIndex"));
            Assert.Equal(0, (int)TwainTest.GetProperty(_value, "DefaultIndex"));
        }

        [Fact]
        public void ArrayCapabilityGetReturnsSupportedCapsArray() {
            var _ds=TwainTest.CreateDataSource<TestAudioDataSource>();
            var _appId=TwainTest.CreateAppIdentity(1);

            TwOn _conType;
            object _value;
            Assert.Equal(TwRC.Success, CapabilityAssert.Get(_ds, _appId, TwCap.SupportedCaps, TwMSG.Get, out _conType, out _value));
            Assert.Equal(TwOn.Array, _conType);
            Assert.Equal(TwType.UInt16, (TwType)TwainTest.GetProperty(_value, "ItemType"));
            Assert.Contains(TwCap.XferCount, ((object[])TwainTest.GetProperty(_value, "Items")).Cast<TwCap>());
        }

        [Fact]
        public void CompressionSupportsResetWithNativeTransfer() {
            var _ds=TwainTest.CreateDataSource<TestImageDataSource>();
            var _appId=TwainTest.CreateAppIdentity(1);
            _ds[TwCap.IXferMech].Value=TwSX.Native;

            var _operations=CapabilityAssert.QuerySupport(_ds, _appId, TwCap.ICompression);
            Assert.True((_operations&TwQC.Set)!=0);
            Assert.True((_operations&TwQC.Reset)!=0);
        }

        [Fact]
        public void ArrayCapabilityGetReturnsSupportedDatsAsUInt32() {
            var _ds=TwainTest.CreateDataSource<TestAudioDataSource>();
            var _appId=TwainTest.CreateAppIdentity(1);

            TwOn _conType;
            object _value;
            Assert.Equal(TwRC.Success, CapabilityAssert.Get(_ds, _appId, TwCap.SupportedDats, TwMSG.Get, out _conType, out _value));
            Assert.Equal(TwOn.Array, _conType);
            Assert.Equal(TwType.UInt32, (TwType)TwainTest.GetProperty(_value, "ItemType"));

            var _items=((object[])TwainTest.GetProperty(_value, "Items")).Select(Convert.ToUInt32).ToArray();
            Assert.Contains((uint)TwDAT.UserInterface, _items);
            Assert.Contains((uint)TwDAT.Capability, _items);
        }

        [Fact]
        public void ResetAllRestoresPowerOnValue() {
            var _ds=TwainTest.CreateDataSource<TestAudioDataSource>();
            var _appId=TwainTest.CreateAppIdentity(1);

            Assert.Equal(TwRC.Success, CapabilityAssert.SetOne(_ds, _appId, TwCap.XferCount, TwType.Int16, 7));
            using(var _request=CapabilityRequest.Create(TwCap.XferCount)) {
                Assert.Equal(TwRC.Success, _request.Send(_ds, _appId, TwMSG.ResetAll));
            }
            Assert.Equal((short)-1, (short)TwainTest.GetProperty(_ds[TwCap.XferCount], "Value"));
        }

        [Fact]
        public void SetupMemXferGetReportsMinPreferredAndMaxBufferSizes() {
            var _ds=TwainTest.CreateDataSource<TestImageDataSource>();
            var _appId=TwainTest.CreateAppIdentity(1);
            var _setup=TwainTest.CreateSetupMemXfer();
            var _ptr=TwainTest.AllocZeroed(Marshal.SizeOf(TwainTest.TwSetupMemXferType));
            try {
                Marshal.StructureToPtr(_setup, _ptr, false);
                Assert.Equal(TwRC.Success, _ds.ProcessRequest(_appId, TwDG.Control, TwDAT.SetupMemXfer, TwMSG.Get, _ptr));

                var _result=Marshal.PtrToStructure(_ptr, TwainTest.TwSetupMemXferType);
                Assert.Equal(512u, (uint)TwainTest.GetField(_result, "MinBufSize"));
                Assert.Equal(1024u, (uint)TwainTest.GetField(_result, "Preferred"));
                Assert.Equal(2048u, (uint)TwainTest.GetField(_result, "MaxBufSize"));
            } finally {
                Marshal.FreeHGlobal(_ptr);
            }
        }

        [Fact]
        public void SetupFileXferIsRejectedForSourcesWithoutFileTransfer() {
            var _ds=TwainTest.CreateDataSource<TestAudioDataSource>();
            var _appId=TwainTest.CreateAppIdentity(1);
            var _ptr=TwainTest.AllocZeroed(Marshal.SizeOf(TwainTest.TwSetupFileXferType));
            try {
                var _ex=Assert.Throws<DataSourceException>(() => _ds.ProcessRequest(_appId, TwDG.Control, TwDAT.SetupFileXfer, TwMSG.Get, _ptr));
                Assert.Equal(TwRC.Failure, _ex.ReturnCode);
                Assert.Equal(TwCC.BadProtocol, _ex.ConditionCode);
            } finally {
                Marshal.FreeHGlobal(_ptr);
            }
        }

        [Fact]
        public void SetupFileXferGetSetDefaultAndResetUseConfiguredFile() {
            var _ds=TwainTest.CreateDataSource<TestImageDataSource>();
            var _appId=TwainTest.CreateAppIdentity(1);

            var _get=TwainTest.New(TwainTest.TwSetupFileXferType);
            var _ptr=TwainTest.AllocZeroed(Marshal.SizeOf(TwainTest.TwSetupFileXferType));
            try {
                Marshal.StructureToPtr(_get, _ptr, false);
                Assert.Equal(TwRC.Success, _ds.ProcessRequest(_appId, TwDG.Control, TwDAT.SetupFileXfer, TwMSG.Get, _ptr));
                var _result=Marshal.PtrToStructure(_ptr, TwainTest.TwSetupFileXferType);
                Assert.Equal(TwFF.Tiff, (TwFF)TwainTest.GetField(_result, "Format"));

                Assert.Equal(TwRC.Success, _ds.ProcessRequest(_appId, TwDG.Control, TwDAT.SetupFileXfer, TwMSG.GetDefault, _ptr));
                _result=Marshal.PtrToStructure(_ptr, TwainTest.TwSetupFileXferType);
                Assert.Equal(TwFF.Tiff, (TwFF)TwainTest.GetField(_result, "Format"));

                var _set=TwainTest.CreateSetupFileXfer(@"C:\temp\scan.bmp", TwFF.Bmp);
                Marshal.StructureToPtr(_set, _ptr, false);
                Assert.Equal(TwRC.Success, _ds.ProcessRequest(_appId, TwDG.Control, TwDAT.SetupFileXfer, TwMSG.Set, _ptr));
                Assert.Equal(@"C:\temp\scan.bmp", _ds.LastFileName);
                Assert.Equal(TwFF.Bmp, _ds.LastFormat);
                Assert.Equal(@"C:\temp\scan.bmp", _ds.XferEnvironment.FileXferName);
                Assert.Equal(TwFF.Bmp, _ds.XferEnvironment.FileXferFormat);

                Assert.Equal(TwRC.Success, _ds.ProcessRequest(_appId, TwDG.Control, TwDAT.SetupFileXfer, TwMSG.Reset, _ptr));
                Assert.Equal(TwFF.Tiff, _ds.XferEnvironment.FileXferFormat);
            } finally {
                Marshal.FreeHGlobal(_ptr);
            }
        }

        [Fact]
        public void PendingXfersResetRequiresReadyStateWithoutActiveTransfer() {
            var _ds=TwainTest.CreateDataSource<TestAudioDataSource>();
            var _appId=TwainTest.CreateAppIdentity(1);
            var _ptr=TwainTest.AllocZeroed(Marshal.SizeOf(TwainTest.TwPendingXfersType));
            try {
                var _ex=Assert.Throws<DataSourceException>(() => _ds.ProcessRequest(_appId, TwDG.Control, TwDAT.PendingXfers, TwMSG.Reset, _ptr));
                Assert.Equal(TwCC.SeqError, _ex.ConditionCode);

                TwainTest.SetState(_ds, DataSourceState.Ready|DataSourceState.Transferring);
                _ex=Assert.Throws<DataSourceException>(() => _ds.ProcessRequest(_appId, TwDG.Control, TwDAT.PendingXfers, TwMSG.Reset, _ptr));
                Assert.Equal(TwCC.SeqError, _ex.ConditionCode);
            } finally {
                Marshal.FreeHGlobal(_ptr);
            }
        }

        [Fact]
        public void PendingXfersResetClearsCountWhenInState5() {
            var _ds=TwainTest.CreateDataSource<TestAudioDataSource>();
            var _appId=TwainTest.CreateAppIdentity(1);
            var _env=_ds.XferEnvironment;
            _env.PendingXfers=4;
            _env.PendingXfersIndeterminate=false;
            TwainTest.SetState(_ds, DataSourceState.Ready);

            var _ptr=TwainTest.AllocZeroed(Marshal.SizeOf(TwainTest.TwPendingXfersType));
            try {
                Assert.Equal(TwRC.Success, _ds.ProcessRequest(_appId, TwDG.Control, TwDAT.PendingXfers, TwMSG.Reset, _ptr));
                Assert.Equal((ushort)0, _env.PendingXfers);
                var _result=Marshal.PtrToStructure(_ptr, TwainTest.TwPendingXfersType);
                Assert.Equal((ushort)0, (ushort)TwainTest.GetField(_result, "Count"));
            } finally {
                Marshal.FreeHGlobal(_ptr);
            }
        }
    }
}
