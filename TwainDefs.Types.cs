/* Этот файл является частью библиотеки Saraff.Twain.DS
 * © SARAFF SOFTWARE (Кирножицкий Андрей), 2015.
 * Saraff.Twain.DS - свободная программа: вы можете перераспространять ее и/или
 * изменять ее на условиях Меньшей Стандартной общественной лицензии GNU в том виде,
 * в каком она была опубликована Фондом свободного программного обеспечения;
 * либо версии 3 лицензии, либо (по вашему выбору) любой более поздней
 * версии.
 * Saraff.Twain.DS распространяется в надежде, что она будет полезной,
 * но БЕЗО ВСЯКИХ ГАРАНТИЙ; даже без неявной гарантии ТОВАРНОГО ВИДА
 * или ПРИГОДНОСТИ ДЛЯ ОПРЕДЕЛЕННЫХ ЦЕЛЕЙ. Подробнее см. в Меньшей Стандартной
 * общественной лицензии GNU.
 * Вы должны были получить копию Меньшей Стандартной общественной лицензии GNU
 * вместе с этой программой. Если это не так, см.
 * <http://www.gnu.org/licenses/>.)
 * 
 * This file is part of Saraff.Twain.DS.
 * © SARAFF SOFTWARE (Kirnazhytski Andrei), 2015.
 * Saraff.Twain.DS is free software: you can redistribute it and/or modify
 * it under the terms of the GNU Lesser General Public License as published by
 * the Free Software Foundation, either version 3 of the License, or
 * (at your option) any later version.
 * Saraff.Twain.DS is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
 * GNU Lesser General Public License for more details.
 * You should have received a copy of the GNU Lesser General Public License
 * along with Saraff.Twain.DS. If not, see <http://www.gnu.org/licenses/>.
 * 
 * PLEASE SEND EMAIL TO:  twain@saraff.ru.
 */
/* Этот файл является частью библиотеки Saraff.Twain.NET
 * © SARAFF SOFTWARE (Кирножицкий Андрей), 2011.
 * Saraff.Twain.NET - свободная программа: вы можете перераспространять ее и/или
 * изменять ее на условиях Меньшей Стандартной общественной лицензии GNU в том виде,
 * в каком она была опубликована Фондом свободного программного обеспечения;
 * либо версии 3 лицензии, либо (по вашему выбору) любой более поздней
 * версии.
 * Saraff.Twain.NET распространяется в надежде, что она будет полезной,
 * но БЕЗО ВСЯКИХ ГАРАНТИЙ; даже без неявной гарантии ТОВАРНОГО ВИДА
 * или ПРИГОДНОСТИ ДЛЯ ОПРЕДЕЛЕННЫХ ЦЕЛЕЙ. Подробнее см. в Меньшей Стандартной
 * общественной лицензии GNU.
 * Вы должны были получить копию Меньшей Стандартной общественной лицензии GNU
 * вместе с этой программой. Если это не так, см.
 * <http://www.gnu.org/licenses/>.)
 * 
 * This file is part of Saraff.Twain.NET.
 * © SARAFF SOFTWARE (Kirnazhytski Andrei), 2011.
 * Saraff.Twain.NET is free software: you can redistribute it and/or modify
 * it under the terms of the GNU Lesser General Public License as published by
 * the Free Software Foundation, either version 3 of the License, or
 * (at your option) any later version.
 * Saraff.Twain.NET is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
 * GNU Lesser General Public License for more details.
 * You should have received a copy of the GNU Lesser General Public License
 * along with Saraff.Twain.NET. If not, see <http://www.gnu.org/licenses/>.
 * 
 * PLEASE SEND EMAIL TO:  twain@saraff.ru.
 */
using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.InteropServices;
using System.Diagnostics;
using System.Drawing;

namespace Saraff.Twain.DS {

    #region Type Definitions

    /// <summary>
    /// Строка фиксированной длинны 32 символа.
    /// </summary>
    [DebuggerDisplay("{Value}")]
    [StructLayout(LayoutKind.Sequential, Pack=2, CharSet=CharSet.Ansi)]
    internal sealed class TwStr32 {

        [MarshalAs(UnmanagedType.ByValTStr, SizeConst=34)]
        public string Value;

        public override string ToString() {
            return this.Value;
        }

        public static implicit operator string(TwStr32 value) {
            return value!=null?value.Value:null;
        }

        public static implicit operator TwStr32(string value) {
            return new TwStr32 {
                Value=value
            };
        }
    }

    /// <summary>
    /// Строка фиксированной длинны 64 символа.
    /// </summary>
    [DebuggerDisplay("{Value}")]
    [StructLayout(LayoutKind.Sequential, Pack=2, CharSet=CharSet.Ansi)]
    internal sealed class TwStr64 {

        [MarshalAs(UnmanagedType.ByValTStr, SizeConst=66)]
        public string Value;

        public override string ToString() {
            return this.Value;
        }

        public static implicit operator string(TwStr64 value) {
            return value!=null?value.Value:null;
        }

        public static implicit operator TwStr64(string value) {
            return new TwStr64 {
                Value=value
            };
        }
    }

    /// <summary>
    /// Строка фиксированной длинны 128 символов.
    /// </summary>
    [DebuggerDisplay("{Value}")]
    [StructLayout(LayoutKind.Sequential, Pack=2, CharSet=CharSet.Ansi)]
    internal sealed class TwStr128 {

        [MarshalAs(UnmanagedType.ByValTStr, SizeConst=130)]
        public string Value;

        public override string ToString() {
            return this.Value;
        }

        public static implicit operator string(TwStr128 value) {
            return value!=null?value.Value:null;
        }

        public static implicit operator TwStr128(string value) {
            return new TwStr128 {
                Value=value
            };
        }
    }

    /// <summary>
    /// Строка фиксированной длинны 255 символов.
    /// </summary>
    [DebuggerDisplay("{Value}")]
    [StructLayout(LayoutKind.Sequential, Pack=2, CharSet=CharSet.Ansi)]
    internal sealed class TwStr255 {

        [MarshalAs(UnmanagedType.ByValTStr, SizeConst=256)]
        public string Value;

        public override string ToString() {
            return this.Value;
        }

        public static implicit operator string(TwStr255 value) {
            return value!=null?value.Value:null;
        }

        public static implicit operator TwStr255(string value) {
            return new TwStr255 {
                Value=value
            };
        }
    }

    /// <summary>
    /// Строка юникода фиксированной длинны 512 символов.
    /// </summary>
    [DebuggerDisplay("{Value}")]
    [StructLayout(LayoutKind.Sequential, Pack=2, CharSet=CharSet.Unicode)]
    internal sealed class TwUni512 {

        [MarshalAs(UnmanagedType.ByValTStr, SizeConst=512)]
        public string Value;

        public override string ToString() {
            return this.Value;
        }

        public static implicit operator string(TwUni512 value) {
            return value!=null?value.Value:null;
        }

        public static implicit operator TwUni512(string value) {
            return new TwUni512 {
                Value=value
            };
        }
    }

    /// <summary>
    /// Строка фиксированной длинны 1024 символов.
    /// </summary>
    [DebuggerDisplay("{Value}")]
    [StructLayout(LayoutKind.Sequential, Pack=2, CharSet=CharSet.Ansi)]
    internal sealed class TwStr1024 {

        [MarshalAs(UnmanagedType.ByValTStr, SizeConst=1026)]
        public string Value;

        public override string ToString() {
            return this.Value;
        }

        public static implicit operator string(TwStr1024 value) {
            return value!=null?value.Value:null;
        }

        public static implicit operator TwStr1024(string value) {
            return new TwStr1024 {
                Value=value
            };
        }
    }

    /// <summary>
    /// Boolean value.
    /// </summary>
    [DebuggerDisplay("{ToBool()}")]
    [StructLayout(LayoutKind.Sequential, Pack=2)]
    internal struct TwBool {

        public ushort Value;

        private bool ToBool() {
            return this.Value!=0;
        }

        public static implicit operator bool(TwBool value) {
            return value.ToBool();
        }

        public static implicit operator TwBool(bool value) {
            return new TwBool {
                Value=(ushort)(value?1:0)
            };
        }
    }

    /// <summary>
    /// Fixed point structure type.
    /// </summary>
    [DebuggerDisplay("{ToFloat()}")]
    [StructLayout(LayoutKind.Sequential, Pack=2)]
    internal struct TwFix32 {									// TW_FIX32

        /// <summary>
        /// Целая часть.
        /// </summary>
        public short Whole;

        /// <summary>
        /// Дробная часть.
        /// </summary>
        public ushort Frac;

        /// <summary>
        /// Приводит тип к числу с плавающей запятой.
        /// </summary>
        /// <returns>Число с плавающей точкой.</returns>
        private float ToFloat() {
            return (float)this.Whole+((float)this.Frac/65536.0f);
        }

        /// <summary>
        /// Создает экземпляр TwFix32 из числа с плавающей точкой.
        /// </summary>
        /// <param name="f">Число с плавающей точкой.</param>
        /// <returns>Экземпляр TwFix32.</returns>
        public static implicit operator TwFix32(float f) {
            int i=(int)((f*65536.0f)+0.5f);
            return new TwFix32() {
                Whole=(short)(i>>16),
                Frac=(ushort)(i&0x0000ffff)
            };
        }

        /// <summary>
        /// Создает экземпляр TwFix32 из целого числа.
        /// </summary>
        /// <param name="f">Целое число.</param>
        /// <returns>Экземпляр TwFix32.</returns>
        public static explicit operator TwFix32(uint value) {
            return new TwFix32() {
                Whole=(short)(value&0x0000ffff),
                Frac=(ushort)(value>>16)
            };
        }

        /// <summary>
        /// Приводит тип к числу с плавающей запятой.
        /// </summary>
        /// <param name="value">Экземпляр TwFix32.</param>
        /// <returns>Число с плавающей точкой.</returns>
        public static implicit operator float(TwFix32 value) {
            return value.ToFloat();
        }

        /// <summary>
        /// Приводит тип к целому числу.
        /// </summary>
        /// <param name="value">Экземпляр TwFix32.</param>
        /// <returns>Целое число.</returns>
        public static explicit operator uint(TwFix32 value) {
            return (uint)(ushort)value.Whole+((uint)value.Frac<<16);
        }
    }

    /// <summary>
    /// Defines a frame rectangle in ICAP_UNITS coordinates.
    /// </summary>
    [DebuggerDisplay("{ToRectangle()}")]
    [StructLayout(LayoutKind.Sequential, Pack=2)]
    internal struct TwFrame {

        /// <summary>
        /// Gets or sets the x-coordinate of the left edge.
        /// </summary>
        public TwFix32 Left;

        /// <summary>
        /// Gets or sets the y-coordinate of the top edge.
        /// </summary>
        public TwFix32 Top;

        /// <summary>
        /// Gets or sets the x-coordinate that is the sum of TwFrame.Left and width of image.
        /// </summary>
        public TwFix32 Right;

        /// <summary>
        /// Gets or sets the y-coordinate that is the sum of TwFrame.Top and length of image.
        /// </summary>
        public TwFix32 Bottom;

        private RectangleF ToRectangle() {
            return new RectangleF(
                this.Left,
                this.Top,
                this.Right-this.Left,
                this.Bottom-this.Top);
        }

        public static implicit operator RectangleF(TwFrame value) {
            return value.ToRectangle();
        }

        public static implicit operator TwFrame(RectangleF value) {
            return new TwFrame() {
                Left=value.Left,
                Top=value.Top,
                Right=value.Right,
                Bottom=value.Bottom
            };
        }
    }

    #endregion

    #region Structure Definitions

    /// <summary>
    /// Identifies the program/library/code resource.
    /// </summary>
    [DebuggerDisplay("{ProductName}, Version = {Version.Info}")]
    [StructLayout(LayoutKind.Sequential, Pack=2, CharSet=CharSet.Ansi)]
    public sealed class TwIdentity {									// TW_IDENTITY
        private uint _id;
        private TwVersion _version;
        private ushort _protocolMajor;
        private ushort _protocolMinor;

        [MarshalAs(UnmanagedType.U4)]
        private TwDG _supportedGroups;
        private TwStr32 _manufacturer;
        private TwStr32 _productFamily;
        private TwStr32 _productName;

        private TwIdentity() {
        }

        internal TwIdentity(uint id, TwVersion version, ushort protocolMajor, ushort protocolMinor, TwDG supportedGroups, TwStr32 manufacturer, TwStr32 productFamily, TwStr32 productName) {
            this._id=id;
            this._version=version;
            this._protocolMajor=protocolMajor;
            this._protocolMinor=protocolMinor;
            this._supportedGroups=supportedGroups;
            this._manufacturer=manufacturer;
            this._productFamily=productFamily;
            this._productName=productName;
        }

        /// <summary>
        /// Unique number.  In Windows, appId hWnd.
        /// </summary>
        internal uint Id {
            get {
                return this._id;
            }
        }

        /// <summary>
        /// Identifies the piece of code
        /// </summary>
        internal TwVersion Version {
            get {
                return this._version;
            }
        }

        /// <summary>
        /// Application and DS must set to TWON_PROTOCOLMAJOR
        /// </summary>
        internal ushort ProtocolMajor {
            get {
                return this._protocolMajor;
            }
        }

        /// <summary>
        /// Application and DS must set to TWON_PROTOCOLMINOR
        /// </summary>
        internal ushort ProtocolMinor {
            get {
                return this._protocolMinor;
            }
        }

        /// <summary>
        /// Bit field OR combination of DG_ constants
        /// </summary>
        internal TwDG SupportedGroups {
            get {
                return this._supportedGroups;
            }
        }

        /// <summary>
        /// Manufacturer name, e.g. "Hewlett-Packard"
        /// </summary>
        internal TwStr32 Manufacturer {
            get {
                return this._manufacturer;
            }
        }

        /// <summary>
        /// Product family name, e.g. "ScanJet"
        /// </summary>
        internal TwStr32 ProductFamily {
            get {
                return this._productFamily;
            }
        }

        /// <summary>
        /// Product name, e.g. "ScanJet Plus"
        /// </summary>
        internal TwStr32 ProductName {
            get {
                return this._productName;
            }
        }

        public override bool Equals(object obj) {
            if(obj!=null&&obj is TwIdentity) {
                return ((TwIdentity)obj).Id==this.Id;
            }
            return false;
        }

        public override int GetHashCode() {
            return this.Id.GetHashCode();
        }
    }

    /// <summary>
    /// Describes version of software currently running.
    /// </summary>
    [DebuggerDisplay("{Info}")]
    [StructLayout(LayoutKind.Sequential, Pack=2, CharSet=CharSet.Ansi)]
    internal struct TwVersion {									// TW_VERSION
        private ushort _majorNum;
        private ushort _minorNum;

        [MarshalAs(UnmanagedType.U2)]
        private TwLanguage _language;

        [MarshalAs(UnmanagedType.U2)]
        private TwCountry _country;
        private TwStr32 _info;

        internal TwVersion(ushort majorNum, ushort minorNum, TwLanguage language, TwCountry country, TwStr32 info) {
            this._majorNum=majorNum;
            this._minorNum=minorNum;
            this._language=language;
            this._country=country;
            this._info=info;
        }

        /// <summary>
        /// Major revision number of the software.
        /// </summary>
        public ushort MajorNum {
            get {
                return this._majorNum;
            }
        }

        /// <summary>
        /// Incremental revision number of the software.
        /// </summary>
        public ushort MinorNum {
            get {
                return this._minorNum;
            }
        }

        /// <summary>
        /// e.g. TWLG_SWISSFRENCH
        /// </summary>
        public TwLanguage Language {
            get {
                return this._language;
            }
        }

        /// <summary>
        /// e.g. TWCY_SWITZERLAND
        /// </summary>
        public TwCountry Country {
            get {
                return this._country;
            }
        }

        /// <summary>
        /// e.g. "1.0b3 Beta release"
        /// </summary>
        public TwStr32 Info {
            get {
                return this._info;
            }
        }
    }

    /// <summary>
    /// Coordinates UI between appId and entry source.
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack=2)]
    internal class TwUserInterface {						    // TW_USERINTERFACE

        /// <summary>
        /// TRUE if DS should bring up its UI
        /// </summary>
        public TwBool ShowUI;				// bool is strictly 32 bit, so use short

        /// <summary>
        /// For Mac only - true if the DS's UI is modal
        /// </summary>
        public TwBool ModalUI;

        /// <summary>
        /// For windows only - Application window handle
        /// </summary>
        public IntPtr ParentHand;
    }

    /// <summary>
    /// Application gets detailed status info from a entry source with this.
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack=2)]
    internal class TwStatus {									// TW_STATUS

        /// <summary>
        /// Any TwCC constant
        /// </summary>
        [MarshalAs(UnmanagedType.U2)]
        public TwCC ConditionCode;		// TwCC

        /// <summary>
        /// Future expansion space
        /// </summary>
        public ushort Reserved;
    }

    /// <summary>
    /// For passing events down from the appId to the DS.
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack=2)]
    internal class TwEvent {									// TW_EVENT

        /// <summary>
        /// Windows pMSG or Mac pEvent.
        /// </summary>
        public IntPtr EventPtr;

        /// <summary>
        /// TwMSG from entry source, e.g. TwMSG.XFerReady
        /// </summary>
        [MarshalAs(UnmanagedType.U2)]
        public TwMSG Message;
    }

    /// <summary>
    /// Application gets detailed image info from DS with this.
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack=2)]
    internal class TwImageInfo {								// TW_IMAGEINFO

        /// <summary>
        /// Resolution in the horizontal
        /// </summary>
        public TwFix32 XResolution;

        /// <summary>
        /// Resolution in the vertical
        /// </summary>
        public TwFix32 YResolution;

        /// <summary>
        /// Columns in the image, -1 if unknown by DS
        /// </summary>
        public int ImageWidth;

        /// <summary>
        /// Rows in the image, -1 if unknown by DS
        /// </summary>
        public int ImageLength;

        /// <summary>
        /// Number of samples per pixel, 3 for RGB
        /// </summary>
        public short SamplesPerPixel;

        /// <summary>
        /// Number of bits for each sample
        /// </summary>
        [MarshalAs(UnmanagedType.ByValArray, SizeConst=8)]
        public short[] BitsPerSample;

        /// <summary>
        /// Number of bits for each padded pixel
        /// </summary>
        public short BitsPerPixel;

        /// <summary>
        /// True if Planar, False if chunky
        /// </summary>
        public TwBool Planar;

        /// <summary>
        /// How to interp entry; photo interp
        /// </summary>
        [MarshalAs(UnmanagedType.U2)]
        public TwPixelType PixelType;

        /// <summary>
        /// How the entry is compressed
        /// </summary>
        [MarshalAs(UnmanagedType.U2)]
        public TwCompression Compression;
    }

    /// <summary>
    /// This structure is used to pass specific information between the entry source and the appId.
    /// </summary>
    //[DebuggerDisplay("InfoId = {InfoId}, ItemType = {ItemType}, ReturnCode = {ReturnCode}")]
    //[StructLayout(LayoutKind.Sequential, Pack=2)]
    //internal class TwInfo:IDisposable {

    //    /// <summary>
    //    /// Tag identifying an information.
    //    /// </summary>
    //    [MarshalAs(UnmanagedType.U2)]
    //    public TwEI InfoId;

    //    /// <summary>
    //    /// Item entry type.
    //    /// </summary>
    //    [MarshalAs(UnmanagedType.U2)]
    //    public TwType ItemType;

    //    /// <summary>
    //    /// Number of items for this field.
    //    /// </summary>
    //    public ushort NumItems;

    //    /// <summary>
    //    /// This is the return code of availability of entry for extended image attribute requested.
    //    /// </summary>
    //    [MarshalAs(UnmanagedType.U2)]
    //    public TwRC ReturnCode;

    //    /// <summary>
    //    /// Contains either entry or a handle to entry.
    //    /// </summary>
    //    public IntPtr Item;

    //    /// <summary>
    //    /// Возвращает true, если значение элемента является дескриптором неуправляемой памяти; иначе, false.
    //    /// </summary>
    //    private bool _IsValue {
    //        get {
    //            return this.ItemType!=TwType.Handle&&TwTypeHelper.SizeOf(this.ItemType)*this.NumItems<=TwTypeHelper.SizeOf(TwType.Handle);
    //        }
    //    }

    //    /// <summary>
    //    /// Возвращает значение элемента.
    //    /// </summary>
    //    /// <returns>Значение элемента.</returns>
    //    public object Value() {
    //        var _result=new object[this.NumItems];
    //        if(this._IsValue) {
    //            for(long i=0, _data=this.Item.ToInt64(), _mask=((1L<<TwTypeHelper.SizeOf(this.ItemType)*7)<<TwTypeHelper.SizeOf(this.ItemType))-1; i<this.NumItems; i++, _data>>=TwTypeHelper.SizeOf(this.ItemType)*8) {
    //                _result[i]=TwTypeHelper.CastToCommon(this.ItemType, TwTypeHelper.ValueToTw<long>(this.ItemType, _data&_mask));
    //            }
    //        } else {
    //            IntPtr _data=Twain32._Memory.Lock(this.Item);
    //            try {
    //                for(int i=0; i<this.NumItems; i++) {
    //                    if(this.ItemType!=TwType.Handle) {
    //                        _result[i]=TwTypeHelper.CastToCommon(this.ItemType, Marshal.PtrToStructure((IntPtr)((long)_data+(TwTypeHelper.SizeOf(this.ItemType)*i)), TwTypeHelper.TypeOf(this.ItemType)));
    //                    } else {
    //                        _result[i]=Marshal.PtrToStringAnsi(_data);
    //                        _data=(IntPtr)((long)_data+_result[i].ToString().Length+1);
    //                    }
    //                }
    //            } finally {
    //                Twain32._Memory.Unlock(this.Item);
    //            }
    //        }
    //        return _result.Length==1?_result[0]:_result;
    //    }

    //    #region IDisposable

    //    public void Dispose() {
    //        if(this.Item!=IntPtr.Zero&&!this._IsValue) {
    //            Twain32._Memory.Free(this.Item);
    //            this.Item=IntPtr.Zero;
    //        }
    //    }

    //    #endregion
    //}

    /// <summary>
    /// This structure is used to pass extended image information from the Data Source to the Application at the end of State 7.
    /// </summary>
    //[StructLayout(LayoutKind.Sequential, Pack=2)]
    //internal class TwExtImageInfo {

    //    /// <summary>
    //    /// Количество элементов расширенного описания изображения.
    //    /// </summary>
    //    public uint NumInfos;

    //    //[MarshalAs(UnmanagedType.ByValArray,SizeConst=1)]
    //    //public TwInfo[] Info;

    //    /// <summary>
    //    /// Выполняет преображование в неуправляемый блок памяти.
    //    /// </summary>
    //    /// <param name="info">Набор элементов расширенного описания изображения.</param>
    //    /// <returns>Указатель на блок неуправляемой памяти.</returns>
    //    public static IntPtr ToPtr(TwInfo[] info) {
    //        var _twExtImageInfoSize=Marshal.SizeOf(typeof(TwExtImageInfo));
    //        var _twInfoSize=Marshal.SizeOf(typeof(TwInfo));
    //        var _data=Marshal.AllocHGlobal(_twExtImageInfoSize+(_twInfoSize*info.Length));
    //        Marshal.StructureToPtr(new TwExtImageInfo {
    //            NumInfos=(uint)info.Length
    //        }, _data, true);
    //        for(int i=0; i<info.Length; i++) {
    //            Marshal.StructureToPtr(info[i], (IntPtr)(_data.ToInt64()+_twExtImageInfoSize+(_twInfoSize*i)), true);
    //        }
    //        return _data;
    //    }
    //}

    /// <summary>
    /// Provides image layout information in current units.
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack=2)]
    internal class TwImageLayout {

        /// <summary>
        /// Frame coords within larger document.
        /// </summary>
        public TwFrame Frame;

        /// <summary>
        /// Номер документа.
        /// </summary>
        public uint DocumentNumber;

        /// <summary>
        /// Номер страницы.
        /// </summary>
        public uint PageNumber; //Reset when you go to next document

        /// <summary>
        /// Номер кадра.
        /// </summary>
        public uint FrameNumber; //Reset when you go to next page
    }

    /// <summary>
    /// Used with TwMSG.EndXfer to indicate additional entry.
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack=2)]
    internal class TwPendingXfers {								// TW_PENDINGXFERS
        public ushort Count;
        public uint EOJ;
    }

    /// <summary>
    /// Used by appId to get/set capability from/in a entry source.
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack=2)]
    internal class TwCapability:IDisposable {					// TW_CAPABILITY

        /// <summary>
        /// Id of capability to set or get, e.g. TwCap.Brightness
        /// </summary>
        [MarshalAs(UnmanagedType.U2)]
        public TwCap Cap;

        /// <summary>
        /// TwOn.One, TwOn.Range, TwOn.Array or TwOn.Enum
        /// </summary>
        [MarshalAs(UnmanagedType.U2)]
        public TwOn ConType;

        /// <summary>
        /// Handle to container of type Dat
        /// </summary>
        public IntPtr Handle;

        private TwCapability() {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TwCapability"/> class.
        /// </summary>
        /// <param name="cap">The cap.</param>
        public TwCapability(TwCap cap) {
            this.Cap=cap;
            this.ConType=TwOn.DontCare;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TwCapability"/> class.
        /// </summary>
        /// <param name="cap">The cap.</param>
        /// <param name="value">The value.</param>
        /// <param name="type">The type.</param>
        public TwCapability(TwCap cap, uint value, TwType type) {
            this.Cap=cap;
            this.ConType=TwOn.One;
            this._SetValue(new TwOneValue() {
                ItemType=type,
                Item=value
            });
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TwCapability"/> class.
        /// </summary>
        /// <param name="cap">The cap.</param>
        /// <param name="value">The value.</param>
        /// <param name="type">The type.</param>
        public TwCapability(TwCap cap, string value, TwType type) {
            this.Cap=cap;
            this.ConType=TwOn.One;
            int _twOneCustumValueSize=Marshal.SizeOf(typeof(TwOneCustumValue));
            this.Handle=DataSourceServices.Memory.Alloc(_twOneCustumValueSize+Marshal.SizeOf(TwTypeHelper.TypeOf(type)));
            IntPtr _ptr=DataSourceServices.Memory.Lock(this.Handle);
            try {
                Marshal.StructureToPtr(new TwOneCustumValue {
                    ItemType=type
                }, _ptr, true);
                Marshal.StructureToPtr(TwTypeHelper.CastToTw(type, value), (IntPtr)(_ptr.ToInt64()+_twOneCustumValueSize), true);
            } finally {
                DataSourceServices.Memory.Unlock(this.Handle);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TwCapability"/> class.
        /// </summary>
        /// <param name="cap">The cap.</param>
        /// <param name="range">The range.</param>
        public TwCapability(TwCap cap, TwRange range) {
            this.Cap=cap;
            this.ConType=TwOn.Range;
            this._SetValue(range);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TwCapability"/> class.
        /// </summary>
        /// <param name="cap">The cap.</param>
        /// <param name="array">The array.</param>
        /// <param name="arrayValue">The array value.</param>
        public TwCapability(TwCap cap, TwArray array, object[] arrayValue) {
            this.Cap=cap;
            this.ConType=TwOn.Array;
            int _twArraySize=Marshal.SizeOf(typeof(TwArray));
            int _twItemSize=Marshal.SizeOf(TwTypeHelper.TypeOf(array.ItemType));
            this.Handle=DataSourceServices.Memory.Alloc(_twArraySize+(_twItemSize*arrayValue.Length));
            IntPtr _pTwArray=DataSourceServices.Memory.Lock(this.Handle);
            try {
                Marshal.StructureToPtr(array, _pTwArray, true);
                for(long i=0, _ptr=_pTwArray.ToInt64()+_twArraySize; i<arrayValue.Length; i++, _ptr+=_twItemSize) {
                    Marshal.StructureToPtr(TwTypeHelper.CastToTw(array.ItemType, arrayValue[i]), (IntPtr)_ptr, true);
                }
            } finally {
                DataSourceServices.Memory.Unlock(this.Handle);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TwCapability"/> class.
        /// </summary>
        /// <param name="cap">The cap.</param>
        /// <param name="enumeration">The enumeration.</param>
        /// <param name="enumerationValue">The enumeration value.</param>
        public TwCapability(TwCap cap, TwEnumeration enumeration, object[] enumerationValue) {
            this.Cap=cap;
            this.ConType=TwOn.Enum;
            int _twEnumerationSize=Marshal.SizeOf(typeof(TwEnumeration));
            int _twItemSize=Marshal.SizeOf(TwTypeHelper.TypeOf(enumeration.ItemType));
            this.Handle=DataSourceServices.Memory.Alloc(_twEnumerationSize+(_twItemSize*enumerationValue.Length));
            IntPtr _pTwEnumeration=DataSourceServices.Memory.Lock(this.Handle);
            try {
                Marshal.StructureToPtr(enumeration, _pTwEnumeration, true);
                for(long i=0, _ptr=_pTwEnumeration.ToInt64()+_twEnumerationSize; i<enumerationValue.Length; i++, _ptr+=_twItemSize) {
                    Marshal.StructureToPtr(TwTypeHelper.CastToTw(enumeration.ItemType, enumerationValue[i]), (IntPtr)_ptr, true);
                }
            } finally {
                DataSourceServices.Memory.Unlock(this.Handle);
            }
        }

        /// <summary>
        /// Возвращает результат для указаной возможности.
        /// </summary>
        /// <returns>Экземпляр TwArray, TwEnumeration, _TwRange или _TwOneValue.</returns>
        public object GetValue() {
            IntPtr _ptr=DataSourceServices.Memory.Lock(this.Handle);
            try {
                switch(this.ConType) {
                    case TwOn.Array:
                        return new __TwArray((TwArray)Marshal.PtrToStructure(_ptr, typeof(TwArray)), (IntPtr)(_ptr.ToInt64()+Marshal.SizeOf(typeof(TwArray))));
                    case TwOn.Enum:
                        return new __TwEnumeration((TwEnumeration)Marshal.PtrToStructure(_ptr, typeof(TwEnumeration)), (IntPtr)(_ptr.ToInt64()+Marshal.SizeOf(typeof(TwEnumeration))));
                    case TwOn.Range:
                        return Marshal.PtrToStructure(_ptr, typeof(TwRange));
                    case TwOn.One:
                        TwOneCustumValue _value=Marshal.PtrToStructure(_ptr, typeof(TwOneCustumValue)) as TwOneCustumValue;
                        switch(_value.ItemType) {
                            case TwType.Str32:
                            case TwType.Str64:
                            case TwType.Str128:
                            case TwType.Str255:
                            case TwType.Str1024:
                            case TwType.Uni512:
                                return Marshal.PtrToStructure((IntPtr)(_ptr.ToInt64()+Marshal.SizeOf(typeof(TwOneCustumValue))), TwTypeHelper.TypeOf(_value.ItemType));
                            default:
                                return Marshal.PtrToStructure(_ptr, typeof(TwOneValue));
                        }
                }
                return null;
            } finally {
                DataSourceServices.Memory.Unlock(this.Handle);
            }
        }

        #region IDisposable

        /// <summary>
        /// Performs appId-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
        /// </summary>
        public void Dispose() {
            if(this.Handle!=IntPtr.Zero) {
                DataSourceServices.Memory.Free(this.Handle);
                this.Handle=IntPtr.Zero;
            }
        }

        #endregion

        private void _SetValue<T>(T value) {
            this.Handle=DataSourceServices.Memory.Alloc(Marshal.SizeOf(typeof(T)));
            IntPtr _ptr=DataSourceServices.Memory.Lock(this.Handle);
            try {
                Marshal.StructureToPtr(value, _ptr, true);
            } finally {
                DataSourceServices.Memory.Unlock(this.Handle);
            }
        }
    }

    internal interface ITwArray {

        TwType ItemType {
            get;
            set;
        }

        uint NumItems {
            get;
            set;
        }
    }

    /// <summary>
    /// Container for array of values.
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack=2)]
    internal class TwArray:ITwArray {                                    //TWON_ARRAY. Container for array of values (a simplified TW_ENUMERATION)
        [MarshalAs(UnmanagedType.U2)]
        private TwType _itemType;
        private uint _numItems;    /* How many items in ItemList           */
        //[MarshalAs(UnmanagedType.ByValArray,SizeConst=1)]
        //public byte[] ItemList; /* Array of ItemType values starts here */

        public TwType ItemType {
            get {
                return this._itemType;
            }
            set {
                this._itemType=value;
            }
        }

        public uint NumItems {
            get {
                return this._numItems;
            }
            set {
                this._numItems=value;
            }
        }
    }

    /// <summary>
    /// Container for a collection of values.
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack=2)]
    internal class TwEnumeration:ITwArray {                              //TWON_ENUMERATION. Container for a collection of values.
        [MarshalAs(UnmanagedType.U2)]
        private TwType _ItemType;
        private uint _numItems;     /* How many items in ItemList                 */
        private uint _currentIndex; /* Current value is in ItemList[CurrentIndex] */
        private uint _defaultIndex; /* Powerup value is in ItemList[DefaultIndex] */
        //[MarshalAs(UnmanagedType.ByValArray,SizeConst=1)]
        //public byte[] ItemList;  /* Array of ItemType values starts here       */

        public TwType ItemType {
            get {
                return this._ItemType;
            }
            set {
                this._ItemType=value;
            }
        }

        public uint NumItems {
            get {
                return this._numItems;
            }
            set {
                this._numItems=value;
            }
        }

        public uint CurrentIndex {
            get {
                return this._currentIndex;
            }
            set {
                this._currentIndex=value;
            }
        }

        public uint DefaultIndex {
            get {
                return this._defaultIndex;
            }
            set {
                this._defaultIndex=value;
            }
        }
    }

    /// <summary>
    /// Container for one value.
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack=2)]
    internal class TwOneValue {                                 //TW_ONEVALUE. Container for one value.
        [MarshalAs(UnmanagedType.U2)]
        public TwType ItemType;
        public uint Item;
    }

    /// <summary>
    /// Container for one custom value.
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack=2)]
    internal class TwOneCustumValue {                                 //TW_ONEVALUE. Container for one value.
        [MarshalAs(UnmanagedType.U2)]
        public TwType ItemType;
    }

    /// <summary>
    /// Container for a range of values.
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack=2)]
    internal class TwRange {                                    //TWON_RANGE. Container for a range of values.
        [MarshalAs(UnmanagedType.U2)]
        public TwType ItemType;
        public uint MinValue;     /* Starting value in the range.           */
        public uint MaxValue;     /* Final value in the range.              */
        public uint StepSize;     /* Increment from MinValue to MaxValue.   */
        public uint DefaultValue; /* Power-up value.                        */
        public uint CurrentValue; /* The value that is currently in effect. */
    }

    /// <summary>
    /// Sets up DS to appId entry transfer via a memory buffer.
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack=2)]
    internal class TwSetupMemXfer {

        /// <summary>
        /// Minimum buffer size in bytes
        /// </summary>
        public uint MinBufSize;

        /// <summary>
        /// Maximum buffer size in bytes
        /// </summary>
        public uint MaxBufSize;

        /// <summary>
        /// Preferred buffer size in bytes
        /// </summary>
        public uint Preferred;
    }

    /// <summary>
    /// Used to pass image entry (e.g. in strips) from DS to appId.
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack=2)]
    internal class TwImageMemXfer {

        public TwImageMemXfer() {
            this.Compression=(TwCompression)ushort.MaxValue;
            this.BytesPerRow=this.BytesWritten=this.Columns=this.Rows=this.XOffset=this.YOffset=uint.MaxValue;
        }

        /// <summary>
        /// How the entry is compressed.
        /// </summary>
        [MarshalAs(UnmanagedType.U2)]
        public TwCompression Compression;

        /// <summary>
        /// Number of bytes in a row of entry.
        /// </summary>
        public uint BytesPerRow;

        /// <summary>
        /// How many columns.
        /// </summary>
        public uint Columns;

        /// <summary>
        /// How many rows.
        /// </summary>
        public uint Rows;

        /// <summary>
        /// How far from the side of the image.
        /// </summary>
        public uint XOffset;

        /// <summary>
        /// How far from the top of the image.
        /// </summary>
        public uint YOffset;

        /// <summary>
        /// How many bytes written in Memory.
        /// </summary>
        public uint BytesWritten;

        /// <summary>
        /// Mem struct used to pass actual image entry.
        /// </summary>
        public TwMemory Memory;
    }

    /// <summary>
    /// Used to manage memory buffers.
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack=2)]
    internal class TwMemory {

        /// <summary>
        /// Any combination of the TWMF_ constants.
        /// </summary>
        [MarshalAs(UnmanagedType.U4)]
        public TwMF Flags;

        /// <summary>
        /// Number of bytes stored in buffer TheMem.
        /// </summary>
        public uint Length;

        /// <summary>
        /// Pointer or handle to the allocated memory buffer.
        /// </summary>
        public IntPtr TheMem;
    }

    /// <summary>
    /// Sets up DS to appId entry transfer via a file.
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack=2)]
    internal class TwSetupFileXfer {

        /// <summary>
        /// File to contain entry.
        /// </summary>
        public TwStr255 FileName;

        /// <summary>
        /// A TWFF_xxxx constant.
        /// </summary>
        [MarshalAs(UnmanagedType.U2)]
        public TwFF Format;

        /// <summary>
        /// Used for Macintosh only.
        /// </summary>
        public IntPtr VrefNum;
    }

    /// <summary>
    /// DAT_PALETTE8. Color palette when TWPT_PALETTE pixels xfer'd in mem buf.
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack=2)]
    internal class TwPalette8 {

        /// <summary>
        /// Number of colors in the color table.
        /// </summary>
        public ushort NumColors;

        /// <summary>
        /// TWPA_xxxx, specifies type of palette.
        /// </summary>
        [MarshalAs(UnmanagedType.U2)]
        public TwPA PaletteType;

        /// <summary>
        /// Array of palette values starts here.
        /// </summary>
        [MarshalAs(UnmanagedType.ByValArray, SizeConst=256)]
        public TwElement8[] Colors;

        //public static implicit operator Twain32.ColorPalette(TwPalette8 palette) {
        //    return Twain32.ColorPalette.Create(palette);
        //}

        //public static implicit operator TwPalette8(Twain32.ColorPalette palette) {
        //    TwPalette8 _result=new TwPalette8 {
        //        PaletteType=palette.PaletteType,
        //        NumColors=(ushort)palette.Colors.Length,
        //        Colors=new TwElement8[256]
        //    };
        //    for(int i=0; i<palette.Colors.Length; i++) {
        //        _result.Colors[i]=palette.Colors[i];
        //    }
        //    return _result;
        //}
    }

    /// <summary>
    /// No DAT needed.
    /// </summary>
    [DebuggerDisplay("RGB=({Channel1},{Channel2},{Channel3}), Index={Index}")]
    [StructLayout(LayoutKind.Sequential, Pack=2)]
    internal struct TwElement8 {

        /// <summary>
        /// Value used to index into the color table.
        /// </summary>
        public byte Index;

        /// <summary>
        /// First  tri-stimulus value (e.g Red).
        /// </summary>
        public byte Channel1;

        /// <summary>
        /// Second tri-stimulus value (e.g Green).
        /// </summary>
        public byte Channel2;

        /// <summary>
        /// Third  tri-stimulus value (e.g Blue).
        /// </summary>
        public byte Channel3;

        public static implicit operator Color(TwElement8 element) {
            return Color.FromArgb(element.Channel1, element.Channel2, element.Channel3);
        }

        public static implicit operator TwElement8(Color color) {
            return new TwElement8 {
                Channel1=color.R,
                Channel2=color.G,
                Channel3=color.B
            };
        }
    }

    /// <summary>
    /// DAT_DEVICEEVENT, information about events.
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack=2)]
    internal class TwDeviceEvent {

        /// <summary>
        /// One of the TWDE_xxxx values.
        /// </summary>
        [MarshalAs(UnmanagedType.U2)]
        public TwDE Event;

        private ushort reserved;

        /// <summary>
        /// The name of the device that generated the event.
        /// </summary>
        public TwStr255 DeviceName;

        /// <summary>
        /// Battery Minutes Remaining.
        /// </summary>
        public uint BatteryMinutes;

        /// <summary>
        /// Battery Percentage Remaining.
        /// </summary>
        public short BatteryPercentAge;

        /// <summary>
        /// Power Supply.
        /// </summary>
        public int PowerSupply;

        /// <summary>
        /// Resolution.
        /// </summary>
        public TwFix32 XResolution;

        /// <summary>
        /// Resolution.
        /// </summary>
        public TwFix32 YResolution;

        /// <summary>
        /// Flash Used2.
        /// </summary>
        public uint FlashUsed2;

        /// <summary>
        /// Automatic Capture.
        /// </summary>
        public uint AutomaticCapture;

        /// <summary>
        /// Automatic Capture.
        /// </summary>
        public uint TimeBeforeFirstCapture;

        /// <summary>
        /// Automatic Capture.
        /// </summary>
        public uint TimeBetweenCaptures;
    }

    /// <summary>
    /// Used to register callbacks.
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack=2)]
    internal class TwCallback {

        [MarshalAs(UnmanagedType.FunctionPtr)]
        public CallBackProc CallBackProc;

        public uint RefCon;

        public short Message;
    }

    /// <summary>
    /// Used to register callbacks.
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack=2)]
    internal class TwCallback2 {

        [MarshalAs(UnmanagedType.FunctionPtr)]
        public CallBackProc CallBackProc;

        public UIntPtr RefCon;

        public short Message;
    }

    [return: MarshalAs(UnmanagedType.U2)]
    internal delegate TwRC CallBackProc(TwIdentity appId, TwIdentity srcId, [MarshalAs(UnmanagedType.U4)]TwDG dg, [MarshalAs(UnmanagedType.U2)]TwDAT dat, [MarshalAs(UnmanagedType.U2)]TwMSG msg, IntPtr data);

    #endregion
}
