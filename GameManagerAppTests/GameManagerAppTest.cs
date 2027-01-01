using CET2007_250769214_GameMangerApp.Factories;
using CET2007_250769214_GameMangerApp.Models;
using CET2007_250769214_GameMangerApp.Services;
using CET2007_250769214_GameMangerApp.Workspace;        
using Microsoft.VisualStudio.TestPlatform.ObjectModel.Client;

namespace GameManagerAppTests
{
    [TestClass]
    public sealed class GameManagerAppTest
    {
        /// <summary>
        /// Verifies that creating a Standard player returns a player with the Standard type.
        /// </summary>
        [TestMethod]
        public void Create_Standard_ReturnsStandardPlayer()
        {
            // Arrange
            var factory = new PlayerFactory();
            // Act
            var player = factory.Create("Standard", "Alex");
            // Assert
            Assert.AreEqual("Standard", player.GetPlayerType());
        }

        /// <summary>
        /// Verifies that creating a premium player returns a player with the Premium type.
        /// </summary>
        [TestMethod]
        public void Create_Premium_ReturnsPremiumPlayer()
        {
            // Arrange
            var factory = new PlayerFactory();
            // Act
            var player = factory.Create("Premium", "Niroj");
            // Assert
            Assert.AreEqual("Premium", player.GetPlayerType());
        }

        /// <summary>
        /// Verifies that creating a player with an invalid type throws an exception.
        /// </summary>
        [TestMethod]
        public void Create_InvalidType_ThrowsException()
        {
            // Arrange
            var factory = new PlayerFactory();
            // Act & Assert
            Assert.Throws<ArgumentException>(() => factory.Create("Normal", "Roshani"));
        }

        /// <summary>
        /// Verifies that recording gameplay updates a player's hours played and high score.
        /// </summary>
        [TestMethod]
        public void RecordGameplay_UpdatesStatistics()
        {
            // Arrange
            var player = new StandardPlayer(Guid.NewGuid(), "Anushka");
            // Act
            player.RecordGameplay(5, 1000);
            // Assert
            Assert.AreEqual(5, player.HoursPlayed);
            Assert.AreEqual(1000, player.HighScore);
        }

        [TestMethod]
        public void RecordGameplay_NegativeHours_ThrowsException()
        {
            // Arrange
            var player = new StandardPlayer(Guid.NewGuid(), "Alex");
            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => player.RecordGameplay(-5, 100));
        }

        /// <summary>
        /// Verifies that a player can be found by username regardless of case.
        /// </summary>
        [TestMethod]
        public void FindByUsername_ReturnsCorrectPlayer()
        {
            // Arrange
            var player = new StandardPlayer(Guid.NewGuid(), "Aasha");
            var search = new SearchPlayer();
            var result = search.FindByUsername(new[] { player }, "aasha");
            // Assert
            Assert.AreEqual(player.Id, result?.Id);
        }

        /// <summary>
        /// Verifies that loading a player repository from a missing file returns an empty result.
        /// </summary>
        /// <returns>A task that represents the asynchronous test operation.</returns>
        [TestMethod]
        public async Task Load_MissingFile_ReturnsEmpty()
        {
            // Arrange
            string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".json");
            var repository = new JsonPlayerRepository(path, new PlayerFactory());
            var result = await repository.LoadAsync();
            // Act & Assert
            Assert.IsEmpty(result);
        }
    }
}
