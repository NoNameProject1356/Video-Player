using Hugo_Ksennikovs_Video_Player.Models;
using Hugo_Ksennikovs_Video_Player.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Hugo_Ksennikovs_Video_Player.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly VideoCollection _videoCollection;
        private readonly PlayListCollection _playlistCollection;
        //private readonly LocalizationService _localizationService;
        public ObservableCollection<Playlist> Playlists => _playlistCollection.Playlists;

        private object _currentViewModel;
        public object CurrentViewModel
        {
            get { return _currentViewModel; }
            set
            {
                SetProperty(ref _currentViewModel, value);
            }
        }

        public MediaViewModel MediaVM { get; }
        public PlayerViewModel PlayerVM { get; }
        public RelayCommand SettingsVM { get; }
        public RelayCommand SetMediaViewModel { get; }
        public RelayCommand SetSettingsViewModel { get; }
        public RelayCommand SetPlayerViewModel { get; }
        public RelayCommand PlayPlaylistCommand { get; }
        public RelayCommand ToggleFullscreenCommand { get; }
        public RelayCommand ShowVideoInfoCommand { get; }

        public MainViewModel()
        {
            _videoCollection = new VideoCollection();
            _playlistCollection = new PlayListCollection();


            MediaVM = new MediaViewModel(this, _videoCollection, _playlistCollection);
            PlayerVM = new PlayerViewModel(this, _playlistCollection);

            CurrentViewModel = MediaVM;

            SetMediaViewModel = new RelayCommand(_ =>
            {
                if (PlayerVM.MediaPlayer.IsPlaying)
                {
                    PlayerVM.MediaPlayer.Stop();
                }
                CurrentViewModel = MediaVM;
            });

            SetSettingsViewModel = new RelayCommand(_ =>
            {
                var vm = new SettingsViewModel(this, _videoCollection);
                var win = new SettingsView
                {
                    DataContext = vm,
                    Owner = Application.Current.MainWindow
                };
                win.ShowDialog();
            });

            SetPlayerViewModel = new RelayCommand(_ =>
            {
                CurrentViewModel = PlayerVM;

                if (PlayerVM.SelectedVideo != null)
                {
                    PlayerVM.Open(PlayerVM.SelectedVideo.Path);
                }
            });

            PlayPlaylistCommand = new RelayCommand(PlayPlaylist);

            ToggleFullscreenCommand = new RelayCommand(_ =>
            {
                Application.Current.MainWindow?.Dispatcher.Invoke(() =>
                {
                    ((MainWindow)Application.Current.MainWindow).ToggleFullscreen();
                });
            });

            ShowVideoInfoCommand = new RelayCommand(_ => ShowVideoInfo());
        }

        // Atskaņot video sarakstu
        private void PlayPlaylist(object parameter)
        {
            if (parameter is not Playlist playlist)
            {
                return;
            }

            if (playlist.Videos.Count == 0)
            {
                return;
            }

            var firstVideo = playlist.Videos[0];

            PlayerVM.SelectedVideo = firstVideo;
            PlayerVM.Open(firstVideo.Path);

            MediaVM.CurrentList = playlist.Videos;
            MediaVM.SelectedVideo = firstVideo;

            SetPlayerViewModel.Execute(null);
        }

        private void ShowVideoInfo()
        {
            if (MediaVM.SelectedVideo == null)
            {
                MessageBox.Show("Select a video first!", "Attention", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var tfile = TagLib.File.Create(MediaVM.SelectedVideo.Path);
            string format = tfile.Properties.MediaTypes.ToString();
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("Duration: " + tfile.Properties.Duration.ToString(@"hh\:mm\:ss"));

            if (tfile.Properties.MediaTypes.HasFlag(TagLib.MediaTypes.Audio))
            {
                sb.AppendLine("Audio bitrate: " + tfile.Properties.AudioBitrate);
                sb.AppendLine("Audio sample rate: " + tfile.Properties.AudioSampleRate);
                sb.AppendLine("Audio channel: " + (tfile.Properties.AudioChannels == 1 ? "Mono" : "Stereo"));
            }

            if (tfile.Properties.MediaTypes.HasFlag(TagLib.MediaTypes.Video))
            {
                sb.AppendLine($"Video resolution: {tfile.Properties.VideoWidth} x {tfile.Properties.VideoHeight}");
                sb.AppendLine($"Video format: {format}");
            }

            MessageBox.Show(sb.ToString(), "Properties");
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (Equals(field, value))
                return false;

            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}
