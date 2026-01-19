using Hugo_Ksennikovs_Video_Player.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Hugo_Ksennikovs_Video_Player.Views
{
    /// <summary>
    /// Interaction logic for SettingsView.xaml
    /// </summary>
    public partial class SettingsView : Window
    {
        public SettingsView()
        {
            InitializeComponent();
        }

        //private void LightTheme_Checked(object sender, RoutedEventArgs e)
        //{
        //    if (DataContext is SettingsViewModel vm)
        //    {
        //        vm.DarkTheme = false;
        //    }
        //}
    }
}
