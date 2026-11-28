using System.Globalization;
using System.Reflection;
using Xunit;

namespace Saraff.Twain.DS.Tests {

    public sealed class LocalizationTests {

        [Theory]
        [InlineData("en", "Invalid container type.")]
        [InlineData("ru", "Недопустимый тип контейнера.")]
        public void MessagesAreLocalized(string culture, string expected) {
            var _previous=CultureInfo.CurrentUICulture;
            try {
                CultureInfo.CurrentUICulture=new CultureInfo(culture);

                var _stringsType=typeof(Saraff.Twain.DS.DataSource).Assembly.GetType("Saraff.Twain.DS.Properties.Strings", true);
                var _value=(string)_stringsType.GetProperty("InvalidContainerType", BindingFlags.NonPublic|BindingFlags.Static).GetValue(null);

                Assert.Equal(expected, _value);
            } finally {
                CultureInfo.CurrentUICulture=_previous;
            }
        }
    }
}
