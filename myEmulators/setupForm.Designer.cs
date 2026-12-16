namespace myEmulators
{
    partial class setupForm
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
            this.save = new System.Windows.Forms.Button();
            this.abort = new System.Windows.Forms.Button();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.edit = new System.Windows.Forms.Button();
            this.remove = new System.Windows.Forms.Button();
            listBox1 = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.add = new System.Windows.Forms.Button();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.display_desc = new System.Windows.Forms.CheckBox();
            this.display_stars = new System.Windows.Forms.CheckBox();
            this.shown_name = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.shutdownonload = new System.Windows.Forms.CheckBox();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.apply = new System.Windows.Forms.Button();
            this.ROM_DB_List_Path = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ROM_DB_List_Name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ROM_DB_List_Emulator = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ROM_DB_List_Grade = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.Count = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Dateplayed = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ROM_DB_List_Description = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Genre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.tabPage3.SuspendLayout();
            this.SuspendLayout();
            // 
            // save
            // 
            this.save.Location = new System.Drawing.Point(286, 263);
            this.save.Name = "save";
            this.save.Size = new System.Drawing.Size(75, 23);
            this.save.TabIndex = 0;
            this.save.Text = "Save";
            this.save.UseVisualStyleBackColor = true;
            this.save.Click += new System.EventHandler(this.save_Click);
            // 
            // abort
            // 
            this.abort.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.abort.Location = new System.Drawing.Point(12, 263);
            this.abort.Name = "abort";
            this.abort.Size = new System.Drawing.Size(75, 23);
            this.abort.TabIndex = 1;
            this.abort.Text = "Cancel";
            this.abort.UseVisualStyleBackColor = true;
            this.abort.Click += new System.EventHandler(this.abort_Click);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(368, 256);
            this.tabControl1.TabIndex = 2;
            this.tabControl1.SelectedIndexChanged += new System.EventHandler(this.tabControl1_SelectedIndexChanged);
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.edit);
            this.tabPage1.Controls.Add(this.remove);
            this.tabPage1.Controls.Add(listBox1);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Controls.Add(this.add);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(360, 230);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Emulators";
            this.tabPage1.UseVisualStyleBackColor = true;
            this.tabPage1.Resize += new System.EventHandler(this.tabPage1_Resize);
            // 
            // edit
            // 
            this.edit.Location = new System.Drawing.Point(254, 39);
            this.edit.Name = "edit";
            this.edit.Size = new System.Drawing.Size(92, 23);
            this.edit.TabIndex = 31;
            this.edit.Text = "Edit";
            this.edit.UseVisualStyleBackColor = true;
            this.edit.Click += new System.EventHandler(this.edit_Click_1);
            // 
            // remove
            // 
            this.remove.Location = new System.Drawing.Point(254, 68);
            this.remove.Name = "remove";
            this.remove.Size = new System.Drawing.Size(92, 23);
            this.remove.TabIndex = 30;
            this.remove.Text = "Remove";
            this.remove.UseVisualStyleBackColor = true;
            this.remove.Click += new System.EventHandler(this.remove_Click_1);
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new System.Drawing.Point(10, 10);
            listBox1.Name = "listBox1";
            listBox1.Size = new System.Drawing.Size(225, 147);
            listBox1.TabIndex = 29;
            listBox1.DoubleClick += new System.EventHandler(this.listBox1_DoubleClick_1);
            listBox1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.listBox1_KeyDown);
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(7, 180);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(350, 31);
            this.label1.TabIndex = 28;
            this.label1.Text = "Hint: If the emulator needs a switch to directly load the ROM, remember to includ" +
                "e that in the \"Path to emulator\" field.";
            // 
            // add
            // 
            this.add.Location = new System.Drawing.Point(254, 10);
            this.add.Name = "add";
            this.add.Size = new System.Drawing.Size(92, 23);
            this.add.TabIndex = 27;
            this.add.Text = "Add emulator";
            this.add.UseVisualStyleBackColor = true;
            this.add.Click += new System.EventHandler(this.add_Click_1);
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.dataGridView1);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(360, 230);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "ROM Database";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ROM_DB_List_Path,
            this.ROM_DB_List_Name,
            this.ROM_DB_List_Emulator,
            this.ROM_DB_List_Grade,
            this.Count,
            this.Dateplayed,
            this.ROM_DB_List_Description,
            this.Genre});
            this.dataGridView1.Location = new System.Drawing.Point(8, 6);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(343, 218);
            this.dataGridView1.TabIndex = 1;
            this.dataGridView1.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellEndEdit);
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.comboBox1);
            this.tabPage3.Controls.Add(this.label3);
            this.tabPage3.Controls.Add(this.display_desc);
            this.tabPage3.Controls.Add(this.display_stars);
            this.tabPage3.Controls.Add(this.shown_name);
            this.tabPage3.Controls.Add(this.label2);
            this.tabPage3.Controls.Add(this.shutdownonload);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(360, 230);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Options";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "English (default)"});
            this.comboBox1.Location = new System.Drawing.Point(72, 112);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(121, 21);
            this.comboBox1.TabIndex = 9;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(8, 116);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(58, 13);
            this.label3.TabIndex = 8;
            this.label3.Text = "Language:";
            // 
            // display_desc
            // 
            this.display_desc.AutoSize = true;
            this.display_desc.Location = new System.Drawing.Point(8, 89);
            this.display_desc.Name = "display_desc";
            this.display_desc.Size = new System.Drawing.Size(212, 17);
            this.display_desc.TabIndex = 7;
            this.display_desc.Text = "Display ROM description in MediaPortal";
            this.display_desc.UseVisualStyleBackColor = true;
            // 
            // display_stars
            // 
            this.display_stars.AutoSize = true;
            this.display_stars.Location = new System.Drawing.Point(8, 62);
            this.display_stars.Name = "display_stars";
            this.display_stars.Size = new System.Drawing.Size(188, 17);
            this.display_stars.TabIndex = 6;
            this.display_stars.Text = "Display ROM grade in MediaPortal";
            this.display_stars.UseVisualStyleBackColor = true;
            // 
            // shown_name
            // 
            this.shown_name.Location = new System.Drawing.Point(156, 32);
            this.shown_name.MaxLength = 30;
            this.shown_name.Name = "shown_name";
            this.shown_name.Size = new System.Drawing.Size(195, 20);
            this.shown_name.TabIndex = 5;
            this.toolTip1.SetToolTip(this.shown_name, "This will be the name shown in the main menu (or plugins menu) in MediaPortal");
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(8, 36);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(142, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Name shown in MediaPortal:";
            // 
            // shutdownonload
            // 
            this.shutdownonload.AutoSize = true;
            this.shutdownonload.CheckAlign = System.Drawing.ContentAlignment.TopLeft;
            this.shutdownonload.Checked = true;
            this.shutdownonload.CheckState = System.Windows.Forms.CheckState.Checked;
            this.shutdownonload.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.shutdownonload.Location = new System.Drawing.Point(8, 9);
            this.shutdownonload.Name = "shutdownonload";
            this.shutdownonload.Size = new System.Drawing.Size(249, 17);
            this.shutdownonload.TabIndex = 3;
            this.shutdownonload.Text = "Shutdown MediaPortal when launching a game";
            this.shutdownonload.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.toolTip1.SetToolTip(this.shutdownonload, "(If not checked, remember to uncheck \"MediaPortal always on top\" from the General" +
                    " section of the main configuration)");
            this.shutdownonload.UseVisualStyleBackColor = true;
            // 
            // toolTip1
            // 
            this.toolTip1.ToolTipTitle = "(If not checked, remember to uncheck \"MediaPortal always on top\" from the General" +
                " section of the main configuration)";
            // 
            // apply
            // 
            this.apply.Location = new System.Drawing.Point(205, 263);
            this.apply.Name = "apply";
            this.apply.Size = new System.Drawing.Size(75, 23);
            this.apply.TabIndex = 3;
            this.apply.Text = "Apply";
            this.apply.UseVisualStyleBackColor = true;
            this.apply.Click += new System.EventHandler(this.apply_Click);
            // 
            // ROM_DB_List_Path
            // 
            this.ROM_DB_List_Path.HeaderText = "Path";
            this.ROM_DB_List_Path.MaxInputLength = 80;
            this.ROM_DB_List_Path.Name = "ROM_DB_List_Path";
            this.ROM_DB_List_Path.ReadOnly = true;
            this.ROM_DB_List_Path.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ROM_DB_List_Path.ToolTipText = "The absolute path to the game";
            // 
            // ROM_DB_List_Name
            // 
            this.ROM_DB_List_Name.HeaderText = "Name";
            this.ROM_DB_List_Name.MaxInputLength = 50;
            this.ROM_DB_List_Name.Name = "ROM_DB_List_Name";
            this.ROM_DB_List_Name.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ROM_DB_List_Name.ToolTipText = "The name shown in MediaPortal";
            // 
            // ROM_DB_List_Emulator
            // 
            this.ROM_DB_List_Emulator.HeaderText = "Emulator";
            this.ROM_DB_List_Emulator.Name = "ROM_DB_List_Emulator";
            this.ROM_DB_List_Emulator.ReadOnly = true;
            this.ROM_DB_List_Emulator.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ROM_DB_List_Emulator.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ROM_DB_List_Emulator.ToolTipText = "The emulator used for launching the game";
            // 
            // ROM_DB_List_Grade
            // 
            this.ROM_DB_List_Grade.HeaderText = "Grade";
            this.ROM_DB_List_Grade.Name = "ROM_DB_List_Grade";
            this.ROM_DB_List_Grade.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ROM_DB_List_Grade.ToolTipText = "A score between 1 and 10";
            this.ROM_DB_List_Grade.Width = 50;
            // 
            // Count
            // 
            this.Count.HeaderText = "Play count";
            this.Count.Name = "Count";
            this.Count.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Count.Width = 60;
            // 
            // Dateplayed
            // 
            this.Dateplayed.HeaderText = "Date played";
            this.Dateplayed.Name = "Dateplayed";
            this.Dateplayed.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Dateplayed.Width = 80;
            // 
            // ROM_DB_List_Description
            // 
            this.ROM_DB_List_Description.HeaderText = "Description";
            this.ROM_DB_List_Description.Name = "ROM_DB_List_Description";
            this.ROM_DB_List_Description.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ROM_DB_List_Description.Width = 200;
            // 
            // Genre
            // 
            this.Genre.HeaderText = "Genre";
            this.Genre.MaxInputLength = 30;
            this.Genre.Name = "Genre";
            this.Genre.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // setupForm
            // 
            this.AcceptButton = this.save;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.abort;
            this.ClientSize = new System.Drawing.Size(367, 293);
            this.Controls.Add(this.apply);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.abort);
            this.Controls.Add(this.save);
            this.MinimumSize = new System.Drawing.Size(375, 320);
            this.Name = "setupForm";
            this.ShowIcon = false;
            this.Text = "myEmulators setup";
            this.Deactivate += new System.EventHandler(this.setupForm_Deactivate);
            this.Resize += new System.EventHandler(this.setupForm_Resize);
            this.Load += new System.EventHandler(this.setupForm_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button save;
        private System.Windows.Forms.Button abort;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Button edit;
        private System.Windows.Forms.Button remove;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button add;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.CheckBox shutdownonload;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.TextBox shown_name;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button apply;
        private System.Windows.Forms.CheckBox display_desc;
        private System.Windows.Forms.CheckBox display_stars;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.DataGridViewTextBoxColumn ROM_DB_List_Path;
        private System.Windows.Forms.DataGridViewTextBoxColumn ROM_DB_List_Name;
        private System.Windows.Forms.DataGridViewTextBoxColumn ROM_DB_List_Emulator;
        private System.Windows.Forms.DataGridViewComboBoxColumn ROM_DB_List_Grade;
        private System.Windows.Forms.DataGridViewTextBoxColumn Count;
        private System.Windows.Forms.DataGridViewTextBoxColumn Dateplayed;
        private System.Windows.Forms.DataGridViewTextBoxColumn ROM_DB_List_Description;
        private System.Windows.Forms.DataGridViewTextBoxColumn Genre;
        private static System.Windows.Forms.ListBox listBox1;
    }
}