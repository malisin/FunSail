using System;
using System.Collections.Generic;
using System.Text.Json;
using FunSail.Shared.Contracts.Dtos;

namespace FunSail.Client.Shared.Services
{
    public class BoatSkinInfo
    {
        public string Id { get; set; } = "classic";
        public string NameTr { get; set; } = "";
        public string NameEn { get; set; } = "";
        public string DescTr { get; set; } = "";
        public string DescEn { get; set; } = "";
        public string Emoji { get; set; } = "⛵";
        public int Cost { get; set; }
        public string HullColor { get; set; } = "#ffffff";
        public string HullStroke { get; set; } = "#0f172a";
        public string DeckColor { get; set; } = "#f1f5f9";
        public string SailColor { get; set; } = "#ffffff";
        public string AccentColor { get; set; } = "#0ea5e9";
    }

    public class UserStateStore
    {
        private const string StorageKey = "funsail_user_state_v2";
        private readonly ILocalStorageService _storage;

        public UserStatsDto Stats { get; private set; } = CreateDefaultStats();

        public event Action? OnChange;
        public event Action<int>? OnLevelUp;

        public HashSet<int> CompletedLessons { get; private set; } = new();
        public HashSet<int> CompletedSimulators { get; private set; } = new();
        public HashSet<string> UnlockedSkins { get; private set; } = new() { "classic" };
        public HashSet<string> CheckedGalleyItems { get; private set; } = new();
        public Dictionary<string, int> MiniGameHighScores { get; private set; } = new();

        public string EquippedBoatSkin { get; private set; } = "classic";
        public int StreakFreezes { get; private set; } = 0;
        public int SaltyChatCount { get; private set; } = 0;
        public bool SoundEnabled { get; private set; } = true;
        public string PreferredLanguage { get; private set; } = "tr";
        public DateTime? DailyChallengeCompletedDate { get; private set; }
        public bool CaptainExamPassed { get; private set; } = false;
        public int CaptainExamBestScore { get; private set; } = 0;
        public DateTime? CaptainExamPassedDate { get; private set; }

        public bool DailyChallengeCompleted =>
            DailyChallengeCompletedDate.HasValue && DailyChallengeCompletedDate.Value.Date == DateTime.Today;

        public static IReadOnlyList<BoatSkinInfo> AvailableSkins { get; } = new List<BoatSkinInfo>
        {
            new()
            {
                Id = "classic",
                NameTr = "Klasik Beyaz",
                NameEn = "Classic White",
                DescTr = "Temiz ve zamansız yelkenli gövdesi.",
                DescEn = "Clean and timeless white sailboat hull.",
                Emoji = "⛵",
                Cost = 0,
                HullColor = "#ffffff",
                HullStroke = "#0f172a",
                DeckColor = "#f1f5f9",
                SailColor = "#ffffff",
                AccentColor = "#0ea5e9"
            },
            new()
            {
                Id = "aegean",
                NameTr = "Ege Turkuazı",
                NameEn = "Aegean Turquoise",
                DescTr = "Bodrum ve Göcek koylarından ilham alan turkuaz gövde.",
                DescEn = "Turquoise hull inspired by Aegean bays.",
                Emoji = "🌊",
                Cost = 120,
                HullColor = "#06b6d4",
                HullStroke = "#164e63",
                DeckColor = "#ecfeff",
                SailColor = "#fef08a",
                AccentColor = "#0284c7"
            },
            new()
            {
                Id = "pirate",
                NameTr = "Siyah İnci Korsan",
                NameEn = "Black Pearl Pirate",
                DescTr = "Koyu abanoz gövde ve kızıl yarış yelkeni!",
                DescEn = "Obsidian hull with crimson racing sail!",
                Emoji = "🏴‍☠️",
                Cost = 250,
                HullColor = "#1e293b",
                HullStroke = "#020617",
                DeckColor = "#78350f",
                SailColor = "#f43f5e",
                AccentColor = "#f59e0b"
            },
            new()
            {
                Id = "sunset",
                NameTr = "Gün Batımı Yarışçısı",
                NameEn = "Sunset Regatta",
                DescTr = "Mercan turuncusu yarış teknesi tasarımı.",
                DescEn = "Coral orange regatta racing livery.",
                Emoji = "🌅",
                Cost = 320,
                HullColor = "#fb7185",
                HullStroke = "#881337",
                DeckColor = "#fff1f2",
                SailColor = "#fde047",
                AccentColor = "#f97316"
            },
            new()
            {
                Id = "gold",
                NameTr = "Altın Amiral Yatı",
                NameEn = "Golden Admiral Yacht",
                DescTr = "Usta kaptanlar için göz alıcı altın detaylı yat.",
                DescEn = "Prestigious gold-trimmed yacht for master captains.",
                Emoji = "👑",
                Cost = 500,
                HullColor = "#f59e0b",
                HullStroke = "#78350f",
                DeckColor = "#fef3c7",
                SailColor = "#ffffff",
                AccentColor = "#eab308"
            }
        };

        public UserStateStore(ILocalStorageService? storage = null)
        {
            _storage = storage ?? new InMemoryLocalStorageService();
            LoadState();
            ValidateStreakOnLaunch();
        }

        public BoatSkinInfo GetEquippedSkin()
        {
            foreach (var skin in AvailableSkins)
            {
                if (skin.Id == EquippedBoatSkin) return skin;
            }
            return AvailableSkins[0];
        }

        public void SetPreferredLanguage(string lang)
        {
            if (lang != "tr" && lang != "en") return;
            if (PreferredLanguage == lang) return;
            PreferredLanguage = lang;
            SaveState();
            NotifyStateChanged();
        }

        public void SetSoundEnabled(bool enabled)
        {
            SoundEnabled = enabled;
            SaveState();
            NotifyStateChanged();
        }

        public void UpdateCaptainName(string firstName, string lastName)
        {
            if (!string.IsNullOrWhiteSpace(firstName))
            {
                Stats.FirstName = firstName.Trim();
            }
            Stats.LastName = (lastName ?? string.Empty).Trim();
            SaveState();
            NotifyStateChanged();
        }

        public void CompleteDailyChallenge()
        {
            if (DailyChallengeCompleted) return;
            DailyChallengeCompletedDate = DateTime.Today;
            AddXp(25);
            RecordDailyActivity();
            SaveState();
            NotifyStateChanged();
        }

        public void CompleteLesson(int lessonIndex, int xpReward)
        {
            bool isNew = CompletedLessons.Add(lessonIndex);
            if (isNew)
            {
                AddXp(xpReward);
                RecordDailyActivity();
            }
            else
            {
                AddXp(5);
            }
            SaveState();
            NotifyStateChanged();
        }

        public void CompleteSimulator(int scenarioIndex, int xpReward)
        {
            bool isNew = CompletedSimulators.Add(scenarioIndex);
            AddXp(isNew ? xpReward : Math.Max(10, xpReward / 2));
            RecordDailyActivity();
            SaveState();
            NotifyStateChanged();
        }

        public void RecordMiniGameScore(string gameId, int score, int xpReward)
        {
            if (!MiniGameHighScores.TryGetValue(gameId, out var existing) || score > existing)
            {
                MiniGameHighScores[gameId] = score;
            }
            if (xpReward > 0)
            {
                AddXp(xpReward);
                RecordDailyActivity();
            }
            SaveState();
            NotifyStateChanged();
        }

        public int GetMiniGameHighScore(string gameId) =>
            MiniGameHighScores.TryGetValue(gameId, out var score) ? score : 0;

        public void RecordSaltyChat()
        {
            SaltyChatCount++;
            AddXp(5);
            SaveState();
            NotifyStateChanged();
        }

        public void ToggleGalleyIngredient(string key)
        {
            if (!CheckedGalleyItems.Remove(key))
            {
                CheckedGalleyItems.Add(key);
            }
            SaveState();
            NotifyStateChanged();
        }

        public bool IsGalleyIngredientChecked(string key) => CheckedGalleyItems.Contains(key);

        public void CompleteOnboarding(string ageTier, string targetBoat, string? captainName = null)
        {
            Stats.OnboardingCompleted = true;
            Stats.ExperienceLevel = ageTier;
            Stats.TargetBoatType = targetBoat;
            if (!string.IsNullOrWhiteSpace(captainName))
            {
                var parts = captainName.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
                Stats.FirstName = parts[0];
                Stats.LastName = parts.Length > 1 ? parts[1] : "";
            }
            AddXp(25);
            RecordDailyActivity();
            SaveState();
            NotifyStateChanged();
        }

        public bool PurchaseStreakFreeze(int cost = 150)
        {
            if (Stats.TotalXp < cost) return false;
            SpendKnots(cost);
            StreakFreezes++;
            SaveState();
            NotifyStateChanged();
            return true;
        }

        public bool PurchaseOrEquipSkin(string skinId)
        {
            BoatSkinInfo? target = null;
            foreach (var s in AvailableSkins)
            {
                if (s.Id == skinId) { target = s; break; }
            }
            if (target == null) return false;

            if (UnlockedSkins.Contains(skinId))
            {
                EquippedBoatSkin = skinId;
                SaveState();
                NotifyStateChanged();
                return true;
            }

            if (Stats.TotalXp < target.Cost) return false;

            SpendKnots(target.Cost);
            UnlockedSkins.Add(skinId);
            EquippedBoatSkin = skinId;
            SaveState();
            NotifyStateChanged();
            return true;
        }

        private void SpendKnots(int cost)
        {
            Stats.TotalXp = Math.Max(0, Stats.TotalXp - cost);
        }

        public void AddXp(int xp)
        {
            if (xp == 0) return;

            Stats.TotalXp = Math.Max(0, Stats.TotalXp + xp);
            if (xp > 0)
            {
                Stats.LevelProgressXp += xp;
                while (Stats.LevelProgressXp >= Stats.XpNeededForNextLevel)
                {
                    Stats.LevelProgressXp -= Stats.XpNeededForNextLevel;
                    Stats.CurrentLevel++;
                    Stats.XpNeededForNextLevel = CalculateXpNeededForLevel(Stats.CurrentLevel);
                    OnLevelUp?.Invoke(Stats.CurrentLevel);
                }
            }

            SaveState();
            NotifyStateChanged();
        }

        public void IncrementStreak()
        {
            RecordDailyActivity();
        }

        private void RecordDailyActivity()
        {
            var today = DateTime.Today;
            if (Stats.LastCompletionDate.HasValue && Stats.LastCompletionDate.Value.Date == today)
            {
                // Already recorded today's streak
                if (Stats.CurrentStreak == 0) Stats.CurrentStreak = 1;
            }
            else if (Stats.LastCompletionDate.HasValue && Stats.LastCompletionDate.Value.Date == today.AddDays(-1))
            {
                Stats.CurrentStreak++;
            }
            else if (Stats.LastCompletionDate.HasValue && Stats.LastCompletionDate.Value.Date == today.AddDays(-2) && StreakFreezes > 0)
            {
                StreakFreezes--;
                Stats.CurrentStreak++;
            }
            else
            {
                Stats.CurrentStreak = 1;
            }

            if (Stats.CurrentStreak > Stats.LongestStreak)
            {
                Stats.LongestStreak = Stats.CurrentStreak;
            }
            Stats.LastCompletionDate = today;
            SaveState();
            NotifyStateChanged();
        }

        private void ValidateStreakOnLaunch()
        {
            if (!Stats.LastCompletionDate.HasValue) return;
            var daysSince = (DateTime.Today - Stats.LastCompletionDate.Value.Date).Days;
            if (daysSince > 1)
            {
                if (daysSince == 2 && StreakFreezes > 0)
                {
                    // Keep streak protected until next activity consumes freeze
                    return;
                }
                Stats.CurrentStreak = 0;
                SaveState();
            }
        }

        public void ResetStreak()
        {
            Stats.CurrentStreak = 0;
            SaveState();
            NotifyStateChanged();
        }

        public void RecordCaptainExamResult(int scorePercent, bool passed)
        {
            if (scorePercent > CaptainExamBestScore)
            {
                CaptainExamBestScore = scorePercent;
            }
            if (passed)
            {
                bool firstTime = !CaptainExamPassed;
                CaptainExamPassed = true;
                if (!CaptainExamPassedDate.HasValue)
                    CaptainExamPassedDate = DateTime.Today;
                AddXp(firstTime ? 100 : 35);
            }
            else
            {
                AddXp(15);
            }
            RecordDailyActivity();
            SaveState();
            NotifyStateChanged();
        }

        public void ResetAllProgress()
        {
            var lang = PreferredLanguage;
            var sound = SoundEnabled;

            Stats = CreateDefaultStats();
            CompletedLessons = new();
            CompletedSimulators = new();
            UnlockedSkins = new() { "classic" };
            CheckedGalleyItems = new();
            MiniGameHighScores = new();
            EquippedBoatSkin = "classic";
            StreakFreezes = 0;
            SaltyChatCount = 0;
            DailyChallengeCompletedDate = null;
            CaptainExamPassed = false;
            CaptainExamBestScore = 0;
            CaptainExamPassedDate = null;
            PreferredLanguage = lang;
            SoundEnabled = sound;

            _storage.Remove(StorageKey);
            SaveState();
            NotifyStateChanged();
        }

        private static UserStatsDto CreateDefaultStats() => new()
        {
            UserId = Guid.NewGuid(),
            Email = "kaptan@funsail.app",
            FirstName = "Kaptan",
            LastName = "Adayı",
            OnboardingCompleted = false,
            ExperienceLevel = "Beginner",
            TargetBoatType = "Dinghy",
            TotalXp = 0,
            CurrentStreak = 0,
            LongestStreak = 0,
            CurrentLevel = 1,
            LevelProgressXp = 0,
            XpNeededForNextLevel = 150
        };

        private static int CalculateXpNeededForLevel(int level)
        {
            double raw = 100 * Math.Pow(level, 1.5);
            return (int)(Math.Round(raw / 10.0) * 10.0);
        }

        private void SaveState()
        {
            try
            {
                var snapshot = new PersistedUserState
                {
                    Stats = Stats,
                    CompletedLessons = new List<int>(CompletedLessons),
                    CompletedSimulators = new List<int>(CompletedSimulators),
                    UnlockedSkins = new List<string>(UnlockedSkins),
                    CheckedGalleyItems = new List<string>(CheckedGalleyItems),
                    MiniGameHighScores = MiniGameHighScores,
                    EquippedBoatSkin = EquippedBoatSkin,
                    StreakFreezes = StreakFreezes,
                    SaltyChatCount = SaltyChatCount,
                    SoundEnabled = SoundEnabled,
                    PreferredLanguage = PreferredLanguage,
                    DailyChallengeCompletedDate = DailyChallengeCompletedDate,
                    CaptainExamPassed = CaptainExamPassed,
                    CaptainExamBestScore = CaptainExamBestScore,
                    CaptainExamPassedDate = CaptainExamPassedDate
                };
                var json = JsonSerializer.Serialize(snapshot);
                _storage.SetString(StorageKey, json);
            }
            catch
            {
                // Ignore persistence errors gracefully
            }
        }

        private void LoadState()
        {
            try
            {
                var json = _storage.GetString(StorageKey);
                if (string.IsNullOrWhiteSpace(json)) return;

                var snapshot = JsonSerializer.Deserialize<PersistedUserState>(json);
                if (snapshot == null) return;

                if (snapshot.Stats != null) Stats = snapshot.Stats;
                CompletedLessons = new HashSet<int>(snapshot.CompletedLessons ?? new List<int>());
                CompletedSimulators = new HashSet<int>(snapshot.CompletedSimulators ?? new List<int>());
                UnlockedSkins = new HashSet<string>(snapshot.UnlockedSkins ?? new List<string> { "classic" });
                UnlockedSkins.Add("classic");
                CheckedGalleyItems = new HashSet<string>(snapshot.CheckedGalleyItems ?? new List<string>());
                MiniGameHighScores = snapshot.MiniGameHighScores ?? new Dictionary<string, int>();
                EquippedBoatSkin = string.IsNullOrWhiteSpace(snapshot.EquippedBoatSkin) ? "classic" : snapshot.EquippedBoatSkin;
                StreakFreezes = snapshot.StreakFreezes;
                SaltyChatCount = snapshot.SaltyChatCount;
                SoundEnabled = snapshot.SoundEnabled;
                PreferredLanguage = snapshot.PreferredLanguage == "en" ? "en" : "tr";
                DailyChallengeCompletedDate = snapshot.DailyChallengeCompletedDate;
                CaptainExamPassed = snapshot.CaptainExamPassed;
                CaptainExamBestScore = snapshot.CaptainExamBestScore;
                CaptainExamPassedDate = snapshot.CaptainExamPassedDate;
            }
            catch
            {
                // Keep clean defaults if saved state is corrupted
            }
        }

        private void NotifyStateChanged() => OnChange?.Invoke();

        private class PersistedUserState
        {
            public UserStatsDto? Stats { get; set; }
            public List<int>? CompletedLessons { get; set; }
            public List<int>? CompletedSimulators { get; set; }
            public List<string>? UnlockedSkins { get; set; }
            public List<string>? CheckedGalleyItems { get; set; }
            public Dictionary<string, int>? MiniGameHighScores { get; set; }
            public string EquippedBoatSkin { get; set; } = "classic";
            public int StreakFreezes { get; set; }
            public int SaltyChatCount { get; set; }
            public bool SoundEnabled { get; set; } = true;
            public string PreferredLanguage { get; set; } = "tr";
            public DateTime? DailyChallengeCompletedDate { get; set; }
            public bool CaptainExamPassed { get; set; }
            public int CaptainExamBestScore { get; set; }
            public DateTime? CaptainExamPassedDate { get; set; }
        }
    }
}
