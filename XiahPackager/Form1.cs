using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using XiahPackageLibrary;
using System.IO;

namespace XiahPackager
{
    public partial class Form1 : Form
    {
        XiahPackage package = new XiahPackage();

        public Form1()
        {
            InitializeComponent();
        }

        private void loadbutton_Click(object sender, EventArgs e)
        {
            DialogResult result = openFileDialog1.ShowDialog();
            if (result == System.Windows.Forms.DialogResult.OK)
            {
                package.FilesInPackage.Clear();
                string path = openFileDialog1.FileName;
                package.LoadFromFile(path);
                UpdateListView();
            }
        }

        private void savebutton_Click(object sender, EventArgs e)
        {
            if (package.PackageName != null)
                package.SaveToFile();
            else
                MessageBox.Show("Import folder before saving!");
        }

        private void ImportButton_Click(object sender, EventArgs e)
        {
            DialogResult result = folderBrowserDialog1.ShowDialog();
            if (result == System.Windows.Forms.DialogResult.OK)
            {
                package.FilesInPackage.Clear();
                string folderPAth = folderBrowserDialog1.SelectedPath;
                DirectoryInfo dInfo = new DirectoryInfo(folderPAth);
                FileInfo[] infos = dInfo.GetFiles();
                package.FilesInPackage = package.ImportFiles(folderPAth);
                package.PackageName = dInfo.Name;
                UpdateListView();
            }
        }

        private void ExportButton_Click(object sender, EventArgs e)
        {
            if (package.PackageName != null)
                package.ExportFiles(package.FilesInPackage, package.PackageName);
            else
                MessageBox.Show("Load .xpk before exporting!");
        }

        private void UpdateListView()
        {
            FileView.Items.Clear();
            foreach (XiahFile f in package.FilesInPackage)
            {
                ListViewItem item = new ListViewItem(f.ID.ToString());
                item.SubItems.Add(f.Type.ToString());
                item.SubItems.Add(f.DataLength.ToString() + " KB");
                FileView.Items.Add(item);
            }
        }
    }
}
