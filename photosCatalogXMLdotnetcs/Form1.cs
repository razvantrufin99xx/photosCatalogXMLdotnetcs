using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;

namespace photosCatalogXMLdotnetcs
{
    public partial class Form1 : Form
    {
        private string currentFilePath = null;
        private List<XElement> items = new List<XElement>();
        private Stack<string> undoStack = new Stack<string>();
        private Stack<string> redoStack = new Stack<string>();
        private string internalClipboard = null;
        private int lastSearchIndex = -1;
        private string lastSearchTerm = null;

        public Form1()
        {
            InitializeComponent();
            RefreshList();
        }

        private void RefreshList()
        {
            lstCatalog.BeginUpdate();
            lstCatalog.Items.Clear();
            foreach (var x in items)
            {
                var name = (string)x.Element("Name") ?? "(no name)";
                lstCatalog.Items.Add(name);
            }
            lstCatalog.EndUpdate();
        }

        private void PushUndo()
        {
            undoStack.Push(GetCatalogSnapshot());
            redoStack.Clear();
        }

        private string GetCatalogSnapshot()
        {
            var doc = new XDocument(new XElement("SoftwareCatalog", items));
            return doc.ToString(SaveOptions.DisableFormatting);
        }

        private void RestoreSnapshot(string xml)
        {
            var doc = XDocument.Parse(xml);
            items = doc.Root.Elements("Software").Select(e => new XElement(e)).ToList();
            RefreshList();
        }

        private XElement CreateElementFromFields()
        {
            var si = new SoftwareItem()
            {
                Name = txtName.Text.Trim(),
                Info = txtInfo.Text,
                Path = txtPath.Text,
                SourceType = cmbSourceType.Text,
                GitHub = txtGitHub.Text,
                LogoPath = txtLogoPath.Text,
                Size = txtSize.Text,
                DateCreated = dtpDateCreated.Value,
                AuthorName = txtAuthorName.Text,
                AuthorInfo = txtAuthorInfo.Text,
                Website = txtWebsite.Text
            };
            return si.ToXElement();
        }

        private void PopulateFieldsFromElement(XElement x)
        {
            if (x == null) return;
            var si = SoftwareItem.FromXElement(x);
            txtName.Text = si.Name;
            txtInfo.Text = si.Info;
            txtPath.Text = si.Path;
            cmbSourceType.Text = si.SourceType;
            txtGitHub.Text = si.GitHub;
            txtLogoPath.Text = si.LogoPath;
            txtSize.Text = si.Size;
            dtpDateCreated.Value = si.DateCreated;
            txtAuthorName.Text = si.AuthorName;
            txtAuthorInfo.Text = si.AuthorInfo;
            txtWebsite.Text = si.Website;
            LoadLogo(si.LogoPath);
        }

        private void LoadLogo(string path)
        {
            pbLogo.Image = null;
            if (string.IsNullOrWhiteSpace(path)) return;
            try
            {
                if (File.Exists(path))
                {
                    using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read))
                    {
                        pbLogo.Image = Image.FromStream(fs);
                    }
                }
            }
            catch
            {
                // ignore load errors
            }
        }

        private void lstCatalog_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstCatalog.SelectedIndex >= 0 && lstCatalog.SelectedIndex < items.Count)
            {
                PopulateFieldsFromElement(items[lstCatalog.SelectedIndex]);
            }
        }

        private void btnAddNew_Click(object sender, EventArgs e)
        {
            PushUndo();
            ClearFields();
            var newElement = CreateElementFromFields();
            // If name blank, give temporary name
            if (string.IsNullOrWhiteSpace((string)newElement.Element("Name")))
                newElement.SetElementValue("Name", "New Software");

            items.Add(newElement);
            RefreshList();
            lstCatalog.SelectedIndex = items.Count - 1;
        }

        private void btnSaveAs_Click(object sender, EventArgs e)
        {
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                currentFilePath = saveFileDialog.FileName;
                SaveToFile(currentFilePath);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath))
            {
                btnSaveAs_Click(sender, e);
                return;
            }
            SaveToFile(currentFilePath);
        }

        private void SaveToFile(string path)
        {
            try
            {
                var doc = new XDocument(new XElement("SoftwareCatalog", items));
                doc.Save(path);
                MessageBox.Show("Saved.", "Save", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Save failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // New: Open an XML file and load its data into the form
        private void btnOpen_Click(object sender, EventArgs e)
        {
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                var path = openFileDialog.FileName;
                if (File.Exists(path))
                {
                    LoadFromFile(path);
                }
                else
                {
                    MessageBox.Show("Selected file not found.", "Open", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath))
            {
                MessageBox.Show("No file loaded.", "Reload", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (!File.Exists(currentFilePath))
            {
                MessageBox.Show("File not found.", "Reload", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            LoadFromFile(currentFilePath);
        }

        private void LoadFromFile(string path)
        {
            try
            {
                var doc = XDocument.Load(path);
                items = doc.Root.Elements("Software").Select(e => new XElement(e)).ToList();
                RefreshList();
                currentFilePath = path;
                undoStack.Clear();
                redoStack.Clear();
                MessageBox.Show("Loaded.", "Load", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Load failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnErase_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtName.Text = "";
            txtInfo.Text = "";
            txtPath.Text = "";
            cmbSourceType.Text = "";
            txtGitHub.Text = "";
            txtLogoPath.Text = "";
            txtSize.Text = "";
            dtpDateCreated.Value = DateTime.Now;
            txtAuthorName.Text = "";
            txtAuthorInfo.Text = "";
            txtWebsite.Text = "";
            pbLogo.Image = null;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (lstCatalog.SelectedIndex < 0) return;
            PushUndo();
            int idx = lstCatalog.SelectedIndex;
            items.RemoveAt(idx);
            RefreshList();
            if (items.Count > 0) lstCatalog.SelectedIndex = Math.Max(0, idx - 1);
        }

        private void btnModify_Click(object sender, EventArgs e)
        {
            if (lstCatalog.SelectedIndex < 0) return;
            PushUndo();
            int idx = lstCatalog.SelectedIndex;
            var updated = CreateElementFromFields();
            items[idx] = updated;
            RefreshList();
            lstCatalog.SelectedIndex = idx;
        }

        private void btnMoveUp_Click(object sender, EventArgs e)
        {
            int idx = lstCatalog.SelectedIndex;
            if (idx <= 0) return;
            PushUndo();
            var el = items[idx];
            items.RemoveAt(idx);
            items.Insert(idx - 1, el);
            RefreshList();
            lstCatalog.SelectedIndex = idx - 1;
        }

        private void btnMoveDown_Click(object sender, EventArgs e)
        {
            int idx = lstCatalog.SelectedIndex;
            if (idx < 0 || idx >= items.Count - 1) return;
            PushUndo();
            var el = items[idx];
            items.RemoveAt(idx);
            items.Insert(idx + 1, el);
            RefreshList();
            lstCatalog.SelectedIndex = idx + 1;
        }

        private void btnCopy_Click(object sender, EventArgs e)
        {
            if (lstCatalog.SelectedIndex < 0) return;
            internalClipboard = items[lstCatalog.SelectedIndex].ToString(SaveOptions.DisableFormatting);
            MessageBox.Show("Item copied to internal clipboard.", "Copy", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnPaste_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(internalClipboard)) return;
            PushUndo();
            var el = XElement.Parse(internalClipboard);
            items.Add(new XElement(el));
            RefreshList();
            lstCatalog.SelectedIndex = items.Count - 1;
        }

        private void btnUndo_Click(object sender, EventArgs e)
        {
            if (undoStack.Count == 0) return;
            redoStack.Push(GetCatalogSnapshot());
            var snap = undoStack.Pop();
            RestoreSnapshot(snap);
        }

        private void btnRedo_Click(object sender, EventArgs e)
        {
            if (redoStack.Count == 0) return;
            undoStack.Push(GetCatalogSnapshot());
            var snap = redoStack.Pop();
            RestoreSnapshot(snap);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            var term = (txtSearch.Text ?? "").Trim();
            if (string.IsNullOrEmpty(term)) return;
            lastSearchTerm = term;
            lastSearchIndex = -1;
            FindNext();
        }

        private void btnSearchNext_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(lastSearchTerm))
            {
                btnSearch_Click(sender, e);
                return;
            }
            FindNext();
        }

        private void FindNext()
        {
            if (string.IsNullOrEmpty(lastSearchTerm)) return;
            int start = lastSearchIndex + 1;
            for (int i = start; i < items.Count; i++)
            {
                var x = items[i];
                if (MatchesSearch(x, lastSearchTerm))
                {
                    lstCatalog.SelectedIndex = i;
                    lastSearchIndex = i;
                    return;
                }
            }
            // wrap
            for (int i = 0; i <= lastSearchIndex; i++)
            {
                var x = items[i];
                if (MatchesSearch(x, lastSearchTerm))
                {
                    lstCatalog.SelectedIndex = i;
                    lastSearchIndex = i;
                    return;
                }
            }
            MessageBox.Show("No more matches.", "Search", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private bool MatchesSearch(XElement x, string term)
        {
            term = term.ToLowerInvariant();
            string all = string.Join(" ", x.Elements().Select(e => e.Value)).ToLowerInvariant();
            if (all.Contains(term)) return true;
            // check author subelement
            var author = x.Element("Author");
            if (author != null)
            {
                var authorAll = string.Join(" ", author.Elements().Select(e => e.Value)).ToLowerInvariant();
                if (authorAll.Contains(term)) return true;
            }
            return false;
        }
    }
}
