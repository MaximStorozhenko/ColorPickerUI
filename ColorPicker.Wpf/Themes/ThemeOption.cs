using ColorPickerUI.Enums;
using System.ComponentModel;
using System.Security.RightsManagement;

namespace ColorPickerUI.Themes
{
    /// <summary>
    /// Represents a theme option with a localized display name.
    /// </summary>
    public class ThemeOption : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Gets the theme identifier.
        /// </summary>
        public ColorPickerTheme Theme { get; }

        private string? displayName;

        /// <summary>
        /// Gets the localized display name of the theme.
        /// </summary>
        public string? DisplayName
        {
            get => displayName;
            private set
            {
                if (displayName == value) return;

                displayName = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(DisplayName)));
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ThemeOption"/> class.
        /// </summary>
        /// <param name="theme">The theme identifier.</param>
        /// <param name="displayName">The localized display name.</param>
        public ThemeOption(ColorPickerTheme theme, string displayName)
        {
            Theme = theme;
            DisplayName = displayName;
        }

        /// <summary>
        /// Updates the localized display name.
        /// </summary>
        /// <param name="displayName">The new display name.</param>
        internal void UpdateDisplayName(string displayName)
        {
            DisplayName = displayName;
        }
    }
}
