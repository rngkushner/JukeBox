
using MediaLibrary.BusinessObjects;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Configuration;
using File = MediaLibrary.BusinessObjects.File;

namespace MediaLibrary.Utilities
{

    public enum FileType
    {
        PlayList = 1,
        Library
    }
       
    public static class FileUtils
    {
        private const string MP3FilePattern = @"^[0-9]{2}\s{1}.+mp3";
        private static readonly Regex mp3PatternFinder = new Regex(MP3FilePattern);
        private const string FILES_PATH = "~/LibraryFiles/";

#if DEBUG
         private const string MEDIA_PATH = @"C:\Users\rngku\Music\";
#else
        private const string MEDIA_PATH = "~/Music/";
#endif  

        public static void Transform(Dictionary<string, File> fileList)
        {
            //The intention here is  to create a soundex that will make fuzzy matches. Maybe it can be used 
            //to clean up funky file names on the hard drive if that's what the user desires. 
            Regex rxLeadingNumbersAndNoise = new Regex(@"^[^a-zA-Z]+");
            Regex rxSymbols = new Regex(@"[^\w\d]");
            Regex rxSpaces = new Regex(@"\s+");

            foreach (string key in fileList.Keys)
            {
                string fileName = fileList[key].FileName;

                //do filename clean up. 
                //1 remove leading numbers
                fileName = rxLeadingNumbersAndNoise.Replace(fileName, "");

                //2 remove symbols (_, -, etc.) replace with space
                fileName = rxSymbols.Replace(fileName, " ");
                fileName = fileName.Replace("_", " ");

                //3 remove more than one space
                fileName = rxSpaces.Replace(fileName, " ");

                //4 remove file extension
                fileName = fileName.Replace("mp3", "");

                //5 remove artist name
                                
                fileList[key].SoundexTag = fileName;
            }
        }

        public static bool FilePatternMatches(string input)
        {
            return mp3PatternFinder.IsMatch(input);
        }

        public static List<KeyValuePair<string, string>> FindPotentialMatches(Dictionary<string, File> fileList)
        {
            //1 maybe run through Soundex
            return null;
        }

        public static byte[] GetFileAsByteArray(string key, Dictionary<string, ExtendedFile> musicList)
        {
            //check for files' existence in musicList. Most likely illegal characters screwing up find.
            if(!musicList.ContainsKey(key))
            {
                return null;
            }
            Stream stream = System.IO.File.OpenRead(MediaPath(musicList[key].Paths[0]));

            MemoryStream sr = new MemoryStream();
            stream.CopyTo(sr);

            byte[] bytes = sr.ToArray();

            stream.Close();
            sr.Close();
            stream.Dispose();
            sr.Dispose();

            return bytes;
        }

        public static string GetSongFileAsBase64String(string key, Dictionary<string, File> musicList)
        {
            Stream stream = System.IO.File.OpenRead(MediaPath(musicList[key].Paths[0]));

            MemoryStream sr = new MemoryStream();
            stream.CopyTo(sr);

            byte[] bytes = sr.ToArray();

            stream.Close();
            sr.Close();
            stream.Dispose();
            sr.Dispose();

            return Convert.ToBase64String(bytes);
        }

        public static Playlist GetPlaylist(string playlistName)
        {
            var fileContent = Read(FilesPath($"playlist_{playlistName}.json"));
            if(fileContent != null)
            {
                return JsonConvert.DeserializeObject<Playlist>(fileContent);
            }

            return new Playlist();
            
        }
        public static List<string> GetFileList(FileType fileType)
        {            

            if (fileType == FileType.PlayList)
            {
                var retn = new List<string>();

                foreach (var fileName in Directory.GetFiles(FilesPath(), "playlist_*.json"))
                {
                    var newFileName = Path.GetFileNameWithoutExtension(fileName);

                    retn.Add(newFileName.Replace("playlist_", ""));
                }

                return retn;

            }
            else if(fileType == FileType.Library)
            {
                var retn = new List<string>();

                foreach(var fileName in Directory.GetFiles(FilesPath(), "lib_*.json"))
                {
                    var newFileName = Path.GetFileNameWithoutExtension(fileName);

                    if(!newFileName.StartsWith("playlist_"))
                    {
                        retn.Add(newFileName);
                    }
                }

                return retn;
            }
            return null;
        }

        public static Dictionary<string, ExtendedFile> LoadLibrary(string libraryName)
        {
            if(!String.IsNullOrEmpty(libraryName) && libraryName == "Default Library")
            {
                libraryName = "default_";
            }

            string[] files = Directory.GetFiles(FilesPath(), "lib_" + libraryName + ".json");
            if (files.Length > 0)
            {
                return JsonConvert.DeserializeObject<Dictionary<string, ExtendedFile>>(Read(files[0]));
            }

            return null;
        }
        public static Dictionary<string, ExtendedFile> LoadDefaultLibrary()
        {
            string [] files = Directory.GetFiles(FilesPath(), "lib_default_.json");
            if(files.Length > 0)
            {
                return JsonConvert.DeserializeObject<Dictionary<string, ExtendedFile>>(Read(files[0]));
            }
            return null;
        }

        public static List<File> GetDefaultLibraryArray()
        {
            string[] files = Directory.GetFiles(FilesPath(), "lib_default_.json");
            if (files.Length > 0)
            {
                var dict = JsonConvert.DeserializeObject<Dictionary<string, File>>(Read(files[0]));
                return dict.Select(f => f.Value).ToList<File>();
            }
            return null;
        }

        /// <summary>
        /// Gets Tuner data (this includes the nuke list)
        /// </summary>
        /// <returns></returns>
        public static string FetchTunerData()
        {
            var tunerData = Read("tunerdata.json");

            if(string.IsNullOrEmpty(tunerData))
            {
                tunerData = "{}";
            }

            return tunerData;
        }

        public static void SaveCrawl(string name, Dictionary<string, File> crawlResults)
        {
            Write("lib_" + name + ".json", crawlResults);
        }
        public static void SavePlaylist(string playlistName, Playlist playlist)
        {
            Write("playlist_" + playlistName + ".json", playlist);
        }

        public static void SaveTunerData(TunerData tunerData)
        {
            Write("tunerdata.json", tunerData);
        }

       /// <summary>
        /// Saves the JSON result from Spotify by ALBUM
        /// </summary>
        /// <param name="artistId"></param>
        /// <param name="json"></param>
        public static string FetchSpotifyMeta(string artistId)
        {
            var fileName = "spotify_" + ConvertToBase64(artistId) + ".json";
            if (System.IO.File.Exists(FilesPath(fileName)))
            {
                return Read(FilesPath(fileName));
            }

            return string.Empty;
        }

        public static void DeletePlaylist(string playlistId)
        {
            playlistId = playlistId.Split('_')[1];
            DeleteFile(FilesPath($"playlist_{playlistId}.json"));
        }

        public static void DeleteFile(string fileName)
        {
            if(System.IO.File.Exists(fileName))
            {
                System.IO.File.Delete(fileName);
            }
        }
        public static string ConvertToBase64(string input)
        {
            return Convert.ToBase64String(Encoding.UTF8.GetBytes(input));
        }

        public static string ConvertFromBase64(string input)
        {
            return Encoding.UTF8.GetString(Convert.FromBase64String(input));
        }

        private static string Read(string fileName)
        {
            if(FileExists(fileName))
            {
                using (StreamReader sr = new StreamReader(FilesPath(fileName)))
                {
                    return sr.ReadToEnd();
                }
            }

            return string.Empty;
        }
        private static void Write(string fileName, object serializableObj)
        {
            using(StreamWriter sw = new StreamWriter(FilesPath(fileName)))
            {
                sw.Write(JsonConvert.SerializeObject(serializableObj));                
                sw.Flush();
            }
        }

        private static void WriteBinary(string path, byte[] content)
        {
            System.IO.File.WriteAllBytes(path, content);
        }

        private static string FilesPath(string file)
        {
            return Path.Combine(HttpContext.Current.Server.MapPath(FILES_PATH), file);
        }

        private static string FilesPath()
        {
            return HttpContext.Current.Server.MapPath(FILES_PATH);
        }

        private static bool FileExists(string file)
        {
            var fullPath = Path.Combine(HttpContext.Current.Server.MapPath(FILES_PATH), file);
            return System.IO.File.Exists(fullPath);
        }

        private static string MediaPath(string file)
        {
            var musicPath = WebConfigurationManager.AppSettings["MusicPath"];

            if (musicPath.StartsWith("C"))
            {
                return musicPath + file;
            }
            else
            {
                return HttpContext.Current.Server.MapPath(musicPath + file);
            }
        }



        /// <summary>
        /// Returns folder for file saving or creates it if it doesn't exist
        /// </summary>
        /// <param name="folder">the artist</param>
        /// <returns></returns>
        private static DirectoryInfo FindOrCreate(string folder)
        {
            string fullPath = MediaPath(folder);

            if (!Directory.Exists(fullPath))
            {
                return Directory.CreateDirectory(folder);
            }

            return new DirectoryInfo(fullPath);
        }
    }
}
