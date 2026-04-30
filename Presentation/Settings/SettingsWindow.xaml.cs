using System.Windows;
using System.Windows.Media.Animation;

namespace CursorTrail.Presentation.Settings;

public partial class SettingsWindow : Window
{
    public SettingsWindow()
    {
        InitializeComponent();
        Loaded += (s, e) => BeginStoryboard((Storyboard)Resources["FadeIn"]);
        MouseLeftButtonDown += (s, e) => DragMove();

        DataContextChanged += (s, e) =>
        {
            if (e.NewValue is SettingsViewModel vm)
            {
                vm.RequestClose += (sender, ok) =>
                {
                    DialogResult = ok;
                    Close();
                };
            }
        };
    }
}
