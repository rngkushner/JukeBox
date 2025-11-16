using System.Collections.Generic;

namespace MediaLibrary.Utilities
{
    public class Playlist
    {
        public Playlist()
        {
            List = new List<string>();
        }
        public string Name { get; set; }
        public List<string> List { get; set; }

        public bool SaveOrUpdate()
        {
            bool retn = true;

            FileUtils.SavePlaylist(Name, this);

            return retn;
        }
    }
}
