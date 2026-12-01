using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using CET2007_GameProject;

namespace LinearSearchByName_NullOrBlankOrMissingName_ReturnsMinusOne
{
    [TestClass]
    public class GameManagerTests
    {
        [TestMethod]
        public void LinearSearchByName_NullOrBlankOrMissingName_ReturnsMinusOne()
        {
            GameManager gameManager = new GameManager();

            int nullResult = gameManager.LinearSearchByName(gameManager.HeroRoster, null);
            int blankResult = gameManager.LinearSearchByName(gameManager.HeroRoster, "   ");
            int missingResult = gameManager.LinearSearchByName(gameManager.HeroRoster, "NonExistentHero");

            Assert.AreEqual(-1, nullResult);
            Assert.AreEqual(-1, blankResult);
            Assert.AreEqual(-1, missingResult);
        }
    }
}
