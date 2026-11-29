using System;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using Xunit;

namespace Saraff.Twain.DS.Tests {

    /// <summary>
    /// Covers the TWAIN data type layer: type mapping, fixed point and frame conversion,
    /// string widths and fixed point sizes required by the TWAIN 2.4 header.
    /// </summary>
    public sealed class TwainTypeTests {

        private static object TypeOf(TwType type) {
            return TwainTest.InvokeStatic(TwainTest.TwTypeHelperType, "TypeOf", type);
        }

        private static object TypeOf(Type type) {
            return TwainTest.InvokeStatic(TwainTest.TwTypeHelperType, "TypeOf", type);
        }

        private static object TypeOf(object value) {
            return TwainTest.InvokeStatic(TwainTest.TwTypeHelperType, "TypeOf", value);
        }

        private static int SizeOf(TwType type) {
            return (int)TwainTest.InvokeStatic(TwainTest.TwTypeHelperType, "SizeOf", type);
        }

        private static object CastToTw(TwType type, object value) {
            return TwainTest.InvokeStatic(TwainTest.TwTypeHelperType, "CastToTw", type, value);
        }

        private static object CastToCommon(TwType type, object value) {
            return TwainTest.InvokeStatic(TwainTest.TwTypeHelperType, "CastToCommon", type, value);
        }

        private static object ValueToTw<T>(TwType type, T value) {
            var _method=TwainTest.TwTypeHelperType
                .GetMethods(BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic)
                .Single(m => m.Name=="ValueToTw"&&m.IsGenericMethodDefinition)
                .MakeGenericMethod(typeof(T));
            return _method.Invoke(null, new object[] { type, value });
        }

        private static T ValueFromTw<T>(object value) {
            var _method=TwainTest.TwTypeHelperType
                .GetMethods(BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic)
                .Single(m => m.Name=="ValueFromTw"&&m.IsGenericMethodDefinition)
                .MakeGenericMethod(typeof(T));
            return (T)_method.Invoke(null, new object[] { value });
        }

        [Theory]
        [InlineData(TwType.Bool, "TwBool")]
        [InlineData(TwType.Fix32, "TwFix32")]
        [InlineData(TwType.Frame, "TwFrame")]
        public void SpecializedTwTypeMapsToExpectedManagedType(TwType type, string expectedName) {
            var _actual=(Type)TwainTest.InvokeStatic(TwainTest.TwTypeHelperType, "TypeOf", type);

            Assert.Equal("Saraff.Twain.DS."+expectedName, _actual.FullName);
        }

        [Theory]
        [InlineData(TwType.Int8, typeof(sbyte))]
        [InlineData(TwType.Int16, typeof(short))]
        [InlineData(TwType.Int32, typeof(int))]
        [InlineData(TwType.UInt8, typeof(byte))]
        [InlineData(TwType.UInt16, typeof(ushort))]
        [InlineData(TwType.UInt32, typeof(uint))]
        [InlineData(TwType.Handle, typeof(IntPtr))]
        public void TwTypeMapsToExpectedManagedType(TwType type, Type expected) {
            var _actual=(Type)TwainTest.InvokeStatic(TwainTest.TwTypeHelperType, "TypeOf", type);

            Assert.Equal(expected, _actual);
        }

        [Theory]
        [InlineData(TwType.Str32, 34)]
        [InlineData(TwType.Str64, 66)]
        [InlineData(TwType.Str128, 130)]
        [InlineData(TwType.Str255, 256)]
        [InlineData(TwType.Str1024, 1026)]
        [InlineData(TwType.Uni512, 1024)]
        public void StringTypesHaveTwain24Width(TwType type, int expected) {
            Assert.Equal(expected, TwainTypeTests.SizeOf(type));
        }

        [Theory]
        [InlineData(TwType.Int8, 1)]
        [InlineData(TwType.Int16, 2)]
        [InlineData(TwType.Int32, 4)]
        [InlineData(TwType.UInt8, 1)]
        [InlineData(TwType.UInt16, 2)]
        [InlineData(TwType.UInt32, 4)]
        [InlineData(TwType.Bool, 2)]
        [InlineData(TwType.Fix32, 4)]
        [InlineData(TwType.Frame, 16)]
        public void ScalarTypesHaveTwain24Size(TwType type, int expected) {
            Assert.Equal(expected, TwainTypeTests.SizeOf(type));
        }

        [Fact]
        public void HandleTypeUsesPlatformPointerSize() {
            Assert.Equal(IntPtr.Size, TwainTypeTests.SizeOf(TwType.Handle));
        }

        [Theory]
        [InlineData(typeof(bool), TwType.Bool)]
        [InlineData(typeof(float), TwType.Fix32)]
        [InlineData(typeof(RectangleF), TwType.Frame)]
        [InlineData(typeof(byte), TwType.UInt8)]
        [InlineData(typeof(short), TwType.Int16)]
        [InlineData(typeof(int), TwType.Int32)]
        [InlineData(typeof(uint), TwType.UInt32)]
        [InlineData(typeof(ushort), TwType.UInt16)]
        [InlineData(typeof(TwUnits), TwType.UInt16)]
        [InlineData(typeof(TwCap), TwType.UInt16)]
        public void ManagedTypeMapsToExpectedTwType(Type managed, TwType expected) {
            Assert.Equal(expected, (TwType)TwainTypeTests.TypeOf(managed));
        }

        [Theory]
        [InlineData(32, TwType.Str32)]
        [InlineData(64, TwType.Str64)]
        [InlineData(128, TwType.Str128)]
        [InlineData(255, TwType.Str255)]
        [InlineData(512, TwType.Uni512)]
        [InlineData(1024, TwType.Str1024)]
        public void StringLengthSelectsMatchingStringType(int length, TwType expected) {
            Assert.Equal(expected, (TwType)TwainTypeTests.TypeOf(new string('x', length)));
        }

        [Fact]
        public void UnsupportedStringLengthIsRejected() {
            Assert.Throws<TargetInvocationException>(() => TwainTypeTests.TypeOf(new string('x', 33)));
        }

        [Theory]
        [InlineData(0.0f)]
        [InlineData(0.25f)]
        [InlineData(1.0f)]
        [InlineData(1.5f)]
        [InlineData(72.0f)]
        [InlineData(300.0f)]
        [InlineData(255.0f)]
        public void Fix32RoundTripsThroughTwainFixedPoint(float value) {
            var _twain=TwainTypeTests.CastToTw(TwType.Fix32, value);
            var _roundTrip=(float)TwainTypeTests.CastToCommon(TwType.Fix32, _twain);

            Assert.Equal(value, _roundTrip, 4);
        }

        [Fact]
        public void BoolRoundTripsThroughTwBool() {
            var _true=TwainTypeTests.CastToTw(TwType.Bool, true);
            var _false=TwainTypeTests.CastToTw(TwType.Bool, false);

            Assert.True((bool)TwainTypeTests.CastToCommon(TwType.Bool, _true));
            Assert.False((bool)TwainTypeTests.CastToCommon(TwType.Bool, _false));
            Assert.Equal(2, TwainTypeTests.SizeOf(TwType.Bool));
        }

        [Fact]
        public void FrameRoundTripsThroughTwFrame() {
            var _frame=new RectangleF(1.25f, 2.5f, 640.0f, 480.0f);
            var _twain=TwainTypeTests.CastToTw(TwType.Frame, _frame);
            var _roundTrip=(RectangleF)TwainTypeTests.CastToCommon(TwType.Frame, _twain);

            Assert.Equal(_frame.Left, _roundTrip.Left, 4);
            Assert.Equal(_frame.Top, _roundTrip.Top, 4);
            Assert.Equal(_frame.Width, _roundTrip.Width, 4);
            Assert.Equal(_frame.Height, _roundTrip.Height, 4);
            Assert.Equal(16, TwainTypeTests.SizeOf(TwType.Frame));
        }

        [Theory]
        [InlineData(TwType.Str32)]
        [InlineData(TwType.Str64)]
        [InlineData(TwType.Str128)]
        [InlineData(TwType.Str255)]
        [InlineData(TwType.Str1024)]
        [InlineData(TwType.Uni512)]
        public void StringRoundTripsThroughTwainString(TwType type) {
            var _twain=TwainTypeTests.CastToTw(type, "Saraff");
            Assert.Equal("Saraff", TwainTypeTests.CastToCommon(type, _twain));
        }

        [Fact]
        public void EnumIsConvertedToUnderlyingTwainType() {
            var _raw=TwainTypeTests.CastToTw(TwType.UInt16, TwUnits.Centimeters);

            Assert.IsType<ushort>(_raw);
            Assert.Equal((ushort)TwUnits.Centimeters, _raw);
        }

        [Fact]
        public void ValueToTwAndValueFromTwPreserveUnsignedValue() {
            var _twain=TwainTypeTests.ValueToTw<uint>(TwType.UInt16, 0xABCDu);
            var _back=TwainTypeTests.ValueFromTw<ushort>(_twain);

            Assert.Equal((ushort)0xABCD, _back);
        }

        [Fact]
        public void ValueToTwAndValueFromTwPreserveSignedValue() {
            var _twain=TwainTypeTests.ValueToTw<short>(TwType.Int16, -1234);
            var _back=TwainTypeTests.ValueFromTw<short>(_twain);

            Assert.Equal((short)-1234, _back);
        }

        [Fact]
        public void TwImageInfoLayoutIsFixedByTwain24() {
            Assert.Equal(typeof(ushort), Enum.GetUnderlyingType(typeof(TwPixelType)));
            Assert.Equal(typeof(ushort), Enum.GetUnderlyingType(typeof(TwCompression)));
            Assert.Equal(typeof(ushort), Enum.GetUnderlyingType(typeof(TwCap)));
            Assert.Equal(4, TwainTypeTests.SizeOf(TwType.Fix32));
        }
    }
}
