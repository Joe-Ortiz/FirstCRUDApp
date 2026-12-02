using System.Globalization;

namespace FirstCRUDApp;

public sealed class AddSongForm : Form
{
    private readonly TextBox genreTextBox = new();
    private readonly TextBox artistsTextBox = new();
    private readonly TextBox songTitleTextBox = new();
    private readonly TextBox albumTextBox = new();
    private readonly TextBox streamsTextBox = new();
    private readonly TextBox fileLocationTextBox = new();

    public Song? Song { get; private set; }

    public AddSongForm()
    {
        Text = "Add Song";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        ClientSize = new Size(560, 330);

        TableLayoutPanel layout = new()
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(12),
            ColumnCount = 2,
            RowCount = 7
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (int i = 0; i < 6; i++)
        {
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / 7));
        }
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / 7));

        AddField(layout, 0, "Genre (optional)", genreTextBox);
        AddField(layout, 1, "Artists (comma-separated)", artistsTextBox);
        AddField(layout, 2, "Song title", songTitleTextBox);
        AddField(layout, 3, "Album", albumTextBox);
        AddField(layout, 4, "Number of streams", streamsTextBox);
        AddField(layout, 5, "MP3 file location", fileLocationTextBox);

        FlowLayoutPanel buttons = new()
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft
        };
        Button addButton = new() { Text = "Add", AutoSize = true };
        Button cancelButton = new() { Text = "Cancel", AutoSize = true, DialogResult = DialogResult.Cancel };
        addButton.Click += AddButton_Click;
        buttons.Controls.Add(addButton);
        buttons.Controls.Add(cancelButton);
        layout.Controls.Add(buttons, 0, 6);
        layout.SetColumnSpan(buttons, 2);

        Controls.Add(layout);
        AcceptButton = addButton;
        CancelButton = cancelButton;
    }

    private static void AddField(TableLayoutPanel layout, int row, string labelText, TextBox textBox)
    {
        Label label = new()
        {
            Text = labelText,
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            TextAlign = ContentAlignment.MiddleLeft
        };
        textBox.Dock = DockStyle.Fill;
        layout.Controls.Add(label, 0, row);
        layout.Controls.Add(textBox, 1, row);
    }

    private void AddButton_Click(object? sender, EventArgs e)
    {
        string songTitle = songTitleTextBox.Text.Trim();
        string album = albumTextBox.Text.Trim();
        string fileLocation = fileLocationTextBox.Text.Trim();
        string[] artists = artistsTextBox.Text
            .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        string formattedArtists = string.Join(", ", artists);
        string genre = genreTextBox.Text.Trim();
        string streamsText = streamsTextBox.Text.Trim();

        string? validationError = null;
        if (artists.Length == 0)
        {
            validationError = "Enter at least one artist.";
            artistsTextBox.Focus();
        }
        else if (songTitle.Length == 0)
        {
            validationError = "Enter a song title.";
            songTitleTextBox.Focus();
        }
        else if (album.Length == 0)
        {
            validationError = "Enter an album.";
            albumTextBox.Focus();
        }
        else if (fileLocation.Length == 0)
        {
            validationError = "Enter the MP3 file location.";
            fileLocationTextBox.Focus();
        }
        else if (!ulong.TryParse(streamsText, NumberStyles.None, CultureInfo.InvariantCulture, out ulong numberOfStreams))
        {
            validationError = "Enter a non-negative whole number of streams.";
            streamsTextBox.Focus();
        }
        else if (genre.Length > 100 || formattedArtists.Length > 500 || songTitle.Length > 374 || album.Length > 200 || fileLocation.Length > 260)
        {
            validationError = "One or more values exceed the maximum allowed length.";
        }
        else
        {
            Song = new Song
            {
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

        if (validationError is not null)
        {
            MessageBox.Show(this, validationError, "Check song details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
