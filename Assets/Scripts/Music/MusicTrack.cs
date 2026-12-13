using System;
namespace Slip
{
    [Serializable]
    public sealed class MusicTrack
    {
        public int id;
        public string artist, title, remix;
        [NonSerialized] public string path, key, collection;
        [NonSerialized] public bool failed;
        public string Title => string.IsNullOrEmpty(remix) ? title : title + " (" + remix + ")";
        public bool Available => (path != null || id < 0) && !failed;
    }
}
