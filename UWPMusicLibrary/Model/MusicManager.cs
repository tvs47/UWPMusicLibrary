using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace UWPMusicLibrary.Model
{
    public static class MusicManager
    {

        public static void GetAllMusic(ObservableCollection<MusicTrack> tracks)
        {
            var alltracks = GetTracksFromJson();
            tracks.Clear();

            alltracks.ForEach(track => tracks.Add(track));
        }


        public static void GetMusicByGenre(ObservableCollection<MusicTrack> tracks, string genreName)
        {
           tracks.Clear();

            if (genreName == "All")
            {
                GetAllMusic(tracks);
            }
            else
            {
                var genreTracks = GetTracksFromJson(genreName);
                genreTracks.ForEach(track => tracks.Add(track));
            }
        }


        private static List<MusicTrack> GetTracksFromJson(string genre)
        {
            List<MusicTrack> genreTracks = new List<MusicTrack>();

            string jsonFilePath = $"Assets/Json/{genre}.json";
            string jsonContent = File.ReadAllText(jsonFilePath);


            // read JsonFile to create track objects
            if (jsonContent != "")
            {
                genreTracks = JsonSerializer.Deserialize<List<MusicTrack>>(jsonContent);
            }

            return genreTracks;

        }

        private static List<MusicTrack> GetTracksFromJson()
        {
            List<MusicTrack> allTracks = new List<MusicTrack>();

            foreach (var genre in Enum.GetValues(typeof(MusicGenre)))
            {
                  string jsonFilePath = $"Assets/Json/{genre}.json";
                  string jsonContent = File.ReadAllText(jsonFilePath);


                // read JsonFile to create track objects
                if (jsonContent != "")
                {
                    List<MusicTrack> genreTracks = JsonSerializer.Deserialize<List<MusicTrack>>(jsonContent);
                    allTracks.AddRange(genreTracks);
                }
                 
            }

            return allTracks;

        }
      
    }
}
