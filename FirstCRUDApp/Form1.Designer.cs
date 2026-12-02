namespace FirstCRUDApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lstSongs = new ListBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            SuspendLayout();
            // 
            // lstSongs
            // 
            lstSongs.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lstSongs.FormattingEnabled = true;
            lstSongs.Location = new Point(12, 12);
            lstSongs.Name = "lstSongs";
            lstSongs.Size = new Size(560, 424);
            lstSongs.TabIndex = 0;
            lstSongs.Format += lstSongs_Format;
            // 
            // btnAdd
            // 
            btnAdd.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAdd.Location = new Point(588, 12);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(200, 34);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "Add Song";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnUpdate.Location = new Point(588, 52);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(200, 34);
            btnUpdate.TabIndex = 2;
            btnUpdate.Text = "Update Song";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDelete.Location = new Point(588, 92);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(200, 34);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "Delete Song";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // Form1
            // 
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(lstSongs);
            Name = "Form1";
            Text = "Songs";
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion

        private ListBox lstSongs;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
    }
}
