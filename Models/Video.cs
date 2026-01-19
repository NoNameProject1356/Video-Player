using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hugo_Ksennikovs_Video_Player.Models
{
    public class Video : INotifyPropertyChanged
    {
        public string Title { get; set; }
        private TimeSpan _duration;
        public TimeSpan Duration
        {
            get { return _duration; }
            set
            {
                _duration = value;
                OnPropertyChanged(nameof(Duration));
                OnPropertyChanged(nameof(DurationFormatted));
            }
        }

        public string Path { get; set; }

        public string DurationFormatted
        {
            get
            {
                return Duration.ToString(@"hh\:mm\:ss");
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
