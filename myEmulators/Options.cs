using System;
using System.Collections.Generic;
using System.Text;
using MediaPortal.Configuration;

namespace myEmulators
{
    class Options
    {
        //Types
        public const int BOOL = 0;
        public const int INT = 1;
        public const int STRING = 2;

        //Static options
        public static String thumb_main = getThumbsFolder() + @"\myEmulators";
        public static String thumb_emulators = getThumbsFolder() + @"\myEmulators\emulators";
        public static String thumb_previews = getThumbsFolder() + @"\myEmulators\previews";
        public static String thumb_games = getThumbsFolder() + @"\myEmulators\games";

        //Dynamic options
        private static List<String> bool_names = new List<String>();
        private static List<bool> bool_values = new List<bool>();
        private static List<String> int_names = new List<String>();
        private static List<int> int_values = new List<int>();
        private static List<String> string_names = new List<String>();
        private static List<String> string_values = new List<String>();

        //Folder location
        public static String getThumbsFolder()
        {
            return Config.GetFolder(Config.Dir.Thumbs);
        }

        //
        // ADD OPTION
        //
        public static void addBoolOption(String name, String value)
        {
            if (!bool_names.Contains(name))
            {
                try
                {
                    bool_values.Add(Boolean.Parse(value));
                    bool_names.Add(name);
                }
                catch (Exception)
                {
                }
            }
        }
        public static void addIntOption(String name, String value)
        {
            if (!int_names.Contains(name))
            {
                try
                {
                    int_values.Add(Int32.Parse(value));
                    int_names.Add(name);
                }
                catch (Exception)
                {
                }
            }
        }
        public static void addStringOption(String name, String value)
        {
            if (!string_names.Contains(name))
            {
                string_values.Add(value);
                string_names.Add(name);
            }
        }

        //
        // UPDATE OPTION
        //
        public static void updateBoolOption(String name, bool value)
        {
            if (bool_names.Contains(name))
            {
                bool_values[bool_names.IndexOf(name)] = value;
            }
            else
            {
                addBoolOption(name, value.ToString());
            }
        }
        public static void updateIntOption(String name, int value)
        {
            if (int_names.Contains(name))
            {
                int_values[int_names.IndexOf(name)] = value;
            }
            else
            {
                addIntOption(name, value.ToString());
            }
        }
        public static void updateStringOption(String name, String value)
        {
            if (string_names.Contains(name))
            {
                string_values[string_names.IndexOf(name)] = value;
            }
            else
            {
                addStringOption(name, value);
            }
        }

        //
        // GET OPTION
        //
        public static bool getBoolOption(String name)
        {
            if (bool_names.Contains(name))
            {
                return bool_values[bool_names.IndexOf(name)];
            }
            return false;
        }
        public static int getIntOption(String name)
        {
            if (int_names.Contains(name))
            {
                return int_values[int_names.IndexOf(name)];
            }
            return 0;
        }
        public static String getStringOption(String name)
        {
            if (string_names.Contains(name))
            {
                return string_values[string_names.IndexOf(name)];
            }
            return "";
        }

        //
        // GET ALL OPTIONS
        //
        public static String[] getAllOptionNamesOfType(int type)
        {
            if (type == BOOL)
            {
                return bool_names.ToArray();
            }
            else if (type == INT)
            {
                return int_names.ToArray();
            }
            else if (type == STRING)
            {
                return string_names.ToArray();
            }
            else{
                return new String[0];
            }
        }
    }
}
