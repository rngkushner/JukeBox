using System.Collections.Generic;
using System.Drawing;

namespace JukeBox.Models
{
    public class BraveAIResult
    {
        public Infobox infobox { get; set; }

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
    }
}