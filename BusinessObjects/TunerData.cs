using MediaLibrary.Utilities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MediaLibrary.BusinessObjects
{
    public class TunerData : Dictionary<string, Dictionary<string, string>>
    {
        //The metadata is structured so that every song (song key) can have a set of name/value pairs
        
        public TunerData()
        {

        }
         
        public void Add(string songKey, string item, string value)
        {
            Dictionary<string, string> songMeta;

            if (!ContainsKey(songKey))
            {
                base.Add(songKey, new Dictionary<string, string> { { item, value } });
            }

            else
            {
                songMeta = this[songKey];

                if (songMeta.ContainsKey(item))
                {
                    songMeta[item] = value;
                }
                else
                {
                    songMeta.Add(item, value);
                }
            }
        }

        public bool SaveOrUpdate()
        {
            bool retn = true;

            FileUtils.SaveTunerData(this);

            return retn;
        }

        /// <summary>
        /// Add or update a tuner item. (Add a nuked item)
        /// </summary>
        /// <param name="tunerDataItem"></param>
        public static void AddToFile(TunerData tunerDataItem)
        {
            var tunerDataFull = LoadFromFile();

            if(tunerDataFull.ContainsKey(tunerDataItem.Keys.First()))
            {
                var updateTunerData = tunerDataFull[tunerDataFull.Keys.First()];

                foreach (var propKey in tunerDataItem.Keys)
                {
                    if(updateTunerData.ContainsKey(propKey))
                    {
                        updateTunerData[propKey] = tunerDataItem[tunerDataItem.Keys.First()][propKey];
                    }
                }                
            }
            else
            {
                tunerDataFull.Add(tunerDataItem.Keys.First(), tunerDataItem[tunerDataItem.Keys.First()]);
            }

            tunerDataFull.SaveOrUpdate();
        }

        public static TunerData LoadFromFile()
        {
            return JsonConvert.DeserializeObject<TunerData>(FileUtils.FetchTunerData());
        }
    }
}
