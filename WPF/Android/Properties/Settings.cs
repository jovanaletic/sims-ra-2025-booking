using System.Configuration;

namespace BookingApp.WPF.Android.Properties
{
    [SettingsProvider(typeof(LocalFileSettingsProvider))]
    public sealed class Settings : ApplicationSettingsBase
    {
        private static Settings defaultInstance = ((Settings)(Synchronized(new Settings())));

        public static Settings Default
        {
            get
            {
                return defaultInstance;
            }
        }

        [UserScopedSetting()]
        [DefaultSettingValue("False")]
        public bool DontShowWizard
        {
            get
            {
                return ((bool)(this["DontShowWizard"]));
            }
            set
            {
                this["DontShowWizard"] = value;
            }
        }
    }

    // Custom provider za lokalno čuvanje settings-a
    public class LocalFileSettingsProvider : SettingsProvider
    {
        private const string SETTINGS_FILE = "app_settings.config";

        public override string ApplicationName { get; set; } = "BookingApp";

        public override void Initialize(string name, System.Collections.Specialized.NameValueCollection config)
        {
            base.Initialize(ApplicationName, config);
        }

        public override SettingsPropertyValueCollection GetPropertyValues(SettingsContext context, SettingsPropertyCollection collection)
        {
            var values = new SettingsPropertyValueCollection();

            foreach (SettingsProperty property in collection)
            {
                var value = new SettingsPropertyValue(property);
                value.IsDirty = false;

                try
                {
                    // Pokušaj učitati iz fajla ili koristi default vrednost
                    if (System.IO.File.Exists(SETTINGS_FILE))
                    {
                        var lines = System.IO.File.ReadAllLines(SETTINGS_FILE);
                        var setting = System.Array.Find(lines, x => x.StartsWith(property.Name + "="));
                        if (setting != null)
                        {
                            var val = setting.Split('=')[1];
                            value.SerializedValue = val;
                        }
                        else
                        {
                            value.SerializedValue = property.DefaultValue;
                        }
                    }
                    else
                    {
                        value.SerializedValue = property.DefaultValue;
                    }
                }
                catch
                {
                    value.SerializedValue = property.DefaultValue;
                }

                values.Add(value);
            }

            return values;
        }

        public override void SetPropertyValues(SettingsContext context, SettingsPropertyValueCollection collection)
        {
            var lines = new System.Collections.Generic.List<string>();

            foreach (SettingsPropertyValue value in collection)
            {
                if (value.IsDirty)
                {
                    lines.Add($"{value.Name}={value.SerializedValue}");
                }
            }

            try
            {
                System.IO.File.WriteAllLines(SETTINGS_FILE, lines);
            }
            catch
            {
                // Ignore save errors
            }
        }
    }
}