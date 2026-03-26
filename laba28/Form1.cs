using System;
using System.IO;
using System.Windows.Forms;

namespace laba28
{
    public partial class Form1 : Form
    {
        string currentPath = "";

        public Form1()
        {
            InitializeComponent();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog fbd = new FolderBrowserDialog();

            if (fbd.ShowDialog() == DialogResult.OK)
            {
                currentPath = fbd.SelectedPath;
                textBoxPath.Text = currentPath;
                LoadFiles();
            }
        }

        void LoadFiles()
        {
            listBoxFiles.Items.Clear();

            if (Directory.Exists(currentPath))
            {
                string[] files = Directory.GetFiles(currentPath);
                string[] dirs = Directory.GetDirectories(currentPath);

                foreach (var dir in dirs)
                    listBoxFiles.Items.Add("[Папка] " + Path.GetFileName(dir));

                foreach (var file in files)
                    listBoxFiles.Items.Add(Path.GetFileName(file));
            }
        }

        private void btnCreateDir_Click(object sender, EventArgs e)
        {
            if (currentPath == "") return;

            string folderName = "NewFolder";
            string folderPath = Path.Combine(currentPath, folderName);

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
                LoadFiles();
            }
        }

        private void btnDeleteDir_Click(object sender, EventArgs e)
        {
            if (listBoxFiles.SelectedItem == null) return;

            string item = listBoxFiles.SelectedItem.ToString();

            if (item.StartsWith("[Папка] "))
            {
                string folderName = item.Replace("[Папка] ", "");
                string folderPath = Path.Combine(currentPath, folderName);

                if (Directory.Exists(folderPath))
                {
                    Directory.Delete(folderPath, true);
                    LoadFiles();
                }
            }
        }

        private void btnCreateFile_Click(object sender, EventArgs e)
        {
            if (currentPath == "") return;

            string filePath = Path.Combine(currentPath, "newfile.txt");

            if (!File.Exists(filePath))
            {
                File.WriteAllText(filePath, "Hello");
                LoadFiles();
            }
        }

        private void btnDeleteFile_Click(object sender, EventArgs e)
        {
            if (listBoxFiles.SelectedItem == null) return;

            string item = listBoxFiles.SelectedItem.ToString();

            if (!item.StartsWith("[Папка] "))
            {
                string filePath = Path.Combine(currentPath, item);

                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                    LoadFiles();
                }
            }
        }

        private void btnCopyFile_Click(object sender, EventArgs e)
        {
            if (listBoxFiles.SelectedItem == null) return;

            string item = listBoxFiles.SelectedItem.ToString();

            if (!item.StartsWith("[Папка] "))
            {
                string sourcePath = Path.Combine(currentPath, item);
                string destPath = Path.Combine(currentPath, "copy_" + item);

                if (File.Exists(sourcePath))
                {
                    File.Copy(sourcePath, destPath, true);
                    LoadFiles();
                }
            }
        }
    }
}