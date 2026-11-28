using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace CET2007_GameProject
{
    /// <summary>
    /// Handles saving, loading, and deleting character roster data in JSON format with error logging.
    /// </summary>
    internal class FileManager
    {
        private readonly Logger logger;
        private readonly string filePath = "roster.json";

        /// <summary>
        /// Initializes a new instance of the file manager using the shared logger instance.
        /// </summary>
        public FileManager()
        {
            logger = Logger.GetInstance();
        }

        /// <summary>
        /// Serializes the provided character roster and writes it to roster.json.
        /// </summary>
        public void SaveRoster(List<Character> roster)
        {
            try
            {
                List<CharacterSave> saveList = new List<CharacterSave>();

                foreach (Character c in roster)
                {
                    CharacterSave save = new CharacterSave
                    {
                        Id = c.Id,
                        Name = c.Name,
                        Type = c.GetType().Name,
                        Level = c.Level,
                        Experience = c.Experience,
                        ExperienceToNextLevel = c.ExperienceToNextLevel,
                        Health = c.Health,
                        MaxHealth = c.MaxHealth,
                        AttackPower = c.AttackPower,
                        DefencePower = c.DefencePower
                    };

                    saveList.Add(save);
                }

                JsonSerializerOptions options = new JsonSerializerOptions
                {
                    WriteIndented = true
                };

                string json = JsonSerializer.Serialize(saveList, options);
                File.WriteAllText(filePath, json);
                logger.Log($"Saved {saveList.Count} characters to {filePath}.");
            }
            catch (Exception ex)
            {
                logger.Log($"Error saving roster: {ex.Message}");
            }
        }

        /// <summary>
        /// Reads and deserializes saved character records from roster.json.
        /// </summary>
        public List<CharacterSave> LoadRoster()
        {
            List<CharacterSave> loadedRoster = new List<CharacterSave>();

            try
            {
                if (File.Exists(filePath))
                {
                    string json = File.ReadAllText(filePath);
                    loadedRoster = JsonSerializer.Deserialize<List<CharacterSave>>(json) ?? new List<CharacterSave>();
                    logger.Log($"Loaded {loadedRoster.Count} characters from {filePath}.");
                }
                else
                {
                    logger.Log($"No existing roster file found at {filePath}. Starting fresh.");
                }
            }
            catch (Exception ex)
            {
                logger.Log($"Error loading roster: {ex.Message}");
                loadedRoster = new List<CharacterSave>();
            }

            return loadedRoster;
        }

        /// <summary>
        /// Deletes the saved roster JSON file if it exists so progress can be reset.
        /// </summary>
        public bool DeleteSavedRoster()
        {
            try
            {
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                    logger.Log($"Deleted saved roster file at {filePath}.");
                    return true;
                }

                logger.Log($"No saved roster file to delete at {filePath}.");
                return false;
            }
            catch (Exception ex)
            {
                logger.Log($"Error deleting saved roster: {ex.Message}");
                return false;
            }
        }
    }
}
