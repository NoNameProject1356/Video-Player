using Hugo_Ksennikovs_Video_Player.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hugo_Ksennikovs_Video_Player
{
    public class VideoCollection
    {
        public ObservableCollection<Video> VideoFile { get; set; } = new();
    }
}
