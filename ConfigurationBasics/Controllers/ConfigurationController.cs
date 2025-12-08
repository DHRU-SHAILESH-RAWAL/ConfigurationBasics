using ConfigurationBasics.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace ConfigurationBasics.Controllers
{
    /// <summary>
    /// Configuration Controller to demonstrate various configuration retrieval methods
    /// Configuration means settings required for application to run.
    /// It contains settings like connection strings, API keys, external service URLs, feature flags, and other environment-specific settings.
    /// Configuration can be retrieved using IConfiguration interface, Options Pattern, Secret Manager, and from JSON files.
    /// </summary>
    [ApiController]
    [Route("api/configuration")]
    public class ConfigurationController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly MySettingsOption _mySettingsOption;
        public ConfigurationController(IConfiguration configuration, IOptions<MySettingsOption> _mySettingsOptions)
        {
            _configuration = configuration;
            _mySettingsOption = _mySettingsOptions.Value;
        }

        [HttpGet("basic")]
        public IActionResult GetBasicConfigurationDetails()
        {
            var Key1Value = _configuration.GetValue("Key1", "Not Able to fetch");
            return Ok(Key1Value);
        }

        [HttpGet("from-section")]
        public IActionResult GetSectionConfiguration()
        {
            var mySettingSection = _configuration.GetSection("MySettings");
            var Key1Value = mySettingSection.GetValue("Key1","Child Not Hirarchical Congiguration Setting");
            return Ok(Key1Value);
        }

        [HttpGet("opitons-pattern")]
        public IActionResult GetUsingOptionsPattern()
        {
            var mySettings1 = _configuration.GetSection("MySettings").Get<MySettingsOption>();

            var valueOfKey1 = mySettings1?.Key1 ?? "Default Value for Key1";
            var valueofKey2 = mySettings1?.Key2 ?? "Default Value for Key2";
            var valueofKey = mySettings1?.Key3 ?? "Default Value for Key3";

            var mySettings2 = _mySettingsOption.Key2 ?? "Default Value for Key2 from Options Pattern";
            var mySettings3 = _mySettingsOption.Key3 ?? "Default Value for Key3 from Options Pattern";

            return Ok(mySettings2);
        }

        [HttpGet("scret-api-key")]
        public IActionResult GetAPIKeyFromSecretManager()
        {
            var secretApiKey = _configuration.GetValue<string>("APIKey", "APi Key not Found");
            return Ok(secretApiKey);
        }

        [HttpGet("from-json")]
        public IActionResult GetFromConfigurationDataFromJson()
        {
            var paymentGateWaySection = _configuration.GetSection("PaymentGateway");
            return Ok(paymentGateWaySection);
        }
    }
}
