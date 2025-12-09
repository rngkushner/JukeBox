using JukeBox.Models;
using MediaLibrary.BusinessObjects;
using MP3Manager.JSONClient;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;

namespace MediaLibrary.Utilities
{
    public class HTMLHelper
    {
        public static string GenerateInPagePlaylist(TunesRequest request)
        {
            Dictionary<string, ExtendedFile> musicFiles = null;

            if (request == null || (string.IsNullOrEmpty(request.playlist) && string.IsNullOrEmpty(request.value)))
            {
                musicFiles = FileUtils.LoadDefaultLibrary();
            }
            else if (!string.IsNullOrEmpty(request.playlist))
            {
                musicFiles = FileUtils.LoadLibrary(request.playlist);
            }
            else if (!string.IsNullOrEmpty(request.value))
            {
                // musicFiles = FileUtils.SearchDefaultLibrary(request.value); // value = filename without .mp3
                musicFiles = Find(request.value.Replace(".mp3", ""), FileUtils.LoadDefaultLibrary());
            }

            StringBuilder sb = new StringBuilder();

            if (musicFiles != null)
            {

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
            }

            return sb.ToString();
        }

        public static Dictionary<string, ExtendedFile> Find(string songKey, Dictionary<string, ExtendedFile> media)
        {
            if (media.ContainsKey(songKey))
            {
                media.Add(songKey, media[songKey]);
            }

            return media;
        }

        public static string GetAIContent(string artist, string title)
        {

            JSONClient jsonClient = new JSONClient();
            var result = jsonClient.Search($"{artist} {title} trivia").Result;

            BraveAIResult braveResult = JsonConvert.DeserializeObject<BraveAIResult>(result);

            return JsonConvert.SerializeObject(braveResult);

        }
    }
}
