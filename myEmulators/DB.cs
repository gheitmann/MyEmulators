using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using MediaPortal.Database;
using MediaPortal.GUI.Library;
using Action = MediaPortal.GUI.Library.Action;
using MediaPortal.Configuration;
using SQLite.NET;
//DEBUG
//using System.Windows.Forms;

namespace myEmulators
{
    class DB
    {
        public static String romPrefix = "%ROM%";

        private static String dbName = "myEmulators.db3";
        private static String tableROMName = "myEmulatorsROMs";
        private static String tableEmuName = "myEmulatorsEmus";
        private static String tableOptionsName = "myEmulatorsOptions";
        private static SQLiteClient sqlDB;

        public enum SaveInfo
        {
            ALL,
            ONLY_VERSION_INFO,
            ONLY_WINDOW_STATE
        }

        public enum SortButton
        {
            BUTTON_MOSTPLAYED,
            BUTTON_RECENTLYPLAYED,
            BUTTON_TOPGRADED
        }
        
        //TODO: REMEMBER to put the correct version number!
        private static int current_version = 200;

        public static void launch()
        {
            String path = Config.GetFile(Config.Dir.Database, dbName);
            sqlDB = new SQLiteClient(path);
            createDBs();
            try
            {
                loadOptions();
            }
            catch (Exception)
            {
                try
                {
                    SQLiteResultSet result = sqlDB.Execute("SELECT * FROM " + tableOptionsName + ";");
                    Options.addIntOption("version", result.GetField(0, 1));
                    Options.addBoolOption("shutdownonlaunch", result.GetField(1, 1));
                }
                catch (Exception)
                {
                }
            }
            
            //Declaration of options with default values
            Options.addBoolOption("shutdownonlaunch", "False");
            Options.addIntOption("default_view", "0");
            Options.addStringOption("shown_name", "My Emulators");
            Options.addIntOption("setup_size_widh", "375");
            Options.addIntOption("setup_size_height", "320");
            Options.addBoolOption("setup_maximized", "False");
            Options.addBoolOption("display_stars", "True");
            Options.addBoolOption("display_desc", "True");
            Options.addStringOption("language", "English");

            //Updates to correct version of DB
            if (Options.getIntOption("version") <= 102)
            {
                sqlDB.Execute("DROP TABLE " + tableOptionsName + ";");
                List<Emulator> loaded = new List<Emulator>();
                SQLiteResultSet result = sqlDB.Execute("SELECT * FROM " + tableEmuName + ";");
                for (int i = 0; i < result.Rows.Count; i++)
                {
                    Emulator item = new Emulator(result.GetField(i, 0), result.GetField(i, 1), result.GetField(i, 2), result.GetField(i, 3), Boolean.Parse(result.GetField(i, 4)), 2, false);
                    item.resetOldName();
                    item.setFlag('C');
                    loaded.Add(item);
                }
                sqlDB.Execute("DROP TABLE " + tableEmuName + ";");
                createDBs();
                saveOptions();
                for (int i = 0; i < loaded.Count; i++)
                {
                    saveEmu(loaded[i]);
                }
            }
            if (Options.getIntOption("version") < 190)
            {
                //Add column noarguments to emulator table
                List<Emulator> loaded = new List<Emulator>();
                SQLiteResultSet result = sqlDB.Execute("SELECT * FROM " + tableEmuName + ";");
                for (int i = 0; i < result.Rows.Count; i++)
                {
                    Emulator item = new Emulator(decode(result.GetField(i, 0)), decode(result.GetField(i, 1)), decode(result.GetField(i, 2)), result.GetField(i, 3), Boolean.Parse(result.GetField(i, 4)), DatabaseUtility.GetAsInt(result, i, 5), false);
                    item.resetOldName();
                    item.setFlag('C');
                    loaded.Add(item);
                }
                sqlDB.Execute("DROP TABLE " + tableEmuName + ";");
                createDBs();
                saveOptions();
                for (int i = 0; i < loaded.Count; i++)
                {
                    saveEmu(loaded[i]);
                }
                //Add column genre to ROM table
                try
                {
                    sqlDB.Execute("ALTER TABLE " + tableROMName + " ADD genre varchar(30) NOT NULL DEFAULT 'No genre'");
                }
                catch (Exception)
                {
                    //If no DB existed
                }
            }
            if (Options.getIntOption("version") < current_version)
            {
                Options.updateIntOption("version", current_version);
                //Saving version info in DB, even if pressing Cancel
                saveOptions(DB.SaveInfo.ONLY_VERSION_INFO);
            }
            
            //Create thumbnail directories
            if (!Directory.Exists(Options.thumb_main))
            {
                Directory.CreateDirectory(Options.thumb_main);
            }
            if (!Directory.Exists(Options.thumb_emulators))
            {
                Directory.CreateDirectory(Options.thumb_emulators);
            }
            //if (!Directory.Exists(Options.thumb_previews))
            //{
            //    Directory.CreateDirectory(Options.thumb_previews);
            //}
            if (!Directory.Exists(Options.thumb_games))
            {
                Directory.CreateDirectory(Options.thumb_games);
            }
        }

        private static void createDBs()
        {
            //DatabaseUtility.SetPragmas(sqlDB);
            String query;
            query = "CREATE TABLE " + tableEmuName + "(emulator_path char(80) NOT NULL, ROM_path char(80) NOT NULL, emulator_name char(25) NOT NULL, filter char(20) NOT NULL, usequotes char(5) NOT NULL, view char(1) NOT NULL, noarguments char(5), PRIMARY KEY(emulator_name));";
            DatabaseUtility.AddTable(sqlDB, tableEmuName, query);
            query = "CREATE TABLE " + tableROMName + "(path char(80) NOT NULL, name char(50) NOT NULL, emulator char(25) NOT NULL, grade int(1), count int NOT NULL, dateplayed int NOT NULL, description text, genre varchar(30) NOT NULL, PRIMARY KEY(path), FOREIGN KEY(emulator) REFERENCES " + tableEmuName + "(emulator_name) ON DELETE CASCADE ON UPDATE CASCADE);";
            DatabaseUtility.AddTable(sqlDB, tableROMName, query);
            query = "CREATE TABLE " + tableOptionsName + "(name char(20) NOT NULL, value char(20) NOT NULL, variable_type char(6) NOT NULL, PRIMARY KEY(name));";
            DatabaseUtility.AddTable(sqlDB, tableOptionsName, query);
        }

        public static bool saveEmu(Emulator item)
        {
            String query;
            //No change
            if (item.getFlag() == '-')
            {
                //DEBUG
                //MessageBox.Show("NO CHANGE");
            }
            //Delete
            else if (item.getFlag() == 'D')
            {
                //DEBUG
                //MessageBox.Show("DELETE");
                Log.Info("My Emulators - Deleting emulator: {0}", item.getName());
                query = "DELETE FROM " + tableEmuName + " WHERE emulator_name='" + encode(item.getName()) + "';";
                sqlDB.Execute(query);
            }
            //New entry
            else if (item.getOldName() == null)
            {
                //DEBUG
                //MessageBox.Show("NEW ENTRY");
                Log.Info("My Emulators - Inserting emulator: {0}", item.getName());
                query = "INSERT INTO " + tableEmuName + " VALUES('" + encode(item.getEmulator_path()) + "','" + encode(item.getROM_path()) + "','" + encode(item.getName()) + "','" + item.getFilter() + "','" + item.isQuotesUsed() + "','" + item.View + "','" + item.isNoArguments() + "');";
                sqlDB.Execute(query);
            }
            //Updated entry, did not change name
            else if (item.getName().Equals(item.getOldName()))
            {
                //DEBUG
                //MessageBox.Show("UPDATED - SAME NAME");
                Log.Info("My Emulators - Updating emulator with same name: {0}", item.getName());
                query = "UPDATE " + tableEmuName + " SET emulator_path='" + encode(item.getEmulator_path()) + "',ROM_path='" + encode(item.getROM_path()) + "',filter='" + item.getFilter() + "',usequotes='" + item.isQuotesUsed() + "',view='" + item.View + "',noarguments='" + item.isNoArguments() + "' WHERE emulator_name='" + encode(item.getName()) + "';";
                item.setFlag('-');
                sqlDB.Execute(query);
            }
            //Updated entry, did change name
            else
            {
                //DEBUG
                //MessageBox.Show("UPDATED - CHANGED NAME");
                Log.Info("My Emulators - Updating emulator with new name: {0}", item.getName());
                query = "UPDATE " + tableEmuName + " SET emulator_path='" + encode(item.getEmulator_path()) + "',ROM_path='" + encode(item.getROM_path()) + "',emulator_name='" + encode(item.getName()) + "',filter='" + item.getFilter() + "',usequotes='" + item.isQuotesUsed() + "',view='" + item.View + "',noarguments='" + item.isNoArguments() + "' WHERE emulator_name='" + encode(item.getOldName()) + "';";
                item.setFlag('-');
                sqlDB.Execute(query);
            }
            item.setFlag('-');
            return true;
        }

        public static Emulator[] loadEmus()
        {
            List<Emulator> retur = new List<Emulator>();
            try
            {
                String query = "SELECT * FROM " + tableEmuName + ";";
                SQLiteResultSet result = sqlDB.Execute(query);
                for (int i = 0; i < result.Rows.Count; i++)
                {
                    Emulator item = new Emulator(decode(result.GetField(i, 0)), decode(result.GetField(i, 1)), decode(result.GetField(i, 2)), result.GetField(i, 3), Boolean.Parse(result.GetField(i, 4)), DatabaseUtility.GetAsInt(result, i, 5), Boolean.Parse(result.GetField(i, 6)));
                    retur.Add(item);
                }
            }
            catch (Exception)
            {
            }
            return retur.ToArray();
        }

        public static ROMItem[] loadROMs()
        {
            Emulator[] loaded = loadEmus();
            List<ROMItem> retur = new List<ROMItem>();
            for (int i = 0; i < loaded.Length; i++)
            {
                ROMItem[] loaded_ROMs = loadROMs(loaded[i]);
                for (int a = 0; a < loaded_ROMs.Length; a++)
                {
                    retur.Add(loaded_ROMs[a]);
                }
            }
            return retur.ToArray();
        }
        public static ROMItem[] loadROMs(Emulator emu)
        {
            try
            {
                List<ROMItem> retur = new List<ROMItem>();
                if (!emu.hasROMs())
                {
                    String[] readROMs = Directory.GetFiles(emu.getROM_path());
                    for (int i = 0; i < readROMs.Length; i++)
                    {
                        if (filterFile(readROMs[i], emu.getFilter().Split(';')))
                        {
                            ROMItem item = new ROMItem(readROMs[i], emu);
                            //Check in ROM DB
                            String query = "SELECT COUNT(*) FROM " + tableROMName + " WHERE path='" + encode(item.getPath()) + "';";
                            if (DatabaseUtility.GetAsInt(sqlDB.Execute(query), 0, 0) > 0)
                            {
                                query = "SELECT * FROM " + tableROMName + " WHERE path='" + encode(item.getPath()) + "';";
                                SQLiteResultSet result = sqlDB.Execute(query);
                                item.setName(decode(result.GetField(0, 1)));
                                item.Grade = Int32.Parse(result.GetField(0, 3));
                                item.Count = Int32.Parse(result.GetField(0, 4));
                                item.DatePlayed = Int32.Parse(result.GetField(0, 5));
                                item.Description = decode(result.GetField(0, 6));
                                item.Genre = decode(result.GetField(0, 7));
                            }
                            else
                            {
                                query = "INSERT INTO " + tableROMName + " VALUES('" + encode(item.getPath()) + "','" + encode(item.getTitle()) + "','" + encode(item.getParent()) + "'," + item.Grade + "," + item.Count + "," + item.DatePlayed + ",'" + encode(item.Description) + "','" + encode(item.Genre) + "');";
                                sqlDB.Execute(query);
                            }
                            retur.Add(item);
                        }
                    }
                    return retur.ToArray();
                }
                return emu.getROMs();
            }
            catch (Exception)
            {
                ROMItem[] retur = new ROMItem[0];
                return retur;
            }
        }

        public static ROMItem[] loadROMsFromDB(SortButton button, Emulator[] lst, int index)
        {
            try
            {
                List<ROMItem> retur = new List<ROMItem>();
                String query = "SELECT * FROM " + tableROMName;
                if (index >= 0)
                {
                    query += " WHERE emulator='" + encode(lst[index].getName()) + "'";
                }
                switch (button)
                {
                    case (SortButton.BUTTON_MOSTPLAYED): { query += " ORDER BY count DESC"; break; }
                    case (SortButton.BUTTON_RECENTLYPLAYED): { query += " ORDER BY dateplayed DESC"; break; }
                    case (SortButton.BUTTON_TOPGRADED): { query += " ORDER BY grade DESC"; break; }
                }
                query += ";";
                SQLiteResultSet result = sqlDB.Execute(query);
                for (int i = 0; i < result.Rows.Count; i++)
                {
                    String emu = decode(result.GetField(i, 2));
                    for (int a = 0; a < lst.Length; a++)
                    {
                        if (lst[a].getName() == emu)
                        {
                            ROMItem item = new ROMItem(decode(result.GetField(i, 0)), decode(result.GetField(i, 1)), lst[a], DatabaseUtility.GetAsInt(result, i, 3), DatabaseUtility.GetAsInt(result, i, 4), DatabaseUtility.GetAsInt(result, i, 5), decode(result.GetField(i, 6)), decode(result.GetField(i, 7)));
                            retur.Add(item);
                        }
                    }
                }
                return retur.ToArray();
            }
            catch (Exception)
            {
                return new ROMItem[0];
            }
        }

        public static void saveROM(ROMItem item)
        {
            sqlDB.Execute("UPDATE " + tableROMName + " SET name='" + encode(item.getTitle()) + "',grade='" + item.Grade + "',count='" + item.Count + "',dateplayed='" + item.DatePlayed + "',description='" + encode(item.Description) + "',genre='" + encode(item.Genre) + "' WHERE path='" + encode(item.getPath()) + "';");
        }

        //Check which files will be shown
        public static bool filterFile(string filename, string[] filters)
        {
            for (int i = 0; i < filters.Length; i++)
            {
                String ext = filters[i].Substring(filters[i].LastIndexOf('.') + 1);
                if (ext == "*" || filename.ToLower().EndsWith(ext.ToLower()))
                {
                    return true;
                }
            }
            return false;
        }

        private static String encode(String str)
        {
            return str.Replace("'", "&#39").Replace("\"", "&#148");
        }
        private static String decode(String str)
        {
            return str.Replace("&#39", "'").Replace("&#148", "\"");
        }

        public static void saveOptions()
        {
            saveOptions(SaveInfo.ALL);
        }
        public static void saveOptions(SaveInfo whattosave)
        {
            try
            {
                String query;
                String[] booloptions;
                String[] intoptions;
                String[] stringoptions;
                if (whattosave == SaveInfo.ONLY_VERSION_INFO)
                {
                    intoptions = new String[1];
                    booloptions = new String[0];
                    stringoptions = new String[0];
                    intoptions[0] = "version";
                }
                else if (whattosave == SaveInfo.ONLY_WINDOW_STATE)
                {
                    intoptions = new String[2];
                    booloptions = new String[1];
                    stringoptions = new String[0];
                    intoptions[0] = "setup_size_widh";
                    intoptions[1] = "setup_size_height";
                    booloptions[0] = "setup_maximized";
                }
                else
                {
                    booloptions = Options.getAllOptionNamesOfType(Options.BOOL);
                    intoptions = Options.getAllOptionNamesOfType(Options.INT);
                    stringoptions = Options.getAllOptionNamesOfType(Options.STRING);
                }
                //Bools
                for (int i = 0; i < booloptions.Length; i++)
                {
                    query = "SELECT COUNT(*) FROM " + tableOptionsName + " WHERE name='" + booloptions[i] + "';";
                    if (DatabaseUtility.GetAsInt(sqlDB.Execute(query), 0, 0) > 0)
                    {
                        query = "UPDATE " + tableOptionsName + " SET value='" + Options.getBoolOption(booloptions[i]) + "' WHERE name='" + booloptions[i] + "';";
                    }
                    else
                    {
                        query = "INSERT INTO " + tableOptionsName + " VALUES('" + booloptions[i] + "','" + Options.getBoolOption(booloptions[i]) + "','bool');";
                    }
                    sqlDB.Execute(query);
                }
                //Ints
                for (int i = 0; i < intoptions.Length; i++)
                {
                    query = "SELECT COUNT(*) FROM " + tableOptionsName + " WHERE name='" + intoptions[i] + "';";
                    if (DatabaseUtility.GetAsInt(sqlDB.Execute(query), 0, 0) > 0)
                    {
                        query = "UPDATE " + tableOptionsName + " SET value='" + Options.getIntOption(intoptions[i]) + "' WHERE name='" + intoptions[i] + "';";
                    }
                    else
                    {
                        query = "INSERT INTO " + tableOptionsName + " VALUES('" + intoptions[i] + "','" + Options.getIntOption(intoptions[i]) + "','int');";
                    }
                    sqlDB.Execute(query);
                }
                //Strings
                for (int i = 0; i < stringoptions.Length; i++)
                {
                    query = "SELECT COUNT(*) FROM " + tableOptionsName + " WHERE name='" + stringoptions[i] + "';";
                    if (DatabaseUtility.GetAsInt(sqlDB.Execute(query), 0, 0) > 0)
                    {
                        query = "UPDATE " + tableOptionsName + " SET value='" + Options.getStringOption(stringoptions[i]) + "' WHERE name='" + stringoptions[i] + "';";
                    }
                    else
                    {
                        query = "INSERT INTO " + tableOptionsName + " VALUES('" + stringoptions[i] + "','" + Options.getStringOption(stringoptions[i]) + "','string');";
                    }
                    sqlDB.Execute(query);
                }
            }
            catch (Exception)
            {
            }
        }

        public static void loadOptions()
        {
            String query;
            SQLiteResultSet result;
            //Bools
            query = "SELECT * FROM " + tableOptionsName + " WHERE variable_type='bool';";
            result = sqlDB.Execute(query);
            for (int i = 0; i < result.Rows.Count; i++)
            {
                Options.addBoolOption(result.GetField(i, 0), result.GetField(i, 1));
            }
            //Ints
            query = "SELECT * FROM " + tableOptionsName + " WHERE variable_type='int';";
            result = sqlDB.Execute(query);
            for (int i = 0; i < result.Rows.Count; i++)
            {
                Options.addIntOption(result.GetField(i, 0), result.GetField(i, 1));
            }
            //Bools
            query = "SELECT * FROM " + tableOptionsName + " WHERE variable_type='string';";
            result = sqlDB.Execute(query);
            for (int i = 0; i < result.Rows.Count; i++)
            {
                Options.addStringOption(result.GetField(i, 0), result.GetField(i, 1));
            }
        }

        public static String[] getGenres()
        {
            List<String> genres = new List<String>();
            SQLiteResultSet result = sqlDB.Execute("SELECT genre FROM " + tableROMName + ";");
            for (int i = 0; i < result.Rows.Count; i++)
            {
                String item = result.GetField(i, 0);
                if (!genres.Contains(item))
                {
                    genres.Add(item);
                }
            }
            genres.Sort();
            return genres.ToArray();
        }
    }
}
