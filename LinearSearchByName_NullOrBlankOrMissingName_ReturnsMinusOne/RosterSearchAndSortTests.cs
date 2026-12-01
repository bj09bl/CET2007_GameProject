using CET2007_GameProject;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace CET2007_GameProject.Tests
{
    [TestClass]
    public class RosterSearchAndSortTests
    {
        [TestMethod]
        public void BubbleSortByAttackPower_UnsortedRoster_OrdersAscendingByAttackPower()
        {
            GameManager gameManager = new GameManager();
            List<Character> roster = gameManager.EnemyRoster;

            gameManager.BubbleSortByAttackPower(roster);

            for (int i = 0; i < roster.Count - 1; i++)
            {
                Assert.IsTrue(
                    roster[i].AttackPower >= roster[i + 1].AttackPower,
                    $"Expected {roster[i].Name} (Atk {roster[i].AttackPower}) >= {roster[i + 1].Name} (Atk {roster[i + 1].AttackPower})"
                );
            }
        }

        [TestMethod]
        public void LinearSearchById_ExistingAndMissingIds_ReturnsExpectedIndex()
        {
            GameManager gameManager = new GameManager();
            List<Character> roster = gameManager.EnemyRoster;
            int expectedFirstId = roster[0].Id;

            int foundIndex = gameManager.LinearSearchById(roster, expectedFirstId);
            int missingIndex = gameManager.LinearSearchById(roster, -1);

            Assert.AreEqual(0, foundIndex);
            Assert.AreEqual(-1, missingIndex);
        }
    }
}
