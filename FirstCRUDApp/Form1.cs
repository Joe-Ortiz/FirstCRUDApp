using Microsoft.Data.SqlClient;

namespace FirstCRUDApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            LoadSongs();
        }

        private void LoadSongs()
        {
            lstSongs.Items.Clear();
            foreach (Song song in SongDB.GetAllSongsByArtist(true))
            {
                // Songs are automatically displayed in the ListBox using the lstSongs_Format event handler
                lstSongs.Items.Add(song);
            }
        }

        // Controls how each Song is displayed: {SongTitle} | {Artists}
        private void lstSongs_Format(object? sender, ListControlConvertEventArgs e)
        {
            if (e.ListItem is Song song)
            {
                e.Value = $"{string.Join(", ", song.Artists)} | {song.SongTitle}";
            }
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            using AddSongForm addSongForm = new();
            if (addSongForm.ShowDialog(this) != DialogResult.OK || addSongForm.Song is not Song song)
            {
                return;
            }

            try
            {
                SongDB.AddSong(song);
            }
            catch (SqlException)
            {
                MessageBox.Show(this, $"The song could not be added.\n\nTry again later.", "Add Song Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            LoadSongs();
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            // TODO: implement update
            throw new NotImplementedException();
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            // TODO: implement delete
            throw new NotImplementedException();
        }
    }
}
