using Hugo_Ksennikovs_Video_Player.Models;
using LibVLCSharp.Shared;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using Microsoft.VisualBasic;
using System.IO; //чё это

namespace Hugo_Ksennikovs_Video_Player.ViewModels
{
    public class MediaViewModel : INotifyPropertyChanged
    {
        private readonly MainViewModel _main;
        private readonly VideoCollection _videoCollection;
        private readonly PlayListCollection _playlistCollection;
        private readonly LibVLC _libVLC;

        public MediaViewModel(MainViewModel main, VideoCollection videoCollection, PlayListCollection playListCollection)
        {

            _main = main;
            _videoCollection = videoCollection;
            _playlistCollection = playListCollection;

            VideoFaile = videoCollection.VideoFile;
            Playlists = playListCollection.Playlists;
            CurrentList = VideoFaile;

            ShowVideoListCommand = new RelayCommand(_ =>
            {
                // Pārslēdzamies uz video sarakstu
                CurrentMediaMode = MediaMode.VideoList;
                CurrentList = VideoFaile;
            });

            ShowPlayListCommand = new RelayCommand(_ =>
            {
                // Tīram jaunu pleilistu
                SelectedPlaylist = null;
                Playlist.Clear();

                CurrentMediaMode = MediaMode.Playlist;
                CurrentList = Playlist;
            });

            AddVideoCommand = new RelayCommand(_ => AddVideo());
            DeleteVideoCommand = new RelayCommand(_ => DeleteVideo());
            PlayVideoCommand = new RelayCommand(_ => PlayVideo());
            CreatePlaylistCommand = new RelayCommand(_ => CreatePlaylist());
            DeletePlaylistCommand = new RelayCommand(_ => DeletePlaylist());
            SavePlaylistsCommand = new RelayCommand(_ => SavePlaylist());
            LoadPlaylistsCommand = new RelayCommand(_ => LoadPlaylist());
            RenamePlaylistCommand = new RelayCommand(_ => RenamePlaylist());
        }

        public enum MediaMode
        {
            VideoList,
            Playlist
        }

        public ObservableCollection<string> SortModes { get; } =
    new ObservableCollection<string>
    {
        "No sorting",
        "Title (Asc)",
        "Title (Desc)",
        "Duration (Asc)",
        "Duration (Desc)",
        "Path (Asc)",
        "Path (Desc)"
    };

        private MediaMode _currentMediaMode = MediaMode.VideoList;
        public MediaMode CurrentMediaMode
        {
            get { return _currentMediaMode; }
            set
            {
                SetProperty(ref _currentMediaMode, value);
            }
        }

        private ObservableCollection<Video> _currentlist;
        public ObservableCollection<Video> CurrentList
        {
            get { return _currentlist; }
            set
            {
                SetProperty(ref _currentlist, value);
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

        private string _playlistName;
        public string PlaylistName
        {
            get { return _playlistName; }
            set
            {
                SetProperty(ref _playlistName, value);
            }
        }

        private Playlist _selectedPlaylist;
        public Playlist SelectedPlaylist
        {
            get { return _selectedPlaylist; }
            set
            {
                SetProperty(ref _selectedPlaylist, value);
                ShowSelectedPlaylistVideos();
            }
        }

        private string _searchText;
        public string SearchText
        {
            get { return _searchText; }
            set
            {
                if (SetProperty(ref _searchText, value))
                {
                    SearchVideo();
                }
            }
        }

        private string _selectedSortMode = "No sorting";

        public string SelectedSortMode
        {
            get { return _selectedSortMode; }
            set
            {
                if (SetProperty(ref _selectedSortMode, value))
                {
                    ApplySorting();
                }
            }
        }

        public ObservableCollection<Video> VideoFaile { get; }
        public ObservableCollection<Playlist> Playlists { get; }
        public ObservableCollection<Video> Playlist { get; } = new ObservableCollection<Video>();

        public RelayCommand PlayVideoCommand { get; }
        public RelayCommand DeleteVideoCommand { get; }
        public RelayCommand ShowVideoListCommand { get; }
        public RelayCommand ShowPlayListCommand { get; }
        public RelayCommand CreatePlaylistCommand { get; }
        public RelayCommand DeletePlaylistCommand { get; }
        public RelayCommand SavePlaylistsCommand { get; }
        public RelayCommand LoadPlaylistsCommand { get; }
        public RelayCommand RenamePlaylistCommand { get; }
        public RelayCommand AddVideoCommand { get; }

        private TimeSpan GetVideoDuration(string path)
        {
            try
            {
                var file = TagLib.File.Create(path);
                return file.Properties.Duration;
            }
            catch
            {
                return TimeSpan.Zero;
            }
        }

        private void AddFilesInternal(string[] files)
        {
            bool hadDuplicates = false;
            int added = 0;

            // Запоминаем файлы, которые уже есть в списке
            List<string> existingPaths = new List<string>();

            foreach (var v in CurrentList)
            {
                existingPaths.Add(v.Path);
            }

            foreach (string filePath in files)
            {
                string extension = Path.GetExtension(filePath).ToLower();

                if (extension != ".mp4" && extension != ".avi" && extension != ".mkv")
                {
                    continue;
                }

                bool alreadyExists = false;

                foreach (var path in existingPaths)
                {
                    if (path == filePath)
                    {
                        alreadyExists = true;
                        break;
                    }
                }

                if (alreadyExists)
                {
                    hadDuplicates = true;
                    continue;
                }

                TimeSpan duration = GetVideoDuration(filePath);

                var video = new Video
                {
                    Path = filePath,
                    Title = Path.GetFileNameWithoutExtension(filePath),
                    Duration = duration
                };

                CurrentList.Add(video);
                existingPaths.Add(filePath); // <-- ВАЖНО: добавляем в список известных
                added++;
            }

            if (hadDuplicates)
            {
                MessageBox.Show(
                    "Some files were skipped because they already exist in the list.",
                    "Duplicates",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }

            if (added == 0 && !hadDuplicates)
            {
                MessageBox.Show(
                    "No supported video files were added.",
                    "Info",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }

        private void AddVideo()
        {
            var dialog = new OpenFileDialog();
            dialog.Filter = "Video files|*.mp4;*.avi;*.mkv|All files|*.*";
            dialog.Multiselect = true;

            if (dialog.ShowDialog() == true)
            {
                AddFilesInternal(dialog.FileNames);
            }
        }

        public void AddFilesFromDrop(string[] files)
        {
            AddFilesInternal(files);
        }


        //private void DeleteVideo()
        //{
        //    if (SelectedVideo == null)
        //    {
        //        MessageBox.Show("Please choose video to delete", "Error", MessageBoxButton.OK, MessageBoxImage.Exclamation);
        //        return;
        //    }

        //    var toDelete = SelectedVideo;

        //    if (_main.PlayerVM.SelectedVideo == toDelete)
        //    {
        //        _main.PlayerVM.MediaPlayer.Stop();
        //        _main.PlayerVM.MediaPlayer.Media?.Dispose();
        //        _main.PlayerVM.MediaPlayer.Media = null;
        //        _main.PlayerVM.SelectedVideo = null;
        //    }

        //    CurrentList.Remove(toDelete);
        //    SelectedVideo = null;
        //}

        private void DeleteVideo()
        {
            if (SelectedVideo == null)
            {
                MessageBox.Show("Please choose video to delete");
                return;
            }

            var toDelete = SelectedVideo;

            bool wasPlayingThis = (_main.PlayerVM.SelectedVideo == toDelete);

            int index = CurrentList.IndexOf(toDelete);

            CurrentList.Remove(toDelete);

            if (wasPlayingThis)
            {
                _main.PlayerVM.StopVideo();
                _main.PlayerVM.SelectedVideo = null;

                if (CurrentList.Count > 0)
                {
                    if (index >= CurrentList.Count)
                        index = CurrentList.Count - 1;

                    var newVideo = CurrentList[index];

                    // ⚠️ ТОЛЬКО ВЫБИРАЕМ, НЕ ЗАПУСКАЕМ
                    _main.PlayerVM.SelectedVideo = newVideo;
                }
            }

            SelectedVideo = null;
        }



        private void PlayVideo()
        {
            if (SelectedVideo == null)
            {
                MessageBox.Show("Please select a video!", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _main.PlayerVM.SelectedVideo = SelectedVideo;
            _main.PlayerVM.Open(SelectedVideo.Path);
            _main.SetPlayerViewModel.Execute(null);
        }

        private void CreatePlaylist()
        {
            if (Playlist.Count == 0)
            {
                MessageBox.Show("Playlist is empty.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string name = Interaction.InputBox("Enter playlist name:", "New Playlist", "My Playlist");

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Name cannot be empty.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Playlist newPl = new Playlist();
            newPl.Name = name;
            newPl.Videos = new ObservableCollection<Video>(Playlist);

            Playlists.Add(newPl);

            Playlist.Clear();
            PlaylistName = "";

            MessageBox.Show("Playlist created!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ShowSelectedPlaylistVideos()
        {
            Playlist.Clear();

            if (SelectedPlaylist == null)
            {
                return;
            }

            foreach (var v in SelectedPlaylist.Videos)
            {
                Playlist.Add(v);
            }

            CurrentMediaMode = MediaMode.Playlist;
            CurrentList = Playlist;
            PlaylistName = SelectedPlaylist.Name;
        }

        private void DeletePlaylist()
        {
            if (SelectedPlaylist == null)
            {
                MessageBox.Show("Select a playlist to delete.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Playlists.Remove(SelectedPlaylist);
        }

        private void SearchVideo()
        {
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                CurrentList = new ObservableCollection<Video>(VideoFaile);
                return;
            }

            var filtered = new ObservableCollection<Video>();

            foreach (var video in VideoFaile)
            {
                if (video.Title != null)
                {
                    if (video.Title.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        filtered.Add(video);
                    }
                }
            }

            CurrentList = filtered;
        }

        private void SavePlaylist()
        {
            if (SelectedPlaylist == null)
            {
                MessageBox.Show("No playlist selected.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var dialog = new SaveFileDialog();
            dialog.Filter = "JSON files (*.json)|*.json";
            dialog.FileName = SelectedPlaylist.Name + ".json";

            if (dialog.ShowDialog() == true)
            {
                string json = JsonSerializer.Serialize(SelectedPlaylist);
                File.WriteAllText(dialog.FileName, json);
                MessageBox.Show("Playlist saved!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void LoadPlaylist()
        {
            var dialog = new OpenFileDialog();
            dialog.Filter = "JSON files (*.json)|*.json";

            if (dialog.ShowDialog() == true)
            {
                string json = File.ReadAllText(dialog.FileName);
                Playlist loaded = JsonSerializer.Deserialize<Playlist>(json);

                if (loaded != null)
                {
                    Playlists.Add(loaded);
                    MessageBox.Show("Playlist loaded!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        private void RenamePlaylist()
        {
            if (SelectedPlaylist == null)
            {
                MessageBox.Show("Select a playlist!", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string name = Interaction.InputBox("Enter new name:", "Rename Playlist", SelectedPlaylist.Name);

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Name cannot be empty.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            SelectedPlaylist.Name = name;
            MessageBox.Show("Playlist renamed!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private bool _sortAscending = true;

        private void ApplySorting()
        {
            if (CurrentList == null || CurrentList.Count == 0)
            {
                return;
            }

            if (SelectedSortMode == "No sorting")
            {
                return;
            }

            List<Video> list = new List<Video>();

            foreach (var v in CurrentList)
            {
                list.Add(v);
            }

            if (SelectedSortMode == "Title (Asc)")
            {
                list.Sort(CompareByTitle);
            }
            else if (SelectedSortMode == "Title (Desc)")
            {
                list.Sort(CompareByTitle);
                list.Reverse();
            }
            else if (SelectedSortMode == "Duration (Asc)")
            {
                list.Sort(CompareByDuration);
            }
            else if (SelectedSortMode == "Duration (Desc)")
            {
                list.Sort(CompareByDuration);
                list.Reverse();
            }
            else if (SelectedSortMode == "Path (Asc)")
            {
                list.Sort(CompareByPath);
            }
            else if (SelectedSortMode == "Path (Desc)")
            {
                list.Sort(CompareByPath);
                list.Reverse();
            }

            CurrentList = new ObservableCollection<Video>(list);
        }

        private int CompareByTitle(Video a, Video b)
        {
            return string.Compare(a.Title, b.Title, StringComparison.OrdinalIgnoreCase);
        }

        private int CompareByDuration(Video a, Video b)
        {
            return a.Duration.CompareTo(b.Duration);
        }

        private int CompareByPath(Video a, Video b)
        {
            return string.Compare(a.Path, b.Path, StringComparison.OrdinalIgnoreCase);
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string name = null)
        {
            if (Equals(field, value))
                return false;

            field = value;
            OnPropertyChanged(name);
            return true;
        }
    }
}
