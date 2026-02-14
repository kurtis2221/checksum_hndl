using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace checksum_hndl
{
    internal class ConfigLoader
    {
        private const string CONFIG_FILE = "checksum_hndl.ini";
        private const char LINE_COMM = '#';
        private const char LINE_DELIM = '=';

        private static string config_file_full;

        public static float Font = 8;
        public static bool Style = true;
        public static bool Resp = true;
        public static string Format = null;
        public static int Buffer = 1024 * 128;
        public static bool MergeOverwrite = false;
        public static bool NewIncludeFolders = false;
        public static bool IncludeSubFolders = false;
        public static bool AddFilteredNewFiles = true;
        public static bool CheckFiltered = true;
        public static bool RecalcFiltered = true;
        public static bool KeepBackup = true;
        public static bool SaveUTF8 = true;
        public static bool UTF8BOM = false;
        public static bool StatusSound = true;
        public static bool ConfirmCheck = true;
        public static bool ConfirmRecalc = true;
        public static bool ConfirmDelete = true;
        public static bool ConfirmChangeFormat = true;
        public static bool ConfirmCancel = true;
        public static bool ConfirmCancelClose = true;
        public static bool CheckUnsaved = true;
        public static bool UnsavedNoSave = false;

        public static void LoadConfig()
        {
            if (config_file_full == null)
            {
                config_file_full = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, CONFIG_FILE));
            }
            try
            {
                if (!File.Exists(config_file_full))
                {
                    File.WriteAllText(config_file_full, Properties.Resources.checksum_hndl);
                }
            }
            catch { }
            if (File.Exists(config_file_full))
            {
                using (StreamReader sr = new StreamReader(config_file_full, Encoding.Default, true))
                {
                    while (sr.Peek() > -1)
                    {
                        string line = sr.ReadLine();
                        if (line.Length == 0 || line[0] == LINE_COMM) continue;
                        int idx = line.IndexOf(LINE_DELIM);
                        if (idx == -1) continue;
                        string name = line.Substring(0, idx);
                        string val = line.Substring(idx + 1);
                        switch (name)
                        {
                            case "Font":
                                Font = float.Parse(val);
                                break;
                            case "Style":
                                Style = StrToBool(val);
                                break;
                            case "Resp":
                                Resp = StrToBool(val);
                                break;
                            case "Format":
                                Format = val;
                                break;
                            case "Buffer":
                                Buffer = int.Parse(val);
                                break;
                            case "MergeOverwrite":
                                MergeOverwrite = StrToBool(val);
                                break;
                            case "NewIncludeFolders":
                                NewIncludeFolders = StrToBool(val);
                                break;
                            case "IncludeSubFolders":
                                IncludeSubFolders = StrToBool(val);
                                break;
                            case "AddFilteredNewFiles":
                                AddFilteredNewFiles = StrToBool(val);
                                break;
                            case "CheckFiltered":
                                CheckFiltered = StrToBool(val);
                                break;
                            case "RecalcFiltered":
                                RecalcFiltered = StrToBool(val);
                                break;
                            case "KeepBackup":
                                KeepBackup = StrToBool(val);
                                break;
                            case "SaveUTF8":
                                SaveUTF8 = StrToBool(val);
                                break;
                            case "UTF8BOM":
                                UTF8BOM = StrToBool(val);
                                break;
                            case "StatusSound":
                                StatusSound = StrToBool(val);
                                break;
                            case "ConfirmCheck":
                                ConfirmCheck = StrToBool(val);
                                break;
                            case "ConfirmRecalc":
                                ConfirmRecalc = StrToBool(val);
                                break;
                            case "ConfirmDelete":
                                ConfirmDelete = StrToBool(val);
                                break;
                            case "ConfirmChangeFormat":
                                ConfirmChangeFormat = StrToBool(val);
                                break;
                            case "ConfirmCancel":
                                ConfirmCancel = StrToBool(val);
                                break;
                            case "ConfirmCancelClose":
                                ConfirmCancelClose = StrToBool(val);
                                break;
                            case "CheckUnsaved":
                                CheckUnsaved = StrToBool(val);
                                break;
                            case "UnsavedNoSave":
                                UnsavedNoSave = StrToBool(val);
                                break;
                        }
                    }
                }
            }
        }

        public static void SaveConfig()
        {
            string bakfile = config_file_full + ".bak";
            try
            {
                File.Delete(bakfile);
            }
            catch { }
            File.Copy(CONFIG_FILE, bakfile);
            using (StreamReader sr = new StreamReader(bakfile))
            {
                using (StreamWriter sw = new StreamWriter(config_file_full))
                {
                    while (sr.Peek() > -1)
                    {
                        string line = sr.ReadLine();
                        if (line.Length == 0 || line[0] == LINE_COMM)
                        {
                            sw.WriteLine(line);
                            continue;
                        }
                        int idx = line.IndexOf(LINE_DELIM);
                        if (idx == -1)
                        {
                            sw.WriteLine(line);
                            continue;
                        }
                        string name = line.Substring(0, idx);
                        sw.Write(name + LINE_DELIM);
                        switch (name)
                        {
                            case "Font":
                                sw.WriteLine(Font);
                                break;
                            case "Style":
                                sw.WriteLine(BoolToStr(Style));
                                break;
                            case "Resp":
                                sw.WriteLine(BoolToStr(Resp));
                                break;
                            case "Format":
                                sw.WriteLine(Format);
                                break;
                            case "Buffer":
                                sw.WriteLine(Buffer);
                                break;
                            case "MergeOverwrite":
                                sw.WriteLine(BoolToStr(MergeOverwrite));
                                break;
                            case "NewIncludeFolders":
                                sw.WriteLine(BoolToStr(NewIncludeFolders));
                                break;
                            case "IncludeSubFolders":
                                sw.WriteLine(BoolToStr(IncludeSubFolders));
                                break;
                            case "AddFilteredNewFiles":
                                sw.WriteLine(BoolToStr(AddFilteredNewFiles));
                                break;
                            case "CheckFiltered":
                                sw.WriteLine(BoolToStr(CheckFiltered));
                                break;
                            case "RecalcFiltered":
                                sw.WriteLine(BoolToStr(RecalcFiltered));
                                break;
                            case "KeepBackup":
                                sw.WriteLine(BoolToStr(KeepBackup));
                                break;
                            default:
                                string val = line.Substring(idx + 1);
                                sw.WriteLine(val);
                                break;
                        }
                    }
                }
            }
            try
            {
                File.Delete(bakfile);
            }
            catch { }
        }

        private static bool StrToBool(string val)
        {
            return val != "0";
        }

        private static string BoolToStr(bool val)
        {
            return val ? "1" : "0";
        }
    }
}
