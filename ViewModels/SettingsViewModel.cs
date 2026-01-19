using Hugo_Ksennikovs_Video_Player.Models;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows;

namespace Hugo_Ksennikovs_Video_Player.ViewModels
{
    public class SettingsViewModel : INotifyPropertyChanged
    {

        public ObservableCollection<Video> VideoFaile { get; }
        public ObservableCollection<string> Languages { get; } = new ObservableCollection<string> { "English", "Latvian" };
        private readonly MainViewModel _main;
        private readonly VideoCollection _videoCollection;

        private string _selectedFolder;
        public string SelectedFolder
        {
            get { return _selectedFolder; }
            set
            {
                SetProperty(ref _selectedFolder, value);
            }
        }

        private bool _darkTheme;
        public bool DarkTheme
        {
            get { return _darkTheme; }
            set
            {
                if (SetProperty(ref _darkTheme, value))
                {
                    ApplyDarkTheme();
                }
            }
        }

        //private string _selectedLanguage;
        //public string SelectedLanguage
        //{
        //    get { return _selectedLanguage; }
        //    set
        //    {
        //        if (SetProperty(ref _selectedLanguage, value))
        //        {
        //            ChangeLanguage();
        //        }
        //    }
        //}

        public RelayCommand AddFolderCommand { get; }
        public RelayCommand ReScanFolderCommand { get; }

        public SettingsViewModel(MainViewModel main, VideoCollection videoCollection)
        {
            _main = main;
            _videoCollection = videoCollection;
            VideoFaile = videoCollection.VideoFile;
            //DarkTheme = false;
            AddFolderCommand = new RelayCommand(_ => AddFolder());
            ReScanFolderCommand = new RelayCommand(_ => ScanFolder());
        }
        //public ICommand ChangeLanguageCommand => _main.ChangeLanguageCommand;

        private void ImportFolder(string folder)
        {
            if (string.IsNullOrEmpty(folder) || !Directory.Exists(folder))
            {
                MessageBox.Show("Folder not found.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string[] files = Directory.GetFiles(folder, "*.*", SearchOption.AllDirectories);

            int added = 0;

            foreach (string file in files)
            {
                string extension = Path.GetExtension(file).ToLower();

                if (extension != ".mp4" && extension != ".avi" && extension != ".mkv")
                {
                    continue;
                }

                bool alreadyExists = false;

                foreach (var video in _videoCollection.VideoFile)
                {
                    if (string.Equals(video.Path, file, StringComparison.OrdinalIgnoreCase))
                    {
                        alreadyExists = true;
                        break;
                    }
                }

                if (alreadyExists)
                {
                    continue;
                }

                TimeSpan duration;

                try
                {
                    var tag = TagLib.File.Create(file);
                    duration = tag.Properties.Duration;
                }
                catch
                {
                    duration = TimeSpan.Zero;
                }

                _videoCollection.VideoFile.Add(new Video
                {
                    Path = file,
                    Title = Path.GetFileNameWithoutExtension(file),
                    Duration = duration
                });

                added++;
            }

            MessageBox.Show($"Added {added} new videos.", "Scan completed", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void AddFolder()
        {
            var dialog = new OpenFolderDialog()
            {
                Title = "Choose folder for videos!",
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Personal),
                Multiselect = false
            };

            if (dialog.ShowDialog() == true)
            {
                SelectedFolder = dialog.FolderName;
                ImportFolder(SelectedFolder);
            }
        }

        private void ScanFolder()
        {
            if (string.IsNullOrEmpty(SelectedFolder))
            {
                MessageBox.Show("No folder selected.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            ImportFolder(SelectedFolder);
        }

        private void ApplyDarkTheme()
        {
            var dict = new ResourceDictionary();

            if (DarkTheme)
            {
                dict.Source = new Uri("Themes/DarkTheme.xaml", UriKind.Relative);
            }
            else
            {
                dict.Source = new Uri("Themes/LightTheme.xaml", UriKind.Relative);
            }

            Application.Current.Resources.MergedDictionaries.Clear();
            Application.Current.Resources.MergedDictionaries.Add(dict);
        }


        //private void ChangeLanguage()
        //{
        //    if (SelectedLanguage == "English")
        //    {
        //        _main.ChangeLanguageCommand.Execute("en");
        //    }
        //    else if (SelectedLanguage == "Latvian")
        //    {
        //        _main.ChangeLanguageCommand.Execute("lv");
        //    }
        //}

        //private void ApplyDarkTheme()
        //{
        //    var dict = new ResourceDictionary();

        //    if (DarkTheme)
        //    {
        //        dict.Source = new Uri("Themes/DarkTheme.xaml", UriKind.Relative);
        //    }
        //    else
        //    {
        //        dict.Source = new Uri("Themes/LightTheme.xaml", UriKind.Relative);
        //    }

        //    Application.Current.Resources.MergedDictionaries.Clear();
        //    Application.Current.Resources.MergedDictionaries.Add(dict);
        //}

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
