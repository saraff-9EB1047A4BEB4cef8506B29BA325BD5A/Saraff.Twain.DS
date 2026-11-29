using System;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using Saraff.Twain.DS.Capabilities;
using Xunit;

namespace Saraff.Twain.DS.Tests {

    /// <summary>
    /// Covers the DS metadata used by the TWAIN Source Manager: supported data groups,
    /// data argument types, transfer mechanisms and the transfer environment.
    /// </summary>
    public sealed class DataSourceMetadataTests {

        [Fact]
        public void AudioDataSourceSupportsControlDatsRequiredByBaseSource() {
            var _ds=TwainTest.CreateDataSource<TestAudioDataSource>();
            var _dats=new[] {
                TwDAT.Event,
                TwDAT.UserInterface,
                TwDAT.XferGroup,
                TwDAT.Capability,
                TwDAT.PendingXfers,
                TwDAT.SetupMemXfer,
                TwDAT.SetupFileXfer
            };

            Assert.Equal(_dats.OrderBy(v => v), _ds.SupportedDataCodes.OrderBy(v => v));
        }

        [Fact]
        public void ImageDataSourceAddsImageDats() {
            var _ds=TwainTest.CreateDataSource<TestImageDataSource>();
            var _dats=_ds.SupportedDataCodes.ToArray();

            Assert.Contains(TwDAT.ImageLayout, _dats);
            Assert.Contains(TwDAT.ImageInfo, _dats);
            Assert.Contains(TwDAT.ImageNativeXfer, _dats);
            Assert.Contains(TwDAT.ImageMemXfer, _dats);
            Assert.Contains(TwDAT.ImageFileXfer, _dats);
            Assert.Equal(_dats.Length, _dats.Distinct().Count());
        }

        [Fact]
        public void DataSourceServicesSupportsIdentityStatusAndEntryPointDats() {
            var _attribute=(SupportedDataCodesAttribute)Attribute.GetCustomAttribute(typeof(DataSourceServices), typeof(SupportedDataCodesAttribute));

            Assert.NotNull(_attribute);
            Assert.Equal(new[] { TwDAT.Identity, TwDAT.Status, TwDAT.EntryPoint }, _attribute.DataCodes);
        }

        [Fact]
        public void BaseSourceAlwaysSupportsNativeAndMemoryTransfer() {
            var _ds=TwainTest.CreateDataSource<TestAudioDataSource>();
            var _mechs=_ds.SupportedXferMechs.ToArray();

            Assert.Equal(new[] { TwSX.Native, TwSX.Memory }, _mechs);
        }

        [Fact]
        public void XferMechAttributeAddsMemFileAndFileTransfers() {
            var _ds=TwainTest.CreateDataSource<TestImageDataSource>();
            var _mechs=_ds.SupportedXferMechs.ToArray();

            Assert.Contains(TwSX.Native, _mechs);
            Assert.Contains(TwSX.Memory, _mechs);
            Assert.Contains(TwSX.MemFile, _mechs);
            Assert.Contains(TwSX.File, _mechs);
            Assert.Equal(4, _mechs.Length);
        }

        [Fact]
        public void AudioSourceReportsAudioXferGroup() {
            var _ds=TwainTest.CreateDataSource<TestAudioDataSource>();
            var _appId=TwainTest.CreateAppIdentity(1);

            Assert.Equal(TwDG.Audio, DataSourceMetadataTests.GetXferGroup(_ds, _appId));
        }

        [Fact]
        public void ImageSourceReportsImageXferGroup() {
            var _ds=TwainTest.CreateDataSource<TestImageDataSource>();
            var _appId=TwainTest.CreateAppIdentity(1);

            Assert.Equal(TwDG.Image, DataSourceMetadataTests.GetXferGroup(_ds, _appId));
        }

        [Fact]
        public void XferEnvironmentUsesMemXferBufferSizeAttribute() {
            var _ds=TwainTest.CreateDataSource<TestImageDataSource>();
            var _env=_ds.XferEnvironment;

            Assert.Equal(1024u, _env.MemXferBufferSize);
            Assert.Equal(512u, _env.MinMemXferBufferSize);
            Assert.Equal(2048u, _env.MaxMemXferBufferSize);
        }

        [Fact]
        public void XferEnvironmentHasFileTransferDefaults() {
            var _ds=TwainTest.CreateDataSource<TestAudioDataSource>();
            var _env=_ds.XferEnvironment;

            Assert.False(string.IsNullOrEmpty(_env.FileXferName));
            Assert.Equal(TwFF.Tiff, _env.FileXferFormat);
        }

        [Fact]
        public void ApplicationIdentityIsPinnedToTheFirstCaller() {
            var _ds=TwainTest.CreateDataSource<TestAudioDataSource>();
            var _first=TwainTest.CreateAppIdentity(1);
            var _second=TwainTest.CreateAppIdentity(2);

            Assert.Equal(TwDG.Audio, DataSourceMetadataTests.GetXferGroup(_ds, _first));
            var _ex=Assert.Throws<DataSourceException>(() => DataSourceMetadataTests.GetXferGroup(_ds, _second));
            Assert.Equal(TwRC.Failure, _ex.ReturnCode);
            Assert.Equal(TwCC.OperationError, _ex.ConditionCode);
        }

        [Fact]
        public void UnsupportedDataArgumentTypeIsRejected() {
            var _ds=TwainTest.CreateDataSource<TestAudioDataSource>();
            var _appId=TwainTest.CreateAppIdentity(1);
            var _ptr=TwainTest.AllocZeroed(8);
            try {
                var _ex=Assert.Throws<DataSourceException>(() => _ds.ProcessRequest(_appId, TwDG.Control, TwDAT.Status, TwMSG.Get, _ptr));
                Assert.Equal(TwRC.Failure, _ex.ReturnCode);
                Assert.Equal(TwCC.OperationError, _ex.ConditionCode);
            } finally {
                Marshal.FreeHGlobal(_ptr);
            }
        }

        [Fact]
        public void UnknownTripletIsRejectedWithBadProtocol() {
            var _ds=TwainTest.CreateDataSource<TestAudioDataSource>();
            var _appId=TwainTest.CreateAppIdentity(1);

            var _ex=Assert.Throws<DataSourceException>(() => _ds.ProcessRequest(_appId, TwDG.Control, TwDAT.Event, TwMSG.Get, IntPtr.Zero));
            Assert.Equal(TwRC.Failure, _ex.ReturnCode);
            Assert.Equal(TwCC.BadProtocol, _ex.ConditionCode);
        }

        [Fact]
        public void DataSourceAttributeDefaultsMatchTwain24Conventions() {
            var _attribute=new DataSourceAttribute(typeof(TestAudioDataSource));

            Assert.Equal(typeof(TestAudioDataSource), _attribute.Type);
            Assert.Equal(TwLanguage.RUSSIAN, _attribute.Language);
            Assert.Equal(TwCountry.BELARUS, _attribute.Country);
            Assert.Equal(1, _attribute.MaxConnectionCount);
            Assert.Null(_attribute.IdentityProvider);
        }

        [Fact]
        public void ImageLayoutAttributeStoresFrame() {
            var _attribute=new ImageLayoutAttribute(1.0f, 2.0f, 3.0f, 4.0f);

            Assert.Equal(new RectangleF(1.0f, 2.0f, 3.0f, 4.0f), _attribute.Frame);
        }

        [Fact]
        public void DevicePropertiesAttributeStoresDeviceGeometry() {
            var _attribute=new DevicePropertiesAttribute(8.5f, 11.0f, 600.0f, 600.0f);

            Assert.Equal(8.5f, _attribute.PhysicalWidth);
            Assert.Equal(11.0f, _attribute.PhysicalHeight);
            Assert.Equal(600.0f, _attribute.XNativeResolution);
            Assert.Equal(600.0f, _attribute.YNativeResolution);
        }

        [Fact]
        public void MemXferBufferSizeAttributeStoresValue() {
            Assert.Equal(4096u, new MemXferBufferSizeAttribute(4096).Value);
        }

        [Fact]
        public void XferMechAttributeDefaultsToNoFileTransfers() {
            var _attribute=new XferMechAttribute();

            Assert.False(_attribute.MemFile);
            Assert.False(_attribute.File);
        }

        [Fact]
        public void SupportedDataCodesAttributeStoresCodes() {
            var _attribute=new SupportedDataCodesAttribute(TwDAT.ImageInfo, TwDAT.ImageMemXfer);

            Assert.Equal(new[] { TwDAT.ImageInfo, TwDAT.ImageMemXfer }, _attribute.DataCodes);
        }

        [Fact]
        public void SupportedGroupsAttributeDefaultsToProtocolVersion23() {
            var _attribute=new SupportedGroupsAttribute(TwDG.Image);

            Assert.Equal(TwDG.Image, _attribute.SupportedGroups);
            Assert.Equal(new Version(2, 3, 0, 0), _attribute.ProtocolVersion);
        }

        private static TwDG GetXferGroup(DataSource ds, TwIdentity appId) {
            var _ptr=TwainTest.AllocZeroed(4);
            try {
                var _rc=ds.ProcessRequest(appId, TwDG.Control, TwDAT.XferGroup, TwMSG.Get, _ptr);
                Assert.Equal(TwRC.Success, _rc);
                return (TwDG)(uint)Marshal.ReadInt32(_ptr);
            } finally {
                Marshal.FreeHGlobal(_ptr);
            }
        }

    }
}
