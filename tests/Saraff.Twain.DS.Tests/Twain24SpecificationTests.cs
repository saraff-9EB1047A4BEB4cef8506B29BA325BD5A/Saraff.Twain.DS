using System;
using Xunit;

namespace Saraff.Twain.DS.Tests {

    /// <summary>
    /// Verifies that the public TWAIN constants expose the exact wire values defined by the
    /// TWAIN 2.4 specification (twain.h). The TWAIN protocol is binary, so a wrong constant
    /// silently breaks interoperability even though the managed code still compiles.
    /// </summary>
    public sealed class Twain24SpecificationTests {

        [Theory]
        [InlineData(TwDG.Control, 0x0001)]
        [InlineData(TwDG.Image, 0x0002)]
        [InlineData(TwDG.Audio, 0x0004)]
        [InlineData(TwDG.DSM2, 0x10000000)]
        [InlineData(TwDG.APP2, 0x20000000)]
        [InlineData(TwDG.DS2, 0x40000000)]
        public void DataGroupsMatchTwain24(TwDG value, int expected) {
            Assert.Equal(expected, (int)value);
        }

        [Theory]
        [InlineData(TwDAT.Null, 0x0000)]
        [InlineData(TwDAT.Capability, 0x0001)]
        [InlineData(TwDAT.Event, 0x0002)]
        [InlineData(TwDAT.Identity, 0x0003)]
        [InlineData(TwDAT.Parent, 0x0004)]
        [InlineData(TwDAT.PendingXfers, 0x0005)]
        [InlineData(TwDAT.SetupMemXfer, 0x0006)]
        [InlineData(TwDAT.SetupFileXfer, 0x0007)]
        [InlineData(TwDAT.Status, 0x0008)]
        [InlineData(TwDAT.UserInterface, 0x0009)]
        [InlineData(TwDAT.XferGroup, 0x000a)]
        [InlineData(TwDAT.CustomDSData, 0x000c)]
        [InlineData(TwDAT.DeviceEvent, 0x000d)]
        [InlineData(TwDAT.FileSystem, 0x000e)]
        [InlineData(TwDAT.Callback, 0x0010)]
        [InlineData(TwDAT.StatusUtf8, 0x0011)]
        [InlineData(TwDAT.Callback2, 0x0012)]
        [InlineData(TwDAT.ImageInfo, 0x0101)]
        [InlineData(TwDAT.ImageLayout, 0x0102)]
        [InlineData(TwDAT.ImageMemXfer, 0x0103)]
        [InlineData(TwDAT.ImageNativeXfer, 0x0104)]
        [InlineData(TwDAT.ImageFileXfer, 0x0105)]
        [InlineData(TwDAT.CieColor, 0x0106)]
        [InlineData(TwDAT.GrayResponse, 0x0107)]
        [InlineData(TwDAT.RGBResponse, 0x0108)]
        [InlineData(TwDAT.JpegCompression, 0x0109)]
        [InlineData(TwDAT.Palette8, 0x010a)]
        [InlineData(TwDAT.ExtImageInfo, 0x010b)]
        [InlineData(TwDAT.IccProfile, 0x0401)]
        [InlineData(TwDAT.ImageMemFileXfer, 0x0402)]
        [InlineData(TwDAT.EntryPoint, 0x0403)]
        public void DataArgumentTypesMatchTwain24(TwDAT value, int expected) {
            Assert.Equal(expected, (int)value);
        }

        [Theory]
        [InlineData(TwMSG.Null, 0x0000)]
        [InlineData(TwMSG.Get, 0x0001)]
        [InlineData(TwMSG.GetCurrent, 0x0002)]
        [InlineData(TwMSG.GetDefault, 0x0003)]
        [InlineData(TwMSG.GetFirst, 0x0004)]
        [InlineData(TwMSG.GetNext, 0x0005)]
        [InlineData(TwMSG.Set, 0x0006)]
        [InlineData(TwMSG.Reset, 0x0007)]
        [InlineData(TwMSG.QuerySupport, 0x0008)]
        [InlineData(TwMSG.XFerReady, 0x0101)]
        [InlineData(TwMSG.CloseDSReq, 0x0102)]
        [InlineData(TwMSG.CloseDSOK, 0x0103)]
        [InlineData(TwMSG.DeviceEvent, 0x0104)]
        [InlineData(TwMSG.CheckStatus, 0x0201)]
        [InlineData(TwMSG.OpenDSM, 0x0301)]
        [InlineData(TwMSG.CloseDSM, 0x0302)]
        [InlineData(TwMSG.OpenDS, 0x0401)]
        [InlineData(TwMSG.CloseDS, 0x0402)]
        [InlineData(TwMSG.UserSelect, 0x0403)]
        [InlineData(TwMSG.DisableDS, 0x0501)]
        [InlineData(TwMSG.EnableDS, 0x0502)]
        [InlineData(TwMSG.EnableDSUIOnly, 0x0503)]
        [InlineData(TwMSG.ProcessEvent, 0x0601)]
        [InlineData(TwMSG.EndXfer, 0x0701)]
        [InlineData(TwMSG.StopFeeder, 0x0702)]
        [InlineData(TwMSG.ChangeDirectory, 0x0801)]
        [InlineData(TwMSG.CreateDirectory, 0x0802)]
        [InlineData(TwMSG.Delete, 0x0803)]
        [InlineData(TwMSG.FormatMedia, 0x0804)]
        [InlineData(TwMSG.GetClose, 0x0805)]
        [InlineData(TwMSG.GetFirstFile, 0x0806)]
        [InlineData(TwMSG.GetInfo, 0x0807)]
        [InlineData(TwMSG.GetNextFile, 0x0808)]
        [InlineData(TwMSG.Rename, 0x0809)]
        [InlineData(TwMSG.Copy, 0x080A)]
        [InlineData(TwMSG.AutoCaptureDir, 0x080B)]
        [InlineData(TwMSG.PassThru, 0x0901)]
        [InlineData(TwMSG.RegisterCallback, 0x0902)]
        [InlineData(TwMSG.ResetAll, 0x0A01)]
        public void MessagesMatchTwain24(TwMSG value, int expected) {
            Assert.Equal(expected, (int)value);
        }

        [Theory]
        [InlineData(TwRC.Success, 0x0000)]
        [InlineData(TwRC.Failure, 0x0001)]
        [InlineData(TwRC.CheckStatus, 0x0002)]
        [InlineData(TwRC.Cancel, 0x0003)]
        [InlineData(TwRC.DSEvent, 0x0004)]
        [InlineData(TwRC.NotDSEvent, 0x0005)]
        [InlineData(TwRC.XferDone, 0x0006)]
        [InlineData(TwRC.EndOfList, 0x0007)]
        [InlineData(TwRC.InfoNotSupported, 0x0008)]
        [InlineData(TwRC.DataNotAvailable, 0x0009)]
        [InlineData(TwRC.Busy, 10)]
        [InlineData(TwRC.ScannerLocked, 11)]
        public void ReturnCodesMatchTwain24(TwRC value, int expected) {
            Assert.Equal(expected, (int)value);
        }

        [Theory]
        [InlineData(TwCC.Success, 0x0000)]
        [InlineData(TwCC.Bummer, 0x0001)]
        [InlineData(TwCC.LowMemory, 0x0002)]
        [InlineData(TwCC.NoDS, 0x0003)]
        [InlineData(TwCC.MaxConnections, 0x0004)]
        [InlineData(TwCC.OperationError, 0x0005)]
        [InlineData(TwCC.BadCap, 0x0006)]
        [InlineData(TwCC.BadProtocol, 0x0009)]
        [InlineData(TwCC.BadValue, 0x000a)]
        [InlineData(TwCC.SeqError, 0x000b)]
        [InlineData(TwCC.BadDest, 0x000c)]
        [InlineData(TwCC.CapUnsupported, 0x000d)]
        [InlineData(TwCC.CapBadOperation, 0x000e)]
        [InlineData(TwCC.CapSeqError, 0x000f)]
        [InlineData(TwCC.Denied, 0x0010)]
        [InlineData(TwCC.FileExists, 0x0011)]
        [InlineData(TwCC.FileNotFound, 0x0012)]
        [InlineData(TwCC.NotEmpty, 0x0013)]
        [InlineData(TwCC.PaperJam, 0x0014)]
        [InlineData(TwCC.PaperDoubleFeed, 0x0015)]
        [InlineData(TwCC.FileWriteError, 0x0016)]
        [InlineData(TwCC.CheckDeviceOnline, 0x0017)]
        [InlineData(TwCC.InterLock, 24)]
        [InlineData(TwCC.DamagedCorner, 25)]
        [InlineData(TwCC.FocusError, 26)]
        [InlineData(TwCC.DocTooLight, 27)]
        [InlineData(TwCC.DocTooDark, 28)]
        [InlineData(TwCC.NoMedia, 29)]
        public void ConditionCodesMatchTwain24(TwCC value, int expected) {
            Assert.Equal(expected, (int)value);
        }

        [Theory]
        [InlineData(TwOn.Array, 0x0003)]
        [InlineData(TwOn.Enum, 0x0004)]
        [InlineData(TwOn.One, 0x0005)]
        [InlineData(TwOn.Range, 0x0006)]
        [InlineData(TwOn.DontCare, 0xffff)]
        public void ContainerTypesMatchTwain24(TwOn value, int expected) {
            Assert.Equal(expected, (int)value);
        }

        [Theory]
        [InlineData(TwType.Int8, 0x0000)]
        [InlineData(TwType.Int16, 0x0001)]
        [InlineData(TwType.Int32, 0x0002)]
        [InlineData(TwType.UInt8, 0x0003)]
        [InlineData(TwType.UInt16, 0x0004)]
        [InlineData(TwType.UInt32, 0x0005)]
        [InlineData(TwType.Bool, 0x0006)]
        [InlineData(TwType.Fix32, 0x0007)]
        [InlineData(TwType.Frame, 0x0008)]
        [InlineData(TwType.Str32, 0x0009)]
        [InlineData(TwType.Str64, 0x000a)]
        [InlineData(TwType.Str128, 0x000b)]
        [InlineData(TwType.Str255, 0x000c)]
        [InlineData(TwType.Str1024, 0x000d)]
        [InlineData(TwType.Uni512, 0x000e)]
        [InlineData(TwType.Handle, 0x000f)]
        public void DataTypesMatchTwain24(TwType value, int expected) {
            Assert.Equal(expected, (int)value);
        }

        [Theory]
        [InlineData(TwQC.Get, 0x0001)]
        [InlineData(TwQC.Set, 0x0002)]
        [InlineData(TwQC.GetDefault, 0x0004)]
        [InlineData(TwQC.GetCurrent, 0x0008)]
        [InlineData(TwQC.Reset, 0x0010)]
        [InlineData(TwQC.SetConstraint, 0x0020)]
        [InlineData(TwQC.ConstrainAble, 0x0040)]
        [InlineData(TwQC.GetHelp, 0x0100)]
        [InlineData(TwQC.GetLabel, 0x0200)]
        [InlineData(TwQC.GetLabelEnum, 0x0400)]
        public void CapabilityOperationsMatchTwain24(TwQC value, int expected) {
            Assert.Equal(expected, (int)value);
        }

        [Theory]
        [InlineData(TwSX.Native, 0)]
        [InlineData(TwSX.File, 1)]
        [InlineData(TwSX.Memory, 2)]
        [InlineData(TwSX.MemFile, 4)]
        public void TransferMechanismsMatchTwain24(TwSX value, int expected) {
            Assert.Equal(expected, (int)value);
        }

        [Theory]
        [InlineData(TwCap.XferCount, 0x0001)]
        [InlineData(TwCap.ICompression, 0x0100)]
        [InlineData(TwCap.IPixelType, 0x0101)]
        [InlineData(TwCap.IUnits, 0x0102)]
        [InlineData(TwCap.IXferMech, 0x0103)]
        [InlineData(TwCap.ImageFileFormat, 0x110c)]
        [InlineData(TwCap.PhysicalWidth, 0x1111)]
        [InlineData(TwCap.PhysicalHeight, 0x1112)]
        [InlineData(TwCap.XNativeResolution, 0x1116)]
        [InlineData(TwCap.YNativeResolution, 0x1117)]
        [InlineData(TwCap.XResolution, 0x1118)]
        [InlineData(TwCap.YResolution, 0x1119)]
        [InlineData(TwCap.BitOrder, 0x111c)]
        [InlineData(TwCap.PixelFlavor, 0x111f)]
        [InlineData(TwCap.PlanarChunky, 0x1120)]
        [InlineData(TwCap.Threshold, 0x1123)]
        [InlineData(TwCap.BitDepth, 0x112b)]
        [InlineData(TwCap.BitDepthReduction, 0x112c)]
        [InlineData(TwCap.FeederEnabled, 0x1002)]
        [InlineData(TwCap.SupportedCaps, 0x1005)]
        [InlineData(TwCap.Indicators, 0x100b)]
        [InlineData(TwCap.UIControllable, 0x100e)]
        [InlineData(TwCap.DeviceOnline, 0x100f)]
        [InlineData(TwCap.SupportedDats, 0x103e)]
        [InlineData(TwCap.IndicatorsMode, 0x1044)]
        public void CapabilityConstantsMatchTwain24(TwCap value, int expected) {
            Assert.Equal(expected, (int)value);
        }

        [Theory]
        [InlineData(TwUnits.Inches, 0)]
        [InlineData(TwUnits.Centimeters, 1)]
        [InlineData(TwUnits.Picas, 2)]
        [InlineData(TwUnits.Points, 3)]
        [InlineData(TwUnits.Twips, 4)]
        [InlineData(TwUnits.Pixels, 5)]
        [InlineData(TwUnits.Millimeters, 6)]
        public void UnitConstantsMatchTwain24(TwUnits value, int expected) {
            Assert.Equal(expected, (int)value);
        }

        [Theory]
        [InlineData(TwPixelType.BW, 0)]
        [InlineData(TwPixelType.Gray, 1)]
        [InlineData(TwPixelType.RGB, 2)]
        [InlineData(TwPixelType.Palette, 3)]
        [InlineData(TwPixelType.CMY, 4)]
        [InlineData(TwPixelType.CMYK, 5)]
        [InlineData(TwPixelType.YUV, 6)]
        [InlineData(TwPixelType.YUVK, 7)]
        [InlineData(TwPixelType.CIEXYZ, 8)]
        [InlineData(TwPixelType.LAB, 9)]
        [InlineData(TwPixelType.SRGB, 10)]
        [InlineData(TwPixelType.SCRGB, 11)]
        [InlineData(TwPixelType.INFRARED, 16)]
        public void PixelTypesMatchTwain24(TwPixelType value, int expected) {
            Assert.Equal(expected, (int)value);
        }

        [Theory]
        [InlineData(TwCompression.None, 0)]
        [InlineData(TwCompression.PackBits, 1)]
        [InlineData(TwCompression.Group31D, 2)]
        [InlineData(TwCompression.Group31Deol, 3)]
        [InlineData(TwCompression.Group32D, 4)]
        [InlineData(TwCompression.Group4, 5)]
        [InlineData(TwCompression.Jpeg, 6)]
        [InlineData(TwCompression.Lzw, 7)]
        [InlineData(TwCompression.Jbig, 8)]
        [InlineData(TwCompression.Png, 9)]
        [InlineData(TwCompression.Rle4, 10)]
        [InlineData(TwCompression.Rle8, 11)]
        [InlineData(TwCompression.BitFields, 12)]
        [InlineData(TwCompression.Zip, 13)]
        [InlineData(TwCompression.Jpeg2000, 14)]
        public void CompressionConstantsMatchTwain24(TwCompression value, int expected) {
            Assert.Equal(expected, (int)value);
        }

        [Theory]
        [InlineData(TwFF.Tiff, 0)]
        [InlineData(TwFF.Pict, 1)]
        [InlineData(TwFF.Bmp, 2)]
        [InlineData(TwFF.Xbm, 3)]
        [InlineData(TwFF.Jfif, 4)]
        [InlineData(TwFF.Fpx, 5)]
        [InlineData(TwFF.TiffMulti, 6)]
        [InlineData(TwFF.Png, 7)]
        [InlineData(TwFF.Spiff, 8)]
        [InlineData(TwFF.Exif, 9)]
        [InlineData(TwFF.Pdf, 10)]
        [InlineData(TwFF.Jp2, 11)]
        [InlineData(TwFF.Jpx, 13)]
        [InlineData(TwFF.Dejavu, 14)]
        [InlineData(TwFF.PdfA, 15)]
        [InlineData(TwFF.PdfA2, 16)]
        public void FileFormatsMatchTwain24(TwFF value, int expected) {
            Assert.Equal(expected, (int)value);
        }

        [Theory]
        [InlineData(TwPC.Chunky, 0)]
        [InlineData(TwPC.Planar, 1)]
        public void PlanarChunkyConstantsMatchTwain24(TwPC value, int expected) {
            Assert.Equal(expected, (int)value);
        }

        [Theory]
        [InlineData(TwBO.LsbFirst, 0)]
        [InlineData(TwBO.MsbFirst, 1)]
        public void BitOrderConstantsMatchTwain24(TwBO value, int expected) {
            Assert.Equal(expected, (int)value);
        }

        [Theory]
        [InlineData(TwPF.Chocolate, 0)]
        [InlineData(TwPF.Vanilla, 1)]
        public void PixelFlavorConstantsMatchTwain24(TwPF value, int expected) {
            Assert.Equal(expected, (int)value);
        }

        [Theory]
        [InlineData(TwBR.Threshold, 0)]
        [InlineData(TwBR.Halftone, 1)]
        [InlineData(TwBR.CustHalftone, 2)]
        [InlineData(TwBR.Diffusion, 3)]
        [InlineData(TwBR.DynamicThreshold, 4)]
        public void BitDepthReductionConstantsMatchTwain24(TwBR value, int expected) {
            Assert.Equal(expected, (int)value);
        }

        [Theory]
        [InlineData(TwCI.Info, 0)]
        [InlineData(TwCI.Warning, 1)]
        [InlineData(TwCI.Error, 2)]
        [InlineData(TwCI.WarmUp, 3)]
        public void IndicatorModesMatchTwain24(TwCI value, int expected) {
            Assert.Equal(expected, (int)value);
        }

        [Theory]
        [InlineData(TwJC.None, 0)]
        [InlineData(TwJC.Jsic, 1)]
        [InlineData(TwJC.Jsis, 2)]
        [InlineData(TwJC.Jsxc, 3)]
        [InlineData(TwJC.Jsxs, 4)]
        public void JobControlConstantsMatchTwain24(TwJC value, int expected) {
            Assert.Equal(expected, (int)value);
        }

        [Fact]
        public void ProtocolVersionCanAdvertiseTwain24() {
            var _default=new SupportedGroupsAttribute(TwDG.Image|TwDG.DS2);
            Assert.Equal(new Version(2, 3, 0, 0), _default.ProtocolVersion);
            Assert.Equal(TwDG.Image|TwDG.DS2, _default.SupportedGroups);

            var _twain24=new SupportedGroupsAttribute(TwDG.Image|TwDG.DS2, "2.4.0.0");
            Assert.Equal(new Version(2, 4, 0, 0), _twain24.ProtocolVersion);
        }

        [Fact]
        public void ReturnCodeEnumHasNoUndefinedHolesBelowScannerLocked() {
            for(var i=0; i<=11; i++) {
                Assert.True(Enum.IsDefined(typeof(TwRC), (ushort)i));
            }
        }
    }
}
