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

    #region Internal Type Definitions

    internal interface __ITwArray {

        TwType ItemType {
            get;
        }

        uint NumItems {
            get;
        }

        object[] Items {
            get;
        }
    }

    internal interface __ITwEnumeration:__ITwArray {

        int CurrentIndex {
            get;
        }

        int DefaultIndex {
            get;
        }
    }

    /// <summary>
    /// Container for array of values.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    internal class __TwArray:__ITwArray {
        private ITwArray _data;
        private object[] _items;

        internal __TwArray(ITwArray data, IntPtr items) {
            this._data=data;
            this._items=new object[this._data.NumItems];
            for(long i=0, _offset=0, _sizeof=TwTypeHelper.SizeOf(this._data.ItemType); i<this._data.NumItems; i++, _offset+=_sizeof) {
                this._items[i]=TwTypeHelper.CastToCommon(this._data.ItemType, Marshal.PtrToStructure((IntPtr)(items.ToInt64()+_offset), TwTypeHelper.TypeOf(this._data.ItemType)));
            }
        }

        public TwType ItemType {
            get {
                return this._data.ItemType;
            }
        }

        public uint NumItems {
            get {
                return this._data.NumItems;
            }
        }

        public object[] Items {
            get {
                return this._items;
            }
        }
    }

    /// <summary>
    /// Container for a collection of values.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    internal class __TwEnumeration:__TwArray, __ITwEnumeration {
        private TwEnumeration _data;

        internal __TwEnumeration(TwEnumeration data, IntPtr items) : base(data, items) {
            this._data=data;
        }

        public int CurrentIndex {
            get {
                return (int)this._data.CurrentIndex;
            }
        }

        public int DefaultIndex {
            get {
                return (int)this._data.DefaultIndex;
            }
        }
    }

    #endregion
}
