using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace UWPMusicLibrary.Model
{
    public enum MusicGenre
    {
        Instrumental,
        KidsMusic,
        Country
    }

   public class MusicTrack
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("title")]
        public string Title { get; set; }

        [JsonPropertyName("artist")]
        public string Artist { get; set; }

        [JsonPropertyName("genre")]
        public string Genre { get; set; }

        [JsonPropertyName("duration")]
        public float Duration { get; set; }

 
        [JsonPropertyName("imagefile")]
        public string ImageFile { get; set; }
        
        [JsonPropertyName("trackfile")]
        public string TrackFile { get; set; }

        public MusicTrack(string id, string title, string artist, string genre, float duration)
        {
            Id = id;
            Title = title;
            Artist = artist;
            Genre = genre;
            Duration = duration;
            // ImageFile = imageloc;
            // TrackFile = trackloc;
        }
    }



}
