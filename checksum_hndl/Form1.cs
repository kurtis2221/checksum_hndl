using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Crc32 = System.IO.Hashing.Crc32;

namespace checksum_hndl
{
    public partial class Form1 : Form
    {
        private static string TITLE;
        private static int BUFFER_SIZE;

        [Flags]
        enum CRCValid
        {
            None = 0,
            Ok = 1 << 0,
            BadCRC = 1 << 1,
            Missing = 1 << 2,
            Error = 1 << 3
        }

        enum ProgramMode
        {
            None,
            Add,
        }

        class CRCFile
        {
            public string name;
            public string ext;
            public Func<string, string> hndl;
            public bool legacy;

            public CRCFile(string name, string ext, Func<string, string> hndl)
            {
                this.name = name;
                this.ext = ext;
                this.hndl = hndl;
            }

            public override string ToString()
            {
                return name + " - " + ext;
            }
        }

        class CRCData
        {
            public CRCValid status;
            public string filename;
            public string crc;
            public string crc_calc;

            public CRCData(string filename, string crc)
            {
                this.filename = filename;
                this.crc = crc;
            }

            public override string ToString()
            {
                return string.Format("{0} - {1} - {2} - {3}", status, filename, crc, crc_calc);
            }
        }

        private List<CRCFile> file_types;
        //
        private List<CRCData> file_list;
        private List<CRCData> file_list_filtered;
        private List<string> file_list_tmp;
        private List<string> file_list_tmp_filtered;
        //
        private CRCFile crc_method;
        private string current_file;
        private List<CRCData> current_file_list;
        private ProgramMode current_mode;
        private Task current_task;
        private List<Control> mode_none_controls;
        private List<Control> mode_add_controls;
        private List<Control> task_lock_controls;
        //
        private bool modified_file;
        private bool abort_task;

        public Form1(string filename)
        {
            InitBefore();
            InitializeComponent();
            InitAfter(filename);
        }

        private void InitBefore()
        {
            try
            {
                ConfigLoader.LoadConfig();
            }
            catch (Exception ex)
            {
                MsgBox(ex.Message, MessageBoxIcon.Error);
            }
            if (ConfigLoader.Style)
            {
                Application.EnableVisualStyles();
            }
        }

        private void InitAfter(string filename)
        {
            file_types = new List<CRCFile>()
            {
                new CRCFile("crc32", "sfv", CalculateCRC32) { legacy = true },
                new CRCFile("md5", "md5", CalculateMD5),
                new CRCFile("sha", "sha", CalculateSHA),
                new CRCFile("sha", "sha1", CalculateSHA),
                new CRCFile("sha256", "sha256", CalculateSHA256),
                new CRCFile("sha512", "sha512", CalculateSHA512)
            };
            file_list = new List<CRCData>();
            file_list_filtered = new List<CRCData>();
            file_list_tmp = new List<string>();
            file_list_tmp_filtered = new List<string>();
            current_file_list = file_list;
            mode_none_controls = new List<Control>()
            {
                bt_reorder, bt_check, bt_check_sel, cb_format, bt_ch_form, bt_recalc, bt_recalc_sel, bt_merge, bt_add_folder,
                ch_filt_none, ch_filt_ok, ch_filt_missing, ch_filt_bad, ch_filt_error
            };
            mode_add_controls = new List<Control>()
            {
                bt_search_add, bt_search_add_sel
            };
            task_lock_controls = Controls.Cast<Control>().Where(x => x != bt_cancel).ToList();
            //
            TITLE = Text;
            //Designer conflict, always caused modified status
            Menu = mainMenu1;
            MinimumSize = Size;
            BUFFER_SIZE = ConfigLoader.Buffer;
            ofd.Filter = "Supported files|" + string.Join(";", file_types.Select(x => "*." + x.ext));
            cb_format.Items.AddRange(file_types.ToArray());
            crc_method = file_types.Find(x => x.ext == ConfigLoader.Format) ?? file_types[0];
            cb_format.SelectedItem = crc_method;
            ConfigLoadValues();
            //
            if (ConfigLoader.Font != 8)
            {
                Font = new Font(Font.FontFamily, ConfigLoader.Font);
            }
            if (ConfigLoader.Resp)
            {
                ch_filt_ok.CheckedChanged += bt_filter_Click;
                ch_filt_missing.CheckedChanged += bt_filter_Click;
                ch_filt_bad.CheckedChanged += bt_filter_Click;
                ch_filt_error.CheckedChanged += bt_filter_Click;
                ch_filt_none.CheckedChanged += bt_filter_Click;
                tb_filter.TextChanged += bt_filter_Click;
            }
            else
            {
                tb_filter.KeyDown += tb_filter_KeyDown;
            }
            if (!string.IsNullOrWhiteSpace(filename))
            {
                SetCurrentFile(filename);
            }
        }

        private void ConfigLoadValues()
        {
            mi_merge_overw.Checked = ConfigLoader.MergeOverwrite;
            mi_new_incl_folders.Checked = ConfigLoader.NewIncludeFolders;
            mi_filtered_add.Checked = ConfigLoader.AddFilteredNewFiles;
            mi_filtered_check.Checked = ConfigLoader.CheckFiltered;
            mi_filtered_recalc.Checked = ConfigLoader.RecalcFiltered;
            mi_keep_bak.Checked = ConfigLoader.KeepBackup;
        }

        private void ConfigSaveValues()
        {
            ConfigLoader.MergeOverwrite = mi_merge_overw.Checked;
            ConfigLoader.NewIncludeFolders = mi_new_incl_folders.Checked;
            ConfigLoader.AddFilteredNewFiles = mi_filtered_add.Checked;
            ConfigLoader.CheckFiltered = mi_filtered_check.Checked;
            ConfigLoader.RecalcFiltered = mi_filtered_recalc.Checked;
            ConfigLoader.KeepBackup = mi_keep_bak.Checked;
        }

        private async Task RunTask(Action task)
        {
            abort_task = false;
            var tmp = task_lock_controls.Select(x => (x, x.Enabled)).ToList();
            tmp.ForEach(x => x.x.Enabled = false);
            current_task = Task.Run(task);
            await current_task;
            current_task = null;
            tmp.ForEach(x => x.x.Enabled = x.Enabled);
        }

        private void SetCurrentFile(string fname)
        {
            current_file = fname;
            if (string.IsNullOrEmpty(fname))
            {
                Text = TITLE;
                return;
            }
            Text = TITLE + " - " + Path.GetFileName(fname);
        }

        private async Task LoadFile(string fname)
        {
            file_list.Clear();
            file_list_filtered.Clear();
            current_file_list = file_list;
            string dir = Path.GetDirectoryName(fname);
            Environment.CurrentDirectory = dir;
            await LoadFileEx(fname, file_list, false);
            Table_ShowData_Full();
        }

        private async Task LoadFileEx(string fname, List<CRCData> file_list, bool merge)
        {
            string ext = Path.GetExtension(fname);
            CRCFile tmp_crc = null;
            if (ext.Length > 0)
            {
                ext = ext.Substring(1);
                tmp_crc = file_types.Find(x => x.ext == ext);
            }
            if (merge && tmp_crc != crc_method)
            {
                MsgBox("Merge failed! Different checksum type!", MessageBoxIcon.Error);
                return;
            }
            if (tmp_crc == null)
            {
                MsgBox("Unknown file type!", MessageBoxIcon.Error);
                SetCurrentFile(null);
                return;
            }
            crc_method = tmp_crc;
            SetCurrentFile(fname);
            ProgressMarqueue();
            cb_format.Text = crc_method.name + " - " + crc_method.ext;
            if (crc_method == null) return;
            await RunTask(() =>
            {
                try
                {
                    using (StreamReader sr = new StreamReader(fname, Encoding.Default, true))
                    {
                        while (sr.Peek() > -1)
                        {
                            string line = sr.ReadLine();
                            if (line.StartsWith(";")) continue;
                            if (!ProcessCRCLine(line, crc_method.legacy, out string file, out string crc)) continue;
                            file_list.Add(new CRCData(file, crc));
                            if (AbortedTask()) return;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MsgBox(ex.Message, MessageBoxIcon.Error);
                }
            });
            ShowFileCount();
            lb_result.Text = "";
            ProgressNormal();
        }

        private async Task SaveFile(string fname)
        {
            ProgressMarqueue();
            string save_format = crc_method.legacy ? "{0} {1}" : "{1} *{0}";
            await RunTask(() =>
            {
                try
                {
                    //Backup file for system crash, power outage, etc.
                    string bakfile = fname + ".bak";
                    try
                    {
                        File.Delete(bakfile);
                    }
                    catch { }
                    if (File.Exists(fname))
                        File.Copy(fname, bakfile);
                    using (StreamWriter sw = new StreamWriter(fname, false, Encoding.Default))
                    {
                        foreach (CRCData file in file_list)
                        {
                            sw.WriteLine(save_format, file.filename, file.crc);
                            if (AbortedTask()) return;
                        }
                    }
                    if (!mi_keep_bak.Checked)
                    {
                        try
                        {
                            File.Delete(bakfile);
                        }
                        catch { }
                    }
                    modified_file = false;
                }
                catch (Exception ex)
                {
                    MsgBox(ex.Message, MessageBoxIcon.Error);
                }
            });
            SetCurrentFile(fname);
            ProgressNormal();
        }

        private async Task SearchForNewFiles(bool newfile, IEnumerable<string> userdir = null)
        {
            if (current_file == null) return;
            ProgressMarqueue();
            await RunTask(() =>
            {
                try
                {
                    file_list_tmp.Clear();
                    file_list_filtered.Clear();
                    string basedir = Environment.CurrentDirectory;
                    int basedir_len = basedir.Length + 1;
                    HashSet<string> dirs;
                    if (userdir == null)
                    {
                        dirs = new HashSet<string>();
                        dirs.Add(basedir);
                        foreach (CRCData file in file_list)
                        {
                            string dir = Path.GetDirectoryName(Path.GetFullPath(file.filename));
                            dirs.Add(dir);
                            if (AbortedTask()) return;
                        }
                    }
                    else
                    {
                        dirs = userdir.ToHashSet();
                    }
                    HashSet<string> files = new HashSet<string>();
                    foreach (string dir in dirs)
                    {
                        try
                        {
                            foreach (string file in Directory.GetFiles(dir))
                            {
                                files.Add(AbsoluteToRelativePath(file, basedir, basedir_len));
                                if (AbortedTask()) return;
                            }
                        }
                        catch (Exception)
                        {
                        }
                    }
                    foreach (CRCData file in file_list)
                    {
                        files.RemoveWhere(x => string.Compare(x, file.filename, true) == 0);
                        if (AbortedTask()) return;
                    }
                    string current_file_alt = AbsoluteToRelativePath(current_file, basedir, basedir_len);
                    files.RemoveWhere(x => string.Compare(x, current_file_alt, true) == 0);
                    file_list_tmp = files.ToList();
                }
                catch (Exception ex)
                {
                    MsgBox(ex.Message, MessageBoxIcon.Error);
                }
            });
            if (newfile)
            {
                await Table_AddItems(file_list_tmp);
            }
            else
            {
                if (file_list_tmp.Count > 0)
                {
                    Table_ShowData_Temp();
                    SetProgramMode(ProgramMode.Add);
                }
                else
                {
                    MsgBox("No new files found.", MessageBoxIcon.Information);
                }
            }
            ProgressNormal();
        }

        private bool ProcessCRCLine(string line, bool legacy, out string file, out string crc)
        {
            file = null;
            crc = null;
            if (legacy)
            {
                int idx = line.LastIndexOf(' ');
                if (idx == -1) return false;
                file = line.Substring(0, idx);
                crc = line.Substring(idx + 1);
            }
            else
            {
                int idx = line.IndexOf(' ');
                if (idx == -1) return false;
                crc = line.Substring(0, idx);
                file = line.Substring(idx + 2); //Skip *
            }
            return true;
        }

        private void CheckCRC(CRCFile crc_method, CRCData data)
        {
            string filename = data.filename;
            string crc = data.crc;
            CRCValid res = CRCValid.None;
            try
            {
                if (!File.Exists(filename))
                {
                    res = CRCValid.Missing;
                    return;
                }
                string crc_calc = crc_method.hndl(filename);
                data.crc_calc = crc_calc;
                res = string.Compare(crc, crc_calc, true) == 0 ? CRCValid.Ok : CRCValid.BadCRC;
            }
            catch (Exception)
            {
                res = CRCValid.Error;
            }
            finally
            {
                data.status = res;
            }
        }

        private string CalculateCRC32(string fname)
        {
            Crc32 crc = new Crc32();
            using (FileStream fs = new FileStream(fname, FileMode.Open, FileAccess.Read))
            {
                byte[] buffer = new byte[BUFFER_SIZE];
                int size = 0;
                while ((size = fs.Read(buffer, 0, buffer.Length)) > 0)
                {
                    if (size < BUFFER_SIZE) Array.Resize(ref buffer, size);
                    crc.Append(buffer);
                }
                return crc.GetCurrentHashAsUInt32().ToString("X8");
                //return BitConverter.ToString(crc.GetCurrentHash().Reverse().ToArray()).Replace("-", "");
            }
        }

        private string CalculateBase(string fname, HashAlgorithm hash)
        {
            using (FileStream fs = new FileStream(fname, FileMode.Open, FileAccess.Read, FileShare.Read, BUFFER_SIZE))
            {
                return BitConverter.ToString(hash.ComputeHash(fs)).Replace("-", "").ToLower();
            }
        }

        private string CalculateMD5(string fname)
        {
            return CalculateBase(fname, MD5.Create());
        }

        private string CalculateSHA(string fname)
        {
            return CalculateBase(fname, SHA1.Create());
        }

        private string CalculateSHA256(string fname)
        {
            return CalculateBase(fname, SHA256.Create());
        }

        private string CalculateSHA512(string fname)
        {
            return CalculateBase(fname, SHA512.Create());
        }

        private async Task CalculateChecksums(List<CRCData> files)
        {
            float cnt = 0;
            int max = files.Count;
            pb_load.Value = 0;
            await RunTask(() =>
            {
                foreach (CRCData data in files)
                {
                    try
                    {
                        cnt += 100;
                        string filename = data.filename;
                        data.crc = crc_method.hndl(filename);
                        data.status = CRCValid.Ok;
                        InvokeSetProgressBar((int)(cnt / max));
                        if (AbortedTask()) return;
                    }
                    catch (Exception)
                    {
                    }
                }
            });
            Table_ShowData_Current();
        }

        private async Task CheckChecksums(List<CRCData> files)
        {
            float cnt = 0;
            int max = files.Count;
            pb_load.Value = 0;
            await RunTask(() =>
            {
                foreach (CRCData file in files)
                {
                    CheckCRC(crc_method, file);
                    cnt += 100;
                    InvokeSetProgressBar((int)(cnt / max));
                    if (AbortedTask()) return;
                }
            });
            ShowCRCResults();
            Table_ShowData_Current();
        }

        private string AbsoluteToRelativePath(string file, string basedir, int basedir_len)
        {
            int idx = file.IndexOf(basedir);
            string tmp;
            if (idx != -1) tmp = file.Substring(basedir_len);
            else tmp = file;
            return tmp;
        }

        private void ShowFileCount()
        {
            lb_files.Text = current_file_list.Count.ToString() + " / " + file_list.Count.ToString();
        }

        private void ShowCRCResults()
        {
            lb_result.Text =
                "Ok: " + file_list.Count(x => x.status == CRCValid.Ok) +
                ", Bad CRC: " + file_list.Count(x => x.status == CRCValid.BadCRC) +
                ", Missing: " + file_list.Count(x => x.status == CRCValid.Missing) +
                ", Error: " + file_list.Count(x => x.status == CRCValid.Error);
        }

        private bool AbortedTask()
        {
            if (abort_task)
            {
                InvokeSetProgressBar(0);
                abort_task = false;
                return true;
            }
            return false;
        }

        private void InvokeSetProgressBar(int val)
        {
            //It should not happen, just in case
            try
            {
                Invoke((Action)delegate { pb_load.Value = val; });
            }
            catch { }
        }

        private void Table_ShowData_Full()
        {
            Table_ShowData_Internal(file_list);
        }

        private void Table_ShowData_Filtered()
        {
            Table_ShowData_Internal(file_list_filtered);
        }

        private void Table_ShowData_Temp()
        {
            Table_ShowData_Internal(file_list_tmp);
        }

        private void Table_ShowData_Temp_Filtered()
        {
            Table_ShowData_Internal(file_list_tmp_filtered);
        }

        private void Table_ShowData_Current()
        {
            Table_ShowData_Internal(li_files.DataSource);
        }

        private void Table_ShowData_FileList()
        {
            Table_ShowData_Internal(current_file_list);
        }

        private void Table_ShowData_Internal(object data)
        {
            li_files.BeginUpdate();
            int idx = li_files.TopIndex;
            //List<CRCData> selected_idxs = li_files.SelectedItems.Cast<CRCData>().ToList();
            li_files.DataSource = null;
            li_files.DataSource = data;
            if (data != file_list_tmp && data != file_list_tmp_filtered)
                current_file_list = (List<CRCData>)data;
            li_files.TopIndex = idx;
            //selected_idxs.ForEach(x => li_files.SelectedItems.Add(x));
            li_files.EndUpdate();
        }

        private void SetProgramMode(ProgramMode mode)
        {
            if (current_mode != mode)
            {
                bool is_none = mode == ProgramMode.None;
                mode_none_controls.ForEach(x => x.Enabled = is_none);
                mode_add_controls.ForEach(x => x.Enabled = !is_none);
            }
            current_mode = mode;
        }

        private void ProgressMarqueue()
        {
            pb_load.Value = 1;
            pb_load.Style = ProgressBarStyle.Marquee;
        }

        private void ProgressNormal()
        {
            pb_load.Value = 0;
            pb_load.Style = ProgressBarStyle.Blocks;
        }

        private DialogResult MsgBox(string msg, MessageBoxIcon icon, MessageBoxButtons btn = MessageBoxButtons.OK)
        {
            return MessageBox.Show(msg, TITLE, btn, icon);
        }

        private async Task Table_AddItems(IEnumerable<string> files)
        {
            await RunTask(() =>
            {
                foreach (string file in files)
                {
                    try
                    {
                        string crc_calc = crc_method.hndl(file);
                        file_list.Add(new CRCData(file, crc_calc));
                        if (AbortedTask()) return;
                    }
                    catch (Exception)
                    {
                    }
                }
            });
            file_list_tmp.Clear();
            file_list_tmp_filtered.Clear();
            Table_ShowData_FileList();
            ShowFileCount();
            SetProgramMode(ProgramMode.None);
        }

        private bool CheckUnsavedFile()
        {
            if (!modified_file) return true;
            DialogResult res = MsgBox("Save file changes?", MessageBoxIcon.Warning, MessageBoxButtons.YesNoCancel);
            if (res == DialogResult.Yes)
            {
                mi_save.PerformClick();
            }
            else if (res == DialogResult.Cancel)
            {
                return false;
            }
            modified_file = false;
            return true;
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            if (current_file != null)
            {
                current_file = Path.GetFullPath(current_file);
                await LoadFile(current_file);
            }
        }

        private async void bt_check_Click(object sender, EventArgs e)
        {
            if (current_file == null) return;
            if (MsgBox("Check all files?", MessageBoxIcon.Question, MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            if (mi_filtered_check.Checked)
            {
                await CheckChecksums(current_file_list);
            }
            else
            {
                await CheckChecksums(file_list);
            }
        }

        private async void bt_check_sel_Click(object sender, EventArgs e)
        {
            if (current_file == null) return;
            List<CRCData> tmp = li_files.SelectedItems.Cast<CRCData>().ToList();
            await CheckChecksums(tmp);
        }

        private async void bt_ch_form_Click(object sender, EventArgs e)
        {
            bool has_files = file_list.Count > 0;
            if (has_files)
            {
                if (MsgBox("Change CRC format? Are you sure?", MessageBoxIcon.Warning, MessageBoxButtons.YesNo) != DialogResult.Yes)
                {
                    cb_format.SelectedItem = crc_method;
                    bt_ch_form.BackColor = BackColor;
                    return;
                }
            }
            crc_method = file_types[cb_format.SelectedIndex];
            if (has_files)
            {
                await CalculateChecksums(file_list);
            }
            bt_ch_form.BackColor = BackColor;
        }

        private async void bt_search_new_Click(object sender, EventArgs e)
        {
            await SearchForNewFiles(false);
        }

        private async void bt_search_new_sel_Click(object sender, EventArgs e)
        {
            if (current_file == null) return;
            CRCData data = (CRCData)li_files.SelectedItem;
            if (data == null) return;
            try
            {
                string dir = Path.GetDirectoryName(Path.GetFullPath(data.filename));
                await SearchForNewFiles(false, new string[] { dir });
            }
            catch (Exception ex)
            {
                MsgBox(ex.Message, MessageBoxIcon.Error);
            }
        }

        private async void bt_search_add_Click(object sender, EventArgs e)
        {
            if (current_mode != ProgramMode.Add) return;
            if (mi_filtered_add.Checked)
            {
                await Table_AddItems((IEnumerable<string>)li_files.DataSource);
            }
            else
            {
                await Table_AddItems(file_list_tmp);
            }
            modified_file = true;
        }

        private async void bt_search_add_sel_Click(object sender, EventArgs e)
        {
            if (current_mode != ProgramMode.Add) return;
            List<string> tmp = li_files.SelectedItems.Cast<string>().ToList();
            await Table_AddItems(tmp);
            modified_file = true;
        }

        private async void bt_recalc_Click(object sender, EventArgs e)
        {
            if (current_file == null) return;
            if (MsgBox("Recalculate checksum for all files?", MessageBoxIcon.Question, MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            if (mi_filtered_recalc.Checked)
            {
                await CalculateChecksums(current_file_list);
            }
            else
            {
                await CalculateChecksums(file_list);
            }
            modified_file = true;
        }

        private async void bt_recalc_sel_Click(object sender, EventArgs e)
        {
            if (current_file == null) return;
            List<CRCData> selected = li_files.SelectedItems.Cast<CRCData>().ToList();
            await CalculateChecksums(selected);
            modified_file = true;
        }

        private void bt_del_Click(object sender, EventArgs e)
        {
            if (current_file == null) return;
            if (li_files.SelectedItems.Count == 0) return;
            if (current_mode == ProgramMode.None)
            {
                List<CRCData> tmp = li_files.SelectedItems.Cast<CRCData>().ToList();
                foreach (CRCData data in tmp)
                {
                    file_list.Remove(data);
                    file_list_filtered.Remove(data);
                }
                modified_file = true;
            }
            else
            {
                List<string> tmp = li_files.SelectedItems.Cast<string>().ToList();
                foreach (string data in tmp)
                {
                    file_list_tmp.Remove(data);
                    file_list_tmp_filtered.Remove(data);
                }
            }
            ShowFileCount();
            Table_ShowData_Current();
        }

        private void bt_del_all_Click(object sender, EventArgs e)
        {
            if (current_file == null) return;
            if (MsgBox("Delete all currently filtered data?", MessageBoxIcon.Warning, MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            if (current_mode == ProgramMode.None)
            {
                List<CRCData> tmp = file_list_filtered.ToList();
                foreach (CRCData data in tmp)
                {
                    file_list.Remove(data);
                    file_list_filtered.Remove(data);
                }
                modified_file = true;
            }
            else
            {
                List<string> tmp = file_list_tmp_filtered.ToList();
                foreach (string data in tmp)
                {
                    file_list_tmp.Remove(data);
                    file_list_tmp_filtered.Remove(data);
                }
            }
            ShowFileCount();
            Table_ShowData_Current();
        }

        private void bt_filter_Click(object sender, EventArgs e)
        {
            if (current_mode == ProgramMode.None) FilterNormalList();
            else FilterAddList();
        }

        private void FilterNormalList()
        {
            bool find_none = ch_filt_none.Checked;
            string filter_str = tb_filter.Text;
            bool filter_str_empty = string.IsNullOrWhiteSpace(filter_str);
            CRCValid flags = 0;
            if (ch_filt_ok.Checked) flags |= CRCValid.Ok;
            if (ch_filt_bad.Checked) flags |= CRCValid.BadCRC;
            if (ch_filt_missing.Checked) flags |= CRCValid.Missing;
            if (ch_filt_error.Checked) flags |= CRCValid.Error;
            file_list_filtered.Clear();
            if (!find_none && flags == CRCValid.None)
            {
                if (filter_str_empty)
                {
                    Table_ShowData_Full();
                }
                else
                {
                    file_list_filtered = file_list.Where(x =>
                        (filter_str_empty || x.filename.IndexOf(filter_str, StringComparison.InvariantCultureIgnoreCase) != -1)
                    ).ToList();
                    Table_ShowData_Filtered();
                }
            }
            else
            {
                file_list_filtered = file_list.Where(x =>
                    (x.status & flags) != 0 || (x.status == 0 && find_none) &&
                    (filter_str_empty || x.filename.IndexOf(filter_str, StringComparison.InvariantCultureIgnoreCase) != -1)
                ).ToList();
                Table_ShowData_Filtered();
            }
            ShowFileCount();
        }

        private void FilterAddList()
        {
            string filter_str = tb_filter.Text;
            bool filter_str_empty = string.IsNullOrWhiteSpace(filter_str);
            if (filter_str_empty)
            {
                Table_ShowData_Temp();
            }
            else
            {
                file_list_tmp_filtered.Clear();
                file_list_tmp_filtered = file_list_tmp.Where(x => x.IndexOf(filter_str, StringComparison.InvariantCultureIgnoreCase) != -1).ToList();
                Table_ShowData_Temp_Filtered();
            }
        }

        private void tb_filter_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            bt_filter.PerformClick();
        }

        private void bt_cancel_Click(object sender, EventArgs e)
        {
            if (current_mode == ProgramMode.Add)
            {
                SetProgramMode(ProgramMode.None);
                Table_ShowData_FileList();
                return;
            }
            abort_task = true;
        }

        private async void bt_add_folder_Click(object sender, EventArgs e)
        {
            if (current_file == null) return;
            sfd.Filter = "";
            sfd.FileName = "Select Folder";
            if (sfd.ShowDialog() != DialogResult.OK) return;
            try
            {
                List<string> dirs = new List<string>();
                string dir = Path.GetDirectoryName(sfd.FileName);
                dirs.Add(dir);
                dirs.AddRange(Directory.GetDirectories(dir));
                await SearchForNewFiles(false, dirs);
            }
            catch (Exception ex)
            {
                MsgBox(ex.Message, MessageBoxIcon.Error);
            }
            modified_file = true;
        }

        private void bt_reorder_Click(object sender, EventArgs e)
        {
            file_list.Sort((a, b) => a.filename.CompareTo(b.filename));
            Table_ShowData_FileList();
        }

        private async void bt_merge_Click(object sender, EventArgs e)
        {
            if (ofd.ShowDialog() != DialogResult.OK) return;
            string fname = ofd.FileName;
            bool crc_overwrite = mi_merge_overw.Checked;
            List<CRCData> tmp = new List<CRCData>();
            try
            {
                await LoadFileEx(fname, tmp, true);
                string basedir = Environment.CurrentDirectory;
                int basedir_len = basedir.Length + 1;
                string dir = Path.GetDirectoryName(fname);
                Environment.CurrentDirectory = dir;
                foreach (CRCData data in tmp)
                {
                    string fullpath = Path.GetFullPath(data.filename);
                    data.filename = AbsoluteToRelativePath(fullpath, basedir, basedir_len);
                }
                for (int i = 0; i < tmp.Count; i++)
                {
                    CRCData data = tmp[i];
                    CRCData file_data = file_list.Find(x => x.filename == data.filename);
                    if (file_data != null)
                    {
                        if (crc_overwrite) file_data.crc = data.crc;
                        continue;
                    }
                    file_list.Add(data);
                }
                Environment.CurrentDirectory = basedir;
                Table_ShowData_Current();
            }
            catch (Exception ex)
            {
                MsgBox(ex.Message, MessageBoxIcon.Error);
            }
            modified_file = true;
        }

        private void cb_format_SelectedIndexChanged(object sender, EventArgs e)
        {
            bt_ch_form.BackColor = crc_method == cb_format.SelectedItem ? BackColor : Color.Pink;
        }

        private async void mi_new_Click(object sender, EventArgs e)
        {
            if (!CheckUnsavedFile()) return;
            if (crc_method == null) return;
            string ext = crc_method.ext;
            sfd.Filter = ext + " file|*." + ext;
            if (sfd.ShowDialog() != DialogResult.OK) return;
            try
            {
                string dir = Path.GetDirectoryName(sfd.FileName);
                Environment.CurrentDirectory = dir;
                SetCurrentFile(sfd.FileName);
                if (mi_new_incl_folders.Checked)
                {
                    List<string> dirs = new List<string>();
                    dirs.Add(dir);
                    dirs.AddRange(Directory.GetDirectories(dir, "*", mi_incl_subdir.Checked ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly));
                    await SearchForNewFiles(true, dirs);
                }
                else
                {
                    await SearchForNewFiles(true);
                }
            }
            catch (Exception ex)
            {
                MsgBox(ex.Message, MessageBoxIcon.Error);
            }
        }

        private async void mi_open_Click(object sender, EventArgs e)
        {
            if (!CheckUnsavedFile()) return;
            if (ofd.ShowDialog() != DialogResult.OK) return;
            await LoadFile(ofd.FileName);
        }

        private async void mi_save_Click(object sender, EventArgs e)
        {
            if (crc_method == null) return;
            if (current_file == null) return;
            await SaveFile(current_file);
        }

        private async void mi_saveas_Click(object sender, EventArgs e)
        {
            if (crc_method == null) return;
            string ext = crc_method.ext;
            sfd.FileName = "";
            sfd.Filter = ext + " file|*." + ext;
            sfd.InitialDirectory = Environment.CurrentDirectory;
            if (sfd.ShowDialog() != DialogResult.OK) return;
            await SaveFile(sfd.FileName);
        }

        private void mi_export_Click(object sender, EventArgs e)
        {
            sfd.Filter = "txt file|*.txt";
            if (sfd.ShowDialog() != DialogResult.OK) return;
            string fname = sfd.FileName;
            try
            {
                using (StreamWriter sw = new StreamWriter(fname, false, Encoding.Default))
                {
                    foreach (CRCData data in file_list)
                    {
                        sw.WriteLine(data.ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                MsgBox(ex.Message, MessageBoxIcon.Error);
            }
        }

        private void mi_exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void mi_settings_check_Click(object sender, EventArgs e)
        {
            MenuItem ctrl = (MenuItem)sender;
            ctrl.Checked = !ctrl.Checked;
        }

        private void mi_save_settings_Click(object sender, EventArgs e)
        {
            ConfigSaveValues();
            try
            {
                ConfigLoader.SaveConfig();
                MsgBox("Settings saved.", MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MsgBox(ex.Message, MessageBoxIcon.Error);
            }
        }

        private void mi_about_Click(object sender, EventArgs e)
        {
            MsgBox("Program written by Kurtis (2026)\nWritten in Visual C# 2022 (.NET Framework 4.7.2)", MessageBoxIcon.Information);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.N))
            {
                mi_new.PerformClick();
            }
            else if (keyData == (Keys.Control | Keys.O))
            {
                mi_open.PerformClick();
            }
            else if (keyData == (Keys.Control | Keys.S))
            {
                mi_save.PerformClick();
            }
            else if (keyData == (Keys.Control | Keys.Shift | Keys.O))
            {
                mi_saveas.PerformClick();
            }
            else if (keyData == (Keys.Control | Keys.A))
            {
                li_files.BeginUpdate();
                int idx = li_files.TopIndex;
                for (int i = 0; i < li_files.Items.Count; i++)
                {
                    li_files.SetSelected(i, true);
                }
                li_files.TopIndex = idx;
                li_files.EndUpdate();
            }
            else if (keyData == (Keys.Control | Keys.I))
            {
                li_files.BeginUpdate();
                int idx = li_files.TopIndex;
                for (int i = 0; i < li_files.Items.Count; i++)
                {
                    li_files.SetSelected(i, !li_files.GetSelected(i));
                }
                li_files.TopIndex = idx;
                li_files.EndUpdate();
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void Form1_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop)) e.Effect = DragDropEffects.Copy;
        }

        private async void Form1_DragDrop(object sender, DragEventArgs e)
        {
            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop, false);
            if (files.Length == 1)
            {
                string file = files[0];
                string ext = Path.GetExtension(file);
                if (ext.Length > 0)
                {
                    ext = ext.Substring(1);
                    if (file_types.Find(x => x.ext == ext) != null)
                    {
                        if (!CheckUnsavedFile()) return;
                        await LoadFile(file);
                        return;
                    }
                }
            }
            if (crc_method == null || current_file == null)
            {
                MsgBox("Make a new file or open file first!", MessageBoxIcon.Error);
                return;
            }
            ProgressMarqueue();
            List<CRCData> tmp_list = new List<CRCData>();
            string basedir = Environment.CurrentDirectory;
            int basedir_len = basedir.Length + 1;
            Action<string> add_file = (file) =>
            {
                string fname = AbsoluteToRelativePath(file, basedir, basedir_len);
                string crc = crc_method.hndl(fname);
                tmp_list.Add(new CRCData(fname, crc));
            };
            await Task.Run(() =>
            {
                try
                {
                    foreach (string file in files)
                    {
                        if (Directory.Exists(file))
                        {
                            string[] dir_files = Directory.GetFiles(file, "*.*",
                                mi_incl_subdir.Checked ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly);
                            foreach (string file2 in dir_files)
                            {
                                add_file(file2);
                                if (AbortedTask()) return;
                            }
                        }
                        else
                        {
                            add_file(file);
                            if (AbortedTask()) return;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MsgBox(ex.Message, MessageBoxIcon.Error);
                }
            });
            if (tmp_list.Count > 0)
            {
                tmp_list.Sort((a, b) => a.filename.CompareTo(b.filename));
                file_list.AddRange(tmp_list);
                ShowFileCount();
                if (ConfigLoader.Resp) bt_filter.PerformClick();
                else Table_ShowData_Current();
                modified_file = true;
            }
            ProgressNormal();
        }

        private async void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (current_task != null)
            {
                if (MsgBox("Cancel current task?", MessageBoxIcon.Warning, MessageBoxButtons.YesNo) != DialogResult.Yes) return;
                abort_task = true;
                await current_task;
            }
            if (!CheckUnsavedFile()) e.Cancel = true;
        }
    }
}
