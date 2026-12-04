using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using CET2007_GameProject;

namespace CET2007_GameProject.Tests
{
    [TestClass]
    public class CharacterDamageTests
    {
        [TestMethod]
        public void TakeDamage_WhenDefending_ReducesDamageAndResetsFlag()
        {
            Character defender = CharacterFactory.CreatePaladin(1, "Holy Paladin");
            defender.Health = 50;
            defender.IsDefending = true;

            defender.TakeDamage(20);

            Assert.AreEqual(45, defender.Health);
            Assert.IsFalse(defender.IsDefending);
        }
    }
}