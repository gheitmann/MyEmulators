using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace myEmulators
{
    public partial class setupForm : Form
    {
        private static List<Emulator> emulators;
        private static ROMItem[] ROMs;

        public setupForm()
        {
            InitializeComponent();
            emulators = new List<Emulator>();
        }

        private void abort_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void save_Click(object sender, EventArgs e)
        {
            saveall(true);
        }

        private void apply_Click(object sender, EventArgs e)
        {
            saveall(false);
        }

        private void saveall(bool close)
        {
            //Save options
            Options.updateBoolOption("shutdownonlaunch", shutdownonload.Checked);
            if (shown_name.Text.Length > 0)
            {
                Options.updateStringOption("shown_name", shown_name.Text);
            }
            Options.updateBoolOption("display_stars", display_stars.Checked);
            Options.updateBoolOption("display_desc", display_desc.Checked);
            //Save language
            if (comboBox1.SelectedIndex != 0)
            {
                Options.updateStringOption("language", comboBox1.SelectedItem.ToString());
            }
            else
            {
                Options.updateStringOption("language", "English");
            }
            DB.saveOptions();

            //Save emulators
            try
            {
                for (int i = 0; i < emulators.Count; i++)
                {
                    Emulator item = emulators[i];
                    if (item.getEmulator_path() == "" || item.getROM_path() == "")
                    {
                        continue;
                    }
                    else if ((!item.isNoArguments() && !item.getROM_path().Contains("\\")) || !item.getEmulator_path().Contains("\\"))
                    {
                        throw new FieldAccessException();
                    }
                    else
                    {
                        for (int a = 0; a < listBox1.Items.Count; a++)
                        {
                            for (int b = a + 1; b < listBox1.Items.Count; b++)
                            {
                                if (listBox1.Items[a].Equals(listBox1.Items[b]))
                                {
                                    throw new DuplicateNameException();
                                }
                            }
                        }
                        if (item.getName() == "")
                        {
                            item.resetName();
                        }
                        if (item.getFilter() == "")
                        {
                            item.resetFilter();
                        }
                        //Saves this emulator
                        if (!DB.saveEmu(item))
                        {
                            throw new Exception();
                        }
                    }
                }
            }
            catch (DuplicateNameException)
            {
                MessageBox.Show("Can not contain two emulators of the same name", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (FieldAccessException)
            {
                MessageBox.Show("The fields are not entered correctly", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception)
            {
                MessageBox.Show("Could not store settings in database", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            //Save ROMs
            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                //TODO: check for not null and correct format
                DataGridViewRow row = dataGridView1.Rows[i];
                ROMs[i].setName(((DataGridViewTextBoxCell)row.Cells[1]).Value.ToString());
                ROMs[i].Grade = Int32.Parse(((DataGridViewComboBoxCell)row.Cells[3]).Value.ToString());
                ROMs[i].Count = Int32.Parse(((DataGridViewTextBoxCell)row.Cells[4]).Value.ToString());
                ROMs[i].DatePlayed = Int32.Parse(((DataGridViewTextBoxCell)row.Cells[5]).Value.ToString());
                if (row.Cells[6].Value != null)
                {
                    ROMs[i].Description = ((DataGridViewTextBoxCell)row.Cells[6]).Value.ToString();
                }
                else
                {
                    ROMs[i].Description = "";
                }
                ROMs[i].Genre = ((DataGridViewTextBoxCell)row.Cells[7]).Value.ToString();
                DB.saveROM(ROMs[i]);
            }
            if (close)
            {
                Close();
            }
            //Refreshes ROM list
            if (!close && tabControl1.SelectedIndex == 1)
            {
                tabControl1_SelectedIndexChanged(this, EventArgs.Empty);
            }
            if (this.Text.EndsWith(" *"))
            {
                this.Text = this.Text.Remove(this.Text.Length - 2);
            }
        }

        private void setupForm_Load(object sender, EventArgs e)
        {
            //Load emulators
            Emulator[] loaded = DB.loadEmus();
            for (int i = 0; i < loaded.Length; i++)
            {
                Emulator item = new Emulator(loaded[i].getEmulator_path(), loaded[i].getROM_path(), loaded[i].getName(), loaded[i].getFilter(), loaded[i].isQuotesUsed(), loaded[i].View, loaded[i].isNoArguments());
                emulators.Add(item);
                listBox1.Items.Add(loaded[i].getName());
            }
            //Load options
            shutdownonload.Checked = Options.getBoolOption("shutdownonlaunch");
            shown_name.Text = Options.getStringOption("shown_name");
            display_stars.Checked = Options.getBoolOption("display_stars");
            display_desc.Checked = Options.getBoolOption("display_desc");
            //Load language
            try
            {
                String[] langDirs = Directory.GetDirectories("language");
                for (int i = 0; i < langDirs.Length; i++)
                {
                    String[] files = Directory.GetFiles(langDirs[i]);
                    for (int a = 0; a < files.Length; a++)
                    {
                        if (files[a].Substring(files[a].LastIndexOf("\\")+1) == "myEmulators.txt")
                        {
                            comboBox1.Items.Add(langDirs[i].Substring(langDirs[i].LastIndexOf("\\")+1));
                        }
                    }
                }
            }
            catch (Exception) { }
            comboBox1.SelectedIndex = 0; //Default-English
            if (comboBox1.Items.Count > 1 && Options.getStringOption("language") != "English")
            {
                for (int i = 1; i < comboBox1.Items.Count; i++) //Skip first, since it is English
                {
                    if (comboBox1.Items[i].ToString() == Options.getStringOption("language"))
                    {
                        comboBox1.SelectedIndex = i;
                        break;
                    }
                }
            }
            //Load remembered window setting
            if (Options.getBoolOption("setup_maximized") == true)
            {
                this.WindowState = FormWindowState.Maximized;
            }
            else
            {
                this.Width = Options.getIntOption("setup_size_widh");
                this.Height = Options.getIntOption("setup_size_height");
            }
        }

        public static void updateList()
        {
            listBox1.Items.Clear();
            for (int i = 0; i < emulators.Count; i++)
            {
                listBox1.Items.Add(emulators[i].getName());
                //TODO: REMEMBER: if anything changes with listbox, it will
                //be remade as non-static and errors will occur. It has to be
                //changed to static in the definition each time (setupForm.Designer.cs)
            }
        }

        private void showEmulatorBox(Emulator emulator)
        {
            Form tempForm = new Form();
            tempForm.Text = "Emulator properties";
            tempForm.Width = 365;
            tempForm.Height = 314;
            tempForm.ShowIcon = false;
            tempForm.FormBorderStyle = FormBorderStyle.FixedSingle;
            Emulator tempEmulator = new Emulator();
            if (emulator == null)
            {
                tempEmulator.show(tempForm, emulators, -1, null);
            }
            else
            {
                tempEmulator.show(tempForm, emulators, emulators.IndexOf(emulator),emulator.getName());
                tempEmulator.update(emulator.getEmulator_path(), emulator.getROM_path(), emulator.getName(), emulator.getFilter(), emulator.isQuotesUsed(), emulator.isNoArguments());
            }
            tempForm.ShowDialog();
        }

        private void add_Click_1(object sender, EventArgs e)
        {
            showEmulatorBox(null);
            if (!this.Text.EndsWith(" *"))
            {
                this.Text += " *";
            }
        }

        private void edit_Click_1(object sender, EventArgs e)
        {
            listBox1_DoubleClick_1(listBox1, EventArgs.Empty);
            if (!this.Text.EndsWith(" *"))
            {
                this.Text += " *";
            }
        }

        private void remove_Click_1(object sender, EventArgs e)
        {
            int index = listBox1.SelectedIndex;
            if (index >= 0 && index < emulators.Count)
            {
                emulators[index].setFlag('D');
                listBox1.Items.RemoveAt(index);
                if (!this.Text.EndsWith(" *"))
                {
                    this.Text += " *";
                }
            }
        }

        private void listBox1_DoubleClick_1(object sender, EventArgs e)
        {
            int index = ((ListBox)sender).SelectedIndex;
            if (index >= 0 && index < emulators.Count)
            {
                showEmulatorBox(emulators[index]);
                if (!this.Text.EndsWith(" *"))
                {
                    this.Text += " *";
                }
            }

        }

        private void tabPage1_Resize(object sender, EventArgs e)
        {
            listBox1.Width = tabPage1.Width - 133;
            listBox1.Height = tabPage1.Height - 73;
            label1.Top = tabPage1.Height - 50;
            add.Left = tabPage1.Width - 106;
            edit.Left = tabPage1.Width - 106;
            remove.Left = tabPage1.Width - 106;
        }

        private void setupForm_Resize(object sender, EventArgs e)
        {
            tabControl1.Width = this.Width - 7;
            tabControl1.Height = this.Height - 64;
            abort.Top = this.Height - 57;
            apply.Top = this.Height - 57;
            apply.Left = this.Width - 170;
            save.Top = this.Height - 57;
            save.Left = this.Width - 89;
            dataGridView1.Width = this.Width - 32;
            dataGridView1.Height = this.Height - 102;
        }

        private void listBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                remove_Click_1(sender, EventArgs.Empty);
            }
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl1.SelectedIndex == 1)
            {
                dataGridView1.Rows.Clear();
                //Fill with ROMs
                ROMs = DB.loadROMs();
                for (int i = 0; i < ROMs.Length; i++)
                {
                    DataGridViewRow row = new DataGridViewRow();
                    DataGridViewTextBoxCell textcell = new DataGridViewTextBoxCell();
                    DataGridViewComboBoxCell combocell;
                    //First cell
                    textcell.Value = ROMs[i].getPath();
                    row.Cells.Add(textcell);
                    textcell = new DataGridViewTextBoxCell();
                    //Second cell
                    textcell.Value = ROMs[i].getTitle();
                    row.Cells.Add(textcell);
                    textcell = new DataGridViewTextBoxCell();
                    //Third cell
                    textcell.Value = ROMs[i].getParent();
                    row.Cells.Add(textcell);
                    combocell = new DataGridViewComboBoxCell();
                    //Fourth cell
                    combocell.Items.Add("0");
                    combocell.Items.Add("1"); combocell.Items.Add("2"); combocell.Items.Add("3"); combocell.Items.Add("4"); combocell.Items.Add("5");
                    combocell.Items.Add("6"); combocell.Items.Add("7"); combocell.Items.Add("8"); combocell.Items.Add("9"); combocell.Items.Add("10");
                    combocell.Value = "" + ROMs[i].Grade;
                    row.Cells.Add(combocell);
                    //Fifth cell
                    textcell = new DataGridViewTextBoxCell();
                    textcell.Value = ROMs[i].Count.ToString();
                    row.Cells.Add(textcell);
                    //Sixth cell
                    textcell = new DataGridViewTextBoxCell();
                    textcell.Value = ROMs[i].DatePlayed.ToString();
                    row.Cells.Add(textcell);
                    //Seventh cell
                    textcell = new DataGridViewTextBoxCell();
                    textcell.Value = ROMs[i].Description;
                    row.Cells.Add(textcell);
                    //Eight cell
                    textcell = new DataGridViewTextBoxCell();
                    textcell.Value = ROMs[i].Genre;
                    row.Cells.Add(textcell);
                    dataGridView1.Rows.Add(row);
                }
            }
        }

        private void setupForm_Deactivate(object sender, EventArgs e)
        {
            //Save window state
            Options.updateIntOption("setup_size_widh", this.Width);
            Options.updateIntOption("setup_size_height", this.Height);
            Options.updateBoolOption("setup_maximized", this.WindowState == FormWindowState.Maximized);
            DB.saveOptions(DB.SaveInfo.ONLY_WINDOW_STATE);
        }

        private void dataGridView1_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            //TODO: Set a flag that changes have been made and only save the ROMItems that has the flag set
        }

    }
}