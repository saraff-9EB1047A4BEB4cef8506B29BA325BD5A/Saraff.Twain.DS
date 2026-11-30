using System;
using System.Collections.Generic;
using System.Linq;
using Saraff.Twain.DS.Capabilities;
using Xunit;

namespace Saraff.Twain.DS.Tests {

    [DataSourceCapability(TwCap.Brightness, TwType.Fix32, SupportedOperations=TwQC.Get|TwQC.GetCurrent|TwQC.GetDefault|TwQC.Set|TwQC.Reset, Get=TwOn.One)]
    internal sealed class TestOneCapability:OneDataSourceCapability<float> {
    }

    [DataSourceCapability(TwCap.Brightness, TwType.UInt16, SupportedOperations=TwQC.Get|TwQC.GetCurrent|TwQC.GetDefault|TwQC.Set|TwQC.Reset, Get=TwOn.Enum)]
    internal sealed class TestEnumCapability:EnumDataSourceCapability<TwUnits> {
    }

    [DataSourceCapability(TwCap.Brightness, TwType.UInt16, SupportedOperations=TwQC.Get|TwQC.GetCurrent|TwQC.GetDefault, Get=TwOn.Array, GetCurrent=TwOn.Array, GetDefault=TwOn.Array)]
    internal sealed class TestArrayCapability:ArrayDataSourceCapability<ushort> {
    }

    internal sealed class UnmarkedCapability:OneDataSourceCapability<float> {
    }

    /// <summary>
    /// Verifies the container type / data type / supported operation declaration of every
    /// capability implemented by the library against the TWAIN 2.4 capability tables.
    /// </summary>
    public sealed class CapabilityMetadataTests {

        [Theory]
        [InlineData("DeviceOnlineDataSourceCapability", TwCap.DeviceOnline, TwType.Bool, TwOn.Enum, TwOn.One, TwOn.One, TwQC.Get|TwQC.GetCurrent|TwQC.GetDefault)]
        [InlineData("SupportedCapsDataSourceCapability", TwCap.SupportedCaps, TwType.UInt16, TwOn.Array, TwOn.Array, TwOn.Array, TwQC.Get|TwQC.GetCurrent|TwQC.GetDefault)]
        [InlineData("SupportedDatsDataSourceCapability", TwCap.SupportedDats, TwType.UInt32, TwOn.Array, TwOn.Array, TwOn.Array, TwQC.Get|TwQC.GetCurrent|TwQC.GetDefault)]
        [InlineData("UIControllableDataSourceCapability", TwCap.UIControllable, TwType.Bool, TwOn.Enum, TwOn.One, TwOn.One, TwQC.Get|TwQC.GetCurrent|TwQC.GetDefault)]
        [InlineData("XferCountDataSourceCapability", TwCap.XferCount, TwType.Int16, TwOn.Range, TwOn.One, TwOn.One, TwQC.Get|TwQC.GetCurrent|TwQC.GetDefault|TwQC.Set|TwQC.Reset)]
        [InlineData("FeederEnabledDataSourceCapability", TwCap.FeederEnabled, TwType.Bool, TwOn.Enum, TwOn.One, TwOn.One, TwQC.Get|TwQC.GetCurrent|TwQC.GetDefault|TwQC.Set|TwQC.Reset)]
        [InlineData("BitDepthDataSourceCapability", TwCap.BitDepth, TwType.UInt16, TwOn.Enum, TwOn.One, TwOn.One, TwQC.Get|TwQC.GetCurrent|TwQC.GetDefault|TwQC.Set|TwQC.Reset)]
        [InlineData("BitOrderDataSourceCapability", TwCap.BitOrder, TwType.UInt16, TwOn.Enum, TwOn.One, TwOn.One, TwQC.Get|TwQC.GetCurrent|TwQC.GetDefault|TwQC.Set|TwQC.Reset)]
        [InlineData("CompressionDataSourceCapability", TwCap.ICompression, TwType.UInt16, TwOn.Enum, TwOn.One, TwOn.One, TwQC.Get|TwQC.GetCurrent|TwQC.GetDefault|TwQC.Set|TwQC.Reset)]
        [InlineData("PhysicalWidthDataSourceCapability", TwCap.PhysicalWidth, TwType.Fix32, TwOn.One, TwOn.One, TwOn.One, TwQC.Get|TwQC.GetCurrent|TwQC.GetDefault)]
        [InlineData("PhysicalHeightDataSourceCapability", TwCap.PhysicalHeight, TwType.Fix32, TwOn.One, TwOn.One, TwOn.One, TwQC.Get|TwQC.GetCurrent|TwQC.GetDefault)]
        [InlineData("PixelFlavorDataSourceCapability", TwCap.PixelFlavor, TwType.UInt16, TwOn.Enum, TwOn.One, TwOn.One, TwQC.Get|TwQC.GetCurrent|TwQC.GetDefault|TwQC.Set|TwQC.Reset)]
        [InlineData("PixelTypeDataSourceCapability", TwCap.IPixelType, TwType.UInt16, TwOn.Enum, TwOn.One, TwOn.One, TwQC.Get|TwQC.GetCurrent|TwQC.GetDefault|TwQC.Set|TwQC.Reset)]
        [InlineData("PlanarChunkyDataSourceCapability", TwCap.PlanarChunky, TwType.UInt16, TwOn.Enum, TwOn.One, TwOn.One, TwQC.Get|TwQC.GetCurrent|TwQC.GetDefault|TwQC.Set|TwQC.Reset)]
        [InlineData("UnitsDataSourceCapability", TwCap.IUnits, TwType.UInt16, TwOn.Enum, TwOn.One, TwOn.One, TwQC.Get|TwQC.GetCurrent|TwQC.GetDefault|TwQC.Set|TwQC.Reset)]
        [InlineData("XNativeResolutionDataSourceCapability", TwCap.XNativeResolution, TwType.Fix32, TwOn.One, TwOn.One, TwOn.One, TwQC.Get|TwQC.GetCurrent|TwQC.GetDefault)]
        [InlineData("YNativeResolutionDataSourceCapability", TwCap.YNativeResolution, TwType.Fix32, TwOn.One, TwOn.One, TwOn.One, TwQC.Get|TwQC.GetCurrent|TwQC.GetDefault)]
        [InlineData("XResolutionDataSourceCapability", TwCap.XResolution, TwType.Fix32, TwOn.Enum, TwOn.One, TwOn.One, TwQC.Get|TwQC.GetCurrent|TwQC.GetDefault|TwQC.Set|TwQC.Reset)]
        [InlineData("YResolutionDataSourceCapability", TwCap.YResolution, TwType.Fix32, TwOn.Enum, TwOn.One, TwOn.One, TwQC.Get|TwQC.GetCurrent|TwQC.GetDefault|TwQC.Set|TwQC.Reset)]
        [InlineData("ImageFileFormatDataSourceCapability", TwCap.ImageFileFormat, TwType.UInt16, TwOn.Enum, TwOn.One, TwOn.One, TwQC.Get|TwQC.GetCurrent|TwQC.GetDefault|TwQC.Set|TwQC.Reset)]
        [InlineData("BitDepthReductionDataSourceCapability", TwCap.BitDepthReduction, TwType.UInt16, TwOn.Enum, TwOn.One, TwOn.One, TwQC.Get|TwQC.GetCurrent|TwQC.GetDefault|TwQC.Set|TwQC.Reset)]
        [InlineData("ThresholdDataSourceCapabilitiy", TwCap.Threshold, TwType.Fix32, TwOn.One, TwOn.One, TwOn.One, TwQC.Get|TwQC.GetCurrent|TwQC.GetDefault|TwQC.Set|TwQC.Reset)]
        [InlineData("HalftonesDataSourceCapability", TwCap.HalfTones, TwType.Str32, TwOn.Enum, TwOn.One, TwOn.One, TwQC.Get|TwQC.GetCurrent|TwQC.GetDefault|TwQC.Set|TwQC.Reset)]
        [InlineData("CustHalftoneDataSourceCapability", TwCap.CustHalfTone, TwType.UInt8, TwOn.Array, TwOn.Array, TwOn.Array, TwQC.Get|TwQC.GetCurrent|TwQC.GetDefault|TwQC.Set|TwQC.Reset)]
        [InlineData("XferMechDataSourceCapability", TwCap.IXferMech, TwType.UInt16, TwOn.Enum, TwOn.One, TwOn.One, TwQC.Get|TwQC.GetCurrent|TwQC.GetDefault|TwQC.Set|TwQC.Reset)]
        [InlineData("IndicatorsDataSourceCapability", TwCap.Indicators, TwType.Bool, TwOn.Enum, TwOn.One, TwOn.One, TwQC.Get|TwQC.GetCurrent|TwQC.GetDefault|TwQC.Set|TwQC.Reset)]
        [InlineData("IndicatorsModeDataSourceCapability", TwCap.IndicatorsMode, TwType.UInt16, TwOn.Array, TwOn.Array, TwOn.Array, TwQC.Get|TwQC.GetCurrent|TwQC.GetDefault|TwQC.Set|TwQC.Reset)]
        public void CapabilityDeclarationMatchesTwain24(string typeName, TwCap cap, TwType type, TwOn get, TwOn getCurrent, TwOn getDefault, TwQC operations) {
            var _capability=(DataSourceCapability)TwainTest.New("Capabilities."+typeName);
            var _info=_capability.CapabilityInfo;

            Assert.Equal(cap, _info.Capability);
            Assert.Equal(type, _info.Type);
            Assert.Equal(get, _info.Get);
            Assert.Equal(getCurrent, _info.GetCurrent);
            Assert.Equal(getDefault, _info.GetDefault);
            Assert.Equal(operations, _info.SupportedOperations);
        }

        [Fact]
        public void DataSourceCapabilityAttributeDefaultsMatchTwain24() {
            var _attribute=new DataSourceCapabilityAttribute(TwCap.Brightness, TwType.Fix32);

            Assert.Equal(TwOn.Enum, _attribute.Get);
            Assert.Equal(TwOn.One, _attribute.GetCurrent);
            Assert.Equal(TwOn.One, _attribute.GetDefault);
            Assert.Equal(TwQC.Get|TwQC.GetCurrent|TwQC.GetDefault|TwQC.Set|TwQC.Reset, _attribute.SupportedOperations);
        }

        [Fact]
        public void CapabilityWithoutAttributeIsRejected() {
            var _capability=new UnmarkedCapability();

            Assert.Throws<InvalidOperationException>(() => _capability.CapabilityInfo);
        }

        [Fact]
        public void RequiredCapabilitiesAreRegisteredByBaseDataSource() {
            var _ds=TwainTest.CreateDataSource<TestAudioDataSource>();
            var _caps=_ds.SupportedCapabilities.ToArray();

            Assert.Contains(TwCap.DeviceOnline, _caps);
            Assert.Contains(TwCap.SupportedCaps, _caps);
            Assert.Contains(TwCap.SupportedDats, _caps);
            Assert.Contains(TwCap.UIControllable, _caps);
            Assert.Contains(TwCap.XferCount, _caps);
            Assert.Contains(TwCap.FeederEnabled, _caps);
        }

        [Fact]
        public void RequiredImageCapabilitiesAreRegisteredByImageDataSource() {
            var _ds=TwainTest.CreateDataSource<PlainImageDataSource>();
            var _caps=_ds.SupportedCapabilities.ToArray();

            Assert.Contains(TwCap.BitDepth, _caps);
            Assert.Contains(TwCap.BitOrder, _caps);
            Assert.Contains(TwCap.ICompression, _caps);
            Assert.Contains(TwCap.PhysicalWidth, _caps);
            Assert.Contains(TwCap.PhysicalHeight, _caps);
            Assert.Contains(TwCap.PixelFlavor, _caps);
            Assert.Contains(TwCap.IPixelType, _caps);
            Assert.Contains(TwCap.PlanarChunky, _caps);
            Assert.Contains(TwCap.IUnits, _caps);
            Assert.Contains(TwCap.XNativeResolution, _caps);
            Assert.Contains(TwCap.YNativeResolution, _caps);
            Assert.Contains(TwCap.XResolution, _caps);
            Assert.Contains(TwCap.YResolution, _caps);
            Assert.Contains(TwCap.ImageFileFormat, _caps);
            Assert.Contains(TwCap.BitDepthReduction, _caps);
            Assert.Contains(TwCap.Threshold, _caps);
            Assert.Contains(TwCap.HalfTones, _caps);
            Assert.Contains(TwCap.CustHalfTone, _caps);
            Assert.Contains(TwCap.IXferMech, _caps);
            Assert.Contains(TwCap.Indicators, _caps);
            Assert.Contains(TwCap.IndicatorsMode, _caps);
        }
    }

    public sealed class CapabilityValueTests {

        [Fact]
        public void DeviceOnlineListsTrueAndFalseAndDefaultsToTrue() {
            var _ds=TwainTest.CreateDataSource<TestAudioDataSource>();
            var _cap=TwainTest.CreateCapability("Capabilities.DeviceOnlineDataSourceCapability", _ds);

            Assert.Equal(true, _cap.Value);
            var _values=(object[])TwainTest.Invoke(_cap, "GetCore");
            Assert.Equal(new object[] { true, false }, _values);
        }

        [Fact]
        public void UiControllableExposesSingleTrueValue() {
            var _ds=TwainTest.CreateDataSource<TestAudioDataSource>();
            var _cap=TwainTest.CreateCapability("Capabilities.UIControllableDataSourceCapability", _ds);

            Assert.Equal(true, _cap.Value);
            Assert.Equal(new object[] { true }, (object[])TwainTest.Invoke(_cap, "GetCore"));
        }

        [Fact]
        public void UnitsAlwaysContainInchesAndDefaultToInches() {
            var _ds=TwainTest.CreateDataSource<PlainImageDataSource>();
            var _cap=TwainTest.CreateCapability("Capabilities.UnitsDataSourceCapability", _ds);

            Assert.Equal(TwUnits.Inches, _cap.Value);
            Assert.Contains(TwUnits.Inches, (object[])TwainTest.Invoke(_cap, "GetCore"));
        }

        [Fact]
        public void PlanarChunkyUsesAttributeValuesAndFirstValueAsDefault() {
            var _ds=TwainTest.CreateDataSource<TestImageDataSource>();
            var _cap=TwainTest.CreateCapability("Capabilities.PlanarChunkyDataSourceCapability", _ds);

            Assert.Equal(TwPC.Chunky, _cap.Value);
            Assert.Equal(new object[] { TwPC.Chunky, TwPC.Planar }, (object[])TwainTest.Invoke(_cap, "GetCore"));
        }

        [Fact]
        public void PixelTypeUsesAttributeValuesAndFirstValueAsDefault() {
            var _ds=TwainTest.CreateDataSource<TestImageDataSource>();
            var _cap=TwainTest.CreateCapability("Capabilities.PixelTypeDataSourceCapability", _ds);

            Assert.Equal(TwPixelType.RGB, _cap.Value);
            Assert.Equal(new object[] { TwPixelType.RGB, TwPixelType.Gray, TwPixelType.BW }, (object[])TwainTest.Invoke(_cap, "GetCore"));
        }

        [Fact]
        public void ImageFileFormatUsesAttributeValues() {
            var _ds=TwainTest.CreateDataSource<TestImageDataSource>();
            var _cap=TwainTest.CreateCapability("Capabilities.ImageFileFormatDataSourceCapability", _ds);

            Assert.Equal(TwFF.Tiff, _cap.Value);
            Assert.Equal(new object[] { TwFF.Tiff, TwFF.Bmp }, (object[])TwainTest.Invoke(_cap, "GetCore"));
        }

        [Fact]
        public void BitOrderIncludesLsbFirstOnlyWhenDeclared() {
            var _plain=TwainTest.CreateDataSource<PlainImageDataSource>();
            var _plainCap=TwainTest.CreateCapability("Capabilities.BitOrderDataSourceCapability", _plain);

            Assert.Equal(new object[] { TwBO.MsbFirst }, (object[])TwainTest.Invoke(_plainCap, "GetCore"));

            var _ds=TwainTest.CreateDataSource<TestImageDataSource>();
            var _cap=TwainTest.CreateCapability("Capabilities.BitOrderDataSourceCapability", _ds);

            Assert.Equal(new object[] { TwBO.MsbFirst, TwBO.LsbFirst }, (object[])TwainTest.Invoke(_cap, "GetCore"));
        }

        [Fact]
        public void ThresholdDefaultsTo128AndAcceptsRangeZeroTo255() {
            var _ds=TwainTest.CreateDataSource<PlainImageDataSource>();
            var _cap=TwainTest.CreateCapability("Capabilities.ThresholdDataSourceCapabilitiy", _ds);

            Assert.Equal(128.0f, _cap.Value);

            _cap.Value=17.0f;
            Assert.Equal(17.0f, _cap.Value);

            Assert.Throws<ArgumentException>(() => _cap.Value=256.0f);
            Assert.Equal(17.0f, _cap.Value);
        }

        [Fact]
        public void ThresholdUsesAttributeAsDefault() {
            var _ds=TwainTest.CreateDataSource<TestImageDataSource>();
            var _cap=TwainTest.CreateCapability("Capabilities.ThresholdDataSourceCapabilitiy", _ds);

            Assert.Equal(200.0f, _cap.Value);
        }

        [Fact]
        public void PhysicalDimensionsComeFromDevicePropertiesAttribute() {
            var _ds=TwainTest.CreateDataSource<TestImageDataSource>();
            var _width=TwainTest.CreateCapability("Capabilities.PhysicalWidthDataSourceCapability", _ds);
            var _height=TwainTest.CreateCapability("Capabilities.PhysicalHeightDataSourceCapability", _ds);

            Assert.Equal(8.5f, _width.Value);
            Assert.Equal(11.0f, _height.Value);
        }

        [Fact]
        public void NativeResolutionComesFromDevicePropertiesAttribute() {
            var _ds=TwainTest.CreateDataSource<TestImageDataSource>();
            var _x=TwainTest.CreateCapability("Capabilities.XNativeResolutionDataSourceCapability", _ds);
            var _y=TwainTest.CreateCapability("Capabilities.YNativeResolutionDataSourceCapability", _ds);

            Assert.Equal(300.0f, _x.Value);
            Assert.Equal(300.0f, _y.Value);
        }

        [Fact]
        public void XferMechAlwaysContainsNativeAndMemoryPlusDeclaredMechanisms() {
            var _plain=TwainTest.CreateDataSource<PlainImageDataSource>();
            var _plainCap=TwainTest.CreateCapability("Capabilities.XferMechDataSourceCapability", _plain);
            Assert.Equal(new object[] { TwSX.Native, TwSX.Memory }, (object[])TwainTest.Invoke(_plainCap, "GetCore"));

            var _ds=TwainTest.CreateDataSource<TestImageDataSource>();
            var _cap=TwainTest.CreateCapability("Capabilities.XferMechDataSourceCapability", _ds);
            var _values=((object[])TwainTest.Invoke(_cap, "GetCore")).Cast<TwSX>().ToArray();

            Assert.Contains(TwSX.Native, _values);
            Assert.Contains(TwSX.Memory, _values);
            Assert.Contains(TwSX.MemFile, _values);
            Assert.Contains(TwSX.File, _values);
            Assert.Equal(TwSX.Native, _cap.Value);
        }

        [Fact]
        public void CompressionIsRestrictedToNoneForNativeTransfer() {
            var _ds=TwainTest.CreateDataSource<TestImageDataSource>();
            var _cap=TwainTest.CreateCapability("Capabilities.CompressionDataSourceCapability", _ds);

            Assert.Equal(TwCompression.None, _cap.Value);
            Assert.Equal(new object[] { TwCompression.None }, (object[])TwainTest.Invoke(_cap, "GetCore"));
        }

        [Fact]
        public void IndicatorsModeExposesAllFourIndicatorKinds() {
            var _ds=TwainTest.CreateDataSource<PlainImageDataSource>();
            var _cap=TwainTest.CreateCapability("Capabilities.IndicatorsModeDataSourceCapability", _ds);

            Assert.Equal(
                new object[] { TwCI.Info, TwCI.Warning, TwCI.Error, TwCI.WarmUp },
                (object[])TwainTest.Invoke(_cap, "GetCore"));
        }

        [Fact]
        public void XferCountIsIndeterminateRangeUpToShortMax() {
            var _ds=TwainTest.CreateDataSource<TestAudioDataSource>();
            var _cap=TwainTest.CreateCapability("Capabilities.XferCountDataSourceCapability", _ds);
            var _range=(object[])TwainTest.Invoke(_cap, "GetCore");

            Assert.Equal((short)-1, _range[0]);
            Assert.Equal((short)short.MaxValue, _range[4]);
        }
    }

    public sealed class CapabilityBaseClassTests {

        [Fact]
        public void EnumCapabilityReportsCurrentAndDefaultIndexes() {
            var _cap=new TestEnumCapability();
            _cap.Value=new[] { TwUnits.Inches, TwUnits.Pixels, TwUnits.Millimeters };

            _cap.Value=TwUnits.Pixels;

            Assert.Equal(TwUnits.Pixels, _cap.Value);
            Assert.Equal(1, (int)TwainTest.GetProperty(_cap, "CurrentIndex"));
            Assert.Equal(0, (int)TwainTest.GetProperty(_cap, "DefaultIndex"));
        }

        [Fact]
        public void EnumCapabilityRejectsValueNotInTheList() {
            var _cap=new TestEnumCapability();
            _cap.Value=new[] { TwUnits.Inches };

            Assert.Throws<InvalidOperationException>(() => _cap.Value=TwUnits.Pixels);
        }

        [Fact]
        public void EnumCapabilityDefaultValueAndReset() {
            var _cap=new TestEnumCapability();
            _cap.Value=new[] { TwUnits.Inches, TwUnits.Pixels };
            _cap.Value=(DefaultValue<TwUnits>)TwUnits.Pixels;
            _cap.Value=TwUnits.Inches;

            Assert.Equal(TwUnits.Inches, _cap.Value);
            Assert.Equal(1, (int)TwainTest.GetProperty(_cap, "DefaultIndex"));

            TwainTest.Invoke(_cap, "Reset");

            Assert.Equal(TwUnits.Pixels, _cap.Value);
        }

        [Fact]
        public void EnumCapabilityRaisesChangedEventWhenCurrentValueChanges() {
            var _cap=new TestEnumCapability();
            _cap.Value=new[] { TwUnits.Inches, TwUnits.Pixels };
            var _changes=0;
            _cap.CapabilityChanged+=(sender, e) => _changes++;

            _cap.Value=TwUnits.Pixels;

            Assert.Equal(1, _changes);
        }

        [Fact]
        public void ArrayCapabilityRemovesDuplicatesAndUsesDefaultValues() {
            var _cap=new TestArrayCapability();
            _cap.Value=new ushort[] { 1, 1, 2, 3 };
            _cap.Value=(DefaultValue<IEnumerable<ushort>>)new ushort[] { 9, 10 };

            var _available=((IEnumerable<ushort>)_cap.Value).ToArray();
            Assert.Equal(new ushort[] { 1, 2, 3 }, _available);

            TwainTest.Invoke(_cap, "Reset");
            Assert.Equal(new ushort[] { 9, 10 }, ((IEnumerable<ushort>)_cap.Value).ToArray());
        }

        [Fact]
        public void OneCapabilityStoresDefaultAndResets() {
            var _cap=new TestOneCapability();
            _cap.Value=(DefaultValue<float>)1.25f;
            _cap.Value=4.5f;

            Assert.Equal(4.5f, _cap.Value);

            TwainTest.Invoke(_cap, "Reset");

            Assert.Equal(1.25f, _cap.Value);
        }

        [Fact]
        public void DefaultValueSupportsImplicitConversions() {
            DefaultValue<int> _default=42;

            Assert.Equal(42, _default.Value);
            int _value=_default;
            Assert.Equal(42, _value);
        }
    }
}
