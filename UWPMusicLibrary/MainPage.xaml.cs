using System;
using System.Windows;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using UWPMusicLibrary.Model;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.Security.Cryptography.Core;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;

// The Blank Page item template is documented at https://go.microsoft.com/fwlink/?LinkId=402352&clcid=0x409

namespace UWPMusicLibrary
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainPage : Page
    {
        private ObservableCollection<MusicTrack> musicTracks = new ObservableCollection<MusicTrack>();
        private List<string> comboItems;
        private string musicTrackBeingPlayed;

        public MainPage()
        {
            this.InitializeComponent();
            MusicManager.GetAllMusic(musicTracks);

            comboItems = new List<string>()
            {
                "All",nameof(MusicGenre.Country), nameof(MusicGenre.Kids), nameof(MusicGenre.Instrumental)
            };
            
        }

        private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var genre = GenreComboBox.SelectedItem;
            MusicManager.GetMusicByGenre(musicTracks, genre.ToString());
        }

        private void PlayButton_Click(object sender, RoutedEventArgs e)
        {

            // Get the button that was clicked
            var button = sender as Button;

            if (button != null)
            {
                // Get the parent ListViewItem that contains the button
                var track = (MusicTrack)button.DataContext;
                Media.Source = new Uri(this.BaseUri, track.TrackFile);
                musicTrackBeingPlayed = track.TrackFile;
                Media.Play();
            }
        }

        private void PauseButton_Click(object sender, RoutedEventArgs e)
        {
            // Get the button that was clicked
            var button = sender as Button;

            if (button != null)
            {
                var track = (MusicTrack)button.DataContext;

                if (Media.CurrentState == MediaElementState.Playing && musicTrackBeingPlayed.Equals(track.TrackFile))
                {
                    Media.Pause();
                }
 
            }

        }
    }
}
