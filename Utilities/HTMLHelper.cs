using MediaLibrary.BusinessObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaLibrary.Utilities
{
    public class HTMLHelper
    {
        public static string GenerateInPagePlaylist()
        {
            Dictionary<string, ExtendedFile> musicFiles = FileUtils.LoadDefaultLibrary();

            StringBuilder sb = new StringBuilder();

            foreach (string key in musicFiles.Keys)
            {

                var escapedKey = FileUtils.ConvertToBase64(key);

                sb.AppendLine(
                    $"allSongs.set(\"{escapedKey}\", {{ album: \"{musicFiles[key].Album}\", " +
                    $"artist: \"{musicFiles[key].Artist}\", " +
                    $"title: \"{musicFiles[key].Title}\"," +
                    $"date: \"{musicFiles[key].FileDate}\" }}" +
                    $");"
                );
            }

            return sb.ToString();
        }
    }
}
