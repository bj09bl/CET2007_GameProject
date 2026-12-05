using CET2007_GameProject;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.IO;

namespace CET2007_GameProject.Tests
{
    [TestClass]
    public class FileManagerTests
    {
        [TestMethod]
        public void SaveRosterAndLoadRoster_ValidCharacter_SavesAndLoadsData()
        {
            FileManager fileManager = new FileManager();
            List<Character> roster = new List<Character>
            {
                CharacterFactory.CreatePaladin(1, "Holy Paladin")
            };

            fileManager.SaveRoster(roster);
            List<CharacterSave> loaded = fileManager.LoadRoster();

            Assert.AreEqual(1, loaded.Count);
            Assert.AreEqual("Holy Paladin", loaded[0].Name);
            Assert.AreEqual(roster[0].Health, loaded[0].Health);
        }
    }
}