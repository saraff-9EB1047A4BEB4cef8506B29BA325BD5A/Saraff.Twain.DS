using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Xunit;

namespace Saraff.Twain.DS.Tests {

    /// <summary>
    /// Guards the native layouts that are exchanged with the TWAIN Data Source
    /// Manager and TWAIN applications. A wrong field type or order here corrupts
    /// application memory even when the managed API behaves correctly.
    /// </summary>
    public sealed class TwainStructureLayoutTests {

        [Fact]
        public void SetupFileXferLayoutMatchesTwain24() {
            Assert.Equal(260,Marshal.SizeOf(TwainTest.TwSetupFileXferType));
            Assert.Equal(0,(int)Marshal.OffsetOf(TwainTest.TwSetupFileXferType,"FileName"));
            Assert.Equal(256,(int)Marshal.OffsetOf(TwainTest.TwSetupFileXferType,"Format"));
            Assert.Equal(258,(int)Marshal.OffsetOf(TwainTest.TwSetupFileXferType,"VrefNum"));
        }

        [Fact]
        public void SetupFileXferDoesNotWritePastTwain24Buffer() {
            var _setup=TwainTest.CreateSetupFileXfer(@"C:\temp\scan.bmp",TwFF.Bmp);
            const int _size=260;
            const int _canary=16;
            var _buffer=Marshal.AllocHGlobal(_size+_canary);
            try {
                for(var _index=0; _index<_size+_canary; _index++) {
                    Marshal.WriteByte(_buffer,_index,0xAA);
                }

                Marshal.StructureToPtr(_setup,_buffer,false);

                for(var _index=_size; _index<_size+_canary; _index++) {
                    Assert.Equal(0xAA,Marshal.ReadByte(_buffer,_index));
                }
            } finally {
                Marshal.FreeHGlobal(_buffer);
            }
        }

        [Fact]
        public void ImageInfoLayoutMatchesTwain24() {
            Assert.Equal(42,Marshal.SizeOf(TwainTest.TwImageInfoType));
            Assert.Equal(0,(int)Marshal.OffsetOf(TwainTest.TwImageInfoType,"XResolution"));
            Assert.Equal(4,(int)Marshal.OffsetOf(TwainTest.TwImageInfoType,"YResolution"));
            Assert.Equal(8,(int)Marshal.OffsetOf(TwainTest.TwImageInfoType,"ImageWidth"));
            Assert.Equal(12,(int)Marshal.OffsetOf(TwainTest.TwImageInfoType,"ImageLength"));
            Assert.Equal(16,(int)Marshal.OffsetOf(TwainTest.TwImageInfoType,"BitsPerSample"));
            Assert.Equal(32,(int)Marshal.OffsetOf(TwainTest.TwImageInfoType,"SamplesPerPixel"));
            Assert.Equal(34,(int)Marshal.OffsetOf(TwainTest.TwImageInfoType,"BitsPerPixel"));
            Assert.Equal(36,(int)Marshal.OffsetOf(TwainTest.TwImageInfoType,"Planar"));
            Assert.Equal(38,(int)Marshal.OffsetOf(TwainTest.TwImageInfoType,"PixelType"));
            Assert.Equal(40,(int)Marshal.OffsetOf(TwainTest.TwImageInfoType,"Compression"));
        }

        [Fact]
        public void ImageInfoToTwImageInfoUsesTwain24FieldOrder() {
            var _info=new ImageInfo {
                BitsPerPixel=24,
                BitsPerSample=new short[] { 8,8,8 },
                Compression=TwCompression.None,
                ImageLength=10,
                ImageWidth=20,
                PixelType=TwPixelType.RGB,
                Planar=false,
                XResolution=300f,
                YResolution=150f
            };

            var _method=typeof(ImageInfo).GetMethod(
                "ToTwImageInfo",
                BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic);
            Assert.NotNull(_method);

            var _marshaled=_method.Invoke(_info,null);
            var _buffer=Marshal.AllocHGlobal(Marshal.SizeOf(_marshaled));
            try {
                Marshal.StructureToPtr(_marshaled,_buffer,false);

                Assert.Equal(8,Marshal.ReadInt16(_buffer,16));
                Assert.Equal(8,Marshal.ReadInt16(_buffer,18));
                Assert.Equal(8,Marshal.ReadInt16(_buffer,20));
                Assert.Equal(0,Marshal.ReadInt16(_buffer,22));
                Assert.Equal(3,Marshal.ReadInt16(_buffer,32));
                Assert.Equal(24,Marshal.ReadInt16(_buffer,34));
                Assert.Equal(0,Marshal.ReadInt16(_buffer,36));
                Assert.Equal((short)TwPixelType.RGB,Marshal.ReadInt16(_buffer,38));
                Assert.Equal((ushort)TwCompression.None,(ushort)Marshal.ReadInt16(_buffer,40));
            } finally {
                Marshal.FreeHGlobal(_buffer);
            }
        }
    }
}

