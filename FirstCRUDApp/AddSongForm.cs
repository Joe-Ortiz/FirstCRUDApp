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
    private readonly Label validationSummaryLabel = new();

    public Song? Song { get; private set; }

    public AddSongForm()
    {
        Text = "Add Song";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        ClientSize = new Size(560, 360);

        TableLayoutPanel layout = new()
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(12),
            ColumnCount = 2,
            RowCount = 8
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        for (int i = 0; i < 7; i++)
        {
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / 7));
        }

        validationSummaryLabel.ForeColor = Color.Firebrick;
        validationSummaryLabel.AutoSize = true;
        validationSummaryLabel.MaximumSize = new Size(520, 0);
        validationSummaryLabel.Visible = false;
        validationSummaryLabel.AccessibleName = "Validation summary";
        layout.Controls.Add(validationSummaryLabel, 0, 0);
        layout.SetColumnSpan(validationSummaryLabel, 2);

        AddField(layout, 1, "Genre (optional)", genreTextBox);
        AddField(layout, 2, "Artists (comma-separated)", artistsTextBox);
        AddField(layout, 3, "Song title", songTitleTextBox);
        AddField(layout, 4, "Album", albumTextBox);
        AddField(layout, 5, "Number of streams", streamsTextBox);
        AddField(layout, 6, "MP3 file location", fileLocationTextBox);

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
        layout.Controls.Add(buttons, 0, 7);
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
