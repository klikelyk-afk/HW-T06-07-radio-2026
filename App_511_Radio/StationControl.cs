using RadioBrowserLibrary;
using RadioPlaybackLibrary;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace App_511_Radio
{
    public partial class StationControl : UserControl
    {
        private StationInfo station;
        private bool isPlaying = false;

        public StationControl(StationInfo station)
        {
            InitializeComponent();

            this.station = station;

            PlaybackCenter.Instance.NotifyPlaybackStateChanged += Instance_NotifyPlaybackStateChanged;
        }

        private void Instance_NotifyPlaybackStateChanged(PlayState state, string playbackUrl)
        {
            UpdateState(state, playbackUrl);
        }

        private void UpdateState(PlayState state, string playbackUrl)
        {
            if (state == PlayState.Play)
            {
                if (string.Equals(station.StrimUrl, playbackUrl))
                {
                    playPauseButton.Text = "Pause";
                    stationName.ForeColor = Color.Green;
                    isPlaying = true;
                }
                //else
                //{
                //    playPauseButton.Text = "Play";
                //}
            }
            else
            {
                playPauseButton.Text = "Play";
                stationName.ForeColor = Color.Black;
                isPlaying = false;
            }
        }

        private void StationControl_Load(object sender, EventArgs e)
        {
            Init();
        }

        private void Init()
        {
            if (station != null)
            {
                stationName.Text = station.Name;
                try
                {
                    stationIcon.LoadAsync(station.Favicon);

                    // If no icon in station then load default local
                    //stationIcon.Image = Image.FromFile("");
                }
                catch { }
            }
        }

        private void playPauseButton_Click(object sender, EventArgs e)
        {
            if (isPlaying)
            {
                PlaybackCenter.Instance.GetRadioPlayback().Stop();
            }
            else
            {
                PlaybackCenter.Instance.GetRadioPlayback().Play(station.StrimUrl);
            }
        }
    }
}
