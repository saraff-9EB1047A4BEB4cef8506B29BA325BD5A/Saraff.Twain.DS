using System;
using System.Drawing;
using System.Reflection;
using System.Runtime.InteropServices;
using Xunit;

namespace Saraff.Twain.DS.Tests {

    [CollectionDefinition("DataSourceServicesMemory", DisableParallelization = true)]
    public sealed class DataSourceServicesMemoryCollection {
    }

    [Collection("DataSourceServicesMemory")]
    public sealed class NativeTransferMemoryTests {

        private static IntPtr _buffer;
        private static int _firstIntAtUnlock;
        private static bool _unlockCalled;

        [Fact]
        public void NativeTransferCopiesDibBeforeUnlockingTheHandle() {
            var _entryPoint=TwainTest.New("TwEntryPoint");
            TwainTest.SetField(_entryPoint, "MemoryAllocate", Delegate.CreateDelegate(TwainTest.Type("DSM_MemoryAllocate"), typeof(NativeTransferMemoryTests).GetMethod(nameof(Allocate), BindingFlags.Static|BindingFlags.NonPublic)));
            TwainTest.SetField(_entryPoint, "MemoryFree", Delegate.CreateDelegate(TwainTest.Type("DSM_MemoryFree"), typeof(NativeTransferMemoryTests).GetMethod(nameof(Free), BindingFlags.Static|BindingFlags.NonPublic)));
            TwainTest.SetField(_entryPoint, "MemoryLock", Delegate.CreateDelegate(TwainTest.Type("DSM_MemoryLock"), typeof(NativeTransferMemoryTests).GetMethod(nameof(Lock), BindingFlags.Static|BindingFlags.NonPublic)));
            TwainTest.SetField(_entryPoint, "MemoryUnlock", Delegate.CreateDelegate(TwainTest.Type("DSM_MemoryUnlock"), typeof(NativeTransferMemoryTests).GetMethod(nameof(Unlock), BindingFlags.Static|BindingFlags.NonPublic)));

            var _entryPointField=typeof(DataSourceServices.Memory).GetField("_entryPoint", BindingFlags.Static|BindingFlags.NonPublic);
            var _originalEntryPoint=_entryPointField.GetValue(null);

            try {
                _entryPointField.SetValue(null, _entryPoint);

                var _ds=TwainTest.CreateDataSource<TestImageDataSource>();
                var _appId=TwainTest.CreateAppIdentity(1);
                _ds.NativeXfer=() => new Bitmap(2, 3);
                TwainTest.SetState(_ds, DataSourceState.Ready);

                var _ptr=TwainTest.AllocZeroed(IntPtr.Size);
                try {
                    Assert.Equal(TwRC.XferDone, _ds.ProcessRequest(_appId, TwDG.Image, TwDAT.ImageNativeXfer, TwMSG.Get, _ptr));

                    var _handle=Marshal.ReadIntPtr(_ptr);
                    Assert.Equal(_buffer, _handle);
                    Assert.True(_unlockCalled);
                    Assert.Equal(40, _firstIntAtUnlock);

                    DataSourceServices.Memory.Free(_handle);
                } finally {
                    Marshal.FreeHGlobal(_ptr);
                }
            } finally {
                _entryPointField.SetValue(null, _originalEntryPoint);
                if(_buffer!=IntPtr.Zero) {
                    Marshal.FreeHGlobal(_buffer);
                    _buffer=IntPtr.Zero;
                }
            }
        }

        private static IntPtr Allocate(int size) {
            _buffer=Marshal.AllocHGlobal(size);
            DataSourceServices.Memory.ZeroMemory(_buffer, (IntPtr)size);
            _firstIntAtUnlock=0;
            _unlockCalled=false;
            return _buffer;
        }

        private static void Free(IntPtr handle) {
            if(_buffer!=IntPtr.Zero) {
                Marshal.FreeHGlobal(_buffer);
                _buffer=IntPtr.Zero;
            }
        }

        private static IntPtr Lock(IntPtr handle) {
            return _buffer;
        }

        private static void Unlock(IntPtr handle) {
            _firstIntAtUnlock=_buffer!=IntPtr.Zero?Marshal.ReadInt32(_buffer):0;
            _unlockCalled=true;
        }
    }
}

