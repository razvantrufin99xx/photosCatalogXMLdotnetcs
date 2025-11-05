namespace photosCatalogXMLdotnetcs
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.ListBox lstCatalog;
        private System.Windows.Forms.Button btnAddNew;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnSaveAs;
        private System.Windows.Forms.Button btnOpen;
        private System.Windows.Forms.Button btnErase;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnModify;
        private System.Windows.Forms.Button btnReload;
        private System.Windows.Forms.Button btnMoveUp;
        private System.Windows.Forms.Button btnMoveDown;
        private System.Windows.Forms.Button btnCopy;
        private System.Windows.Forms.Button btnPaste;
        private System.Windows.Forms.Button btnUndo;
        private System.Windows.Forms.Button btnRedo;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnSearchNext;

        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtInfo;
        private System.Windows.Forms.TextBox txtPath;
        private System.Windows.Forms.ComboBox cmbSourceType;
        private System.Windows.Forms.TextBox txtGitHub;
        private System.Windows.Forms.TextBox txtLogoPath;
        private System.Windows.Forms.PictureBox pbLogo;
        private System.Windows.Forms.TextBox txtSize;
        private System.Windows.Forms.DateTimePicker dtpDateCreated;
        private System.Windows.Forms.TextBox txtAuthorName;
        private System.Windows.Forms.TextBox txtAuthorInfo;
        private System.Windows.Forms.TextBox txtWebsite;

        private System.Windows.Forms.OpenFileDialog openFileDialog;
        private System.Windows.Forms.SaveFileDialog saveFileDialog;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lstCatalog = new System.Windows.Forms.ListBox();
            this.btnAddNew = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnSaveAs = new System.Windows.Forms.Button();
            this.btnOpen = new System.Windows.Forms.Button();
            this.btnErase = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnModify = new System.Windows.Forms.Button();
            this.btnReload = new System.Windows.Forms.Button();
            this.btnMoveUp = new System.Windows.Forms.Button();
            this.btnMoveDown = new System.Windows.Forms.Button();
            this.btnCopy = new System.Windows.Forms.Button();
            this.btnPaste = new System.Windows.Forms.Button();
            this.btnUndo = new System.Windows.Forms.Button();
            this.btnRedo = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnSearchNext = new System.Windows.Forms.Button();

            this.txtName = new System.Windows.Forms.TextBox();
            this.txtInfo = new System.Windows.Forms.TextBox();
            this.txtPath = new System.Windows.Forms.TextBox();
            this.cmbSourceType = new System.Windows.Forms.ComboBox();
            this.txtGitHub = new System.Windows.Forms.TextBox();
            this.txtLogoPath = new System.Windows.Forms.TextBox();
            this.pbLogo = new System.Windows.Forms.PictureBox();
            this.txtSize = new System.Windows.Forms.TextBox();
            this.dtpDateCreated = new System.Windows.Forms.DateTimePicker();
            this.txtAuthorName = new System.Windows.Forms.TextBox();
            this.txtAuthorInfo = new System.Windows.Forms.TextBox();
            this.txtWebsite = new System.Windows.Forms.TextBox();

            this.openFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.saveFileDialog = new System.Windows.Forms.SaveFileDialog();

            ((System.ComponentModel.ISupportInitialize)(this.pbLogo)).BeginInit();
            this.SuspendLayout();

            // Form
            this.ClientSize = new System.Drawing.Size(1000, 620);
            this.Text = "Software Catalog";

            // lstCatalog
            this.lstCatalog.Location = new System.Drawing.Point(12, 50);
            this.lstCatalog.Size = new System.Drawing.Size(300, 540);
            this.lstCatalog.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)));
            this.lstCatalog.SelectedIndexChanged += new System.EventHandler(this.lstCatalog_SelectedIndexChanged);

            // Buttons column left top
            this.btnAddNew.Location = new System.Drawing.Point(12, 12);
            this.btnAddNew.Size = new System.Drawing.Size(70, 30);
            this.btnAddNew.Text = "Add New";
            this.btnAddNew.Click += new System.EventHandler(this.btnAddNew_Click);

            this.btnSave.Location = new System.Drawing.Point(88, 12);
            this.btnSave.Size = new System.Drawing.Size(60, 30);
            this.btnSave.Text = "Save";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.btnSaveAs.Location = new System.Drawing.Point(152, 12);
            this.btnSaveAs.Size = new System.Drawing.Size(70, 30);
            this.btnSaveAs.Text = "Save As";
            this.btnSaveAs.Click += new System.EventHandler(this.btnSaveAs_Click);

            // New Open button (opens an XML file and loads it)
            this.btnOpen.Location = new System.Drawing.Point(228, 12);
            this.btnOpen.Size = new System.Drawing.Size(70, 30);
            this.btnOpen.Text = "Open...";
            this.btnOpen.Click += new System.EventHandler(this.btnOpen_Click);

            this.btnReload.Location = new System.Drawing.Point(304, 12);
            this.btnReload.Size = new System.Drawing.Size(70, 30);
            this.btnReload.Text = "Reload";
            this.btnReload.Click += new System.EventHandler(this.btnReload_Click);

            // Edit buttons (next to list)
            this.btnErase.Location = new System.Drawing.Point(380, 12);
            this.btnErase.Size = new System.Drawing.Size(70, 30);
            this.btnErase.Text = "Erase";
            this.btnErase.Click += new System.EventHandler(this.btnErase_Click);

            this.btnDelete.Location = new System.Drawing.Point(456, 12);
            this.btnDelete.Size = new System.Drawing.Size(70, 30);
            this.btnDelete.Text = "Delete";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            this.btnModify.Location = new System.Drawing.Point(532, 12);
            this.btnModify.Size = new System.Drawing.Size(70, 30);
            this.btnModify.Text = "Modify";
            this.btnModify.Click += new System.EventHandler(this.btnModify_Click);

            this.btnMoveUp.Location = new System.Drawing.Point(608, 12);
            this.btnMoveUp.Size = new System.Drawing.Size(60, 30);
            this.btnMoveUp.Text = "Move▲";
            this.btnMoveUp.Click += new System.EventHandler(this.btnMoveUp_Click);

            this.btnMoveDown.Location = new System.Drawing.Point(674, 12);
            this.btnMoveDown.Size = new System.Drawing.Size(60, 30);
            this.btnMoveDown.Text = "Move▼";
            this.btnMoveDown.Click += new System.EventHandler(this.btnMoveDown_Click);

            this.btnCopy.Location = new System.Drawing.Point(740, 12);
            this.btnCopy.Size = new System.Drawing.Size(60, 30);
            this.btnCopy.Text = "Copy";
            this.btnCopy.Click += new System.EventHandler(this.btnCopy_Click);

            this.btnPaste.Location = new System.Drawing.Point(806, 12);
            this.btnPaste.Size = new System.Drawing.Size(60, 30);
            this.btnPaste.Text = "Paste";
            this.btnPaste.Click += new System.EventHandler(this.btnPaste_Click);

            this.btnUndo.Location = new System.Drawing.Point(872, 12);
            this.btnUndo.Size = new System.Drawing.Size(60, 30);
            this.btnUndo.Text = "Undo";
            this.btnUndo.Click += new System.EventHandler(this.btnUndo_Click);

            this.btnRedo.Location = new System.Drawing.Point(938, 12);
            this.btnRedo.Size = new System.Drawing.Size(60, 30);
            this.btnRedo.Text = "Redo";
            this.btnRedo.Click += new System.EventHandler(this.btnRedo_Click);

            // Search controls
            this.txtSearch.Location = new System.Drawing.Point(320, 50);
            this.txtSearch.Size = new System.Drawing.Size(300, 22);
            this.btnSearch.Location = new System.Drawing.Point(630, 50);
            this.btnSearch.Size = new System.Drawing.Size(60, 24);
            this.btnSearch.Text = "Find";
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            this.btnSearchNext.Location = new System.Drawing.Point(696, 50);
            this.btnSearchNext.Size = new System.Drawing.Size(80, 24);
            this.btnSearchNext.Text = "Find Next";
            this.btnSearchNext.Click += new System.EventHandler(this.btnSearchNext_Click);

            // Right-side editor fields
            int left = 320;
            int labelWidth = 70;
            int controlLeft = left + labelWidth + 10;
            int y = 90;
            int vspace = 30;

            // Name (label omitted in designer code for brevity - Name textbox placed)
            this.txtName.Location = new System.Drawing.Point(controlLeft, y);
            this.txtName.Size = new System.Drawing.Size(640 - labelWidth, 22);
            y += vspace;

            // Info
            this.txtInfo.Location = new System.Drawing.Point(controlLeft, y);
            this.txtInfo.Size = new System.Drawing.Size(640 - labelWidth, 80);
            this.txtInfo.Multiline = true;
            y += 90;

            // Path
            this.txtPath.Location = new System.Drawing.Point(controlLeft, y);
            this.txtPath.Size = new System.Drawing.Size(560 - labelWidth, 22);
            y += vspace;

            // SourceType (ComboBox)
            this.cmbSourceType.Location = new System.Drawing.Point(controlLeft, y);
            this.cmbSourceType.Size = new System.Drawing.Size(200, 22);
            this.cmbSourceType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            this.cmbSourceType.Items.AddRange(new object[] {
                "C#",
                "VB.NET",
                "C++",
                "JavaScript",
                "TypeScript",
                "Python",
                "Other"
            });
            y += vspace;

            // GitHub
            this.txtGitHub.Location = new System.Drawing.Point(controlLeft, y);
            this.txtGitHub.Size = new System.Drawing.Size(640 - labelWidth, 22);
            y += vspace;

            // Logo path and picture
            this.txtLogoPath.Location = new System.Drawing.Point(controlLeft, y);
            this.txtLogoPath.Size = new System.Drawing.Size(560 - labelWidth, 22);
            y += vspace;
            this.pbLogo.Location = new System.Drawing.Point(controlLeft, y);
            this.pbLogo.Size = new System.Drawing.Size(120, 120);
            this.pbLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;

            // Size, DateCreated
            this.txtSize.Location = new System.Drawing.Point(controlLeft + 130, y);
            this.txtSize.Size = new System.Drawing.Size(150, 22);
            this.dtpDateCreated.Location = new System.Drawing.Point(controlLeft + 290, y);
            this.dtpDateCreated.Size = new System.Drawing.Size(220, 22);
            y += 130;

            // AuthorName
            this.txtAuthorName.Location = new System.Drawing.Point(controlLeft, y);
            this.txtAuthorName.Size = new System.Drawing.Size(300, 22);
            y += vspace;

            // AuthorInfo
            this.txtAuthorInfo.Location = new System.Drawing.Point(controlLeft, y);
            this.txtAuthorInfo.Size = new System.Drawing.Size(640 - labelWidth, 60);
            this.txtAuthorInfo.Multiline = true;
            y += 70;

            // Website
            this.txtWebsite.Location = new System.Drawing.Point(controlLeft, y);
            this.txtWebsite.Size = new System.Drawing.Size(640 - labelWidth, 22);
            y += vspace;

            // Open/Save file dialogs defaults
            this.openFileDialog.Filter = "XML files (*.xml)|*.xml|All files (*.*)|*.*";
            this.saveFileDialog.Filter = "XML files (*.xml)|*.xml|All files (*.*)|*.*";

            // Add controls to the form
            this.Controls.Add(this.lstCatalog);
            this.Controls.Add(this.btnAddNew);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnSaveAs);
            this.Controls.Add(this.btnOpen);
            this.Controls.Add(this.btnReload);
            this.Controls.Add(this.btnErase);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnModify);
            this.Controls.Add(this.btnMoveUp);
            this.Controls.Add(this.btnMoveDown);
            this.Controls.Add(this.btnCopy);
            this.Controls.Add(this.btnPaste);
            this.Controls.Add(this.btnUndo);
            this.Controls.Add(this.btnRedo);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.btnSearchNext);

            this.Controls.Add(this.txtName);
            this.Controls.Add(this.txtInfo);
            this.Controls.Add(this.txtPath);
            this.Controls.Add(this.cmbSourceType);
            this.Controls.Add(this.txtGitHub);
            this.Controls.Add(this.txtLogoPath);
            this.Controls.Add(this.pbLogo);
            this.Controls.Add(this.txtSize);
            this.Controls.Add(this.dtpDateCreated);
            this.Controls.Add(this.txtAuthorName);
            this.Controls.Add(this.txtAuthorInfo);
            this.Controls.Add(this.txtWebsite);

            ((System.ComponentModel.ISupportInitialize)(this.pbLogo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}