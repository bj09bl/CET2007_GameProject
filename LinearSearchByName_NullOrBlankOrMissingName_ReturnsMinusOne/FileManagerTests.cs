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
        private const string DefaultRosterFile = "roster.json";

        [TestMethod]
        public void SaveRosterAndLoadRoster_ValidCharacters_SerializesAndDeserializesMatchingData()
        {
            // Arrange
            string backupPath = DefaultRosterFile + ".bak";
            bool hadExistingFile = File.Exists(DefaultRosterFile);
            if (hadExistingFile)
            {
                File.Copy(DefaultRosterFile, backupPath, overwrite: true);
            }

            try
            {
                FileManager fileManager = new FileManager();
                List<Character> rosterToSave = new List<Character>
                {
                    new Paladin(1, "Holy Paladin")
                };

                // Act
                fileManager.SaveRoster(rosterToSave);
                List<CharacterSave> loadedRoster = fileManager.LoadRoster();

                // Assert
                Assert.IsNotNull(loadedRoster);
                Assert.AreEqual(1, loadedRoster.Count);
                Assert.AreEqual(1, loadedRoster[0].Id);
                Assert.AreEqual("Holy Paladin", loadedRoster[0].Name);
                Assert.AreEqual(rosterToSave[0].Health, loadedRoster[0].Health);
                Assert.AreEqual(rosterToSave[0].MaxHealth, loadedRoster[0].MaxHealth);
                Assert.AreEqual(rosterToSave[0].AttackPower, loadedRoster[0].AttackPower);
                Assert.AreEqual(rosterToSave[0].DefencePower, loadedRoster[0].DefencePower);
            }
            finally
            {
                if (File.Exists(DefaultRosterFile))
                {
                    File.Delete(DefaultRosterFile);
                }

                if (hadExistingFile && File.Exists(backupPath))
                {
                    File.Move(backupPath, DefaultRosterFile);
                }
            }
        }
    }
}