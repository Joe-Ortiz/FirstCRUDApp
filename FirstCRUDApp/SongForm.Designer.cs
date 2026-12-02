namespace FirstCRUDApp;

partial class SongForm
{
    private System.ComponentModel.IContainer? components;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        genreTextBox = new TextBox();
        artistsTextBox = new TextBox();
        songTitleTextBox = new TextBox();
        albumTextBox = new TextBox();
        streamsTextBox = new TextBox();
        fileLocationTextBox = new TextBox();
        validationSummaryLabel = new Label();
        layoutPanel = new TableLayoutPanel();
        genreLabel = new Label();
        artistsLabel = new Label();
        songTitleLabel = new Label();
        albumLabel = new Label();
        streamsLabel = new Label();
        fileLocationLabel = new Label();
        buttonsPanel = new FlowLayoutPanel();
        saveButton = new Button();
        cancelButton = new Button();
        layoutPanel.SuspendLayout();
        buttonsPanel.SuspendLayout();
        SuspendLayout();
        // 
        // genreTextBox
        // 
        genreTextBox.Dock = DockStyle.Fill;
        genreTextBox.Location = new Point(145, 30);
        genreTextBox.Name = "genreTextBox";
        genreTextBox.Size = new Size(400, 23);
        genreTextBox.TabIndex = 2;
        // 
        // artistsTextBox
        // 
        artistsTextBox.Dock = DockStyle.Fill;
        artistsTextBox.Location = new Point(145, 75);
        artistsTextBox.Name = "artistsTextBox";
        artistsTextBox.Size = new Size(400, 23);
        artistsTextBox.TabIndex = 4;
        // 
        // songTitleTextBox
        // 
        songTitleTextBox.Dock = DockStyle.Fill;
        songTitleTextBox.Location = new Point(145, 120);
        songTitleTextBox.Name = "songTitleTextBox";
        songTitleTextBox.Size = new Size(400, 23);
        songTitleTextBox.TabIndex = 6;
        // 
        // albumTextBox
        // 
        albumTextBox.Dock = DockStyle.Fill;
        albumTextBox.Location = new Point(145, 165);
        albumTextBox.Name = "albumTextBox";
        albumTextBox.Size = new Size(400, 23);
        albumTextBox.TabIndex = 8;
        // 
        // streamsTextBox
        // 
        streamsTextBox.Dock = DockStyle.Fill;
        streamsTextBox.Location = new Point(145, 210);
        streamsTextBox.Name = "streamsTextBox";
        streamsTextBox.Size = new Size(400, 23);
        streamsTextBox.TabIndex = 10;
        // 
        // fileLocationTextBox
        // 
        fileLocationTextBox.Dock = DockStyle.Fill;
        fileLocationTextBox.Location = new Point(145, 255);
        fileLocationTextBox.Name = "fileLocationTextBox";
        fileLocationTextBox.Size = new Size(400, 23);
        fileLocationTextBox.TabIndex = 12;
        // 
        // validationSummaryLabel
        // 
        validationSummaryLabel.AccessibleName = "Validation summary";
        validationSummaryLabel.AutoSize = true;
        layoutPanel.SetColumnSpan(validationSummaryLabel, 2);
        validationSummaryLabel.ForeColor = Color.Firebrick;
        validationSummaryLabel.Location = new Point(15, 12);
        validationSummaryLabel.MaximumSize = new Size(520, 0);
        validationSummaryLabel.Name = "validationSummaryLabel";
        validationSummaryLabel.Size = new Size(0, 15);
        validationSummaryLabel.TabIndex = 0;
        validationSummaryLabel.Visible = false;
        // 
        // layoutPanel
        // 
        layoutPanel.ColumnCount = 2;
        layoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
        layoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layoutPanel.Controls.Add(validationSummaryLabel, 0, 0);
        layoutPanel.Controls.Add(genreLabel, 0, 1);
        layoutPanel.Controls.Add(genreTextBox, 1, 1);
        layoutPanel.Controls.Add(artistsLabel, 0, 2);
        layoutPanel.Controls.Add(artistsTextBox, 1, 2);
        layoutPanel.Controls.Add(songTitleLabel, 0, 3);
        layoutPanel.Controls.Add(songTitleTextBox, 1, 3);
        layoutPanel.Controls.Add(albumLabel, 0, 4);
        layoutPanel.Controls.Add(albumTextBox, 1, 4);
        layoutPanel.Controls.Add(streamsLabel, 0, 5);
        layoutPanel.Controls.Add(streamsTextBox, 1, 5);
        layoutPanel.Controls.Add(fileLocationLabel, 0, 6);
        layoutPanel.Controls.Add(fileLocationTextBox, 1, 6);
        layoutPanel.Controls.Add(buttonsPanel, 0, 7);
        layoutPanel.Dock = DockStyle.Fill;
        layoutPanel.Location = new Point(0, 0);
        layoutPanel.Name = "layoutPanel";
        layoutPanel.Padding = new Padding(12);
        layoutPanel.RowCount = 8;
        layoutPanel.RowStyles.Add(new RowStyle());
        layoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layoutPanel.Size = new Size(560, 360);
        layoutPanel.TabIndex = 0;
        // 
        // genreLabel
        // 
        genreLabel.Anchor = AnchorStyles.Left;
        genreLabel.AutoSize = true;
        genreLabel.Location = new Point(15, 42);
        genreLabel.Name = "genreLabel";
        genreLabel.Size = new Size(93, 15);
        genreLabel.TabIndex = 1;
        genreLabel.Text = "Genre (optional)";
        // 
        // artistsLabel
        // 
        artistsLabel.Anchor = AnchorStyles.Left;
        artistsLabel.AutoSize = true;
        artistsLabel.Location = new Point(15, 79);
        artistsLabel.Name = "artistsLabel";
        artistsLabel.Size = new Size(112, 30);
        artistsLabel.TabIndex = 3;
        artistsLabel.Text = "Artists (comma-separated)";
        // 
        // songTitleLabel
        // 
        songTitleLabel.Anchor = AnchorStyles.Left;
        songTitleLabel.AutoSize = true;
        songTitleLabel.Location = new Point(15, 132);
        songTitleLabel.Name = "songTitleLabel";
        songTitleLabel.Size = new Size(57, 15);
        songTitleLabel.TabIndex = 5;
        songTitleLabel.Text = "Song title";
        // 
        // albumLabel
        // 
        albumLabel.Anchor = AnchorStyles.Left;
        albumLabel.AutoSize = true;
        albumLabel.Location = new Point(15, 177);
        albumLabel.Name = "albumLabel";
        albumLabel.Size = new Size(43, 15);
        albumLabel.TabIndex = 7;
        albumLabel.Text = "Album";
        // 
        // streamsLabel
        // 
        streamsLabel.Anchor = AnchorStyles.Left;
        streamsLabel.AutoSize = true;
        streamsLabel.Location = new Point(15, 222);
        streamsLabel.Name = "streamsLabel";
        streamsLabel.Size = new Size(109, 15);
        streamsLabel.TabIndex = 9;
        streamsLabel.Text = "Number of streams";
        // 
        // fileLocationLabel
        // 
        fileLocationLabel.Anchor = AnchorStyles.Left;
        fileLocationLabel.AutoSize = true;
        fileLocationLabel.Location = new Point(15, 267);
        fileLocationLabel.Name = "fileLocationLabel";
        fileLocationLabel.Size = new Size(96, 15);
        fileLocationLabel.TabIndex = 11;
        fileLocationLabel.Text = "MP3 file location";
        // 
        // buttonsPanel
        // 
        layoutPanel.SetColumnSpan(buttonsPanel, 2);
        buttonsPanel.Controls.Add(saveButton);
        buttonsPanel.Controls.Add(cancelButton);
        buttonsPanel.Dock = DockStyle.Fill;
        buttonsPanel.FlowDirection = FlowDirection.RightToLeft;
        buttonsPanel.Location = new Point(15, 300);
        buttonsPanel.Name = "buttonsPanel";
        buttonsPanel.Size = new Size(530, 45);
        buttonsPanel.TabIndex = 13;
        // 
        // saveButton
        // 
        saveButton.AutoSize = true;
        saveButton.Location = new Point(452, 3);
        saveButton.Name = "saveButton";
        saveButton.Size = new Size(75, 25);
        saveButton.TabIndex = 0;
        saveButton.Text = "Save";
        saveButton.Click += SaveButton_Click;
        // 
        // cancelButton
        // 
        cancelButton.AutoSize = true;
        cancelButton.DialogResult = DialogResult.Cancel;
        cancelButton.Location = new Point(371, 3);
        cancelButton.Name = "cancelButton";
        cancelButton.Size = new Size(75, 25);
        cancelButton.TabIndex = 1;
        cancelButton.Text = "Cancel";
        // 
        // SongForm
        // 
        AcceptButton = saveButton;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = cancelButton;
        ClientSize = new Size(560, 360);
        Controls.Add(layoutPanel);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "SongForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        layoutPanel.ResumeLayout(false);
        layoutPanel.PerformLayout();
        buttonsPanel.ResumeLayout(false);
        buttonsPanel.PerformLayout();
        ResumeLayout(false);
    }

    private TextBox genreTextBox;
    private TextBox artistsTextBox;
    private TextBox songTitleTextBox;
    private TextBox albumTextBox;
    private TextBox streamsTextBox;
    private TextBox fileLocationTextBox;
    private Label validationSummaryLabel;
    private TableLayoutPanel layoutPanel;
    private FlowLayoutPanel buttonsPanel;
    private Label genreLabel;
    private Label artistsLabel;
    private Label songTitleLabel;
    private Label albumLabel;
    private Label streamsLabel;
    private Label fileLocationLabel;
    private Button saveButton;
    private Button cancelButton;
}
