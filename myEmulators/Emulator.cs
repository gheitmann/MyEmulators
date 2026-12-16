using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace myEmulators
{
    class Emulator
    {
        public Form owner;
        private GroupBox groupbox;
        private GroupBox groupbox2;
        private int indexInList;
        private String oldname;
        private int view;
        private char flag;
        private bool usequotes;
        private bool noarguments;
        private List<Emulator> emulators;
        private List<ROMItem> ROMs;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox textbox1;
        private TextBox textbox2;
        private TextBox textbox3;
        private TextBox textbox4;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private CheckBox checkbox1;
        private CheckBox checkbox2;

        public Emulator()
        {
            init("", "", "", "*.*");
            usequotes = true;
            noarguments = false;
            view = 2;
        }

        public Emulator(string emulator_path, string ROM_path, string name, string filter, bool usequotes, int view, bool noarguments)
        {
            init(emulator_path, ROM_path, name, filter);
            this.usequotes = usequotes;
            this.view = view;
            this.noarguments = noarguments;
        }

        private void init(string emulator_path, string ROM_path, string name, string filter)
        {
            flag = '-';
            oldname = name;
            textbox1 = new TextBox();
            textbox1.Text = emulator_path;
            textbox2 = new TextBox();
            textbox2.Text = ROM_path;
            textbox3 = new TextBox();
            textbox3.Text = name;
            textbox4 = new TextBox();
            textbox4.Text = filter;
        }

        public void update(string emulator_path, string ROM_path, string name, string filter, bool usequotes, bool noarguments)
        {
            textbox1.Text = emulator_path;
            textbox2.Text = ROM_path;
            textbox3.Text = name;
            textbox4.Text = filter;
            checkbox1.Checked = usequotes;
            checkbox2.Checked = noarguments;
        }

        public String getEmulator_path()
        {
            return textbox1.Text;
        }

        public String getROM_path()
        {
            return textbox2.Text;
        }

        public String getName()
        {
            return textbox3.Text;
        }

        public void resetName()
        {
            textbox3.Text = textbox1.Text;
        }

        public String getFilter()
        {
            return textbox4.Text;
        }

        public void resetFilter()
        {
            textbox4.Text = "*.*";
        }

        public String getOldName()
        {
            return oldname;
        }

        public void resetOldName()
        {
            oldname = null;
        }

        public char getFlag(){
            return flag;
        }

        public void setFlag(char flag)
        {
            this.flag = flag;
        }

        public bool isQuotesUsed()
        {
            return usequotes;
        }

        public bool isNoArguments()
        {
            return noarguments;
        }

        public int View
        {
            get
            {
                return view;
            }
            set
            {
                view = value;
            }
        }

        public void show(Form owner, List<Emulator> emulators, int index, String oldname)
        {
            int x = 12;
            int y = 8;
            this.owner = owner;
            indexInList = index;
            this.oldname = oldname;
            this.emulators = emulators;

            groupbox = new GroupBox();
            groupbox.Text = "Emulator info";
            groupbox.Width = 336;
            groupbox.Height = 155;
            groupbox.Left = x;
            groupbox.Top = y;

            groupbox2 = new GroupBox();
            groupbox2.Text = "Advanced";
            groupbox2.Width = 336;
            groupbox2.Height = 70;
            groupbox2.Left = x;
            groupbox2.Top = groupbox.Bottom + 10;

            label1 = new Label();
            label1.Text = "Path to emulator:";
            label1.Width = 90;
            label1.Left = x + 6;
            label1.Top = y + 27;
            label2 = new Label();
            label2.Text = "Path to directory with ROMs:";
            label2.Width = 148;
            label2.Left = x + 6;
            label2.Top = y + 59;
            label3 = new Label();
            label3.Text = "Name shown in Media Portal:";
            label3.Width = 160;
            label3.Left = x + 6;
            label3.Top = y + 91;
            label4 = new Label();
            label4.Text = "Filter for showing files:";
            label4.Width = 160;
            label4.Left = x + 6;
            label4.Top = y + 122;

            textbox1 = new TextBox();
            textbox1.Width = 182;
            textbox1.Left = x + 99;
            textbox1.Top = y + 27;
            textbox1.TextChanged += new System.EventHandler(this.updateFlag);
            textbox2 = new TextBox();
            textbox2.Width = 127;
            textbox2.Left = x + 154;
            textbox2.Top = y + 59;
            textbox2.TextChanged += new System.EventHandler(this.updateFlag);
            textbox3 = new TextBox();
            textbox3.Width = 137;
            textbox3.Left = x + 176;
            textbox3.Top = y + 91;
            textbox3.MaxLength = 25;
            textbox3.TextChanged += new System.EventHandler(this.updateFlag);
            textbox4 = new TextBox();
            textbox4.Text = "*.*";
            textbox4.Width = 137;
            textbox4.Left = x + 176;
            textbox4.Top = y + 122;
            textbox4.MaxLength = 20;
            textbox4.TextChanged += new System.EventHandler(this.updateFlag);

            checkbox1 = new CheckBox();
            checkbox1.Text = "Use quotes in paths";
            checkbox1.Left = x + 6;
            checkbox1.Top = y + 182;
            checkbox1.Width = 325;
            checkbox1.CheckedChanged += new System.EventHandler(this.useQuotesChanged);
            checkbox1.Checked = usequotes;

            checkbox2 = new CheckBox();
            checkbox2.Text = "Execute without arguments";
            checkbox2.Left = x + 6;
            checkbox2.Top = y + 200;
            checkbox2.Width = 325;
            checkbox2.CheckedChanged += new EventHandler(this.useArgumentsChanged);
            checkbox2.Checked = noarguments;

            button1 = new Button();
            button1.Text = "...";
            button1.Width = 26;
            button1.Height = 23;
            button1.Left = x + 287;
            button1.Top = y + 27;
            button1.Click += new System.EventHandler(this.emulator_browse_Click);
            button2 = new Button();
            button2.Text = "...";
            button2.Width = 26;
            button2.Height = 23;
            button2.Left = x + 287;
            button2.Top = y + 59;
            button2.Click += new System.EventHandler(this.ROM_browse_Click);
            button3 = new Button();
            button3.Text = "Cancel";
            button3.Width = 70;
            button3.Left = x;
            button3.Top = y + 247;
            button3.Click += new System.EventHandler(this.Cancel_Click);
            button4 = new Button();
            button4.Text = "OK";
            button4.Width = 70;
            button4.Left = x + 266;
            button4.Top = y + 247;
            button4.Click += new System.EventHandler(this.OK_Click);

            ToolTip tooltip1 = new ToolTip();
            tooltip1.SetToolTip(textbox1, "Eg: C:\\Programs\\emulator.exe -load");
            ToolTip tooltip2 = new ToolTip();
            tooltip2.SetToolTip(textbox2, "Eg: C:\\Games");
            ToolTip tooltip3 = new ToolTip();
            tooltip3.SetToolTip(textbox3, "This will be the visible text in Media Portal");
            ToolTip tooltip4 = new ToolTip();
            tooltip4.SetToolTip(textbox4, "Separate with ;. Eg: *.nes;*.rom");
            ToolTip tooltip5 = new ToolTip();
            tooltip5.SetToolTip(checkbox1, "Uncheck to correct compability issues with Project64 among others");
            ToolTip tooltip6 = new ToolTip();
            tooltip6.SetToolTip(checkbox2, "To use PC games, check this and enter the path to the game in the topmost box");

            owner.AcceptButton = button4;
            owner.CancelButton = button3;

            owner.Controls.Add(label1);
            owner.Controls.Add(label2);
            owner.Controls.Add(label3);
            owner.Controls.Add(label4);
            owner.Controls.Add(textbox1);
            owner.Controls.Add(textbox2);
            owner.Controls.Add(textbox3);
            owner.Controls.Add(textbox4);
            owner.Controls.Add(checkbox1);
            owner.Controls.Add(checkbox2);
            owner.Controls.Add(button1);
            owner.Controls.Add(button2);
            owner.Controls.Add(button3);
            owner.Controls.Add(button4);
            owner.Controls.Add(groupbox);
            owner.Controls.Add(groupbox2);

        }
        private void emulator_browse_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog dialog = new OpenFileDialog();
                dialog.Filter = "Executables (*.exe, *.bat)|*.exe;*.bat";
                dialog.CheckFileExists = true;
                dialog.RestoreDirectory = true;
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    textbox1.Text = dialog.FileName;
                }
            }
            catch (Exception)
            {
            }
        }
        private void ROM_browse_Click(object sender, EventArgs e)
        {
            try
            {
                FolderBrowserDialog dialog = new FolderBrowserDialog();
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    textbox2.Text = dialog.SelectedPath;
                }
            }
            catch (Exception)
            {
            }
        }
        private void useQuotesChanged(object sender, EventArgs e)
        {
            usequotes = ((CheckBox)sender).Checked;
        }
        private void useArgumentsChanged(object sender, EventArgs e)
        {
            noarguments = ((CheckBox)sender).Checked;
            if (noarguments)
            {
                textbox2.Enabled = false;
                textbox2.Text = "not applicable";
                button2.Enabled = false;
                textbox4.Enabled = false;
                textbox4.Text = "not applicable";
                checkbox1.Enabled = false;
            }
            else
            {
                textbox2.Text = "";
                textbox2.Enabled = true;
                button2.Enabled = true;
                textbox4.Text = "*.*";
                textbox4.Enabled = true;
                checkbox1.Enabled = true;
            }
        }
        private void updateFlag(object sender, EventArgs e)
        {
            setFlag('C');
        }
        private void Cancel_Click(object sender, EventArgs e)
        {
            owner.Close();
        }
        private void OK_Click(object sender, EventArgs e)
        {
            try
            {
                String emulator_path = textbox1.Text;
                String ROM_path = textbox2.Text;
                String emulator_name = textbox3.Text;
                String filter = textbox4.Text;
                if (emulator_path == "" || ROM_path == "")
                {
                    throw new Exception();
                }
                else if ((!checkbox2.Checked && !ROM_path.Contains("\\")) || !emulator_path.Contains("\\"))
                {
                    throw new Exception();
                }
                else
                {
                    if (emulator_name == "")
                    {
                        emulator_name = emulator_path;
                    }
                    if (filter == "")
                    {
                        filter = "*.*";
                    }
                    //Saves the information
                    if (indexInList < 0)
                    {
                        Emulator temp = new Emulator(emulator_path, ROM_path, emulator_name, filter, usequotes, view, noarguments);
                        temp.resetOldName();
                        temp.setFlag(flag);
                        emulators.Add(temp);
                    }
                    else
                    {
                        emulators[indexInList].textbox1.Text = emulator_path;
                        emulators[indexInList].textbox2.Text = ROM_path;
                        emulators[indexInList].textbox3.Text = emulator_name;
                        emulators[indexInList].textbox4.Text = filter;
                        emulators[indexInList].usequotes = usequotes;
                        emulators[indexInList].noarguments = noarguments;
                        emulators[indexInList].oldname = oldname;
                        emulators[indexInList].flag = flag;
                        emulators[indexInList].view = view;
                    }
                    setupForm.updateList();
                    owner.Close();
                }
            }
            catch (Exception)
            {
                MessageBox.Show("The fields are not entered correctly", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }

        public bool hasROMs()
        {
            return ROMs != null;
        }

        public ROMItem[] getROMs()
        {
            return getROMs(null);
        }
        public ROMItem[] getROMs(String genre)
        {
            if (genre == null)
            {
                return ROMs.ToArray();
            }
            else
            {
                List<ROMItem> temp = new List<ROMItem>();
                for (int i = 0; i < ROMs.Count; i++)
                {
                    if (ROMs[i].Genre.ToLower().Equals(genre.ToLower()))
                    {
                        temp.Add(ROMs[i]);
                    }
                }
                return temp.ToArray();
            }
        }

        public ROMItem getROMat(int index)
        {
            if (index >= 0 && index < ROMs.Count)
            {
                return ROMs[index];
            }
            return null;
        }

        public void readROMs()
        {
            ROMs = new List<ROMItem>(DB.loadROMs(this));
        }

    }
}
