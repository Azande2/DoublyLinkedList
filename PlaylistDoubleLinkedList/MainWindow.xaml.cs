using System;
using System.Windows;
using System.Windows.Controls.Primitives;
using Microsoft.Win32;
using PlaylistDoubleLinkedList.Models;
using PlaylistDoubleLinkedList.Services;
using MyTrack = PlaylistDoubleLinkedList.Models.Track;

namespace PlaylistDoubleLinkedList
{
    public partial class MainWindow : Window
    {
        private readonly DoublyLinkedList playlist = new();
        private readonly AudioPlayer audioPlayer = new();

        public MainWindow()
        {
            InitializeComponent();
            RefreshList();
        }

        private void RefreshList()
        {
            TrackListBox.Items.Clear();
            var node = playlist.Head;
            while (node != null)
            {
                TrackListBox.Items.Add(node.Data.ToString());
                node = node.Next;
            }
        }

        private void UpdateNowPlaying()
        {
            if (playlist.Current != null)
            {
                NowPlayingText.Text = $"🎵 Now Playing: {playlist.Current.Data}";
            }
            else
            {
                NowPlayingText.Text = "No track selected.";
            }
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Filter = "Audio Files (*.mp3;*.wav)|*.mp3;*.wav",
                Title = "Select a music file"
            };

            if (dialog.ShowDialog() == true)
            {
                string filePath = dialog.FileName;
                string fileName = System.IO.Path.GetFileNameWithoutExtension(filePath);

                // ✅ FIXED: use MyTrack instead of Track to avoid ambiguity
                var newTrack = new MyTrack(fileName, "Unknown Artist", filePath);

                playlist.Add(newTrack);
                RefreshList();
                UpdateNowPlaying();
            }
        }

        private void Remove_Click(object sender, RoutedEventArgs e)
        {
            audioPlayer.Stop();
            playlist.RemoveCurrent();
            RefreshList();
            UpdateNowPlaying();
        }

        private void Prev_Click(object sender, RoutedEventArgs e)
        {
            playlist.Prev();
            UpdateNowPlaying();
        }

        private void Next_Click(object sender, RoutedEventArgs e)
        {
            playlist.Next();
            UpdateNowPlaying();
        }

        private void Shuffle_Click(object sender, RoutedEventArgs e)
        {
            audioPlayer.Stop();
            playlist.Shuffle();
            RefreshList();
            UpdateNowPlaying();
        }

        private void Play_Click(object sender, RoutedEventArgs e)
        {
            if (playlist.Current != null)
            {
                audioPlayer.Play(playlist.Current.Data.FilePath, 30);
                UpdateNowPlaying();
            }
            else
            {
                MessageBox.Show("No track to play!", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void Pause_Click(object sender, RoutedEventArgs e)
        {
            audioPlayer.Pause();
        }

        private void Resume_Click(object sender, RoutedEventArgs e)
        {
            audioPlayer.Resume();
        }
    }
}
