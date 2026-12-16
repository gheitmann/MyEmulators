My Emulators plugin for Media Portal


Readme
===========================================

CHANGELOG
-------------------------------------------
v2.0
-Filter for showing files made case-
 insensitive

v1.9
-Support for Windows Vista and MP RC1  
-Execute PC games, or other programs without
 arguments. See USAGE below for instructions.
-Support for using .bat files as emulators
-Added a column for genre, or type of game,
 which can be used to filter games via the
 context menu in MP. The translation files
 will have to be updated with two new
 strings, shown in the TRANSLATION section
 below.

v1.8
-A couple more skin files are now included
-More flexible passing of arguments, see USAGE
-Use delete key in Emulator list in setup

v1.7
-Built for MP 0.2.3.0
-Fixed bugs with paths to thumbs and data-
 base, fixing error with SQLite: CANTOPEN

v1.6
-Solved problem when returning from
 a launched emulator
-Added support for translations, see below
-The ROM images must now be placed in a
 subfolder of thumbs\myEmulators\games
 named as the emulator it belongs to

v1.5.1
-Fixed compability issues with MP

v1.5
-A ROM Database accessed from the 
 configuration that lets the user:
  -Change the name of each game
  -Write a description
  -Set a grade that is displayed in the
   plugin (can also be set from the
   context menu inside MP)
  -Change and view a play count and the 
   latest date the game has been launched.
-Buttons to sort the ROMs according to grade,
 number of times played or the latest date
 launched.
-Thumbnail support! After the first run,
 directories will be created in the thumbs-
 directory. Name the image exactly the same
 as the emulator or game to make it visible.
-An option to change the label of the plugin
-Switched to rar file format for the 
 distribution file, and included source code.
 Most of the comments are in Swedish though.
-Loads of GUI improvements to the setup...
-...and a much better looking skin...
-...with animations and different views.

v1.0.2
-Option to not use quotes on ROM paths,
 which should solve some compability
 issues
-All settings are now stored in a
 database (which means the plugin
 must be reconfigured)
-Tabbed configuration layout
-New header logo

v1.0.1
-Added an option to not close MediaPortal
 after launching a game

PURPOSE
-------------------------------------------
This plugin lets the user in a quick and
easy way list and launch the ROMs on the 
harddrive in an installed emulator.

It also features a database function that
can hold information about how many times
a game has been played, a grade and more.

REQUIREMENTS
-------------------------------------------
The plugin has been build from and tested
to work with MediaPortal version 0.2.3.0,
but it may work just fine for older
versions too. No guarantee though.

INSTALLATION
-------------------------------------------
Extract all the files in the archive to
the folder where Mediaportal.exe is located.
Remember to keep the directory structure.

(Alternatively, you can extract only the
neccesary files: 
-myEmulators.dll to plugins\windows folder, 
-myEmulators.xml to current skin folder. 
-myEmulators_logo.png to the Media folder
in current skin folder
-hover_myEmulators.png to the same folder
-selected thumbnail files to 
thumbs\myEmulators\emulators).

USAGE
--------------------------------------------
Before first use, enter Mediaportal configur-
ation and activate and setup the plugin. In
the setup, you should enter a path to the
emulator that is to load the ROMs, a folder
where all the ROMs are stored, and a name
and filter for which files will be shown.
When you run the plugin in Media Portal you
will be presented with a list of the ROMs.
By pressing a ROM, that one is loaded in
the correct emulator.

To execute PC games or other programs dir-
ectly without arguments, check "Execute 
without arguments" in that Emulator prop-
erties window. When the button corresponding
to that program is pressed in the main
screen of the plugin no list will be showed,
but instead the program will launch.

Whenever something is changed in the setup,
a star in the title bar appears. After pres-
sing Apply, the ROM database will be updated.
This tab makes it easy to edit the name of
the games shown in MP all well as other
fields, such as a grade and description.

To pass argments to the emulator, just add
them in the Path to Emulator field, ie
C:\n64.exe -switch1. To have switches after
the executable, add the widcard %ROM% where
the path is to be inserted, ie
C:\n64.exe -switch1 %ROM% -switch2. When a
game is launched from the list, the wildcard
will be replaced by the correct game file.
If no %ROM% is defined, the path to the game
file will be inserted at the end.

Make certain to disable Mediaportal always
on top in the configuration to be able to
launch the games correctly.

IMAGES
--------------------------------------------
Each emulator can have its own image. To show
that, it must be placed in the 
thumbs\myEmulators\emulators folder in the
MediaPortal folder. The image should be named
exactly the same as the shown name of the
emulator. To show images of specific games,
create a subfolder in thumbs\myEmulators\
games named as the emulator and name the
image exactly the same as the game.

TRANSLATION
--------------------------------------------
To translate myEmulators into another lang-
uage, create a file named myEmulators.txt
in the appropriate dir in Mediaportal\
language. The file MUST contain the fol-
lowing lines:

Line 1 - View: List
Line 2 - View: Large Icons
Line 3 - View: Icons
Line 4 - Most played
Line 5 - Recently played
Line 6 - Top graded
Line 7 - Select grade for this game
Line 8 - Set grade to
Line 9 - No grade
Line 10 - Filter by genre
Line 11 - Show all

Note that the setup is not translated, only
the buttons in the main program. If you want
to translate the title of the plugin, you
can do that from the plugin setup.

============================================

Christer Carlsund
www.carlsund.se, chrille110@hotmail.com