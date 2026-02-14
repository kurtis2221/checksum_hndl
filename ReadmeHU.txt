Checksum File Handler
=====================

Info
====
Egyszerû checksum fájlkezelõ program. sfv, md5, sha, sha256, sha512 fájlokat kezeli.
Total Commander és Double Commander checksum fájlok kényelmesebb kezelésére készítettem el.
Ezek a checksum fájlok egyszeri generálásra jók, viszont hiányzott nekem pár hasznos dolog:
Túl sok fájl esetén nem lehet könnyen megkeresni, a hibás fájlokat.
Nem lehet részleges ellenõrzést csinálni, ha több mappa is van, de nem akarom az összeset ellenõrizni.
Ha frissítenem kell checksum-ot, akkor azt kézzel lehet vagy teljes fájl újragenerálással.
Fájlt utólag módosítani csak szövegszerkesztõvel lehet.

.NET Framework 4.7.2 szükséges a program futtatásához.
A program beállítható a támogatott fájlkiterjesztésekre.

Telepítés
=========
Csomagold ki a fájlokat valahova.

Törlés
======
Töröld a fájlokat.

Használat
=========

Menük
=====

File
----
New - Új fájl, mentett mappában lévõ fájlokat beleteszi a listába.
Open - Fájl megnyitása.
Save - Fájl mentése.
Save As - Fájl mentése másként.
Export Results - Eredmények szöveges fájlba mentése.
Exit - Kilépés.

Settings
--------
New file include folders - Új fájl létrehozásnál mappák hozzáadása.
Include subfolders - Minden almappát belevesz mappa hozzáadásnál.
Merge overwrite checksums - Checksum fájl egyesítésnél felülírja a meglévõ checksumokat ha van ütközés.
Add filtered new files - Szûrés esetén csak a szûrt fájlokat adja hozzá.
Check filtered list - Szûrés esetén csak a szûrt fájlokat ellenõrzi.
Recalculate filtered list - Szûrés esetén csak a szûrt fájlok checksumját számolja újra.
Keep backup file after save - Mentés után megmarad a biztonsági másolat az elõzõ állapotról.
Save ANSI file as UTF8 - ANSI fájlokat mentéskor UTF8-ra konvertálja.
UTF8 with BOM - UTF8 fájlt BOM-al ment, kikapcsolt állapotban nem veszi ki ha már van BOM.
Save settings - Beállítások mentése.

Confirm Settings
----------------
Confirm Check All - Check All elõtt megerõsítõ párbeszédablak.
Confirm Recalculate All - Recalculate All elõtt megerõsítõ párbeszédablak.
Confirm Delete All - Delete All elõtt megerõsítõ párbeszédablak.
Confirm Change Format - Change Format elõtt megerõsítõ párbeszédablak.
Confirm Cancel - Cancel gomb megnyomáskor megerõsítõ párbeszédablak.
Confirm Cancel when closing - Program bezárásakor futó mûvelet esetén megerõsítõ párbeszédablak.
Check unsaved file - Mentetlen fájl figyelmeztetõ párbeszédablak.
Do not save unsaved file - Ha a Check unsaved file nincs bepipálva, nem fogja elmenteni a fájlt.
Save settings - Beállítások mentése.

Gombok
======
Cancel - Adott mûvelet megszakítása.
Reorder List - Fájl lista név szerinti átrendezése.
Check All - Minden fájl ellenõrzése.
Check Selected - Csak a kijelölt fájlok ellenõrzése.
Change Format - Checksum formátum csere. A tõle balra lévõ lenyíló megerõsítõ gombja. Új fájl is ezt használja.
Recalculate Selected - A kijelölt fájlok checksumjait újraszámolja.
Recalculate All - Minden fájl checksumját újraszámolja.
Search New Files - Új fájlokat keres a listában lévõ fájlok mappáiban.
Search Selected Folder - Csak a kijelölt fájl mappájában keres új fájlokat.
Add Folder - Mappa hozzáadása, benne lévõ fájlokat hozzáadja.
Add All - Fájl listában lévõ összes fájl hozzáadása.
Add Selected - Csak a kijelölt fájlokat adja hozzá a fájl listából.
Delete Selected - Kijelölt elemek törlése a listából.
Delete All (Filtered) - Csak a szûrt elemek törlése a listából.
Merge with File - Másik checksum fájllal egyesítés.

Gyorsgombok
===========
CTRL+A - Mindent kijelöl
CTRL+I - Fordított kijelölés

Szûrés
======
Filter gomb - Szûrés, ha nem frissülne automatikusan
Szöveg mezõ - Szöveget tartalmazó fájlnevekre, útvonalakra keres
None (Semmi), Ok, Missing (Hiányzik), Bad CRC (Rossz CRC), Error (Hiba) - Fájl státuszra szûrés

Fogd és Vidd
============
1 db checksum fájl esetén megnyitja a fájlt.
Egyéb esetben vagy több fájl esetén hozzáadja a fájlokat a listához.

Különleges beállítások
======================
checksum_hndl.ini fájlt nyisd meg szövegszerkesztõvel. Betûméret, pufferméret, stb. állítható.

Verziótörténet
==============

1.0.1.0
-------
Állapotjelzõ hangeffektekkel
Megerõsítõ beállítások hozzáadva
UTF8 BOM nélküli checksum fájlkezelés javítva
Cancel task párbeszédpanel mindig megszakított bezárásnál javítva
Új fájl létrehozás után módosított állapot hiányzott javítva

1.0.0.0
-------
Elsõ kiadás

=========================
Készítette: Kurtis (2026)