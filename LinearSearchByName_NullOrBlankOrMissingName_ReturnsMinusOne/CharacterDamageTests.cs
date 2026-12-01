using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using CET2007_GameProject;

namespace CET2007_GameProject.Tests
{
    [TestClass]
    public class CharacterDamageTests
    {
        [TestMethod]
        public void TakeDamage_WhenDefending_ReducesDamageToQuarterWithMinimumOne()
        {
            Character defender = new Paladin(1, "Holy Paladin");
            defender.Health = defender.MaxHealth;
            defender.IsDefending = true;

            int incomingDamage = 20;
            int expectedDamageTaken = Math.Max(1, (int)Math.Round(incomingDamage * 0.25));
            int expectedHealth = defender.Health - expectedDamageTaken;

            defender.TakeDamage(incomingDamage);

            Assert.AreEqual(expectedHealth, defender.Health);
            Assert.IsFalse(defender.IsDefending);
        }
    }
}