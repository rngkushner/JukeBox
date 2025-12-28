public class TunesRequest
{
    public string value { get; set; }
    public string playlist { get; set; }

    public bool autoplay
    {
        get { return !string.IsNullOrEmpty(value) || !string.IsNullOrEmpty(playlist); }
    }
}