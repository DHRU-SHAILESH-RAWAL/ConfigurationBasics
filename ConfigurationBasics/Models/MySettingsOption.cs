namespace ConfigurationBasics.Models
{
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
