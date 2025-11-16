using System;

namespace MediaLibrary.BusinessObjects
{
    public class ExtendedFile : File
    {
        public ExtendedFile(string name, string path) : base(name, path)
        {

        }
        public decimal FileSize { get; set; }
        public DateTime FileDate { get; set; }
        public int BitRate { get; set; }
        public string SongLength { get; set; }


    }
}