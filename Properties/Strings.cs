using System.Resources;

namespace Saraff.Twain.DS.Properties {

    /// <summary>
    /// Centralized user-facing message strings resolved from the neutral and culture-specific resources.
    /// </summary>
    internal static class Strings {

        private static readonly ResourceManager _resources = new ResourceManager("Saraff.Twain.DS.Properties.Resources", typeof(Strings).Assembly);

        internal static string CapabilityTypeMustDerive => Strings._resources.GetString("CapabilityTypeMustDerive");

        internal static string InvalidContainerType => Strings._resources.GetString("InvalidContainerType");

        internal static string TypeNotMarkedWithAttribute => Strings._resources.GetString("TypeNotMarkedWithAttribute");

        internal static string HandlerAssemblyNotFound => Strings._resources.GetString("HandlerAssemblyNotFound");

        internal static string ImageLayoutAttributeNotSet => Strings._resources.GetString("ImageLayoutAttributeNotSet");

        internal static string DevicePropertiesAttributeNotSet => Strings._resources.GetString("DevicePropertiesAttributeNotSet");
    }
}
