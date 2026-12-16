using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Windows.Forms;
using MediaPortal.Dialogs;
using MediaPortal.GUI.Library;
using Action = MediaPortal.GUI.Library.Action;

namespace myEmulators
{
    public class Class1 : GUIWindow, ISetupForm
    {
        //The logical list with emulators
        private List<Emulator> emulators;
        //Variable for checking if is browsing roms or emulators
        private bool isInFolder;
        //Variable for checking the parent emulator of a ROM folder
        private int indexOfEmulator;
        //To compare with the current marked
        private int previouslySelectedIndex;
        //Translation strings
        private String[] translation = { "View: List", "View: Large Icons", "View: Icons", "Most played", "Recently played", "Top graded", "Select grade for this game", "Set grade to", "No grade", "Filter by genre", "Show all" };
        //The header label
        [SkinControlAttribute(9)]  protected GUILabelControl headerText = null;
        
        //The emulator/rom list control
        [SkinControlAttribute(50)] protected GUIFacadeControl lstEmulators = null;
        //The buttons in the menu to the left
        [SkinControlAttribute(10)] protected GUIButtonControl button_viewAs = null;
        [SkinControlAttribute(11)] protected GUIButtonControl button_mostPlayed = null;
        [SkinControlAttribute(12)] protected GUIButtonControl button_recentlyPlayed = null;
        [SkinControlAttribute(13)] protected GUIButtonControl button_topGraded = null;
        //Description text
        [SkinControlAttribute(40)] protected GUITextScrollUpControl text_description = null;
        //Grade star images
        [SkinControlAttribute(101)] protected GUIImage starimage1 = null;
        [SkinControlAttribute(102)] protected GUIImage starimage2 = null;
        [SkinControlAttribute(103)] protected GUIImage starimage3 = null;
        [SkinControlAttribute(104)] protected GUIImage starimage4 = null;
        [SkinControlAttribute(105)] protected GUIImage starimage5 = null;
        [SkinControlAttribute(106)] protected GUIImage starimage6 = null;
        [SkinControlAttribute(107)] protected GUIImage starimage7 = null;
        [SkinControlAttribute(108)] protected GUIImage starimage8 = null;
        [SkinControlAttribute(109)] protected GUIImage starimage9 = null;
        [SkinControlAttribute(110)] protected GUIImage starimage10 = null;
        private GUIImage[] stars;

        #region Methods for plugin description
        //Namn p� pluginet
        public string PluginName()
        {
            return "My Emulators";
        }
        //Beskrivning av pluginet
        public string Description()
        {
            return "Lists and lets you start ROMs on the harddrive";
        }
        //F�rfattare
        public string Author()
        {
            return "Christer Carlsund";
        }
        //Rutan som visas i Options
        public void ShowPlugin()
        {
            DB.launch();
            (new setupForm()).Show();
        }
        //Best�mmer om det g�r att aktivera
        public bool CanEnable()
        {
            return true;
        }
        //ID p� f�nstret
        public int GetWindowId()
        {
            return 50910;
        }
        //Best�mmer om det �r aktiverat fr�n b�rjan
        public bool DefaultEnabled()
        {
            return true;
        }
        //Best�mmer om pluginet har en egen setup-ruta
        public bool HasSetup()
        {
            return true;
        }
        //Best�mmer knappens utseende och om den finns p� huvudsk�rmen
        public bool GetHome(out string strButtonText, out string strButtonImage, out string strButtonImageFocus, out string strPictureImage)
        {
            try
            {
                strButtonText = Options.getStringOption("shown_name");
            }
            catch (Exception)
            {
                strButtonText = PluginName();
            }
            strButtonImage = String.Empty;
            strButtonImageFocus = String.Empty;
            //It is correct below, but the image must be named hover_myEmulators.png
            strPictureImage = GUIGraphicsContext.Skin + @"\\Media\\myEmulators.png";
            return true;
        }
        #endregion
        
        #region Obligatory methods for the plugin to work
        public override int GetID
        {
            get
            {
                return 50910;
            }
            set
            {
                
            }
        }
        //At start of MP
        public override bool Init()
        {
            Log.Info("My Emulators - Init{0}","");
            DB.launch();
            emulators = new List<Emulator>();
            stars = new GUIImage[10];
            previouslySelectedIndex = -1;
            //Loads the list of emulators
            Emulator[] loaded = DB.loadEmus();
            for (int i = 0; i < loaded.Length; i++)
            {
                emulators.Add(new Emulator(loaded[i].getEmulator_path(), loaded[i].getROM_path(), loaded[i].getName(), loaded[i].getFilter(), loaded[i].isQuotesUsed(), loaded[i].View, loaded[i].isNoArguments()));
            }
            _autoHideTopbar = true;
            _autoHideTopbarType = AutoHideTopBar.Yes;
            //Loads the translation strings
            try
            {
                Log.Info("My Emulators - Language is set to {0}", Options.getStringOption("language"));
                if (Options.getStringOption("language") != "English")
                {
                    StreamReader translationFile = new StreamReader("language\\" + Options.getStringOption("language") + "\\myEmulators.txt", Encoding.Default);
                    int i = 0;
                    for (; i < translation.Length; i++)
                    {
                        String line = translationFile.ReadLine();
                        if (line == null) { break; }
                        translation[i] = line;
                    }
                    Log.Info("My Emulators - Found {0} translated strings", i);
                    translationFile.Close();
                }
            }
            catch (Exception) { }
            //Loads the skin
            return Load(GUIGraphicsContext.Skin+@"\myEmulators.xml");
        }
        #endregion

        #region Methods for events
        protected override void OnPageLoad()
        {
            stars[0] = starimage1; stars[1] = starimage2; stars[2] = starimage3; stars[3] = starimage4; stars[4] = starimage5;
            stars[5] = starimage6; stars[6] = starimage7; stars[7] = starimage8; stars[8] = starimage9; stars[9] = starimage10;
            displayStars(0);

            headerText.Label = Options.getStringOption("shown_name");
            text_description.Label = String.Empty;
            button_mostPlayed.Label = translation[3];
            button_recentlyPlayed.Label = translation[4];
            button_topGraded.Label = translation[5];

            switch (Options.getIntOption("default_view"))
            {
                case (0): { lstEmulators.CurrentLayout = GUIFacadeControl.Layout.LargeIcons; button_viewAs.Label = translation[1]; break; }
                case (1): { lstEmulators.CurrentLayout = GUIFacadeControl.Layout.SmallIcons; button_viewAs.Label = translation[2]; break; }
                case (2): { lstEmulators.CurrentLayout = GUIFacadeControl.Layout.List; button_viewAs.Label = translation[0]; break; }
            }
            if (lstEmulators == null)
            {
                lstEmulators = new GUIFacadeControl(GetID);
            }
            if (emulators.Count > 0)
            {
                isInFolder = false;
                //Fills the list with the emulators
                refreshEmulatorList(true);
            }
            else
            {
                GUIDialogOK box = GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_OK) as GUIDialogOK;
                if (box != null)
                {
                    box.SetHeading("No configuration file");
                    box.SetLine(1, "Please setup the plugin in");
                    box.SetLine(2, "Media Portal Configuration");
                    box.SetLine(3, "before using it");
                    box.DoModal(GUIWindowManager.ActiveWindow);
                }
            }
        }
        protected override void OnPageDestroy(int new_windowId)
        {
            DB.saveOptions();
            for (int i = 0; i < emulators.Count; i++)
            {
                DB.saveEmu(emulators[i]);
            }
            base.OnPageDestroy(new_windowId);
        }
        public override void OnAction(Action action)
        {
            base.OnAction(action);
            if (lstEmulators != null && lstEmulators.Count > 0)
            {
                if ((isInFolder || lstEmulators[0].Label == "..") && (lstEmulators.SelectedListItemIndex != previouslySelectedIndex))
                {
                    if (lstEmulators.SelectedListItemIndex == 0)
                    {
                        displayStars(0);
                        text_description.Label = String.Empty;
                    }
                    else
                    {
                        ROMItem item = (ROMItem)lstEmulators.SelectedListItem;
                        displayStars(item.Grade);
                        if (Options.getBoolOption("display_desc"))
                        {
                            text_description.Label = item.Description + "                  ";
                        }
                    }
                    previouslySelectedIndex = lstEmulators.SelectedListItemIndex;
                }
            }
        }
        protected override void OnShowContextMenu()
        {
            if ((isInFolder || lstEmulators[0].Label == "..") && lstEmulators.SelectedListItemIndex != 0 && lstEmulators.Focus)
            {
                ROMItem item = (ROMItem)lstEmulators.SelectedListItem;
                GUIDialogMenu dlg = (GUIDialogMenu)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_MENU);
                if (dlg != null)
                {
                    dlg.Reset();
                    dlg.SetHeading(Options.getStringOption("shown_name"));
                    dlg.Add(new GUIListItem(translation[6]));
                    dlg.Add(new GUIListItem(translation[9]));
                    dlg.DoModal(GetID);
                    //Set grade
                    if (dlg.SelectedId == 1)
                    {
                        dlg.Reset();
                        dlg.SetHeading(translation[6]);
                        for (int i = 1; i < 11; i++)
                        {
                            dlg.Add(new GUIListItem(translation[7] + " " + i));
                        }
                        dlg.Add(new GUIListItem(translation[8]));
                        dlg.DoModal(GetID);
                        if (dlg.SelectedId > 0 && dlg.SelectedId <= 10)
                        {
                            item.Grade = dlg.SelectedId;
                            DB.saveROM(item);
                            displayStars(dlg.SelectedId);
                        }
                        else if (dlg.SelectedId == 11)
                        {
                            item.Grade = 0;
                            DB.saveROM(item);
                            displayStars(0);
                        }
                    }
                    //Filter by genre
                    else if (dlg.SelectedId == 2)
                    {
                        showGenreFilterMenu(dlg);
                    }
                }
            }
            else if (isInFolder)
            {
                GUIDialogMenu dlg = (GUIDialogMenu)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_MENU);
                if (dlg != null)
                {
                    showGenreFilterMenu(dlg);
                }
            }
            base.OnShowContextMenu();
        }

        private void showGenreFilterMenu(GUIDialogMenu dlg)
        {
            dlg.Reset();
            dlg.SetHeading(translation[9]);
            dlg.Add(new GUIListItem(translation[10]));
            String[] genres = DB.getGenres();
            for (int i = 0; i < genres.Length; i++)
            {
                dlg.Add(new GUIListItem(genres[i]));
            }
            dlg.DoModal(GetID);
            if (dlg.SelectedId == 1)
            {
                refreshROMList(true);
            }
            else if (dlg.SelectedId > 1)
            {
                refreshROMList(false, dlg.SelectedLabelText);
            }
        }

        protected override void OnClicked(int controlId, GUIControl control, Action.ActionType actionType)
        {
            base.OnClicked(controlId, control, actionType);
            if (controlId == lstEmulators.GetID)
            {
                //Is in folder
                if (isInFolder || ((GUIFacadeControl)control)[0].Label == "..")
                {
                    int index = ((GUIFacadeControl)control).SelectedListItemIndex;
                    //If selected back button
                    if (index == 0)
                    {
                        OnPageLoad();
                    }
                    else
                    {
                        //Run the emulator with the correct ROM
                        try
                        {
                            ROMItem selected = ((ROMItem)(((GUIFacadeControl)control).SelectedListItem));
                            String path = selected.getParentItem().getEmulator_path();
                            String args = "";
                            //Takes away the switch from path if it exists
                            if (!path.EndsWith(".exe") && !path.EndsWith(".bat"))
                            {
                                args += path.Substring(path.LastIndexOf('.') + 5);
                                path = path.Remove(path.LastIndexOf('.') + 4);
                            }
                            String rompath = selected.getPath();
                            //To allow the use of arguments after the ROM file, use wildcard DB.romPrefix
                            if (!args.Contains(DB.romPrefix))
                            {
                                if (args.Length > 0)
                                {
                                    args += " ";
                                }
                                args += DB.romPrefix;
                            }
                            if (selected.getParentItem().isQuotesUsed())
                            {
                                args = args.Replace(DB.romPrefix, "\"" + rompath + "\"");
                            }
                            else
                            {
                                args = args.Replace(DB.romPrefix, rompath);
                            }
                            Log.Info("My Emulators - Executing: {0}", path + " " + args);

                            String date_str = DateTime.Now.Year.ToString();
                            if (DateTime.Now.Month.ToString().Length < 2)
                            {
                                date_str += "0";
                            }
                            date_str += DateTime.Now.Month.ToString();
                            if (DateTime.Now.Day.ToString().Length < 2)
                            {
                                date_str += "0";
                            }
                            date_str += DateTime.Now.Day.ToString();
                            selected.DatePlayed = Int32.Parse(date_str);
                            selected.Count++;
                            DB.saveROM(selected);
                            
                            if (!Options.getBoolOption("shutdownonlaunch"))
                            {
                                System.Diagnostics.Process spelproc = new System.Diagnostics.Process();
                                spelproc.StartInfo = new System.Diagnostics.ProcessStartInfo(path, args);
                                spelproc.Start();
                                //spelproc.WaitForExit();
                                //OnPageDestroy(GetWindowId());
                            }
                            else
                            {
                                System.Diagnostics.Process.Start(path, args);
                                Log.Info("My Emulators - Shutting down MediaPortal{0}", "");
                                Application.Exit();
                            }
                        }
                        catch (IOException)
                        {
                        }
                        catch (Exception)
                        {
                        }
                    }
                }
                //Is in the list of emulators
                else
                {
                    //Checks which emulator has been selected
                    indexOfEmulator = ((GUIFacadeControl)control).SelectedListItemIndex;
                    //If it should be executed directly without arguments
                    if (emulators[indexOfEmulator].isNoArguments())
                    {
                        Log.Info("My Emulators - Executing: {0} without arguments", emulators[indexOfEmulator].getEmulator_path());
                        System.Diagnostics.Process.Start(emulators[indexOfEmulator].getEmulator_path());
                        if (Options.getBoolOption("shutdownonlaunch"))
                        {
                            Log.Info("My Emulators - Shutting down MediaPortal{0}", "");
                            Application.Exit();
                        }
                    }
                    else
                    {
                        //Open the games associated with that emulator
                        switch (emulators[indexOfEmulator].View)
                        {
                            case (0): { lstEmulators.CurrentLayout = GUIFacadeControl.Layout.LargeIcons; button_viewAs.Label = translation[1]; break; }
                            case (1): { lstEmulators.CurrentLayout = GUIFacadeControl.Layout.SmallIcons; button_viewAs.Label = translation[2]; break; }
                            case (2): { lstEmulators.CurrentLayout = GUIFacadeControl.Layout.List; button_viewAs.Label = translation[0]; break; }
                        }
                        isInFolder = true;
                        //Fills the list with files from the directory
                        refreshROMList(true);
                    }
                }
            }
            //The buttons on the left have been pushed
            else if (controlId == button_viewAs.GetID)
            {
                switch (lstEmulators.CurrentLayout)
                {
                    case (GUIFacadeControl.Layout.LargeIcons):
                        {
                            button_viewAs.Label = translation[2];
                            lstEmulators.CurrentLayout = GUIFacadeControl.Layout.SmallIcons;
                            if (!isInFolder)
                            {
                                refreshEmulatorList(false);
                                Options.updateIntOption("default_view", 1);
                            }
                            else
                            {
                                emulators[indexOfEmulator].View = 1;
                                emulators[indexOfEmulator].setFlag('C');
                                refreshROMList(false);
                            }
                            break;
                        }
                    case (GUIFacadeControl.Layout.SmallIcons):
                        {
                            button_viewAs.Label = translation[0];
                            lstEmulators.CurrentLayout = GUIFacadeControl.Layout.List;
                            if (!isInFolder)
                            {
                                refreshEmulatorList(false);
                                Options.updateIntOption("default_view", 2);
                            }
                            else
                            {
                                emulators[indexOfEmulator].View = 2;
                                emulators[indexOfEmulator].setFlag('C');
                                refreshROMList(false);
                            }
                            break;
                        }
                    case (GUIFacadeControl.Layout.List):
                        {
                            button_viewAs.Label = translation[1];
                            lstEmulators.CurrentLayout = GUIFacadeControl.Layout.LargeIcons;
                            if (!isInFolder)
                            {
                                refreshEmulatorList(false);
                                Options.updateIntOption("default_view", 0);
                            }
                            else
                            {
                                emulators[indexOfEmulator].View = 0;
                                emulators[indexOfEmulator].setFlag('C');
                                refreshROMList(false);
                            }
                            break;
                        }
                }
            }
            //The sort buttons
            else
            {
                DB.SortButton button = DB.SortButton.BUTTON_MOSTPLAYED;
                int index = -1;
                if (controlId == button_mostPlayed.GetID)
                {
                    Log.Info("My Emulators - Sorting ROMs by most played {0}", "");
                    button = DB.SortButton.BUTTON_MOSTPLAYED;
                }
                else if (controlId == button_recentlyPlayed.GetID)
                {
                    Log.Info("My Emulators - Sorting ROMs by recently played {0}", "");
                    button = DB.SortButton.BUTTON_RECENTLYPLAYED;
                }
                else if (controlId == button_topGraded.GetID)
                {
                    Log.Info("My Emulators - Sorting ROMs by top graded {0}", "");
                    button = DB.SortButton.BUTTON_TOPGRADED;
                }
                //Read all files not already read
                if (!isInFolder)
                {
                    for (int i = 0; i < emulators.Count; i++)
                    {
                        if (!emulators[i].hasROMs())
                        {
                            emulators[i].readROMs();
                        }
                    }
                    button_viewAs.Label = translation[0];
                    lstEmulators.CurrentLayout = GUIFacadeControl.Layout.List;
                }
                else
                {
                    index = indexOfEmulator;
                }
                ROMItem[] items = DB.loadROMsFromDB(button, emulators.ToArray(), index);
                refreshROMList(items, button);
            }
        }
        private void displayStars(int grade)
        {
            if (!Options.getBoolOption("display_stars") || grade < 1 || grade > 10)
            {
                for (int i = 0; i < stars.Length; i++)
                {
                    stars[i].SetFileName("");
                }
            }
            else
            {
                for (int i = 0; i < stars.Length; i++)
                {
                    stars[i].SetFileName(GUIGraphicsContext.Skin + @"\\Media\\stargood.png");
                    if (i < grade)
                    {
                        stars[i].Dimmed = false;
                    }
                    else
                    {
                        stars[i].Dimmed = true;
                    }
                }
            }
        }
        private void refreshEmulatorList(bool log)
        {
            lstEmulators.Clear();
            //Fills the list with the emulators
            for (int i = 0; i < emulators.Count; i++)
            {
                if (log)
                {
                    Log.Info("My Emulators - Loading emulator: {0}", emulators[i].getName());
                }
                GUIListItem item = new GUIListItem(emulators[i].getName());
                String thumbpath = Options.thumb_emulators + "\\" + emulators[i].getName();
                if (File.Exists(thumbpath + ".png"))
                {
                    item.ThumbnailImage = thumbpath + ".png";
                }
                else if (File.Exists(thumbpath + ".jpg"))
                {
                    item.ThumbnailImage = thumbpath + ".jpg";
                }
                else if (File.Exists(thumbpath + ".gif"))
                {
                    item.ThumbnailImage = thumbpath + ".gif";
                }
                lstEmulators.Add(item);
            }
        }
        private void refreshROMList(bool log)
        {
            refreshROMList(log, null);
        }
        private void refreshROMList(bool log, String genre)
        {
            lstEmulators.Clear();
            //Adds the back button
            GUIListItem backdots = new GUIListItem("..");
            backdots.ThumbnailImage = GUIGraphicsContext.Skin + @"\\Media\\DefaultFolderBackBig.png";
            backdots.IconImage = GUIGraphicsContext.Skin + @"\\Media\\defaultFolderBack.png";
            lstEmulators.Add(backdots);
            try
            {
                if (!emulators[indexOfEmulator].hasROMs())
                {
                    if (log)
                    {
                        Log.Info("My Emulators - Listing files in dir: {0}", emulators[indexOfEmulator].getROM_path());
                    }
                    emulators[indexOfEmulator].readROMs();
                }
                ROMItem[] list = emulators[indexOfEmulator].getROMs(genre);
                for (int i = 0; i < list.Length; i++)
                {
                    String thumbpath = Options.thumb_games + "\\" + emulators[indexOfEmulator].getName() + "\\" + list[i].getTitle();
                    if (File.Exists(thumbpath + ".png"))
                    {
                        list[i].ThumbnailImage = thumbpath + ".png";
                    }
                    else if (File.Exists(thumbpath + ".jpg"))
                    {
                        list[i].ThumbnailImage = thumbpath + ".jpg";
                    }
                    else if (File.Exists(thumbpath + ".gif"))
                    {
                        list[i].ThumbnailImage = thumbpath + ".gif";
                    }
                    lstEmulators.Add(list[i]);
                }
            }
            catch (Exception)
            {
                OnPageLoad();
            }
        }
        private void refreshROMList(ROMItem[] list, DB.SortButton type)
        {
            lstEmulators.Clear();
            //Adds the back-button
            GUIListItem backdots = new GUIListItem("..");
            backdots.ThumbnailImage = GUIGraphicsContext.Skin + @"\\Media\\DefaultFolderBackBig.png";
            backdots.IconImage = GUIGraphicsContext.Skin + @"\\Media\\defaultFolderBack.png";
            lstEmulators.Add(backdots);
            try
            {
                for (int i = 0; i < list.Length; i++)
                {
                    String thumbpath = Options.thumb_games + "\\" + list[i].getTitle();
                    if (File.Exists(thumbpath + ".png"))
                    {
                        list[i].ThumbnailImage = thumbpath + ".png";
                    }
                    else if (File.Exists(thumbpath + ".jpg"))
                    {
                        list[i].ThumbnailImage = thumbpath + ".jpg";
                    }
                    else if (File.Exists(thumbpath + ".gif"))
                    {
                        list[i].ThumbnailImage = thumbpath + ".gif";
                    }
                    //Add Label2
                    if (type == DB.SortButton.BUTTON_MOSTPLAYED && list[i].Count > 0)
                    {
                        list[i].Label2 = "(" + list[i].Count.ToString() + ")";
                    }
                    else if (type == DB.SortButton.BUTTON_RECENTLYPLAYED && list[i].DatePlayed > 0)
                    {
                        list[i].Label2 = "(" + list[i].DatePlayed.ToString() + ")";
                    }
                    else if (type == DB.SortButton.BUTTON_TOPGRADED && list[i].Grade > 0)
                    {
                        list[i].Label2 = "(" + list[i].Grade.ToString() + ")";
                    }
                    lstEmulators.Add(list[i]);
                }
            }
            catch (Exception)
            {
                OnPageLoad();
            }
        }
        #endregion
    }
}
