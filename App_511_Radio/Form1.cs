using RadioBrowserLibrary;
using RadioPlaybackLibrary;

namespace App_511_Radio
{
    public partial class Form1 : Form
    {
        private IRadioPlayback radioPlayback;
        private RadioBrowser radioBrowser;


        public Form1()
        {
            InitializeComponent();

            // Data
            radioBrowser = new RadioBrowser();
            // Playback
            radioPlayback = PlaybackCenter.Instance.GetRadioPlayback();
            radioPlayback.SetVolumeLevel(0.2);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (GetSelectedStation() is StationInfo station)
            {
                radioPlayback.Play(station.StrimUrl);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            radioPlayback.Stop();
        }

        private async void button3_Click(object sender, EventArgs e)
        {
            RadioBrowser radioBrowser = new RadioBrowser();
            ServerInfo serverInfo = await radioBrowser.GetServerInfo();
            await radioBrowser.UpdateServerUrl();
            List<CountryInfo> countries = await radioBrowser.GetCountries();
            List<StationInfo> stations = await radioBrowser.GetStations("ua", 50, 7);
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            await LoadData();
        }

        private async Task LoadData()
        {
            ServerInfo serverInfo = await radioBrowser.GetServerInfo();
            await radioBrowser.UpdateServerUrl();
            List<CountryInfo> countries = await radioBrowser.GetCountries();
            FillCountries(countries);
        }

        private void FillCountries(List<CountryInfo> countries)
        {
            foreach (var item in countries)
            {
                comboBox1.Items.Add(item);
            }

            int startIndex = countries.FindIndex(c => string.Equals(c.CountryCode, "ua", StringComparison.OrdinalIgnoreCase));
            startIndex = startIndex >= 0 ? startIndex : 0;
            comboBox1.SelectedIndex = startIndex;
        }

        private async void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem is CountryInfo countryInfo)
            {
                string countryCode = countryInfo.CountryCode.ToLower();
                await LoadStationsData(countryCode);
            }
        }

        private async Task LoadStationsData(string countryCode)
        {
            List<StationInfo> stations = await radioBrowser.GetStations(countryCode, 50, 7);
            FillStations(stations);
            FillItemsPanel(stations);
        }

        private void FillStations(List<StationInfo> stations)
        {
            listBox1.Items.Clear();
            foreach (var item in stations)
            {
                listBox1.Items.Add(item);
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            labelStationName.Text = GetSelectedStation()?.Name ?? "Unset";
        }

        private StationInfo GetSelectedStation() => listBox1.SelectedItem as StationInfo;

        private void FillItemsPanel(List<StationInfo> stations)
        {
            itemsPanel.Controls.Clear();
            foreach (var item in stations)
            {
                itemsPanel.Controls.Add(new StationControl(item));
            }
        }
    }
}
