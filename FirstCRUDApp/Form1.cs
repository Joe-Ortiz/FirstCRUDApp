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
            using SongForm addSongForm = new();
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
            if (lstSongs.SelectedItem is not Song selectedSong)
            {
                MessageBox.Show(this, "Select a song to update.", "No Song Selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using SongForm updateSongForm = new(selectedSong);
            if (updateSongForm.ShowDialog(this) != DialogResult.OK || updateSongForm.Song is not Song updatedSong)
            {
                return;
            }

            try
            {
                SongDB.UpdateSong(updatedSong);
            }
            catch (SqlException)
            {
                MessageBox.Show(this, "The song could not be updated.\n\nTry again later.", "Update Song Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            LoadSongs();
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (lstSongs.SelectedItem is not Song selectedSong)
            {
                MessageBox.Show(this, "Select a song to delete.", "No Song Selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult confirmation = MessageBox.Show(this,
                $"Are you sure you want to delete \"{selectedSong.SongTitle}\"?",
                "Delete Song", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (confirmation != DialogResult.Yes)
            {
                return;
            }

            try
            {
                SongDB.DeleteSong(selectedSong.Id);
            }
            catch (SqlException)
            {
                MessageBox.Show(this, "The song could not be deleted.\n\nTry again later.", "Delete Song Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            LoadSongs();
        }
    }
}
