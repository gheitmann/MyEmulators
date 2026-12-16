using System;
using System.Collections.Generic;
using System.Text;

namespace myEmulators
{
    class ROMItem: MediaPortal.GUI.Library.GUIListItem
    {
        private String path;
        private Emulator parent;
        private int grade;
        private int dateplayed;
        private String description;
        private String name;
        private int count;
        private char flag;
        private String genre;

        public ROMItem(String path, Emulator parent)
        {
            init(path, null, parent, 0, 0, 0, "", "No genre");
        }

        public ROMItem(String path, String name, Emulator parent, int grade, int count, int dateplayed, String description, String genre)
        {
            init(path, name, parent, grade, count, dateplayed, description, genre);
        }

        public void init(String path, String name, Emulator parent, int grade, int count, int dateplayed, String description, String genre)
        {
            this.path = path;
            this.name = name;
            this.parent = parent;
            this.grade = grade;
            this.count = count;
            this.dateplayed = dateplayed;
            this.description = description;
            this.genre = genre;
            flag = '-';
            Label = getTitle();
        }

        public String getPath()
        {
            return path;
        }

        public String getParent()
        {
            return parent.getName();
        }

        public Emulator getParentItem()
        {
            return parent;
        }

        public void setName(String name)
        {
            this.name = name;
            Label = getTitle();
        }

        public char Flag
        {
            get
            {
                return flag;
            }
            set
            {
                flag = value;
            }
        }

        public int Grade
        {
            get
            {
                return grade;
            }
            set
            {
                grade = value;
            }
        }

        public int DatePlayed
        {
            get
            {
                return dateplayed;
            }
            set
            {
                dateplayed = value;
            }
        }

        public String Description
        {
            get
            {
                return description;
            }
            set
            {
                description = value;
            }
        }

        public String Genre
        {
            get
            {
                return genre;
            }
            set
            {
                genre = value;
            }
        }

        public int Count
        {
            get
            {
                return count;
            }
            set
            {
                count = value;
            }
        }

        public String getTitle()
        {
            if (name == null)
            {
                String retur = path.Substring(path.LastIndexOf("\\") + 1);
                retur = retur.Substring(0, retur.Length - 4);
                return retur;
            }
            return name;
        }
    }
}
