using System.Net.Http;
using System.Threading.Tasks;
using System.Web;

namespace MP3Manager.JSONClient
{
    /// <summary>
    /// This class is used to call the Brave Search API and retrieve JSON results.
    /// </summary>
    public class JSONClient
    {
        private readonly HttpClient client = null;
        private readonly string CLIENT_KEY = "";
        private readonly string CLIENT_ENDPOINT = "https://api.search.brave.com/res/v1/web/search";
        private readonly string CLIENT_SUMMARIZER_ENDPOINT = "https://api.search.brave.com/res/v1/summarizer/search";

        public JSONClient()
        {
            client = new HttpClient();
        }

        //Authorization call reference (CURL)
        /*
         * this is the first call. 
            curl -s --compressed "https://api.search.brave.com/res/v1/web/search?q=devo+whip+it&summary=1" 
                    -H "x-subscription-token:  
                    -H "Api-Version": "2024-04-23"

           in the result is a summarizer key to be used in the second call: 	
            "summarizer": {
		    "type": "summarizer",
		    "key": "{\"v\":\"2\",\"query\":\"devo whip it\",\"country\":\"us\",\"language\":\"en\",\"safesearch\":\"moderate\",\"results_hash\":\"daf53f3403b3032209ff7f1777d2212a1a93a3e11852a93c4f3f2709bc778cb9\",\"experimental_inline_refs\":true}"
         
        curl -s --compressed "https://api.search.brave.com/res/v1/summarizer/search?key=%7B%22query%22%3A%22what%20is%20the%20second%20highest%20mountain%22%2C%22country%22%3A%22us%22%2C%22language%22%3A%22en%22%2C%22safesearch%22%3A%22moderate%22%2C%22results_hash%22%3A%22a51e129180225a2f4fe1a00984bcbf58f0ae0625c97723aae43c2c6e3440715b%22%7D&entity_info=1" \
          -H "accept: application/json" \
          -H "Accept-Encoding: gzip" \
          -H "x-subscription-token: <YOUR_API_KEY>"
         
         */


        public async Task<string> Search(string query)
        {
            string retn = string.Empty;

            query = HttpUtility.UrlEncode(query);
            string url = $"{CLIENT_ENDPOINT}?q={query}&summary=1";

            var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Add("x-subscription-token", CLIENT_KEY);
            //request.Headers.Add("Api-Version", "2024-04-23");
            //request.Headers.Add("Accept-Encoding", "gzip");
            request.Headers.Add("Accept", "application/json");

            var response = client.SendAsync(request).Result;
            retn = await response.Content.ReadAsStringAsync(); //.ConfigureAwait(false);

            return retn;
        }

        public async Task<string> Summarizer(string query)
        {
            string retn = string.Empty;

            query = HttpUtility.UrlEncode(query);
            string url = $"{CLIENT_SUMMARIZER_ENDPOINT}?key={query}&entity_info=1";

            var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Add("x-subscription-token", CLIENT_KEY);
            //request.Headers.Add("Api-Version", "2024-04-23");
            //request.Headers.Add("Accept-Encoding", "gzip");
            request.Headers.Add("Accept", "application/json");

            var response = client.SendAsync(request).Result;
            retn = await response.Content.ReadAsStringAsync(); 

            return retn;
        }
    }
}
