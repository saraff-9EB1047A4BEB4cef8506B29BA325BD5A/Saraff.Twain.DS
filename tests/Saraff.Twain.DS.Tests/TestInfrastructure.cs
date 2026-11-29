using System;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using Saraff.Twain.DS.Capabilities;

namespace Saraff.Twain.DS.Tests {

    /// <summary>
    /// Reflection helpers for exercising the internal TWAIN structures and helpers
    /// without weakening the production assembly (it is strong-named).
    /// </summary>
    internal static class TwainTest {
        internal static readonly Assembly Assembly = typeof(DataSource).Assembly;

        internal static readonly Type TwCapabilityType = Type("TwCapability");
        internal static readonly Type TwOneValueType = Type("TwOneValue");
        internal static readonly Type TwSetupMemXferType = Type("TwSetupMemXfer");
        internal static readonly Type TwSetupFileXferType = Type("TwSetupFileXfer");
        internal static readonly Type TwImageLayoutType = Type("TwImageLayout");
        internal static readonly Type TwImageInfoType = Type("TwImageInfo");
        internal static readonly Type TwImageMemXferType = Type("TwImageMemXfer");
        internal static readonly Type TwMemoryType = Type("TwMemory");
        internal static readonly Type TwUserInterfaceType = Type("TwUserInterface");
        internal static readonly Type TwPendingXfersType = Type("TwPendingXfers");
        internal static readonly Type TwTypeHelperType = Type("TwTypeHelper");
        internal static readonly Type TwBoolType = Type("TwBool");
        internal static readonly Type TwStr255Type = Type("TwStr255");
        internal static readonly Type TwMFType = Type("TwMF");

        internal static Type Type(string name) {
            return TwainTest.Assembly.GetType("Saraff.Twain.DS." + name, true);
        }

        internal static object New(Type type) {
            return Activator.CreateInstance(type, true);
        }

        internal static object New(string name) {
            return TwainTest.New(TwainTest.Type(name));
        }

        internal static object GetField(object instance, string name) {
            return TwainTest._Field(instance.GetType(), name).GetValue(instance);
        }

        internal static void SetField(object instance, string name, object value) {
            TwainTest._Field(instance.GetType(), name).SetValue(instance, value);
        }

        internal static object GetProperty(object instance, string name) {
            var _property=instance.GetType().GetProperty(name, BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic);
            if(_property==null) {
                throw new MissingMemberException(instance.GetType().FullName, name);
            }
            return _property.GetValue(instance, null);
        }

        internal static object Invoke(object instance, string name, params object[] args) {
            var _method=TwainTest._Method(instance.GetType(), name, args, BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic);
            return _method.Invoke(instance, args);
        }

        internal static object InvokeStatic(string typeName, string name, params object[] args) {
            return TwainTest.InvokeStatic(TwainTest.Type(typeName), name, args);
        }

        internal static object InvokeStatic(Type type, string name, params object[] args) {
            var _method=TwainTest._Method(type, name, args, BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic);
            return _method.Invoke(null, args);
        }

        internal static object CastToTw(TwType type, object value) {
            return TwainTest.InvokeStatic(TwainTest.TwTypeHelperType, "CastToTw", type, value);
        }

        internal static object CastToCommon(TwType type, object value) {
            return TwainTest.InvokeStatic(TwainTest.TwTypeHelperType, "CastToCommon", type, value);
        }

        internal static object TwBool(bool value) {
            var _result=TwainTest.New(TwainTest.TwBoolType);
            TwainTest.SetField(_result, "Value", (ushort)(value?1:0));
            return _result;
        }

        internal static object TwMemoryFlags(string flags) {
            return Enum.Parse(TwainTest.TwMFType, flags);
        }

        internal static IntPtr AllocZeroed(int size) {
            var _ptr=Marshal.AllocHGlobal(size);
            DataSourceServices.Memory.ZeroMemory(_ptr, (IntPtr)size);
            return _ptr;
        }

        internal static TwIdentity CreateAppIdentity(uint id) {
            var _identity=(TwIdentity)Activator.CreateInstance(typeof(TwIdentity), true);
            TwainTest.SetField(_identity, "_id", id);
            return _identity;
        }

        internal static T CreateDataSource<T>() where T:DataSource {
            var _ds=(T)Activator.CreateInstance(typeof(T), true);
            _ds.Factory=new TestInstanceFactory(_ds);
            return _ds;
        }

        internal static void SetState(DataSource ds, DataSourceState state) {
            typeof(DataSource).GetProperty("State", BindingFlags.Instance|BindingFlags.NonPublic).SetValue(ds, state, null);
        }

        internal static DataSourceState GetState(DataSource ds) {
            return (DataSourceState)typeof(DataSource).GetProperty("State", BindingFlags.Instance|BindingFlags.NonPublic).GetValue(ds, null);
        }

        internal static DataSourceCapability CreateCapability(string typeName, DataSource ds) {
            var _cap=(DataSourceCapability)TwainTest.New(typeName);
            _cap.DataSource=ds;
            return _cap;
        }

        internal static IntPtr CreateUserInterface(bool showUi, bool modalUi, IntPtr hwnd) {
            var _ui=TwainTest.New(TwainTest.TwUserInterfaceType);
            TwainTest.SetField(_ui, "ShowUI", TwainTest.TwBool(showUi));
            TwainTest.SetField(_ui, "ModalUI", TwainTest.TwBool(modalUi));
            TwainTest.SetField(_ui, "ParentHand", hwnd);

            var _ptr=TwainTest.AllocZeroed(Marshal.SizeOf(TwainTest.TwUserInterfaceType));
            Marshal.StructureToPtr(_ui, _ptr, false);
            return _ptr;
        }

        internal static object CreateSetupMemXfer() {
            return TwainTest.New(TwainTest.TwSetupMemXferType);
        }

        internal static object CreateSetupFileXfer(string fileName, TwFF format) {
            var _setup=TwainTest.New(TwainTest.TwSetupFileXferType);
            TwainTest.SetField(_setup, "FileName", TwainTest.TwStr255(fileName));
            TwainTest.SetField(_setup, "Format", format);
            return _setup;
        }

        internal static object TwStr255(string value) {
            var _str=TwainTest.New(TwainTest.TwStr255Type);
            TwainTest.SetField(_str, "Value", value);
            return _str;
        }

        internal static object CreateImageMemXfer(IntPtr memory, uint length) {
            var _memory=TwainTest.New(TwainTest.TwMemoryType);
            TwainTest.SetField(_memory, "Flags", TwainTest.TwMemoryFlags("Pointer"));
            TwainTest.SetField(_memory, "Length", length);
            TwainTest.SetField(_memory, "TheMem", memory);

            var _memXfer=TwainTest.New(TwainTest.TwImageMemXferType);
            TwainTest.SetField(_memXfer, "Memory", _memory);
            return _memXfer;
        }

        private static FieldInfo _Field(Type type, string name) {
            var _field=type.GetField(name, BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic);
            if(_field==null) {
                throw new MissingFieldException(type.FullName, name);
            }
            return _field;
        }

        private static MethodInfo _Method(Type type, string name, object[] args, BindingFlags flags) {
            var _methods=type.GetMethods(flags).Where(m => m.Name==name && m.GetParameters().Length==args.Length && !m.IsGenericMethodDefinition).ToArray();
            if(_methods.Length==0) {
                throw new MissingMethodException(type.FullName, name);
            }

            foreach(var _method in _methods) {
                var _parameters=_method.GetParameters();
                var _matches=true;
                for(var i=0; i<args.Length; i++) {
                    if(args[i]!=null&&_parameters[i].ParameterType!=args[i].GetType()) {
                        _matches=false;
                        break;
                    }
                }
                if(_matches) {
                    return _method;
                }
            }

            foreach(var _method in _methods) {
                var _parameters=_method.GetParameters();
                var _matches=true;
                for(var i=0; i<args.Length; i++) {
                    if(args[i]!=null&&!_parameters[i].ParameterType.IsInstanceOfType(args[i])) {
                        _matches=false;
                        break;
                    }
                }
                if(_matches) {
                    return _method;
                }
            }

            return _methods[0];
        }
    }

    internal sealed class TestInstanceFactory:Saraff.Twain.DS.IoC.IInstanceFactory {
        private readonly DataSource _ds;

        internal TestInstanceFactory(DataSource ds) {
            this._ds=ds;
        }

        public object CreateInstance(Type type, params Saraff.Twain.DS.IoC.CtorCallback[] args) {
            var _instance=Activator.CreateInstance(type, true);
            var _capability=_instance as DataSourceCapability;
            if(_capability!=null) {
                _capability.DataSource=this._ds;
            }
            return _instance;
        }

        public T CreateInstance<T>(params Saraff.Twain.DS.IoC.CtorCallback[] args) where T:class {
            return (T)this.CreateInstance(typeof(T), args);
        }
    }

    /// <summary>
    /// A complete DG_CONTROL / DAT_CAPABILITY request buffer.
    /// </summary>
    internal sealed class CapabilityRequest:IDisposable {
        private readonly IntPtr _data;
        private readonly IntPtr _inputContainer;

        private CapabilityRequest(TwCap cap, TwOn conType, IntPtr container, bool ownsContainer) {
            this._data=TwainTest.AllocZeroed(Marshal.SizeOf(TwainTest.TwCapabilityType));
            this._inputContainer=ownsContainer?container:IntPtr.Zero;

            var _request=TwainTest.New(TwainTest.TwCapabilityType);
            TwainTest.SetField(_request, "Cap", cap);
            TwainTest.SetField(_request, "ConType", conType);
            TwainTest.SetField(_request, "Handle", container);
            Marshal.StructureToPtr(_request, this._data, false);
        }

        internal static CapabilityRequest Create(TwCap cap) {
            return new CapabilityRequest(cap, TwOn.DontCare, IntPtr.Zero, false);
        }

        internal static CapabilityRequest CreateOne(TwCap cap, TwType type, uint value) {
            var _one=TwainTest.New(TwainTest.TwOneValueType);
            TwainTest.SetField(_one, "ItemType", type);
            TwainTest.SetField(_one, "Item", value);

            var _handle=DataSourceServices.Memory.Alloc(Marshal.SizeOf(TwainTest.TwOneValueType));
            var _ptr=DataSourceServices.Memory.Lock(_handle);
            try {
                DataSourceServices.Memory.ZeroMemory(_ptr, (IntPtr)Marshal.SizeOf(TwainTest.TwOneValueType));
                Marshal.StructureToPtr(_one, _ptr, false);
            } finally {
                DataSourceServices.Memory.Unlock(_handle);
            }

            return new CapabilityRequest(cap, TwOn.One, _handle, true);
        }

        internal IntPtr Pointer {
            get {
                return this._data;
            }
        }

        internal TwRC Send(DataSource ds, TwIdentity appId, TwMSG msg) {
            return ds.ProcessRequest(appId, TwDG.Control, TwDAT.Capability, msg, this._data);
        }

        internal CapabilityResult Result {
            get {
                return new CapabilityResult(Marshal.PtrToStructure(this._data, TwainTest.TwCapabilityType));
            }
        }

        public void Dispose() {
            Marshal.FreeHGlobal(this._data);
            if(this._inputContainer!=IntPtr.Zero) {
                DataSourceServices.Memory.Free(this._inputContainer);
            }
        }
    }

    internal sealed class CapabilityResult {
        private readonly object _value;

        internal CapabilityResult(object value) {
            this._value=value;
        }

        internal TwOn ConType {
            get {
                return (TwOn)TwainTest.GetField(this._value, "ConType");
            }
        }

        internal object GetValue() {
            return TwainTest.Invoke(this._value, "GetValue");
        }

        internal void FreeContainer() {
            var _handle=(IntPtr)TwainTest.GetField(this._value, "Handle");
            if(_handle!=IntPtr.Zero) {
                DataSourceServices.Memory.Free(_handle);
                TwainTest.SetField(this._value, "Handle", IntPtr.Zero);
            }
        }
    }

    internal static class CapabilityAssert {
        internal static TwRC Get(DataSource ds, TwIdentity appId, TwCap cap, TwMSG msg, out TwOn conType, out object value) {
            using(var _request=CapabilityRequest.Create(cap)) {
                var _rc=_request.Send(ds, appId, msg);
                var _result=_request.Result;
                conType=_result.ConType;
                value=_result.GetValue();
                _result.FreeContainer();
                return _rc;
            }
        }

        internal static TwQC QuerySupport(DataSource ds, TwIdentity appId, TwCap cap) {
            TwOn _conType;
            object _value;
            var _rc=CapabilityAssert.Get(ds, appId, cap, TwMSG.QuerySupport, out _conType, out _value);
            if(_rc!=TwRC.Success) {
                throw new InvalidOperationException("MSG_QUERYSUPPORT failed: " + _rc);
            }
            return (TwQC)(uint)TwainTest.GetField(_value, "Item");
        }

        internal static TwRC SetOne(DataSource ds, TwIdentity appId, TwCap cap, TwType type, uint value) {
            using(var _request=CapabilityRequest.CreateOne(cap, type, value)) {
                return _request.Send(ds, appId, TwMSG.Set);
            }
        }
    }

    internal abstract class ImageDataSourceStub:ImageDataSource {
        internal Func<Image> NativeXfer {
            get;
            set;
        }

        internal Func<long, bool, ImageMemXfer> MemXfer {
            get;
            set;
        }

        internal Action FileXfer {
            get;
            set;
        }

        internal string LastFileName {
            get;
            private set;
        }

        internal TwFF LastFormat {
            get;
            private set;
        }

        protected override Image OnImageNativeXfer() {
            return this.NativeXfer!=null?this.NativeXfer():new Bitmap(1, 1);
        }

        protected override ImageMemXfer OnImageMemXfer(long length, bool isMemFile) {
            return this.MemXfer!=null?this.MemXfer(length, isMemFile):null;
        }

        protected override void OnImageFileXfer() {
            if(this.FileXfer!=null) {
                this.FileXfer();
                return;
            }
            base.OnImageFileXfer();
        }

        protected override void OnSetupFileXfer(string fileName, TwFF format) {
            this.LastFileName=fileName;
            this.LastFormat=format;
        }
    }

    internal sealed class PlainImageDataSource:ImageDataSourceStub {
    }

    [ImageLayout(0.0f, 0.0f, 8.5f, 11.0f)]
    [Capabilities.DeviceProperties(8.5f, 11.0f, 300.0f, 300.0f)]
    [Capabilities.PixelType(TwPixelType.RGB, TwPixelType.Gray, TwPixelType.BW)]
    [Capabilities.Compression(TwCompression.None, TwCompression.Jpeg)]
    [Capabilities.ImageFileFormat(TwFF.Tiff, TwFF.Bmp)]
    [Capabilities.XferMech(MemFile=true, File=true)]
    [Capabilities.PlanarChunky(TwPC.Chunky, TwPC.Planar)]
    [Capabilities.Threshold(200.0f)]
    [Capabilities.LsbFirstSupported]
    [MemXferBufferSize(1024)]
    internal sealed class TestImageDataSource:ImageDataSourceStub {
    }

    internal sealed class TestAudioDataSource:AudioDataSource {
    }
}
