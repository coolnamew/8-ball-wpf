using CommunityToolkit.Mvvm.ComponentModel;

using System.Windows;

namespace _8_ball_wpf
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainVM();
        }
        
    }
}