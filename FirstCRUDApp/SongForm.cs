using System.Globalization;

namespace FirstCRUDApp;

public sealed partial class SongForm : Form
{
    private readonly Song? songToEdit;

    public Song? Song { get; private set; }

    public SongForm(Song? songToEdit = null)
    {
        this.songToEdit = songToEdit;
        InitializeComponent();
        Text = songToEdit is null ? "Add Song" : "Update Song";
        saveButton.Text = songToEdit is null ? "Add" : "Save";

        if (songToEdit is not null)
        {
            genreTextBox.Text = songToEdit.Genre ?? string.Empty;
            artistsTextBox.Text = string.Join(", ", songToEdit.Artists);
            songTitleTextBox.Text = songToEdit.SongTitle;
            albumTextBox.Text = songToEdit.Album;
            streamsTextBox.Text = songToEdit.NumberOfStreams.ToString(CultureInfo.InvariantCulture);
            fileLocationTextBox.Text = songToEdit.SongFileLocation;
        }
    }

    private void SaveButton_Click(object? sender, EventArgs e)
    {
        string songTitle = songTitleTextBox.Text.Trim();
        string album = albumTextBox.Text.Trim();
        string fileLocation = fileLocationTextBox.Text.Trim();
        string[] artists = artistsTextBox.Text
            .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        string formattedArtists = string.Join(", ", artists);
        string genre = genreTextBox.Text.Trim();
        string streamsText = streamsTextBox.Text.Trim();

        List<string> validationErrors = [];
        Control? firstInvalidControl = null;
        if (artists.Length == 0)
        {
            validationErrors.Add("Enter at least one artist.");
            firstInvalidControl ??= artistsTextBox;
        }
        if (songTitle.Length == 0)
        {
            validationErrors.Add("Enter a song title.");
            firstInvalidControl ??= songTitleTextBox;
        }
        if (album.Length == 0)
        {
            validationErrors.Add("Enter an album.");
            firstInvalidControl ??= albumTextBox;
        }
        if (fileLocation.Length == 0)
        {
            validationErrors.Add("Enter the MP3 file location.");
            firstInvalidControl ??= fileLocationTextBox;
        }

        bool streamsAreValid = ulong.TryParse(streamsText, NumberStyles.None, CultureInfo.InvariantCulture, out ulong numberOfStreams);
        if (!streamsAreValid)
        {
            validationErrors.Add("Enter a non-negative whole number of streams.");
            firstInvalidControl ??= streamsTextBox;
        }

        if (genre.Length > 100 || formattedArtists.Length > 500 || songTitle.Length > 374 || album.Length > 200 || fileLocation.Length > 260)
        {
            validationErrors.Add("One or more values exceed the maximum allowed length.");
            firstInvalidControl ??= genre.Length > 100 ? genreTextBox
                : formattedArtists.Length > 500 ? artistsTextBox
                : songTitle.Length > 374 ? songTitleTextBox
                : album.Length > 200 ? albumTextBox
                : fileLocationTextBox;
        }

        if (validationErrors.Count > 0)
        {
            validationSummaryLabel.Text = string.Join(Environment.NewLine, validationErrors);
            validationSummaryLabel.Visible = true;
            firstInvalidControl?.Focus();
            return;
        }

        validationSummaryLabel.Text = string.Empty;
        validationSummaryLabel.Visible = false;
        Song = new Song
        {
            Id = songToEdit?.Id ?? 0,
            Genre = genre.Length == 0 ? null : genre,
            Artists = [.. artists],
            SongTitle = songTitle,
            Album = album,
            NumberOfStreams = numberOfStreams,
            SongFileLocation = fileLocation
        };
        DialogResult = DialogResult.OK;
        Close();
    }
}
