namespace checksum_hndl
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.ofd = new System.Windows.Forms.OpenFileDialog();
            this.sfd = new System.Windows.Forms.SaveFileDialog();
            this.bt_check = new System.Windows.Forms.Button();
            this.bt_check_sel = new System.Windows.Forms.Button();
            this.bt_search_new = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lb_files = new System.Windows.Forms.Label();
            this.lb_result = new System.Windows.Forms.Label();
            this.bt_search_add = new System.Windows.Forms.Button();
            this.bt_recalc_sel = new System.Windows.Forms.Button();
            this.bt_del = new System.Windows.Forms.Button();
            this.bt_search_add_sel = new System.Windows.Forms.Button();
            this.ch_filt_missing = new System.Windows.Forms.CheckBox();
            this.ch_filt_bad = new System.Windows.Forms.CheckBox();
            this.ch_filt_error = new System.Windows.Forms.CheckBox();
            this.bt_filter = new System.Windows.Forms.Button();
            this.ch_filt_ok = new System.Windows.Forms.CheckBox();
            this.ch_filt_none = new System.Windows.Forms.CheckBox();
            this.tb_filter = new System.Windows.Forms.TextBox();
            this.bt_cancel = new System.Windows.Forms.Button();
            this.li_files = new System.Windows.Forms.ListBox();
            this.cb_format = new System.Windows.Forms.ComboBox();
            this.bt_ch_form = new System.Windows.Forms.Button();
            this.bt_search_new_sel = new System.Windows.Forms.Button();
            this.bt_recalc = new System.Windows.Forms.Button();
            this.bt_add_folder = new System.Windows.Forms.Button();
            this.bt_reorder = new System.Windows.Forms.Button();
            this.bt_merge = new System.Windows.Forms.Button();
            this.mainMenu1 = new System.Windows.Forms.MainMenu(this.components);
            this.mi_file = new System.Windows.Forms.MenuItem();
            this.mi_new = new System.Windows.Forms.MenuItem();
            this.mi_open = new System.Windows.Forms.MenuItem();
            this.mi_save = new System.Windows.Forms.MenuItem();
            this.mi_saveas = new System.Windows.Forms.MenuItem();
            this.mi_export = new System.Windows.Forms.MenuItem();
            this.mi_exit = new System.Windows.Forms.MenuItem();
            this.mi_settings = new System.Windows.Forms.MenuItem();
            this.mi_new_incl_folders = new System.Windows.Forms.MenuItem();
            this.mi_incl_subdir = new System.Windows.Forms.MenuItem();
            this.mi_merge_overw = new System.Windows.Forms.MenuItem();
            this.mi_filtered_add = new System.Windows.Forms.MenuItem();
            this.mi_filtered_check = new System.Windows.Forms.MenuItem();
            this.mi_filtered_recalc = new System.Windows.Forms.MenuItem();
            this.mi_keep_bak = new System.Windows.Forms.MenuItem();
            this.mi_save_utf8 = new System.Windows.Forms.MenuItem();
            this.mi_utf8bom = new System.Windows.Forms.MenuItem();
            this.mi_finishstat_snd = new System.Windows.Forms.MenuItem();
            this.menuItem4 = new System.Windows.Forms.MenuItem();
            this.mi_save_settings = new System.Windows.Forms.MenuItem();
            this.mi_confset = new System.Windows.Forms.MenuItem();
            this.mi_conf_check = new System.Windows.Forms.MenuItem();
            this.mi_conf_recalc = new System.Windows.Forms.MenuItem();
            this.mi_conf_del = new System.Windows.Forms.MenuItem();
            this.mi_conf_chform = new System.Windows.Forms.MenuItem();
            this.mi_conf_canc = new System.Windows.Forms.MenuItem();
            this.mi_conf_canc_close = new System.Windows.Forms.MenuItem();
            this.mi_check_unsaved = new System.Windows.Forms.MenuItem();
            this.mi_unsaved_nosave = new System.Windows.Forms.MenuItem();
            this.menuItem9 = new System.Windows.Forms.MenuItem();
            this.mi_save_settings2 = new System.Windows.Forms.MenuItem();
            this.mi_help = new System.Windows.Forms.MenuItem();
            this.mi_about = new System.Windows.Forms.MenuItem();
            this.bt_del_all = new System.Windows.Forms.Button();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.pb_load = new System.Windows.Forms.ToolStripProgressBar();
            this.ts_status = new System.Windows.Forms.ToolStripStatusLabel();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // bt_check
            // 
            this.bt_check.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.bt_check.Location = new System.Drawing.Point(12, 323);
            this.bt_check.Name = "bt_check";
            this.bt_check.Size = new System.Drawing.Size(128, 24);
            this.bt_check.TabIndex = 14;
            this.bt_check.Text = "Check All";
            this.bt_check.UseVisualStyleBackColor = true;
            this.bt_check.Click += new System.EventHandler(this.bt_check_Click);
            // 
            // bt_check_sel
            // 
            this.bt_check_sel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.bt_check_sel.Location = new System.Drawing.Point(146, 323);
            this.bt_check_sel.Name = "bt_check_sel";
            this.bt_check_sel.Size = new System.Drawing.Size(128, 24);
            this.bt_check_sel.TabIndex = 15;
            this.bt_check_sel.Text = "Check Selected";
            this.bt_check_sel.UseVisualStyleBackColor = true;
            this.bt_check_sel.Click += new System.EventHandler(this.bt_check_sel_Click);
            // 
            // bt_search_new
            // 
            this.bt_search_new.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.bt_search_new.Location = new System.Drawing.Point(12, 353);
            this.bt_search_new.Name = "bt_search_new";
            this.bt_search_new.Size = new System.Drawing.Size(128, 24);
            this.bt_search_new.TabIndex = 19;
            this.bt_search_new.Text = "Search New Files";
            this.bt_search_new.UseVisualStyleBackColor = true;
            this.bt_search_new.Click += new System.EventHandler(this.bt_search_new_Click);
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 291);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(31, 13);
            this.label1.TabIndex = 8;
            this.label1.Text = "Files:";
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 308);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(40, 13);
            this.label2.TabIndex = 10;
            this.label2.Text = "Result:";
            // 
            // lb_files
            // 
            this.lb_files.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lb_files.AutoSize = true;
            this.lb_files.Location = new System.Drawing.Point(58, 291);
            this.lb_files.Name = "lb_files";
            this.lb_files.Size = new System.Drawing.Size(0, 13);
            this.lb_files.TabIndex = 9;
            // 
            // lb_result
            // 
            this.lb_result.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lb_result.AutoSize = true;
            this.lb_result.Location = new System.Drawing.Point(58, 308);
            this.lb_result.Name = "lb_result";
            this.lb_result.Size = new System.Drawing.Size(0, 13);
            this.lb_result.TabIndex = 11;
            // 
            // bt_search_add
            // 
            this.bt_search_add.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.bt_search_add.Enabled = false;
            this.bt_search_add.Location = new System.Drawing.Point(146, 353);
            this.bt_search_add.Name = "bt_search_add";
            this.bt_search_add.Size = new System.Drawing.Size(128, 24);
            this.bt_search_add.TabIndex = 20;
            this.bt_search_add.Text = "Add All";
            this.bt_search_add.UseVisualStyleBackColor = true;
            this.bt_search_add.Click += new System.EventHandler(this.bt_search_add_Click);
            // 
            // bt_recalc_sel
            // 
            this.bt_recalc_sel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.bt_recalc_sel.Location = new System.Drawing.Point(548, 323);
            this.bt_recalc_sel.Name = "bt_recalc_sel";
            this.bt_recalc_sel.Size = new System.Drawing.Size(128, 24);
            this.bt_recalc_sel.TabIndex = 18;
            this.bt_recalc_sel.Text = "Recalculate Selected";
            this.bt_recalc_sel.UseVisualStyleBackColor = true;
            this.bt_recalc_sel.Click += new System.EventHandler(this.bt_recalc_sel_Click);
            // 
            // bt_del
            // 
            this.bt_del.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.bt_del.Location = new System.Drawing.Point(414, 353);
            this.bt_del.Name = "bt_del";
            this.bt_del.Size = new System.Drawing.Size(128, 24);
            this.bt_del.TabIndex = 22;
            this.bt_del.Text = "Delete Selected";
            this.bt_del.UseVisualStyleBackColor = true;
            this.bt_del.Click += new System.EventHandler(this.bt_del_Click);
            // 
            // bt_search_add_sel
            // 
            this.bt_search_add_sel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.bt_search_add_sel.Enabled = false;
            this.bt_search_add_sel.Location = new System.Drawing.Point(280, 353);
            this.bt_search_add_sel.Name = "bt_search_add_sel";
            this.bt_search_add_sel.Size = new System.Drawing.Size(128, 24);
            this.bt_search_add_sel.TabIndex = 21;
            this.bt_search_add_sel.Text = "Add Selected";
            this.bt_search_add_sel.UseVisualStyleBackColor = true;
            this.bt_search_add_sel.Click += new System.EventHandler(this.bt_search_add_sel_Click);
            // 
            // ch_filt_missing
            // 
            this.ch_filt_missing.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.ch_filt_missing.AutoSize = true;
            this.ch_filt_missing.Location = new System.Drawing.Point(481, 8);
            this.ch_filt_missing.Name = "ch_filt_missing";
            this.ch_filt_missing.Size = new System.Drawing.Size(61, 17);
            this.ch_filt_missing.TabIndex = 4;
            this.ch_filt_missing.Text = "Missing";
            this.ch_filt_missing.UseVisualStyleBackColor = true;
            // 
            // ch_filt_bad
            // 
            this.ch_filt_bad.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.ch_filt_bad.AutoSize = true;
            this.ch_filt_bad.Location = new System.Drawing.Point(548, 8);
            this.ch_filt_bad.Name = "ch_filt_bad";
            this.ch_filt_bad.Size = new System.Drawing.Size(70, 17);
            this.ch_filt_bad.TabIndex = 5;
            this.ch_filt_bad.Text = "Bad CRC";
            this.ch_filt_bad.UseVisualStyleBackColor = true;
            // 
            // ch_filt_error
            // 
            this.ch_filt_error.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.ch_filt_error.AutoSize = true;
            this.ch_filt_error.Location = new System.Drawing.Point(624, 8);
            this.ch_filt_error.Name = "ch_filt_error";
            this.ch_filt_error.Size = new System.Drawing.Size(48, 17);
            this.ch_filt_error.TabIndex = 6;
            this.ch_filt_error.Text = "Error";
            this.ch_filt_error.UseVisualStyleBackColor = true;
            // 
            // bt_filter
            // 
            this.bt_filter.Location = new System.Drawing.Point(12, 3);
            this.bt_filter.Name = "bt_filter";
            this.bt_filter.Size = new System.Drawing.Size(64, 24);
            this.bt_filter.TabIndex = 0;
            this.bt_filter.Text = "Filter";
            this.bt_filter.UseVisualStyleBackColor = true;
            this.bt_filter.Click += new System.EventHandler(this.bt_filter_Click);
            // 
            // ch_filt_ok
            // 
            this.ch_filt_ok.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.ch_filt_ok.AutoSize = true;
            this.ch_filt_ok.Location = new System.Drawing.Point(435, 8);
            this.ch_filt_ok.Name = "ch_filt_ok";
            this.ch_filt_ok.Size = new System.Drawing.Size(40, 17);
            this.ch_filt_ok.TabIndex = 3;
            this.ch_filt_ok.Text = "Ok";
            this.ch_filt_ok.UseVisualStyleBackColor = true;
            // 
            // ch_filt_none
            // 
            this.ch_filt_none.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.ch_filt_none.AutoSize = true;
            this.ch_filt_none.Location = new System.Drawing.Point(377, 8);
            this.ch_filt_none.Name = "ch_filt_none";
            this.ch_filt_none.Size = new System.Drawing.Size(52, 17);
            this.ch_filt_none.TabIndex = 2;
            this.ch_filt_none.Text = "None";
            this.ch_filt_none.UseVisualStyleBackColor = true;
            // 
            // tb_filter
            // 
            this.tb_filter.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tb_filter.Location = new System.Drawing.Point(82, 6);
            this.tb_filter.Name = "tb_filter";
            this.tb_filter.Size = new System.Drawing.Size(289, 20);
            this.tb_filter.TabIndex = 1;
            // 
            // bt_cancel
            // 
            this.bt_cancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.bt_cancel.Location = new System.Drawing.Point(414, 293);
            this.bt_cancel.Name = "bt_cancel";
            this.bt_cancel.Size = new System.Drawing.Size(128, 24);
            this.bt_cancel.TabIndex = 12;
            this.bt_cancel.Text = "Cancel";
            this.bt_cancel.UseVisualStyleBackColor = true;
            this.bt_cancel.Click += new System.EventHandler(this.bt_cancel_Click);
            // 
            // li_files
            // 
            this.li_files.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.li_files.HorizontalScrollbar = true;
            this.li_files.IntegralHeight = false;
            this.li_files.Location = new System.Drawing.Point(12, 31);
            this.li_files.Name = "li_files";
            this.li_files.ScrollAlwaysVisible = true;
            this.li_files.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
            this.li_files.Size = new System.Drawing.Size(660, 256);
            this.li_files.TabIndex = 7;
            // 
            // cb_format
            // 
            this.cb_format.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.cb_format.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_format.FormattingEnabled = true;
            this.cb_format.Location = new System.Drawing.Point(280, 326);
            this.cb_format.Name = "cb_format";
            this.cb_format.Size = new System.Drawing.Size(128, 21);
            this.cb_format.TabIndex = 16;
            this.cb_format.SelectedIndexChanged += new System.EventHandler(this.cb_format_SelectedIndexChanged);
            // 
            // bt_ch_form
            // 
            this.bt_ch_form.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.bt_ch_form.Location = new System.Drawing.Point(414, 323);
            this.bt_ch_form.Name = "bt_ch_form";
            this.bt_ch_form.Size = new System.Drawing.Size(128, 24);
            this.bt_ch_form.TabIndex = 17;
            this.bt_ch_form.Text = "Change Format";
            this.bt_ch_form.UseVisualStyleBackColor = true;
            this.bt_ch_form.Click += new System.EventHandler(this.bt_ch_form_Click);
            // 
            // bt_search_new_sel
            // 
            this.bt_search_new_sel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.bt_search_new_sel.Location = new System.Drawing.Point(12, 383);
            this.bt_search_new_sel.Name = "bt_search_new_sel";
            this.bt_search_new_sel.Size = new System.Drawing.Size(128, 24);
            this.bt_search_new_sel.TabIndex = 24;
            this.bt_search_new_sel.Text = "Search Selected Folder";
            this.bt_search_new_sel.UseVisualStyleBackColor = true;
            this.bt_search_new_sel.Click += new System.EventHandler(this.bt_search_new_sel_Click);
            // 
            // bt_recalc
            // 
            this.bt_recalc.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.bt_recalc.Location = new System.Drawing.Point(548, 353);
            this.bt_recalc.Name = "bt_recalc";
            this.bt_recalc.Size = new System.Drawing.Size(128, 24);
            this.bt_recalc.TabIndex = 23;
            this.bt_recalc.Text = "Recalculate All";
            this.bt_recalc.UseVisualStyleBackColor = true;
            this.bt_recalc.Click += new System.EventHandler(this.bt_recalc_Click);
            // 
            // bt_add_folder
            // 
            this.bt_add_folder.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.bt_add_folder.Location = new System.Drawing.Point(146, 383);
            this.bt_add_folder.Name = "bt_add_folder";
            this.bt_add_folder.Size = new System.Drawing.Size(128, 24);
            this.bt_add_folder.TabIndex = 25;
            this.bt_add_folder.Text = "Add Folder";
            this.bt_add_folder.UseVisualStyleBackColor = true;
            this.bt_add_folder.Click += new System.EventHandler(this.bt_add_folder_Click);
            // 
            // bt_reorder
            // 
            this.bt_reorder.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.bt_reorder.Location = new System.Drawing.Point(548, 293);
            this.bt_reorder.Name = "bt_reorder";
            this.bt_reorder.Size = new System.Drawing.Size(128, 24);
            this.bt_reorder.TabIndex = 13;
            this.bt_reorder.Text = "Reorder List";
            this.bt_reorder.UseVisualStyleBackColor = true;
            this.bt_reorder.Click += new System.EventHandler(this.bt_reorder_Click);
            // 
            // bt_merge
            // 
            this.bt_merge.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.bt_merge.Location = new System.Drawing.Point(548, 383);
            this.bt_merge.Name = "bt_merge";
            this.bt_merge.Size = new System.Drawing.Size(128, 24);
            this.bt_merge.TabIndex = 27;
            this.bt_merge.Text = "Merge with File";
            this.bt_merge.UseVisualStyleBackColor = true;
            this.bt_merge.Click += new System.EventHandler(this.bt_merge_Click);
            // 
            // mainMenu1
            // 
            this.mainMenu1.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.mi_file,
            this.mi_settings,
            this.mi_confset,
            this.mi_help});
            // 
            // mi_file
            // 
            this.mi_file.Index = 0;
            this.mi_file.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.mi_new,
            this.mi_open,
            this.mi_save,
            this.mi_saveas,
            this.mi_export,
            this.mi_exit});
            this.mi_file.Text = "&File";
            // 
            // mi_new
            // 
            this.mi_new.Index = 0;
            this.mi_new.Text = "&New (Ctrl+N)";
            this.mi_new.Click += new System.EventHandler(this.mi_new_Click);
            // 
            // mi_open
            // 
            this.mi_open.Index = 1;
            this.mi_open.Text = "&Open (Ctrl+O)";
            this.mi_open.Click += new System.EventHandler(this.mi_open_Click);
            // 
            // mi_save
            // 
            this.mi_save.Index = 2;
            this.mi_save.Text = "&Save (Ctrl+S)";
            this.mi_save.Click += new System.EventHandler(this.mi_save_Click);
            // 
            // mi_saveas
            // 
            this.mi_saveas.Index = 3;
            this.mi_saveas.Text = "Save &As (Ctrl+Shift+S)";
            this.mi_saveas.Click += new System.EventHandler(this.mi_saveas_Click);
            // 
            // mi_export
            // 
            this.mi_export.Index = 4;
            this.mi_export.Text = "E&xport Results";
            this.mi_export.Click += new System.EventHandler(this.mi_export_Click);
            // 
            // mi_exit
            // 
            this.mi_exit.Index = 5;
            this.mi_exit.Text = "E&xit (Alt+F4)";
            this.mi_exit.Click += new System.EventHandler(this.mi_exit_Click);
            // 
            // mi_settings
            // 
            this.mi_settings.Index = 1;
            this.mi_settings.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.mi_new_incl_folders,
            this.mi_incl_subdir,
            this.mi_merge_overw,
            this.mi_filtered_add,
            this.mi_filtered_check,
            this.mi_filtered_recalc,
            this.mi_keep_bak,
            this.mi_save_utf8,
            this.mi_utf8bom,
            this.mi_finishstat_snd,
            this.menuItem4,
            this.mi_save_settings});
            this.mi_settings.Text = "&Settings";
            // 
            // mi_new_incl_folders
            // 
            this.mi_new_incl_folders.Index = 0;
            this.mi_new_incl_folders.Text = "&New file include folders";
            this.mi_new_incl_folders.Click += new System.EventHandler(this.mi_settings_check_Click);
            // 
            // mi_incl_subdir
            // 
            this.mi_incl_subdir.Index = 1;
            this.mi_incl_subdir.Text = "&Include subfolders";
            this.mi_incl_subdir.Click += new System.EventHandler(this.mi_settings_check_Click);
            // 
            // mi_merge_overw
            // 
            this.mi_merge_overw.Index = 2;
            this.mi_merge_overw.Text = "&Merge overwrite checksums";
            this.mi_merge_overw.Click += new System.EventHandler(this.mi_settings_check_Click);
            // 
            // mi_filtered_add
            // 
            this.mi_filtered_add.Index = 3;
            this.mi_filtered_add.Text = "&Add filtered new files";
            this.mi_filtered_add.Click += new System.EventHandler(this.mi_settings_check_Click);
            // 
            // mi_filtered_check
            // 
            this.mi_filtered_check.Index = 4;
            this.mi_filtered_check.Text = "&Check filtered list";
            this.mi_filtered_check.Click += new System.EventHandler(this.mi_settings_check_Click);
            // 
            // mi_filtered_recalc
            // 
            this.mi_filtered_recalc.Index = 5;
            this.mi_filtered_recalc.Text = "&Recalculate filtered list";
            this.mi_filtered_recalc.Click += new System.EventHandler(this.mi_settings_check_Click);
            // 
            // mi_keep_bak
            // 
            this.mi_keep_bak.Index = 6;
            this.mi_keep_bak.Text = "Keep &backup file after save";
            this.mi_keep_bak.Click += new System.EventHandler(this.mi_settings_check_Click);
            // 
            // mi_save_utf8
            // 
            this.mi_save_utf8.Index = 7;
            this.mi_save_utf8.Text = "Save A&NSI file as UTF8";
            this.mi_save_utf8.Click += new System.EventHandler(this.mi_settings_check_Click);
            // 
            // mi_utf8bom
            // 
            this.mi_utf8bom.Index = 8;
            this.mi_utf8bom.Text = "&UTF8 with BOM";
            this.mi_utf8bom.Click += new System.EventHandler(this.mi_settings_check_Click);
            // 
            // mi_finishstat_snd
            // 
            this.mi_finishstat_snd.Index = 9;
            this.mi_finishstat_snd.Text = "&Finished status sound";
            this.mi_finishstat_snd.Click += new System.EventHandler(this.mi_settings_check_Click);
            // 
            // menuItem4
            // 
            this.menuItem4.Index = 10;
            this.menuItem4.Text = "-";
            // 
            // mi_save_settings
            // 
            this.mi_save_settings.Index = 11;
            this.mi_save_settings.Text = "&Save settings";
            this.mi_save_settings.Click += new System.EventHandler(this.mi_save_settings_Click);
            // 
            // mi_confset
            // 
            this.mi_confset.Index = 2;
            this.mi_confset.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.mi_conf_check,
            this.mi_conf_recalc,
            this.mi_conf_del,
            this.mi_conf_chform,
            this.mi_conf_canc,
            this.mi_conf_canc_close,
            this.mi_check_unsaved,
            this.mi_unsaved_nosave,
            this.menuItem9,
            this.mi_save_settings2});
            this.mi_confset.Text = "&Confirm Settings";
            // 
            // mi_conf_check
            // 
            this.mi_conf_check.Index = 0;
            this.mi_conf_check.Text = "Confirm &Check All";
            this.mi_conf_check.Click += new System.EventHandler(this.mi_settings_check_Click);
            // 
            // mi_conf_recalc
            // 
            this.mi_conf_recalc.Index = 1;
            this.mi_conf_recalc.Text = "Confirm &Recalculate All";
            this.mi_conf_recalc.Click += new System.EventHandler(this.mi_settings_check_Click);
            // 
            // mi_conf_del
            // 
            this.mi_conf_del.Index = 2;
            this.mi_conf_del.Text = "Confirm &Delete All";
            this.mi_conf_del.Click += new System.EventHandler(this.mi_settings_check_Click);
            // 
            // mi_conf_chform
            // 
            this.mi_conf_chform.Index = 3;
            this.mi_conf_chform.Text = "Confirm C&hange Format";
            this.mi_conf_chform.Click += new System.EventHandler(this.mi_settings_check_Click);
            // 
            // mi_conf_canc
            // 
            this.mi_conf_canc.Index = 4;
            this.mi_conf_canc.Text = "Confirm C&ancel";
            this.mi_conf_canc.Click += new System.EventHandler(this.mi_settings_check_Click);
            // 
            // mi_conf_canc_close
            // 
            this.mi_conf_canc_close.Index = 5;
            this.mi_conf_canc_close.Text = "Confirm Ca&ncel when closing";
            this.mi_conf_canc_close.Click += new System.EventHandler(this.mi_settings_check_Click);
            // 
            // mi_check_unsaved
            // 
            this.mi_check_unsaved.Index = 6;
            this.mi_check_unsaved.Text = "Check &unsaved file";
            this.mi_check_unsaved.Click += new System.EventHandler(this.mi_settings_check_Click);
            // 
            // mi_unsaved_nosave
            // 
            this.mi_unsaved_nosave.Index = 7;
            this.mi_unsaved_nosave.Text = "Do not save unsaved &file";
            this.mi_unsaved_nosave.Click += new System.EventHandler(this.mi_settings_check_Click);
            // 
            // menuItem9
            // 
            this.menuItem9.Index = 8;
            this.menuItem9.Text = "-";
            // 
            // mi_save_settings2
            // 
            this.mi_save_settings2.Index = 9;
            this.mi_save_settings2.Text = "&Save settings";
            this.mi_save_settings2.Click += new System.EventHandler(this.mi_save_settings_Click);
            // 
            // mi_help
            // 
            this.mi_help.Index = 3;
            this.mi_help.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.mi_about});
            this.mi_help.Text = "&Help";
            // 
            // mi_about
            // 
            this.mi_about.Index = 0;
            this.mi_about.Text = "&About";
            this.mi_about.Click += new System.EventHandler(this.mi_about_Click);
            // 
            // bt_del_all
            // 
            this.bt_del_all.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.bt_del_all.Location = new System.Drawing.Point(414, 383);
            this.bt_del_all.Name = "bt_del_all";
            this.bt_del_all.Size = new System.Drawing.Size(128, 24);
            this.bt_del_all.TabIndex = 26;
            this.bt_del_all.Text = "Delete All (Filtered)";
            this.bt_del_all.UseVisualStyleBackColor = true;
            this.bt_del_all.Click += new System.EventHandler(this.bt_del_all_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.pb_load,
            this.ts_status});
            this.statusStrip1.Location = new System.Drawing.Point(0, 419);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(684, 22);
            this.statusStrip1.TabIndex = 29;
            // 
            // pb_load
            // 
            this.pb_load.Name = "pb_load";
            this.pb_load.Size = new System.Drawing.Size(200, 16);
            // 
            // ts_status
            // 
            this.ts_status.Name = "ts_status";
            this.ts_status.Size = new System.Drawing.Size(467, 17);
            this.ts_status.Spring = true;
            this.ts_status.Text = "Ready";
            this.ts_status.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // Form1
            // 
            this.AllowDrop = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(684, 441);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.bt_merge);
            this.Controls.Add(this.bt_ch_form);
            this.Controls.Add(this.cb_format);
            this.Controls.Add(this.li_files);
            this.Controls.Add(this.tb_filter);
            this.Controls.Add(this.bt_filter);
            this.Controls.Add(this.ch_filt_none);
            this.Controls.Add(this.ch_filt_error);
            this.Controls.Add(this.ch_filt_bad);
            this.Controls.Add(this.ch_filt_ok);
            this.Controls.Add(this.ch_filt_missing);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lb_result);
            this.Controls.Add(this.lb_files);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.bt_cancel);
            this.Controls.Add(this.bt_search_add_sel);
            this.Controls.Add(this.bt_search_add);
            this.Controls.Add(this.bt_search_new_sel);
            this.Controls.Add(this.bt_search_new);
            this.Controls.Add(this.bt_del_all);
            this.Controls.Add(this.bt_del);
            this.Controls.Add(this.bt_recalc);
            this.Controls.Add(this.bt_recalc_sel);
            this.Controls.Add(this.bt_check_sel);
            this.Controls.Add(this.bt_check);
            this.Controls.Add(this.bt_reorder);
            this.Controls.Add(this.bt_add_folder);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Checksum File Handler";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.DragDrop += new System.Windows.Forms.DragEventHandler(this.Form1_DragDrop);
            this.DragEnter += new System.Windows.Forms.DragEventHandler(this.Form1_DragEnter);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.OpenFileDialog ofd;
        private System.Windows.Forms.SaveFileDialog sfd;
        private System.Windows.Forms.Button bt_check;
        private System.Windows.Forms.Button bt_check_sel;
        private System.Windows.Forms.Button bt_search_new;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lb_files;
        private System.Windows.Forms.Label lb_result;
        private System.Windows.Forms.Button bt_search_add;
        private System.Windows.Forms.Button bt_recalc_sel;
        private System.Windows.Forms.Button bt_del;
        private System.Windows.Forms.Button bt_search_add_sel;
        private System.Windows.Forms.CheckBox ch_filt_missing;
        private System.Windows.Forms.CheckBox ch_filt_bad;
        private System.Windows.Forms.CheckBox ch_filt_error;
        private System.Windows.Forms.Button bt_filter;
        private System.Windows.Forms.CheckBox ch_filt_ok;
        private System.Windows.Forms.CheckBox ch_filt_none;
        private System.Windows.Forms.TextBox tb_filter;
        private System.Windows.Forms.Button bt_cancel;
        private System.Windows.Forms.ListBox li_files;
        private System.Windows.Forms.ComboBox cb_format;
        private System.Windows.Forms.Button bt_ch_form;
        private System.Windows.Forms.Button bt_search_new_sel;
        private System.Windows.Forms.Button bt_recalc;
        private System.Windows.Forms.Button bt_add_folder;
        private System.Windows.Forms.Button bt_reorder;
        private System.Windows.Forms.Button bt_merge;
        private System.Windows.Forms.MainMenu mainMenu1;
        private System.Windows.Forms.MenuItem mi_file;
        private System.Windows.Forms.MenuItem mi_new;
        private System.Windows.Forms.MenuItem mi_open;
        private System.Windows.Forms.MenuItem mi_save;
        private System.Windows.Forms.MenuItem mi_saveas;
        private System.Windows.Forms.MenuItem mi_exit;
        private System.Windows.Forms.MenuItem mi_export;
        private System.Windows.Forms.MenuItem mi_settings;
        private System.Windows.Forms.MenuItem mi_new_incl_folders;
        private System.Windows.Forms.MenuItem mi_merge_overw;
        private System.Windows.Forms.MenuItem mi_filtered_add;
        private System.Windows.Forms.MenuItem mi_filtered_check;
        private System.Windows.Forms.MenuItem mi_filtered_recalc;
        private System.Windows.Forms.MenuItem mi_incl_subdir;
        private System.Windows.Forms.Button bt_del_all;
        private System.Windows.Forms.MenuItem mi_keep_bak;
        private System.Windows.Forms.MenuItem menuItem4;
        private System.Windows.Forms.MenuItem mi_save_settings;
        private System.Windows.Forms.MenuItem mi_help;
        private System.Windows.Forms.MenuItem mi_about;
        private System.Windows.Forms.MenuItem mi_save_utf8;
        private System.Windows.Forms.MenuItem mi_utf8bom;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripProgressBar pb_load;
        private System.Windows.Forms.ToolStripStatusLabel ts_status;
        private System.Windows.Forms.MenuItem mi_confset;
        private System.Windows.Forms.MenuItem mi_save_settings2;
        private System.Windows.Forms.MenuItem mi_conf_check;
        private System.Windows.Forms.MenuItem mi_conf_recalc;
        private System.Windows.Forms.MenuItem mi_conf_chform;
        private System.Windows.Forms.MenuItem mi_conf_canc_close;
        private System.Windows.Forms.MenuItem mi_check_unsaved;
        private System.Windows.Forms.MenuItem menuItem9;
        private System.Windows.Forms.MenuItem mi_conf_canc;
        private System.Windows.Forms.MenuItem mi_finishstat_snd;
        private System.Windows.Forms.MenuItem mi_conf_del;
        private System.Windows.Forms.MenuItem mi_unsaved_nosave;
    }
}
