using System;
using System.Drawing;
using System.Runtime.InteropServices;
using Xunit;

namespace Saraff.Twain.DS.Tests {

    /// <summary>
    /// DG_IMAGE triplets: DAT_IMAGELAYOUT, DAT_IMAGEINFO, DAT_IMAGENATIVEXFER,
    /// DAT_IMAGEMEMXFER, DAT_IMAGEMEMFILEXFER and DAT_IMAGEFILEXFER.
    /// </summary>
    public sealed class ImageTripletTests {

        [Fact]
        public void ImageLayoutGetDefaultReturnsAttributeLayout() {
            var _ds=TwainTest.CreateDataSource<TestImageDataSource>();
            var _appId=TwainTest.CreateAppIdentity(1);
            var _ptr=TwainTest.AllocZeroed(Marshal.SizeOf(TwainTest.TwImageLayoutType));
            try {
                Assert.Equal(TwRC.Success, _ds.ProcessRequest(_appId, TwDG.Image, TwDAT.ImageLayout, TwMSG.GetDefault, _ptr));

                var _layout=Marshal.PtrToStructure(_ptr, TwainTest.TwImageLayoutType);
                var _frame=(RectangleF)TwainTest.CastToCommon(TwType.Frame, TwainTest.GetField(_layout, "Frame"));
                Assert.Equal(new RectangleF(0.0f, 0.0f, 8.5f, 11.0f), _frame);
                Assert.Equal(1u, (uint)TwainTest.GetField(_layout, "DocumentNumber"));
                Assert.Equal(1u, (uint)TwainTest.GetField(_layout, "PageNumber"));
                Assert.Equal(1u, (uint)TwainTest.GetField(_layout, "FrameNumber"));
            } finally {
                Marshal.FreeHGlobal(_ptr);
            }
        }

        [Fact]
        public void ImageLayoutSetAndResetRoundTripTheFrame() {
            var _ds=TwainTest.CreateDataSource<TestImageDataSource>();
            var _appId=TwainTest.CreateAppIdentity(1);
            var _ptr=TwainTest.AllocZeroed(Marshal.SizeOf(TwainTest.TwImageLayoutType));
            try {
                var _frame=new RectangleF(1.0f, 2.0f, 3.0f, 4.0f);
                var _layout=ImageTripletTests.CreateLayout(_frame);
                Marshal.StructureToPtr(_layout, _ptr, false);
                Assert.Equal(TwRC.Success, _ds.ProcessRequest(_appId, TwDG.Image, TwDAT.ImageLayout, TwMSG.Set, _ptr));

                Assert.Equal(TwRC.Success, _ds.ProcessRequest(_appId, TwDG.Image, TwDAT.ImageLayout, TwMSG.Get, _ptr));
                var _result=Marshal.PtrToStructure(_ptr, TwainTest.TwImageLayoutType);
                Assert.Equal(_frame, (RectangleF)TwainTest.CastToCommon(TwType.Frame, TwainTest.GetField(_result, "Frame")));

                Assert.Equal(TwRC.Success, _ds.ProcessRequest(_appId, TwDG.Image, TwDAT.ImageLayout, TwMSG.Reset, _ptr));
                Assert.Equal(TwRC.Success, _ds.ProcessRequest(_appId, TwDG.Image, TwDAT.ImageLayout, TwMSG.Get, _ptr));
                _result=Marshal.PtrToStructure(_ptr, TwainTest.TwImageLayoutType);
                Assert.Equal(new RectangleF(0.0f, 0.0f, 8.5f, 11.0f), (RectangleF)TwainTest.CastToCommon(TwType.Frame, TwainTest.GetField(_result, "Frame")));
            } finally {
                Marshal.FreeHGlobal(_ptr);
            }
        }

        [Fact]
        public void EnableDsUIOnlyEntersEnabledStateAndDisableReturnsToState4() {
            var _ds=TwainTest.CreateDataSource<TestImageDataSource>();
            var _appId=TwainTest.CreateAppIdentity(1);
            var _ui=TwainTest.CreateUserInterface(true, false, IntPtr.Zero);
            var _layout=TwainTest.AllocZeroed(Marshal.SizeOf(TwainTest.TwImageLayoutType));
            try {
                Assert.Equal(TwRC.Success, _ds.ProcessRequest(_appId, TwDG.Control, TwDAT.UserInterface, TwMSG.EnableDSUIOnly, _ui));
                Assert.True((TwainTest.GetState(_ds)&DataSourceState.Enabled)!=0);

                Assert.Equal(TwRC.Success, _ds.ProcessRequest(_appId, TwDG.Image, TwDAT.ImageLayout, TwMSG.Get, _layout));

                var _ex=Assert.Throws<DataSourceException>(() => _ds.ProcessRequest(_appId, TwDG.Image, TwDAT.ImageLayout, TwMSG.Set, _layout));
                Assert.Equal(TwCC.SeqError, _ex.ConditionCode);

                _ex=Assert.Throws<DataSourceException>(() => _ds.ProcessRequest(_appId, TwDG.Image, TwDAT.ImageLayout, TwMSG.Reset, _layout));
                Assert.Equal(TwCC.SeqError, _ex.ConditionCode);

                Assert.Equal(TwRC.Success, _ds.ProcessRequest(_appId, TwDG.Control, TwDAT.UserInterface, TwMSG.DisableDS, _ui));
                Assert.True((TwainTest.GetState(_ds)&DataSourceState.Enabled)==0);
            } finally {
                Marshal.FreeHGlobal(_ui);
                Marshal.FreeHGlobal(_layout);
            }
        }

        [Fact]
        public void InvalidMessagesOnImageTransferDatsReturnBadProtocol() {
            var _ds=TwainTest.CreateDataSource<TestImageDataSource>();
            var _appId=TwainTest.CreateAppIdentity(1);
            var _ptr=TwainTest.AllocZeroed(64);
            try {
                var _ex=Assert.Throws<DataSourceException>(() => _ds.ProcessRequest(_appId, TwDG.Image, TwDAT.ImageMemXfer, TwMSG.Set, _ptr));
                Assert.Equal(TwCC.BadProtocol, _ex.ConditionCode);

                _ex=Assert.Throws<DataSourceException>(() => _ds.ProcessRequest(_appId, TwDG.Image, TwDAT.ImageNativeXfer, TwMSG.Set, _ptr));
                Assert.Equal(TwCC.BadProtocol, _ex.ConditionCode);
            } finally {
                Marshal.FreeHGlobal(_ptr);
            }
        }

        [Fact]
        public void ImageLayoutSetAndResetAreRejectedWhileEnabled() {
            var _ds=TwainTest.CreateDataSource<TestImageDataSource>();
            var _appId=TwainTest.CreateAppIdentity(1);
            var _ptr=TwainTest.AllocZeroed(Marshal.SizeOf(TwainTest.TwImageLayoutType));
            try {
                TwainTest.SetState(_ds, DataSourceState.Enabled);

                var _ex=Assert.Throws<DataSourceException>(() => _ds.ProcessRequest(_appId, TwDG.Image, TwDAT.ImageLayout, TwMSG.Set, _ptr));
                Assert.Equal(TwCC.SeqError, _ex.ConditionCode);

                _ex=Assert.Throws<DataSourceException>(() => _ds.ProcessRequest(_appId, TwDG.Image, TwDAT.ImageLayout, TwMSG.Reset, _ptr));
                Assert.Equal(TwCC.SeqError, _ex.ConditionCode);
            } finally {
                Marshal.FreeHGlobal(_ptr);
            }
        }

        [Fact]
        public void ImageInfoIsAvailableOnlyInState6AndContainsImageDescription() {
            var _ds=TwainTest.CreateDataSource<TestImageDataSource>();
            var _appId=TwainTest.CreateAppIdentity(1);
            var _ptr=TwainTest.AllocZeroed(Marshal.SizeOf(TwainTest.TwImageInfoType));
            try {
                var _ex=Assert.Throws<DataSourceException>(() => _ds.ProcessRequest(_appId, TwDG.Image, TwDAT.ImageInfo, TwMSG.Get, _ptr));
                Assert.Equal(TwCC.SeqError, _ex.ConditionCode);

                _ds.XferEnvironment.ImageInfo=new ImageInfo {
                    XResolution=300.0f,
                    YResolution=600.0f,
                    ImageWidth=2,
                    ImageLength=3,
                    BitsPerSample=new short[] { 8, 8, 8 },
                    BitsPerPixel=24,
                    Planar=false,
                    PixelType=TwPixelType.RGB,
                    Compression=TwCompression.None
                };
                TwainTest.SetState(_ds, DataSourceState.Ready);

                Assert.Equal(TwRC.Success, _ds.ProcessRequest(_appId, TwDG.Image, TwDAT.ImageInfo, TwMSG.Get, _ptr));

                var _info=Marshal.PtrToStructure(_ptr, TwainTest.TwImageInfoType);
                Assert.Equal(300.0f, (float)TwainTest.CastToCommon(TwType.Fix32, TwainTest.GetField(_info, "XResolution")), 4);
                Assert.Equal(600.0f, (float)TwainTest.CastToCommon(TwType.Fix32, TwainTest.GetField(_info, "YResolution")), 4);
                Assert.Equal(2, (int)TwainTest.GetField(_info, "ImageWidth"));
                Assert.Equal(3, (int)TwainTest.GetField(_info, "ImageLength"));
                Assert.Equal((short)3, (short)TwainTest.GetField(_info, "SamplesPerPixel"));
                Assert.Equal((short)24, (short)TwainTest.GetField(_info, "BitsPerPixel"));
                Assert.False((bool)TwainTest.CastToCommon(TwType.Bool, TwainTest.GetField(_info, "Planar")));
                Assert.Equal(TwPixelType.RGB, (TwPixelType)TwainTest.GetField(_info, "PixelType"));
                Assert.Equal(TwCompression.None, (TwCompression)TwainTest.GetField(_info, "Compression"));

                var _bits=(short[])TwainTest.GetField(_info, "BitsPerSample");
                Assert.Equal(8, _bits.Length);
                Assert.Equal(new short[] { 8, 8, 8, 0, 0, 0, 0, 0 }, _bits);
            } finally {
                Marshal.FreeHGlobal(_ptr);
            }
        }

        [Fact]
        public void NativeTransferReturnsGlobalMemoryHandleAndEntersTransferringState() {
            var _ds=TwainTest.CreateDataSource<TestImageDataSource>();
            var _appId=TwainTest.CreateAppIdentity(1);
            _ds.NativeXfer=() => new Bitmap(2, 3);
            TwainTest.SetState(_ds, DataSourceState.Ready);

            var _ptr=TwainTest.AllocZeroed(IntPtr.Size);
            try {
                Assert.Equal(TwRC.XferDone, _ds.ProcessRequest(_appId, TwDG.Image, TwDAT.ImageNativeXfer, TwMSG.Get, _ptr));

                var _hDib=Marshal.ReadIntPtr(_ptr);
                Assert.NotEqual(IntPtr.Zero, _hDib);

                var _pDib=DataSourceServices.Memory.Lock(_hDib);
                try {
                    Assert.NotEqual(IntPtr.Zero, _pDib);
                    Assert.Equal(40, Marshal.ReadInt32(_pDib));
                    Assert.True((TwainTest.GetState(_ds)&DataSourceState.Transferring)!=0);
                } finally {
                    if(_pDib!=IntPtr.Zero) {
                        DataSourceServices.Memory.Unlock(_hDib);
                        DataSourceServices.Memory.Free(_hDib);
                    }
                }
            } finally {
                Marshal.FreeHGlobal(_ptr);
            }
        }

        [Fact]
        public void MemTransferReturnsXferDoneAndCopiesDataToApplicationBuffer() {
            var _ds=TwainTest.CreateDataSource<TestImageDataSource>();
            var _appId=TwainTest.CreateAppIdentity(1);
            _ds.MemXfer=(length, isMemFile) => new ImageMemXfer {
                Compression=TwCompression.None,
                BytesPerRow=2,
                Columns=2,
                Rows=2,
                XOffset=0,
                YOffset=0,
                IsXferDone=true,
                ImageData=new byte[] { 1, 2, 3, 4 }
            };
            TwainTest.SetState(_ds, DataSourceState.Ready);

            var _buffer=Marshal.AllocHGlobal(1024);
            var _memXfer=TwainTest.CreateImageMemXfer(_buffer, 1024);
            var _ptr=TwainTest.AllocZeroed(Marshal.SizeOf(TwainTest.TwImageMemXferType));
            try {
                Marshal.StructureToPtr(_memXfer, _ptr, false);
                Assert.Equal(TwRC.XferDone, _ds.ProcessRequest(_appId, TwDG.Image, TwDAT.ImageMemXfer, TwMSG.Get, _ptr));

                var _result=Marshal.PtrToStructure(_ptr, TwainTest.TwImageMemXferType);
                Assert.Equal(4u, (uint)TwainTest.GetField(_result, "BytesWritten"));
                Assert.Equal(2u, (uint)TwainTest.GetField(_result, "Columns"));
                Assert.Equal(2u, (uint)TwainTest.GetField(_result, "Rows"));
                Assert.Equal(TwCompression.None, (TwCompression)TwainTest.GetField(_result, "Compression"));
                Assert.Equal((uint)2, (uint)TwainTest.GetField(_result, "BytesPerRow"));

                var _data=new byte[4];
                Marshal.Copy(_buffer, _data, 0, _data.Length);
                Assert.Equal(new byte[] { 1, 2, 3, 4 }, _data);
            } finally {
                Marshal.FreeHGlobal(_ptr);
                Marshal.FreeHGlobal(_buffer);
            }
        }

        [Fact]
        public void MemFileTransferPassesMemFileFlagToSource() {
            var _ds=TwainTest.CreateDataSource<TestImageDataSource>();
            var _appId=TwainTest.CreateAppIdentity(1);
            var _observed=false;
            _ds.MemXfer=(length, isMemFile) => {
                _observed=isMemFile;
                return new ImageMemXfer { ImageData=new byte[] { 1 }, IsXferDone=true };
            };
            TwainTest.SetState(_ds, DataSourceState.Ready);

            var _buffer=Marshal.AllocHGlobal(1024);
            var _memXfer=TwainTest.CreateImageMemXfer(_buffer, 1024);
            var _ptr=TwainTest.AllocZeroed(Marshal.SizeOf(TwainTest.TwImageMemXferType));
            try {
                Marshal.StructureToPtr(_memXfer, _ptr, false);
                Assert.Equal(TwRC.XferDone, _ds.ProcessRequest(_appId, TwDG.Image, TwDAT.ImageMemFileXfer, TwMSG.Get, _ptr));
                Assert.True(_observed);
            } finally {
                Marshal.FreeHGlobal(_ptr);
                Marshal.FreeHGlobal(_buffer);
            }
        }

        [Fact]
        public void MemTransferReturnsCancelWhenSourceHasNoMoreData() {
            var _ds=TwainTest.CreateDataSource<TestImageDataSource>();
            var _appId=TwainTest.CreateAppIdentity(1);
            TwainTest.SetState(_ds, DataSourceState.Ready);

            var _buffer=Marshal.AllocHGlobal(1024);
            var _memXfer=TwainTest.CreateImageMemXfer(_buffer, 1024);
            var _ptr=TwainTest.AllocZeroed(Marshal.SizeOf(TwainTest.TwImageMemXferType));
            try {
                Marshal.StructureToPtr(_memXfer, _ptr, false);
                Assert.Equal(TwRC.Cancel, _ds.ProcessRequest(_appId, TwDG.Image, TwDAT.ImageMemXfer, TwMSG.Get, _ptr));
            } finally {
                Marshal.FreeHGlobal(_ptr);
                Marshal.FreeHGlobal(_buffer);
            }
        }

        [Theory]
        [InlineData(1)]
        [InlineData(4096)]
        public void MemTransferRejectsBufferSizeOutsideNegotiatedRange(int length) {
            var _ds=TwainTest.CreateDataSource<TestImageDataSource>();
            var _appId=TwainTest.CreateAppIdentity(1);
            _ds.MemXfer=(l, isMemFile) => new ImageMemXfer { ImageData=new byte[] { 1 }, IsXferDone=true };
            TwainTest.SetState(_ds, DataSourceState.Ready);

            var _buffer=Marshal.AllocHGlobal(length);
            var _memXfer=TwainTest.CreateImageMemXfer(_buffer, (uint)length);
            var _ptr=TwainTest.AllocZeroed(Marshal.SizeOf(TwainTest.TwImageMemXferType));
            try {
                Marshal.StructureToPtr(_memXfer, _ptr, false);
                var _ex=Assert.Throws<DataSourceException>(() => _ds.ProcessRequest(_appId, TwDG.Image, TwDAT.ImageMemXfer, TwMSG.Get, _ptr));
                Assert.Equal(TwRC.Failure, _ex.ReturnCode);
                Assert.Equal(TwCC.BadValue, _ex.ConditionCode);
            } finally {
                Marshal.FreeHGlobal(_ptr);
                Marshal.FreeHGlobal(_buffer);
            }
        }

        [Fact]
        public void FileTransferInvokesSourceAndReturnsXferDone() {
            var _ds=TwainTest.CreateDataSource<TestImageDataSource>();
            var _appId=TwainTest.CreateAppIdentity(1);
            var _called=false;
            _ds.FileXfer=() => _called=true;
            TwainTest.SetState(_ds, DataSourceState.Ready);

            Assert.Equal(TwRC.XferDone, _ds.ProcessRequest(_appId, TwDG.Image, TwDAT.ImageFileXfer, TwMSG.Get, IntPtr.Zero));
            Assert.True(_called);
        }

        [Fact]
        public void FileTransferFailsWhenSourceDoesNotImplementIt() {
            var _ds=TwainTest.CreateDataSource<TestImageDataSource>();
            var _appId=TwainTest.CreateAppIdentity(1);
            TwainTest.SetState(_ds, DataSourceState.Ready);

            var _ex=Assert.Throws<DataSourceException>(() => _ds.ProcessRequest(_appId, TwDG.Image, TwDAT.ImageFileXfer, TwMSG.Get, IntPtr.Zero));
            Assert.Equal(TwCC.SeqError, _ex.ConditionCode);
        }

        [Theory]
        [InlineData(TwDAT.ImageInfo)]
        [InlineData(TwDAT.ImageMemXfer)]
        [InlineData(TwDAT.ImageNativeXfer)]
        [InlineData(TwDAT.ImageFileXfer)]
        public void ImageTransferDatsRequireReadyState(TwDAT dat) {
            var _ds=TwainTest.CreateDataSource<TestImageDataSource>();
            var _appId=TwainTest.CreateAppIdentity(1);
            var _ptr=TwainTest.AllocZeroed(1024);
            try {
                var _ex=Assert.Throws<DataSourceException>(() => _ds.ProcessRequest(_appId, TwDG.Image, dat, TwMSG.Get, _ptr));
                Assert.Equal(TwCC.SeqError, _ex.ConditionCode);
            } finally {
                Marshal.FreeHGlobal(_ptr);
            }
        }

        private static object CreateLayout(RectangleF frame) {
            var _layout=TwainTest.New(TwainTest.TwImageLayoutType);
            TwainTest.SetField(_layout, "Frame", TwainTest.CastToTw(TwType.Frame, frame));
            TwainTest.SetField(_layout, "DocumentNumber", 1u);
            TwainTest.SetField(_layout, "PageNumber", 1u);
            TwainTest.SetField(_layout, "FrameNumber", 1u);
            return _layout;
        }
    }
}
