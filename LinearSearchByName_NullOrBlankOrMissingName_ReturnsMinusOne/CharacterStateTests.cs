using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using CET2007_GameProject;

namespace CET2007_GameProject.Tests
{
    [TestClass]
    public class CharacterStateTests
    {
        [TestMethod]
        public void IsAlive_WhenHealthAboveZero_ReturnsTrue()
        {
            Character character = CharacterFactory.CreatePaladin(1, "Holy Paladin");
            character.Health = 10;

            bool isAlive = character.IsAlive;

            Assert.IsTrue(isAlive);
        }

        [TestMethod]
        public void IsAlive_WhenHealthIsZero_ReturnsFalse()
        {
            Character character = CharacterFactory.CreatePaladin(1, "Holy Paladin");
            character.Health = 0;

            bool isAlive = character.IsAlive;

            Assert.IsFalse(isAlive);
        }
    }
}