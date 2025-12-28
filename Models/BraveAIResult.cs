using System.Collections.Generic;
using System.Linq;

namespace JukeBox.Models
{
    public class BraveAIResult
    {
        public Infobox infobox { get; set; }
        public Summarizer summarizer { get; set; }
        public Web web { get; set; }

        public class Web
        {
            public List<Result> results { get; set; }
            public class Result
            {
                public string title { get; set; }
                public string description { get; set; }
                public string url { get; set; }
                public List<string> extra_snippets { get; set; }
            }
        }

        public class Infobox
        {
            public List<Result> results { get; set; }
            public class Result
            {
                public string title { get; set; }
                public string long_desc { get; set; }
                public string url { get; set; }
                public List<Image> images { get; set; }

                public class Image
                {
                    public string src { get; set; }
                    public bool logo { get; set; }
                }

            }
        }
        public class Summarizer
        {
            public string type { get; set; }
            public string key { get; set; }
        }

        public SearchResult GetResult()
        {
            var searchResult = new SearchResult();
            searchResult.Content = "No information available.";

            string[] tags = { "genius.com", "discogs.com", "yahoo.com", "spotify.com" };

            // use infobox if available
            if (infobox?.results != null && infobox.results.Count > 0)
            {                
                var result = infobox.results[0];
                string host = new System.Uri(result.url).Host;
                searchResult.Source = "Infobox";
                searchResult.Content = $"{result.long_desc} <a href='{result.url}' target='_blank'>more (source: {host})</a>";
            }
            else if (web?.results != null && web.results.Count > 0)
            {

                var webResult = web.results.Where(wr => wr.extra_snippets != null);

                foreach (var tag in tags)
                {
                    foreach (var wr in webResult)
                    {
                        if (wr.url.ToLower().Contains(tag))
                        {
                            foreach (var snippet in wr.extra_snippets)
                            {
                                if (!string.IsNullOrEmpty(snippet) && snippet.Length > 50)
                                {
                                    string host = new System.Uri(wr.url).Host;
                                    searchResult.Source = "Web";
                                    searchResult.Content = $"{snippet} <a href='{wr.url}' target='_blank'>more (source: {host})</a>";
                                    return searchResult;
                                }
                            }
                        }
                    }
                }
            }

            return searchResult;
        }
    }
}