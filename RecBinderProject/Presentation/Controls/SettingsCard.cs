using System.Windows;

using System.Windows.Controls;


namespace RecBinderProject.Presentation.Controls
{
    public class SettingsCard : ContentControl
    {
        public static readonly DependencyProperty IconProperty = DependencyProperty.Register(nameof(Icon), typeof(string), typeof(SettingsCard));
        public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(nameof(Title), typeof(string), typeof(SettingsCard));

        public string? Icon
        {
            get => (string?)this.GetValue(IconProperty);
            set => this.SetValue(IconProperty, value);
        }

        public string? Title
        {
            get => (string?)this.GetValue(TitleProperty);
            set => this.SetValue(TitleProperty, value);
        }
    }
}
