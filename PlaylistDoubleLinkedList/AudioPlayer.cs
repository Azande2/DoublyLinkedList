using NAudio.Wave;

namespace PlaylistDoubleLinkedList.Services
{
    public class AudioPlayer
    {
        private IWavePlayer? outputDevice;
        private AudioFileReader? audioFile;
        private Timer? stopTimer;

        public void Play(string path, int seconds = 30)
        {
            Stop();

            audioFile = new AudioFileReader(path);
            outputDevice = new WaveOutEvent();
            outputDevice.Init(audioFile);
            outputDevice.Play();

            stopTimer = new Timer(_ => Stop(), null, seconds * 1000, Timeout.Infinite);
        }

        public void Pause() => outputDevice?.Pause();
        public void Resume() => outputDevice?.Play();

        public void Stop()
        {
            stopTimer?.Dispose();
            stopTimer = null;

            outputDevice?.Stop();
            outputDevice?.Dispose();
            outputDevice = null;

            audioFile?.Dispose();
            audioFile = null;
        }
    }
}
