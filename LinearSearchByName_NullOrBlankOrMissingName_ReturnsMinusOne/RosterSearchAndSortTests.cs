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
        public void BubbleSortByAttackPower_UnsortedRoster_OrdersDescendingByAttackPower()
        {
            GameManager gameManager = new GameManager();
            List<Character> roster = gameManager.EnemyRoster;

            gameManager.BubbleSortByAttackPower(roster);

            for (int i = 0; i < roster.Count - 1; i++)
            {
                Assert.IsTrue(roster[i].AttackPower >= roster[i + 1].AttackPower);
            }
        }

        [TestMethod]
        public void LinearSearchById_ExistingAndMissingId_ReturnsExpectedIndex()
        {
            GameManager gameManager = new GameManager();
            List<Character> roster = gameManager.EnemyRoster;
            int firstId = roster[0].Id;

            Assert.AreEqual(0, gameManager.LinearSearchById(roster, firstId));
            Assert.AreEqual(-1, gameManager.LinearSearchById(roster, -1));
        }
    }
}