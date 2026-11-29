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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Saraff.Twain.DS {

    /// <summary>
    /// Provide a Data Source that controls the audio acquisition device and is written by the device developer to
    /// comply with TWAIN specifications. Traditional device drivers are now included with the
    /// Source software and do not need to be shipped by applications.
    /// </summary>
    /// <seealso cref="Saraff.Twain.DS.DataSource" />
    /// <remarks>
    /// When ICAP_XFERCOUNT is set to -1 the number of audio snippets is indeterminate. In this case the
    /// Source stays in State 6 and DAT_PENDINGXFERS reports an indeterminate count until the series is
    /// finished by calling <see cref="DataSource.EndOfXfers"/>.
    /// </remarks>
    [SupportedGroups(TwDG.Audio|TwDG.DS2)]
    public abstract class AudioDataSource:DataSource {

        /// <summary>
        /// Returns the Data Group (the type of data) for the upcoming transfer. The Source is required to
        /// only supply one of the DGs specified in the SupportedGroups field of a AppIdentity.
        /// </summary>
        /// <returns>
        /// The DG_xxxx constant that identifies the type of data that is ready for transfer
        /// from the Source
        /// </returns>
        protected override TwDG OnGetXferGroup() {
            return TwDG.Audio;
        }
    }
}
