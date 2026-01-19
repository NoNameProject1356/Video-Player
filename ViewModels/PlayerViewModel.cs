using Hugo_Ksennikovs_Video_Player.Models;
using LibVLCSharp.Shared;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Threading;
using System.Windows;

namespace Hugo_Ksennikovs_Video_Player.ViewModels
{
    public class PlayerViewModel : INotifyPropertyChanged
    {
        private readonly MainViewModel _main;
        private readonly PlayListCollection _playlistCollection;
        public ObservableCollection<Playlist> Playlists => _playlistCollection.Playlists;
        public MediaPlayer MediaPlayer { get; }
        private readonly LibVLC _libVLC;
        public LibVLC LibVLC => _libVLC;

        DispatcherTimer _timer;

        public PlayerViewModel(MainViewModel main, PlayListCollection playlistCollection)
        {
            Core.Initialize();

            _libVLC = new LibVLC();
            MediaPlayer = new MediaPlayer(_libVLC);

            MediaPlayer.EndReached += MediaPlayer_EndReached;

            _main = main;

            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(100)
            };

            _timer.Tick += (s, e) =>
            {
                if (MediaPlayer?.Media != null && !IsSeeking)
                {
                    TotalTime = MediaPlayer.Length;
                    CurrentTime = MediaPlayer.Time;

                    OnPropertyChanged(nameof(TotalTimeFormatted));
                    OnPropertyChanged(nameof(CurrentTimeFormatted));
                }
            };

            _timer.Start();

            SeekCommand = new RelayCommand(_ => {
                if (MediaPlayer?.Media != null)
                {
                    MediaPlayer.Time = CurrentTime;
                }
            });


            BackCommand = new RelayCommand(_ => _main.SetMediaViewModel.Execute(null));

            PauseVideoCommand = new RelayCommand(_ => PauseVideo());
            _playlistCollection = playlistCollection;

            VolumeControl = 50;

            MuteVideoCommand = new RelayCommand(_ =>
            {
                Muted = !Muted;
            });

            StopVideoCommand = new RelayCommand(_ => StopVideo());

            NextVideoCommand = new RelayCommand(_ => PlayNextVideo());
            PreviusVideoCommand = new RelayCommand(_ => PreviusNextVideo());

            BeginSeekCommand = new RelayCommand(_ => IsSeeking = true);

            EndSeekCommand = new RelayCommand(_ => IsSeeking = false);

            RepeateVideo = new RelayCommand(_ =>
            {
                CurrentPlaybackMode = PlaybackMode.RepeatVideo;
            });

            PlayNextVideos = new RelayCommand(_ =>
            {
                CurrentPlaybackMode = PlaybackMode.NextVideo;
            });

            PlayRandomVideos = new RelayCommand(_ =>
            {
                CurrentPlaybackMode = PlaybackMode.RandomVideo;
            });

            SeekForwardCommand = new RelayCommand(_ => SeekBy(5000));
            SeekBackwardCommand = new RelayCommand(_ => SeekBy(-5000));

            VolumeUpCommand = new RelayCommand(_ =>
            {
                VolumeControl = Math.Min(100, VolumeControl + 5);
            });

            VolumeDownCommand = new RelayCommand(_ =>
            {
                VolumeControl = Math.Max(0, VolumeControl - 5);
            });
        }

        private void MediaPlayer_EndReached(object? sender, EventArgs e)
        {
            ThreadPool.QueueUserWorkItem(_ =>
            {
                Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                {

                    if (CurrentPlaybackMode == PlaybackMode.Normal)
                    {
                        StopVideo();
                    }
                    else if (CurrentPlaybackMode == PlaybackMode.RepeatVideo)
                    {
                        Open(SelectedVideo.Path);
                    }
                    else if (CurrentPlaybackMode == PlaybackMode.NextVideo)
                    {
                        PlayNextVideo();
                    }
                    else if (CurrentPlaybackMode == PlaybackMode.RandomVideo)
                    {
                        PlayRandomVideo();
                    }
                    else
                    {
                        MediaPlayer.Stop();
                    }
                }));
            });
        }

        private bool _isPlaying;
        public bool IsPlaying
        {
            get { return _isPlaying; }
            set
            {
                SetProperty(ref _isPlaying, value);
            }
        }

        private Video _selectedVideo;
        public Video SelectedVideo
        {
            get { return _selectedVideo; }
            set
            {
                SetProperty(ref _selectedVideo, value);
            }
        }

        private int _volumeControl;
        public int VolumeControl
        {
            get { return _volumeControl; }
            set
            {
                if (SetProperty(ref _volumeControl, value))
                {
                    MediaPlayer.Volume = value;
                }
            }
        }

        private bool _muted;
        public bool Muted
        {
            get { return _muted; }
            set
            {
                if (SetProperty(ref _muted, value))
                {
                    MediaPlayer.Mute = value;
                }
            }
        }

        private int _selectedSpeed;
        public int SelectedSpeed
        {
            get { return _selectedSpeed; }
            set
            {
                if (SetProperty(ref _selectedSpeed, value))
                {
                    SpeedVideo(value);
                }
            }
        }

        private Playlist _selectedPlaylist;
        public Playlist SelectedPlaylist
        {
            get { return _selectedPlaylist; }
            set
            {
                if (SetProperty(ref _selectedPlaylist, value))
                {
                    LoadPlaylist();
                }
            }
        }

        private long _currentTime;
        public long CurrentTime
        {
            get { return _currentTime; }
            set
            {
                SetProperty(ref _currentTime, value);
            }
        }

        private long _totalTime;
        public long TotalTime
        {
            get { return _totalTime; }
            set
            {
                SetProperty(ref _totalTime, value);
            }
        }

        private bool _isSeeking;
        public bool IsSeeking
        {
            get { return _isSeeking; }
            set
            {
                SetProperty(ref _isSeeking, value);
            }
        }

        public enum PlaybackMode
        {
            Normal,
            RepeatVideo,
            NextVideo,
            RandomVideo
        }

        private PlaybackMode _playbackMode;

        public PlaybackMode CurrentPlaybackMode
        {
            get { return _playbackMode; }
            set
            {
                SetProperty(ref _playbackMode, value);
            }
        }

        public Array PlaybackModes => Enum.GetValues(typeof(PlaybackMode));

        //public bool IsRepeatMode
        //{
        //    get { return CurrentPlaybackMode == PlaybackMode.RepeatVideo; }
        //    set
        //    {
        //        if (value)
        //        {
        //            CurrentPlaybackMode = PlaybackMode.RepeatVideo;
        //        }
        //        else
        //        {
        //            CurrentPlaybackMode = PlaybackMode.Stop;
        //        }
        //    }
        //}

        //public bool IsNextMode
        //{
        //    get { return CurrentPlaybackMode == PlaybackMode.NextVideo; }
        //    set
        //    {
        //        if (value)
        //        {
        //            CurrentPlaybackMode = PlaybackMode.NextVideo;
        //        }
        //    }
        //}

        //public bool IsRandomMode
        //{
        //    get { return CurrentPlaybackMode == PlaybackMode.RandomVideo; }
        //    set
        //    {
        //        if (value)
        //        {
        //            CurrentPlaybackMode = PlaybackMode.RandomVideo;
        //        }
        //    }
        //}

        private string? _lastVideoPath; // Для сохранения и воспроизведения последнего видео

        public RelayCommand BeginSeekCommand { get; }
        public RelayCommand EndSeekCommand { get; }



        public RelayCommand BackCommand { get; }
        public RelayCommand PauseVideoCommand { get; }

        public RelayCommand NextVideoCommand { get; }
        public RelayCommand PreviusVideoCommand { get; }
        public RelayCommand MuteVideoCommand { get; }
        public RelayCommand StopVideoCommand { get; }
        public RelayCommand SeekCommand { get; }
        public RelayCommand RepeateVideo { get; }
        public RelayCommand PlayNextVideos { get; }
        public RelayCommand PlayRandomVideos { get; }

        // Биндинги кнопок клавы(управление клавиатурой)
        public RelayCommand SeekForwardCommand { get; }
        public RelayCommand SeekBackwardCommand { get; }
        public RelayCommand VolumeUpCommand { get; }
        public RelayCommand VolumeDownCommand { get; }

        public async void Open(string path)
        {
            MediaPlayer.Stop();
            MediaPlayer.Media?.Dispose();

            await Task.Delay(100);

            var media = new Media(_libVLC, path, FromType.FromPath);
            MediaPlayer.Media = media;
            MediaPlayer.Play();

            //ResizeWindowToVideo(path);
        }

        private void PauseVideo()
        {
            if (MediaPlayer.Media == null)
            {
                if (SelectedVideo != null)
                {
                    Open(SelectedVideo.Path);
                }
                return;
            }

            if (MediaPlayer.IsPlaying)
            {
                MediaPlayer.Pause();
                IsPlaying = false;
            }
            else
            {
                MediaPlayer.Play();
                IsPlaying = true;
            }
        }

        public void StopVideo()
        {
            MediaPlayer.Stop();
        }

        public void PlayNextVideo()
        {
            var list = _main.MediaVM.CurrentList;

            if (SelectedVideo == null || list == null || list.Count == 0)
            {
                return;
            }

            int index = list.IndexOf(SelectedVideo);

            if (index < list.Count - 1)
            {
                SelectedVideo = list[index + 1];
            }
            else
            {
                SelectedVideo = list[0];
            }
            Open(SelectedVideo.Path);
        }

        private void PreviusNextVideo()
        {
            var list = _main.MediaVM.CurrentList;
            if (SelectedVideo == null || list.Count == 0)
            {
                return;
            }

            int index = list.IndexOf(SelectedVideo);

            if (index > 0)
            {
                SelectedVideo = list[index - 1];
            }
            else
            {
                SelectedVideo = list[list.Count - 1];
            }

            _main.PlayerVM.Open(SelectedVideo.Path);
            _main.SetPlayerViewModel.Execute(null);
        }

        private void SpeedVideo(int index)
        {
            switch (index)
            {
                case 0:
                    MediaPlayer.SetRate(0.5f);
                    break;
                case 1:
                    MediaPlayer.SetRate(0.75f);
                    break;
                case 2:
                    MediaPlayer.SetRate(1f);
                    break;
                case 3:
                    MediaPlayer.SetRate(1.5f);
                    break;
                case 4:
                    break;
                case 5:
                    MediaPlayer.SetRate(1.75f);
                    break;
                case 6:
                    MediaPlayer.SetRate(2f);
                    break;
            }
        }

        private void LoadPlaylist()
        {
            if (SelectedPlaylist == null || SelectedPlaylist.Videos.Count == 0)
            {
                MessageBox.Show("No playlists in the file!", "No playlist", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var firstVideo = SelectedPlaylist.Videos[0];
            Open(firstVideo.Path);

            _main.MediaVM.CurrentList = SelectedPlaylist.Videos;
            _main.MediaVM.SelectedVideo = firstVideo;
        }

        private void PlayRandomVideo()
        {
            if (_main.MediaVM.CurrentList == null || _main.MediaVM.CurrentList.Count == 0)
            {
                MediaPlayer.Stop();
                return;
            }

            var random = new Random();
            int index = random.Next(_main.MediaVM.CurrentList.Count);

            var next = _main.MediaVM.CurrentList[index];

            _main.MediaVM.SelectedVideo = next;
            SelectedVideo = next;

            Open(next.Path);
        }

        public string CurrentTimeFormatted
        {
            get
            {
                return FormatTime(CurrentTime);
            }
        }

        public string TotalTimeFormatted
        {
            get
            {
                return FormatTime(TotalTime);
            }
        }

        private string FormatTime(long timeMs)
        {
            if (timeMs <= 0)
            {
                return "00:00";
            }

            TimeSpan time = TimeSpan.FromMilliseconds(timeMs);

            if (time.TotalHours >= 1)
            {
                return time.ToString(@"hh\:mm\:ss");
            }
            else
            {
                return time.ToString(@"mm\:ss");
            }
        }

        private void SeekBy(long deltaMs)
        {
            if (MediaPlayer == null || MediaPlayer.Media == null)
            {
                return;
            }

            long newTime = MediaPlayer.Time + deltaMs;

            if (newTime < 0) newTime = 0;
            if (newTime > MediaPlayer.Length) newTime = MediaPlayer.Length;

            MediaPlayer.Time = newTime;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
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
