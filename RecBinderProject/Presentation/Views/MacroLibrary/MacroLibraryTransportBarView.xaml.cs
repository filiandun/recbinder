using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;


namespace RecBinderProject.Presentation.Views.MacroLibrary
{
    /// <summary>
    /// Interaction logic for MacroTransportBarView.xaml
    /// </summary>
    public partial class MacroLibraryTransportBarView : UserControl
    {
        public MacroLibraryTransportBarView()
        {
            InitializeComponent();
        }

        private void SpeedButton_Checked(object sender, RoutedEventArgs e) => this.SpeedPopup.IsOpen = true;
        private void SpeedButton_Unchecked(object sender, RoutedEventArgs e) => this.SpeedPopup.IsOpen = false;
        private void SpeedPopup_Closed(object sender, EventArgs e) => this.ResetButton(this.SpeedButton);

        private void LoopButton_Checked(object sender, RoutedEventArgs e) => this.LoopPopup.IsOpen = true;
        private void LoopButton_Unchecked(object sender, RoutedEventArgs e) => this.LoopPopup.IsOpen = false;
        private void LoopPopup_Closed(object sender, EventArgs e) => this.ResetButton(this.LoopButton);

        private void ResetButton(ToggleButton button)
        {
            bool isCursorOverButton = new Rect(button.RenderSize).Contains(Mouse.GetPosition(button));
            bool isLeftPressed = Mouse.LeftButton == MouseButtonState.Pressed;

            if (!(isCursorOverButton && isLeftPressed))
            {
                button.IsChecked = false;
            }
        }
    }
}
