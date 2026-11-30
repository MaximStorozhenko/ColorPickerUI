using ColorPickerUI.Enums;
using ColorPickerUI.Themes;
using System.ComponentModel;
using System.Globalization;
using System.Security.RightsManagement;

namespace ColorPickerUI.Localization
{
    /// <summary>
    /// Manages localized resources for a ColorPicker instance.
    /// </summary>
    internal class LocalizationManager : IColorPickerLocalization
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Contains the cultures supported by the ColorPicker control.
        /// </summary>
        private static readonly Dictionary<ColorPickerLanguage, CultureInfo> SupportedLanguages = new()
        {
            [ColorPickerLanguage.English] = new("en"),
            [ColorPickerLanguage.Russian] = new("ru"),
            [ColorPickerLanguage.Ukrainian] = new("uk")
        };

        private CultureInfo culture = new("en");

        /// <summary>
        /// Gets or sets the current localization culture.
        /// </summary>
        internal CultureInfo Culture
        {
            get => culture;
            private set
            {
                if (culture.Equals(value)) return;

                culture = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string.Empty));
            }
        }

        /// <summary>
        /// Gets the automatically generated list of available language options.
        /// </summary>
        public static IReadOnlyList<ColorPickerLanguageOption> AvailableLanguages { get; } = new[]
            {
                new ColorPickerLanguageOption(ColorPickerLanguage.Auto, "Auto")
            }
        .Concat(SupportedLanguages.Select(language =>
        new ColorPickerLanguageOption(language.Key, GetNativeLanguageName(language.Value)))).ToArray();

        /// <summary>
        /// Stores the available theme options with localized display names.
        /// </summary>
        private readonly List<ThemeOption> availableThemes;

        /// <summary>
        /// Gets the available themes with display names localized
        /// according to the current culture.
        /// </summary>
        public IReadOnlyList<ThemeOption> AvailableThemes => availableThemes;

        public string Apply_Text => GetString(nameof(Strings.Apply));
        public string ApplyToolTip_Text => GetString(nameof(Strings.ApplyColor));
        public string Copy_Text => GetString(nameof(Strings.Copy));
        public string Eyedropper_Text => GetString(nameof(Strings.Eyedropper));
        public string PresetColors_Text => GetString(nameof(Strings.PresetColors)).ToUpper();

        public LocalizationManager()
        {
            availableThemes =
            [
                new(ColorPickerTheme.Dark, GetString(nameof(Strings.ThemeDark))),
                new(ColorPickerTheme.Light, GetString(nameof(Strings.ThemeLight)))
            ];
        }

        /// <summary>
        /// Updates the localization culture.
        /// </summary>
        /// <param name="culture">The culture to apply.</param>
        internal void ChangeCulture(CultureInfo culture)
        {
            Culture = culture;
            UpdateAvailableThemes();
        }

        /// <summary>
        /// Retrieves a localized string using the specified resource key
        /// and the current localization culture.
        /// </summary>
        /// <param name="key">The resource key.</param>
        /// <returns>The localized string, or the resource key if no translation is found.</returns>
        private string GetString(string key)
        {
            return Strings.ResourceManager.GetString(key, Culture) ?? key;
        }

        /// <summary>
        /// Updates the available themes using the current localization culture.
        /// </summary>
        private void UpdateAvailableThemes()
        {
            availableThemes[0].UpdateDisplayName(
                GetString(nameof(Strings.ThemeDark)));

            availableThemes[1].UpdateDisplayName(
                GetString(nameof(Strings.ThemeLight)));

            foreach(ThemeOption option in availableThemes)
            {
                option.UpdateDisplayName(GetThemeDisplayName(option.Theme));
            }
        }

        /// <summary>
        /// Gets the localized display name of the specified theme.
        /// </summary>
        /// <param name="theme">The theme identifier.</param>
        /// <returns>The localized theme name.</returns>
        private string GetThemeDisplayName(ColorPickerTheme theme)
        {
            string resourceKey = theme switch
            {
                ColorPickerTheme.Dark => nameof(Strings.ThemeDark),
                ColorPickerTheme.Light => nameof(Strings.ThemeLight),
                _ => theme.ToString()
            };

            return GetString(resourceKey);
        }

        /// <summary>
        /// Gets the culture associated with the specified language.
        /// </summary>
        /// <param name="language">The selected ColorPicker language.</param>
        /// <returns>The culture used for localization.</returns>
        internal static CultureInfo GetCulture(ColorPickerLanguage language)
        {
            if(language.Equals(ColorPickerLanguage.Auto))
            {
                string currentLanguage = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;

                return SupportedLanguages.Values.FirstOrDefault(
                    Culture => Culture.TwoLetterISOLanguageName == currentLanguage)
                    ?? SupportedLanguages[ColorPickerLanguage.English];
            }

            return SupportedLanguages.TryGetValue(language, out CultureInfo? culture)
                ? culture : SupportedLanguages[ColorPickerLanguage.English];
        }

        /// <summary>
        /// Gets the native display name of the specified culture.
        /// </summary>
        /// <param name="culture">The culture to retrieve the native name for.</param>
        /// <returns>The capitalized native name of the culture.</returns>
        private static string GetNativeLanguageName(CultureInfo culture)
        {
            return culture.TextInfo.ToTitleCase(culture.NativeName);
        }
    }
}