namespace ConfigurationBasics.Models
{
    /// <summary>
    /// My Settings Option class to bind configuration settings
    /// It is strongly recommended to use Options Pattern to retrieve configuration settings in ASP.NET Core applications.
    /// Its should be used to represent a group of related settings.
    /// It should contain all the non abstract properties to hold configuration values.
    /// </summary>
    public class MySettingsOption
    {
        /// <summary>
        /// Gets or sets Key1.
        /// </summary>
        public string? Key1 { get; set; }

        /// <summary>
        /// Gets or sets Key2.  
        /// </summary>
        public string? Key2 { get; set; }

        /// <summary>
        /// Gets or sets Key3.
        /// </summary>
        public string Key3 { get; set; } = string.Empty;

    }
}
//You promised that Key1 would never be null, but you didn't give it a value when you created the object. So, it is currently null, which breaks your promise.
// So either assign default value or make it optional i.e. allowing null value
