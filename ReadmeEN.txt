Checksum File Handler
=====================

Info
====
Simple checksum file handler program. It supports sfv, md5, sha, sha256, sha512 files.
I made this to make Total Commander and Double Commander checksum file handling more convenient.
These checksum files are good for one generation, but some useful things were missing for me:
When there are too many files, you can't find the bad files easily.
You can't do partial check, if there are more folders, but I don't want to check all of it.
If I need to update the checksum, then it's only possible by hand or regenerating the whole file.
Modifying the file later is only possible with a text editor.

.NET Framework 4.7.2 is required to run this program.
The program can be set to the supported file extensions.

Install
=======
Unpack the files somewhere.

Uninstall
=========
Delete the files.

Menus
=====

File
----
New - New file, adds files to the list from the saved folder.
Open - Open file.
Save - Save file.
Save As - Save file as.
Export Results - Save results to a text file.
Exit - Exit.

Settings
--------
New file include folders - Add folders when making a new file.
Include subfolders - Adds all subfolders when adding folder.
Merge overwrite checksums - When merging checksum file, overwrites current checksums if there's conflict.
Add filtered new files - If filtered only the filtered files are added.
Check filtered list - If filtered only the filtered files are checked.
Recalculate filtered list - If filtered only the filtered file checksums get recalculated.
Keep backup file after save - After saving the backup file remains from the previous state.
Save ANSI file as UTF8 - Converts ANSI files to UTF8 when saving.
UTF8 with BOM - Saves UTF8 files with BOM, when unchecked it won't remove the BOM if it has one.
Finished status sound - When an operation finishes it makes a sound.
Save settings - Save settings.

Confirm Settings
----------------
Confirm Check All - Confirm dialog before Check All.
Confirm Recalculate All - Confirm dialog before Recalculate All.
Confirm Delete All - Confirm dialog before Delete All.
Confirm Change Format - Confirm dialog before Change Format.
Confirm Cancel - Confirm dialog when pressing the Cancel button.
Confirm Cancel when closing - When closing if an operation is running.
Check unsaved file - Unsaved file warning dialog.
Do not save unsaved file - If Check unsaved file is unchecked it will not save the file.
Save settings - Save settings.

Buttons
=======
Cancel - Cancel current operation.
Reorder list - Reorder the file list by Name.
Check All - Check every file.
Check Selected - Only check selected files.
Change Format - Change checksum format. It's a confirm button for the dropdown left to it. New file uses this too.
Recalculate Selected - Recalculates the selected file's checksum.
Recalculate All - Recalculates every file checksums.
Search New Files - Search for new files in the listed files' folders.
Search Selected Folder - Search for new files in the selected file's folder.
Add Folder - Add folder, adds files in folder.
Add All - Add every file from the file list.
Add Selected - Only add selected files from the file list.
Delete Selected - Delete selected items from the list.
Delete All (Filtered) - Only delete filtered items from the list.
Merge with File - Merge with another checksum file.

Hotkeys
=======
CTRL+A - Select all
CTRL+I - Select inverse

Filter
======
Filter button - Filter, if it doesn't update automatically.
Text area - Searches for filenames, paths that contains this text
None, Ok, Missing, Bad CRC, Error - Filter for file status

Drag and Drop
=============
When it's 1 checksum file it will open the file.
Otherwise or with more files it will add the files to the list.

Special settings
================
Open checksum_hndl.ini file with text editor. Font size, buffer size, etc. can be adjusted.

Version history
===============

1.0.1.0
-------
Added statusbar with sound alerts
Added confirm settings
Fixed UTF8 without BOM checksum file handling
Fixed cancel task dialog always canceling on close
Fixed unsaved state missing after creating new file

1.0.0.0
-------
First release

======================
Made by: Kurtis (2026)