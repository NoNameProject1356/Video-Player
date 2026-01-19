using Hugo_Ksennikovs_Video_Player.ViewModels;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Hugo_Ksennikovs_Video_Player
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
            PreviewKeyDown += MainWindow_PreviewKeyDown;
        }

        private bool _isFullscreen = false;
        private WindowState _oldState;
        private WindowStyle _oldStyle;
        private ResizeMode _oldResizeMode;

        public void ToggleFullscreen()
        {
            if (!_isFullscreen)
            {
                _oldState = this.WindowState;
                _oldStyle = this.WindowStyle;
                _oldResizeMode = this.ResizeMode;

                this.WindowStyle = WindowStyle.None;
                this.ResizeMode = ResizeMode.NoResize;
                this.WindowState = WindowState.Maximized;

                _isFullscreen = true;
            }
            else
            {
                this.WindowStyle = _oldStyle;
                this.ResizeMode = _oldResizeMode;
                this.WindowState = _oldState;

                _isFullscreen = false;
            }
        }

        //public void ResizeToVideo(int videoWidth, int videoHeight)
        //{
        //    if (videoWidth <= 0 || videoHeight <= 0)
        //    {
        //        return;
        //    }

        //    double chromeHeight = this.ActualHeight - this.ActualHeight + this.ActualHeight;

        //    double extraWidth = this.Width - this.ActualWidth;
        //    double extraHeight = this.Height - this.ActualHeight;

        //    this.Width = videoWidth + extraWidth;
        //    this.Height = videoHeight + extraHeight + 100;
        //}

        private void MainWindow_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            var vm = DataContext as MainViewModel;
            if (vm == null) return;

            switch (e.Key)
            {
                case Key.Space:
                    vm.PlayerVM.PauseVideoCommand.Execute(null);
                    e.Handled = true;
                    break;

                case Key.Left:
                    vm.PlayerVM.SeekBackwardCommand.Execute(null);
                    e.Handled = true;
                    break;

                case Key.Right:
                    vm.PlayerVM.SeekForwardCommand.Execute(null);
                    e.Handled = true;
                    break;

                case Key.Up:
                    vm.PlayerVM.VolumeUpCommand.Execute(null);
                    e.Handled = true;
                    break;

                case Key.Down:
                    vm.PlayerVM.VolumeDownCommand.Execute(null);
                    e.Handled = true;
                    break;

                case Key.F:
                    vm.ToggleFullscreenCommand.Execute(null);
                    e.Handled = true;
                    break;
            }
        }
    }
}