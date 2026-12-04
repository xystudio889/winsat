using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Threading.Tasks;
using winsat.helpers;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace winsat.pages
{
    public sealed partial class DebugPage : Page
    {
        public DebugPage()
        {
            this.InitializeComponent();

            toggle_button.IsChecked = WindowsVersion.isWin11;
            version_text.Text = $"Build: {WindowsVersion.build}";
        }

        private void ToggleButton_Click(object sender, RoutedEventArgs e)
        {
            WindowsVersion.isWin11 = !WindowsVersion.isWin11;
        }
    }
}
