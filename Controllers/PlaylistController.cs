using MediaLibrary.BusinessObjects;
using MediaLibrary.Utilities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace MediaPlayerWebApp.Controllers
{
    public class PlaylistController : ApiController
    {
        // GET api/playlist 
        // returns a list of all playlists
        public IEnumerable<string> Get()
        {
            return FileUtils.GetFileList(FileType.PlayList);
        }

        // GET api/playlist/longkey
        // Method takes the B64 key to a single song and returns it to 
        // the player.
  
        public HttpResponseMessage Get(string id)
        {
            //set return headings to audio/mpeg
            var res = Request.CreateResponse(HttpStatusCode.OK);

            try
            {
                id = FileUtils.ConvertFromBase64(id);
                byte[] content = FileUtils.GetFileAsByteArray(id, FileUtils.LoadDefaultLibrary());

                
                res.Content = new ByteArrayContent(content);
            }
            catch(System.Exception e)
            {
                res.Content = new StringContent(e.Message + " - " + e.StackTrace);
            }

            return res;
        }

        // POST api/playlist
        public void Post([FromBody] Dictionary<string, string[]> playlistContent)
        {
            Playlist playlist = new Playlist();

            string key = playlistContent.Keys.FirstOrDefault();

            playlist.Name = key;

            foreach (string song in playlistContent[key])
            {
                playlist.List.Add(song);
            }

            playlist.SaveOrUpdate();
        }

        //Doesn't work on my Arvixe host. Duplicated on POST
        // PUT api/playlist
        // Saves or updates a playlist
        [AcceptVerbs("PUT")]        
        public void Put([FromBody] Dictionary<string, string[]> playlistContent)
        {
            Playlist playlist = new Playlist();

            string key = playlistContent.Keys.FirstOrDefault();

            playlist.Name = key;

            foreach (string song in playlistContent[key])
            {
                playlist.List.Add(song);
            }

            playlist.SaveOrUpdate();

        }

        [Route("~/playlisting/delete/{id}")]
        [AcceptVerbs("GET")]
        public HttpResponseMessage DeletePlayList(string id)
        {
            FileUtils.DeletePlaylist(id);

            var res = Request.CreateResponse(HttpStatusCode.OK);

            res.Content = new StringContent("{status: \"success\"}");

            return res;
        }

        public void Delete(string id)
        {
            FileUtils.DeletePlaylist(id);
        }

        [Route("~/playlisting/{id}")]
        public HttpResponseMessage GetPlayListListing(string id)
        {            
            var res = Request.CreateResponse(HttpStatusCode.OK);
            res.Content = new StringContent(JsonConvert.SerializeObject(FileUtils.GetPlaylist(id)));

            return res;
        }

        [Route("~/metadata/{artist}")]
        [AcceptVerbs("GET")]
        public HttpResponseMessage GetSpotifyData(string artist)        {

            var res = Request.CreateResponse(HttpStatusCode.OK);
            res.Content = new StringContent(JsonConvert.SerializeObject(FileUtils.FetchSpotifyMeta(artist)));

            return res;
        }

        [Route("~/defaultlibrary")]
        [AcceptVerbs("GET")]
        public HttpResponseMessage GetDefaultLibrary()
        {
            var res = Request.CreateResponse(HttpStatusCode.OK);
            res.Content = new StringContent(JsonConvert.SerializeObject(FileUtils.LoadDefaultLibrary()));

            return res;
        }

        [Route("~/defaultlibraryarray")]
        [AcceptVerbs("GET")]
        public HttpResponseMessage GetDefaultLibraryArray()
        {
            var res = Request.CreateResponse(HttpStatusCode.OK);
            res.Content = new StringContent(JsonConvert.SerializeObject(FileUtils.GetDefaultLibraryArray()));

            return res;
        }

        /// <summary>
        /// Accepts file uploads, creates meta tags and writes it to the directory.
        /// </summary>
        /// <param name="artist"></param>
        /// <returns></returns>
        [Route("~/files/upload")]
        [AcceptVerbs("POST")]
        public HttpResponseMessage AddFile(string artist)
        {
            var res = Request.CreateResponse(HttpStatusCode.OK);
            res.Content = new StringContent(FileUtils.FetchSpotifyMeta(artist));

            return res;
        }

        [Route("~/tunerdata")]
        [AcceptVerbs("GET")]
        public HttpResponseMessage GetTunerData()
        {
            var res = Request.CreateResponse(HttpStatusCode.OK);
            res.Content = new StringContent(FileUtils.FetchTunerData());

            return res;
        }

        /// <summary>
        /// Accepts a single song
        /// </summary>
        /// <param name="artist">tunerDataItem</param>
        /// <returns></returns>
        [Route("~/tuner/save")]
        [AcceptVerbs("POST")]
        public HttpResponseMessage SaveTunerData([FromBody] TunerData tunerDataItem)
        {
            // ackshually, get a single element (e.g. { songKey: xxxx,  {action:nuke }})
            TunerData.AddToFile(tunerDataItem);
            
            return GetTunerData();
        }

    }
}
