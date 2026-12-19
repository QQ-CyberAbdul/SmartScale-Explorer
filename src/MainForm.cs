using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;

namespace SmartScaleExplorer
{
    public class MainForm : Form
    {
        private TextBox txtPath = null!;
        private CheckBox chkBinary = null!;
        private ListView listView = null!;
        private Label lblStatus = null!;
        private string currentPath;

        public MainForm(string startPath)
        {
            currentPath = startPath;
            BuildUI();
            _ = ScanAsync(currentPath);
        }

        private void BuildUI()
        {
            Text = "SmartScale Explorer (1.00 - 999.99) :: QQ-CyberAbdul";
            Size = new Size(920, 600);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(18, 18, 22);
            ForeColor = Color.WhiteSmoke;
            Font = new Font("Segoe UI", 10F);

            var top = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = Color.FromArgb(26, 26, 32) };
            txtPath = new TextBox { Text = currentPath, Left = 12, Top = 13, Width = 420, BackColor = Color.FromArgb(36, 36, 44), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle };

            var btnBrowse = MakeBtn("Browse", 440, 80, Color.FromArgb(55, 55, 68));
            btnBrowse.Click += (_, _) => { using var d = new FolderBrowserDialog { SelectedPath = txtPath.Text }; if (d.ShowDialog() == DialogResult.OK) { txtPath.Text = d.SelectedPath; _ = ScanAsync(d.SelectedPath); } };

            var btnScan = MakeBtn("Scan", 528, 70, Color.FromArgb(180, 35, 35));
            btnScan.Click += (_, _) => _ = ScanAsync(txtPath.Text);

            chkBinary = new CheckBox { Text = "Binary (1024)", Left = 608, Top = 15, Width = 120, ForeColor = Color.LightGray };
            chkBinary.CheckedChanged += (_, _) => _ = ScanAsync(txtPath.Text);

            var btnMenu = MakeBtn("+ Explorer Menu", 735, 155, Color.FromArgb(35, 110, 65));
            btnMenu.Click += (_, _) => RegisterMenu();

            top.Controls.AddRange(new Control[] { txtPath, btnBrowse, btnScan, chkBinary, btnMenu });

            listView = new ListView { Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true, BackColor = Color.FromArgb(22, 22, 27), ForeColor = Color.WhiteSmoke, BorderStyle = BorderStyle.None };
            listView.Columns.Add("Name", 380);
            listView.Columns.Add("Type", 90);
            listView.Columns.Add("Smart Size (1 - 999.99)", 180);
            listView.Columns.Add("Exact Bytes", 180);
            listView.DoubleClick += (_, _) => { if (listView.SelectedItems.Count > 0 && listView.SelectedItems[0].Tag is string p && Directory.Exists(p)) { txtPath.Text = p; _ = ScanAsync(p); } };

            lblStatus = new Label { Dock = DockStyle.Bottom, Height = 28, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(12, 0, 0, 0), BackColor = Color.FromArgb(14, 14, 18), ForeColor = Color.Silver, Text = "Ready." };

            Controls.Add(listView);
            Controls.Add(top);
            Controls.Add(lblStatus);
        }

        private static Button MakeBtn(string text, int left, int width, Color bg)
        {
            var b = new Button { Text = text, Left = left, Top = 11, Width = width, Height = 28, FlatStyle = FlatStyle.Flat, BackColor = bg, ForeColor = Color.White, Cursor = Cursors.Hand };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        private async Task ScanAsync(string path)
        {
            if (!Directory.Exists(path)) { lblStatus.Text = "Invalid path."; return; }
            currentPath = path;
            bool bin = chkBinary.Checked;
            lblStatus.Text = $"Scanning: {path} ...";
            listView.Items.Clear();

            var data = await Task.Run(() =>
            {
                var list = new List<(string Name, string Type, long Bytes, string Full)>();
                var di = new DirectoryInfo(path);
                try
                {
                    foreach (var d in di.GetDirectories()) list.Add((d.Name, "Folder", GetFolderBytes(d), d.FullName));
                    foreach (var f in di.GetFiles()) list.Add((f.Name, f.Extension.ToUpperInvariant(), f.Length, f.FullName));
                }
                catch { }
                return list.OrderByDescending(x => x.Bytes).ToList();
            });

            listView.BeginUpdate();
            long total = 0;
            foreach (var x in data)
            {
                total += x.Bytes;
                var item = new ListViewItem(x.Name) { Tag = x.Full };
                item.SubItems.Add(x.Type);
                item.SubItems.Add(SmartUnitFormatter.Format(x.Bytes, bin));
                item.SubItems.Add($"{x.Bytes:N0} B");
                if (x.Type == "Folder") item.ForeColor = Color.FromArgb(255, 195, 110);
                listView.Items.Add(item);
            }
            listView.EndUpdate();
            lblStatus.Text = $"Items: {data.Count} | Total: {SmartUnitFormatter.Format(total, bin)} ({total:N0} Bytes)";
        }

        private static long GetFolderBytes(DirectoryInfo dir)
        {
            long sum = 0;
            try { foreach (var f in dir.EnumerateFiles("*", new EnumerationOptions { IgnoreInaccessible = true, RecurseSubdirectories = true })) sum += f.Length; } catch { }
            return sum;
        }

        private static void RegisterMenu()
        {
            try
            {
                string exe = Environment.ProcessPath ?? Application.ExecutablePath;
                using var k1 = Registry.CurrentUser.CreateSubKey(@"Software\Classes\Directory\shell\SmartScaleExplorer");
                k1.SetValue("", "Open with SmartScale (1 - 999.99)");
                k1.SetValue("Icon", exe);
                using var c1 = k1.CreateSubKey("command");
                c1.SetValue("", "\"" + exe + "\" \"%1\"");

                using var k2 = Registry.CurrentUser.CreateSubKey(@"Software\Classes\Directory\Background\shell\SmartScaleExplorer");
                k2.SetValue("", "Open with SmartScale (1 - 999.99)");
                k2.SetValue("Icon", exe);
                using var c2 = k2.CreateSubKey("command");
                c2.SetValue("", "\"" + exe + "\" \"%V\"");

                MessageBox.Show("Added to Windows Explorer Right-Click Menu!", "SmartScale Explorer", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}
