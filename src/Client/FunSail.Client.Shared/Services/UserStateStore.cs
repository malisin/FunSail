using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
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

    public class SaltyCostumeInfo
    {
        public string Id { get; set; } = "classic";
        public string NameTr { get; set; } = "";
        public string NameEn { get; set; } = "";
        public string DescTr { get; set; } = "";
        public string DescEn { get; set; } = "";
        public string Emoji { get; set; } = "⚓";
        public int Cost { get; set; }
        public string AccentBg { get; set; } = "#e0f2fe";
    }

    public class VoyageLogEntry
    {
        public string Id { get; set; } = Guid.NewGuid().ToString("N");
        public DateTime Date { get; set; } = DateTime.Today;
        public string RouteTitle { get; set; } = "";
        public double NauticalMiles { get; set; }
        public int MaxWindKnots { get; set; }
        public string Notes { get; set; } = "";
    }

    public class SavedAccountSummary
    {
        public string Email { get; set; } = "";
        public string DisplayName { get; set; } = "";
        public int Level { get; set; } = 1;
        public int CompletedIslands { get; set; }
        public bool IsGuest { get; set; }
        public string BoatEmoji { get; set; } = "⛵";
    }

    public class UserStateStore
    {
        private const string AccountsRegistryKey = "funsail_accounts_registry_v3";
        private const string ActiveSessionKey = "funsail_active_session_v3";
        private const string LegacyStorageKey = "funsail_user_state_v2";
        private const string GuestEmail = "guest@funsail.local";

        private readonly ILocalStorageService _storage;
        private Dictionary<string, AccountRecord> _accounts = new(StringComparer.OrdinalIgnoreCase);

        public bool IsLoggedIn { get; private set; } = false;
        public string CurrentAccountEmail { get; private set; } = string.Empty;
        public bool IsGuest => CurrentAccountEmail.Equals(GuestEmail, StringComparison.OrdinalIgnoreCase);

        public UserStatsDto Stats { get; private set; } = CreateDefaultStats();

        public event Action? OnChange;
        public event Action<int>? OnLevelUp;

        public HashSet<int> CompletedLessons { get; private set; } = new();
        public HashSet<int> CompletedSimulators { get; private set; } = new();
        public HashSet<string> UnlockedSkins { get; private set; } = new() { "classic" };
        public HashSet<string> UnlockedCostumes { get; private set; } = new() { "classic" };
        public HashSet<string> CheckedGalleyItems { get; private set; } = new();
        public Dictionary<string, int> MiniGameHighScores { get; private set; } = new();
        public HashSet<string> CompletedEmergencyDrills { get; private set; } = new();
        public List<VoyageLogEntry> LogbookEntries { get; private set; } = new();

        public string EquippedBoatSkin { get; private set; } = "classic";
        public string EquippedSaltyCostume { get; private set; } = "classic";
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

        public double TotalLoggedMiles => Math.Round(LogbookEntries.Sum(e => e.NauticalMiles), 1);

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

        public static IReadOnlyList<SaltyCostumeInfo> AvailableCostumes { get; } = new List<SaltyCostumeInfo>
        {
            new()
            {
                Id = "classic",
                NameTr = "Klasik Kaptan Salty",
                NameEn = "Classic Captain Salty",
                DescTr = "Beyaz kaptan şapkası ve kırmızı denizci fuları.",
                DescEn = "Crisp white captain's cap and classic red neckerchief.",
                Emoji = "⚓",
                Cost = 0,
                AccentBg = "#e0f2fe"
            },
            new()
            {
                Id = "pirate",
                NameTr = "Korsan Salty",
                NameEn = "Pirate Salty",
                DescTr = "Siyah üç köşe korsan şapkası ve göz bandı!",
                DescEn = "Black tricorn pirate hat and gold-rimmed eye patch!",
                Emoji = "🏴‍☠️",
                Cost = 100,
                AccentBg = "#ffe4e6"
            },
            new()
            {
                Id = "storm",
                NameTr = "Fırtına Yağmurluğu",
                NameEn = "Storm Rain Slicker",
                DescTr = "Sarı denizci yağmurluğu ve fırtına şapkası!",
                DescEn = "Bright yellow foul-weather slicker and sou'wester hat!",
                Emoji = "⛈️",
                Cost = 180,
                AccentBg = "#fef9c3"
            },
            new()
            {
                Id = "admiral",
                NameTr = "Altın Amiral Salty",
                NameEn = "Golden Admiral Salty",
                DescTr = "Altın yıldızlı amiral şapkası ve apoletli ceket!",
                DescEn = "Navy & gold braided admiral cap with golden epaulettes!",
                Emoji = "👑",
                Cost = 350,
                AccentBg = "#fef3c7"
            }
        };

        public UserStateStore(ILocalStorageService? storage = null)
        {
            _storage = storage ?? new InMemoryLocalStorageService();
            LoadAccountsRegistry();
            RestoreActiveSession();
            ValidateStreakOnLaunch();
        }

        // ==================== ACCOUNT & MEMBERSHIP API ====================

        public string GetDisplayCaptainName(string lang)
        {
            var full = $"{Stats.FirstName} {Stats.LastName}".Trim();
            if (string.IsNullOrWhiteSpace(full) || full.Equals("Kaptan Adayı", StringComparison.OrdinalIgnoreCase))
            {
                return lang == "tr" ? "Kaptan Adayı" : "Cadet Captain";
            }
            return full;
        }

        public List<SavedAccountSummary> GetSavedAccountSummaries()
        {
            return _accounts.Values
                .OrderByDescending(a => a.LastLoginUtc)
                .Select(a =>
                {
                    var name = $"{a.State.Stats?.FirstName} {a.State.Stats?.LastName}".Trim();
                    if (string.IsNullOrWhiteSpace(name)) name = a.Email;
                    var skin = AvailableSkins.FirstOrDefault(s => s.Id == a.State.EquippedBoatSkin) ?? AvailableSkins[0];
                    return new SavedAccountSummary
                    {
                        Email = a.Email,
                        DisplayName = name,
                        Level = a.State.Stats?.CurrentLevel ?? 1,
                        CompletedIslands = a.State.CompletedLessons?.Count ?? 0,
                        IsGuest = a.IsGuest,
                        BoatEmoji = skin.Emoji
                    };
                })
                .ToList();
        }

        public (bool Success, string ErrorCode) RegisterAccount(string email, string password, string captainName, bool carryOverGuestProgress = false)
        {
            var normEmail = NormalizeEmail(email);
            if (string.IsNullOrWhiteSpace(normEmail) || !normEmail.Contains('@') || normEmail == GuestEmail)
                return (false, "invalid_email");

            if (string.IsNullOrWhiteSpace(password) || password.Length < 4)
                return (false, "weak_password");

            if (_accounts.ContainsKey(normEmail))
                return (false, "email_exists");

            PersistedUserState initialState;
            if (carryOverGuestProgress && IsLoggedIn && IsGuest)
            {
                initialState = BuildCurrentSnapshot();
                initialState.Stats ??= CreateDefaultStats();
                initialState.Stats.Email = normEmail;
            }
            else
            {
                var stats = CreateDefaultStats();
                stats.Email = normEmail;
                initialState = new PersistedUserState
                {
                    Stats = stats,
                    PreferredLanguage = PreferredLanguage,
                    SoundEnabled = SoundEnabled
                };
            }

            if (!string.IsNullOrWhiteSpace(captainName) && initialState.Stats != null)
            {
                var parts = captainName.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
                initialState.Stats.FirstName = parts[0];
                initialState.Stats.LastName = parts.Length > 1 ? parts[1] : "";
            }

            var record = new AccountRecord
            {
                Email = normEmail,
                PasswordHash = HashPassword(normEmail, password),
                IsGuest = false,
                CreatedAtUtc = DateTime.UtcNow,
                LastLoginUtc = DateTime.UtcNow,
                State = initialState
            };

            _accounts[normEmail] = record;
            ApplyAccountRecord(record);
            _storage.SetString(ActiveSessionKey, normEmail);
            SaveAccountsRegistry();
            NotifyStateChanged();
            return (true, string.Empty);
        }

        public (bool Success, string ErrorCode) LoginAccount(string email, string password)
        {
            var normEmail = NormalizeEmail(email);
            if (!_accounts.TryGetValue(normEmail, out var record) || record.IsGuest)
                return (false, "account_not_found");

            if (!string.Equals(record.PasswordHash, HashPassword(normEmail, password), StringComparison.Ordinal))
                return (false, "wrong_password");

            record.LastLoginUtc = DateTime.UtcNow;
            ApplyAccountRecord(record);
            ValidateStreakOnLaunch();
            _storage.SetString(ActiveSessionKey, normEmail);
            SaveAccountsRegistry();
            NotifyStateChanged();
            return (true, string.Empty);
        }

        public void ContinueAsGuest()
        {
            if (!_accounts.TryGetValue(GuestEmail, out var guest))
            {
                var stats = CreateDefaultStats();
                stats.Email = GuestEmail;
                guest = new AccountRecord
                {
                    Email = GuestEmail,
                    PasswordHash = string.Empty,
                    IsGuest = true,
                    CreatedAtUtc = DateTime.UtcNow,
                    LastLoginUtc = DateTime.UtcNow,
                    State = new PersistedUserState
                    {
                        Stats = stats,
                        PreferredLanguage = PreferredLanguage,
                        SoundEnabled = SoundEnabled
                    }
                };
                _accounts[GuestEmail] = guest;
            }
            else
            {
                guest.LastLoginUtc = DateTime.UtcNow;
            }

            ApplyAccountRecord(guest);
            ValidateStreakOnLaunch();
            _storage.SetString(ActiveSessionKey, GuestEmail);
            SaveAccountsRegistry();
            NotifyStateChanged();
        }

        public void LogoutAccount()
        {
            if (IsLoggedIn)
            {
                SaveState();
            }
            IsLoggedIn = false;
            CurrentAccountEmail = string.Empty;
            _storage.Remove(ActiveSessionKey);
            NotifyStateChanged();
        }

        public void DeleteCurrentAccount()
        {
            if (!string.IsNullOrEmpty(CurrentAccountEmail))
            {
                _accounts.Remove(CurrentAccountEmail);
            }
            IsLoggedIn = false;
            CurrentAccountEmail = string.Empty;
            _storage.Remove(ActiveSessionKey);
            ResetInMemoryFieldsOnly();
            SaveAccountsRegistry();
            NotifyStateChanged();
        }

        public string ExportBackupCode()
        {
            var snapshot = BuildCurrentSnapshot();
            var json = JsonSerializer.Serialize(snapshot);
            var b64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(json));
            return $"FS1-{b64}";
        }

        public bool ImportBackupCode(string rawCode)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(rawCode)) return false;
                var trimmed = rawCode.Trim();
                if (trimmed.StartsWith("FS1-", StringComparison.OrdinalIgnoreCase))
                {
                    trimmed = trimmed.Substring(4);
                }

                var json = Encoding.UTF8.GetString(Convert.FromBase64String(trimmed));
                var snapshot = JsonSerializer.Deserialize<PersistedUserState>(json);
                if (snapshot?.Stats == null) return false;

                if (!IsLoggedIn)
                {
                    ContinueAsGuest();
                }

                ApplySnapshot(snapshot);
                Stats.Email = CurrentAccountEmail;
                SaveState();
                NotifyStateChanged();
                return true;
            }
            catch
            {
                return false;
            }
        }

        // ==================== GAMIFICATION & STATE ====================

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
            if (!IsLoggedIn)
            {
                ContinueAsGuest();
            }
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

        public bool PurchaseOrEquipCostume(string costumeId)
        {
            SaltyCostumeInfo? target = null;
            foreach (var c in AvailableCostumes)
            {
                if (c.Id == costumeId) { target = c; break; }
            }
            if (target == null) return false;

            if (UnlockedCostumes.Contains(costumeId))
            {
                EquippedSaltyCostume = costumeId;
                SaveState();
                NotifyStateChanged();
                return true;
            }

            if (Stats.TotalXp < target.Cost) return false;

            SpendKnots(target.Cost);
            UnlockedCostumes.Add(costumeId);
            EquippedSaltyCostume = costumeId;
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

        public void IncrementStreak() => RecordDailyActivity();

        private void RecordDailyActivity()
        {
            var today = DateTime.Today;
            if (Stats.LastCompletionDate.HasValue && Stats.LastCompletionDate.Value.Date == today)
            {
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
            if (!IsLoggedIn || !Stats.LastCompletionDate.HasValue) return;
            var daysSince = (DateTime.Today - Stats.LastCompletionDate.Value.Date).Days;
            if (daysSince > 1)
            {
                if (daysSince == 2 && StreakFreezes > 0) return;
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

        public void CompleteEmergencyDrill(string drillId, int xpReward = 40)
        {
            if (string.IsNullOrWhiteSpace(drillId)) return;
            bool isNew = CompletedEmergencyDrills.Add(drillId);
            AddXp(isNew ? xpReward : Math.Max(15, xpReward / 3));
            RecordDailyActivity();
            SaveState();
            NotifyStateChanged();
        }

        public void AddLogbookEntry(string routeTitle, double nauticalMiles, int maxWindKnots, string notes)
        {
            if (string.IsNullOrWhiteSpace(routeTitle)) return;
            bool firstEver = LogbookEntries.Count == 0;
            LogbookEntries.Insert(0, new VoyageLogEntry
            {
                Id = Guid.NewGuid().ToString("N"),
                Date = DateTime.Today,
                RouteTitle = routeTitle.Trim(),
                NauticalMiles = Math.Max(0, Math.Round(nauticalMiles, 1)),
                MaxWindKnots = Math.Max(0, maxWindKnots),
                Notes = (notes ?? string.Empty).Trim()
            });
            if (firstEver)
            {
                AddXp(15);
            }
            SaveState();
            NotifyStateChanged();
        }

        public void DeleteLogbookEntry(string id)
        {
            if (LogbookEntries.RemoveAll(e => e.Id == id) > 0)
            {
                SaveState();
                NotifyStateChanged();
            }
        }

        public void ResetAllProgress()
        {
            var keepEmail = CurrentAccountEmail;
            var keepFirst = Stats.FirstName;
            var keepLast = Stats.LastName;

            ResetInMemoryFieldsOnly();
            if (!string.IsNullOrEmpty(keepEmail))
            {
                Stats.Email = keepEmail;
                Stats.FirstName = keepFirst;
                Stats.LastName = keepLast;
            }

            SaveState();
            NotifyStateChanged();
        }

        private void ResetInMemoryFieldsOnly()
        {
            var lang = PreferredLanguage;
            var sound = SoundEnabled;

            Stats = CreateDefaultStats();
            CompletedLessons = new();
            CompletedSimulators = new();
            UnlockedSkins = new() { "classic" };
            UnlockedCostumes = new() { "classic" };
            CheckedGalleyItems = new();
            MiniGameHighScores = new();
            CompletedEmergencyDrills = new();
            LogbookEntries = new();
            EquippedBoatSkin = "classic";
            EquippedSaltyCostume = "classic";
            StreakFreezes = 0;
            SaltyChatCount = 0;
            DailyChallengeCompletedDate = null;
            CaptainExamPassed = false;
            CaptainExamBestScore = 0;
            CaptainExamPassedDate = null;
            PreferredLanguage = lang;
            SoundEnabled = sound;
        }

        // ==================== STORAGE INTERNALS ====================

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

        private static string NormalizeEmail(string email) => (email ?? string.Empty).Trim().ToLowerInvariant();

        private static string HashPassword(string normEmail, string password)
        {
            var raw = Encoding.UTF8.GetBytes($"FunSailSalt::{normEmail}::{password}");
            var hash = SHA256.HashData(raw);
            return Convert.ToHexString(hash);
        }

        private PersistedUserState BuildCurrentSnapshot() => new()
        {
            Stats = Stats,
            CompletedLessons = new List<int>(CompletedLessons),
            CompletedSimulators = new List<int>(CompletedSimulators),
            UnlockedSkins = new List<string>(UnlockedSkins),
            UnlockedCostumes = new List<string>(UnlockedCostumes),
            CheckedGalleyItems = new List<string>(CheckedGalleyItems),
            MiniGameHighScores = new Dictionary<string, int>(MiniGameHighScores),
            CompletedEmergencyDrills = new List<string>(CompletedEmergencyDrills),
            LogbookEntries = new List<VoyageLogEntry>(LogbookEntries),
            EquippedBoatSkin = EquippedBoatSkin,
            EquippedSaltyCostume = EquippedSaltyCostume,
            StreakFreezes = StreakFreezes,
            SaltyChatCount = SaltyChatCount,
            SoundEnabled = SoundEnabled,
            PreferredLanguage = PreferredLanguage,
            DailyChallengeCompletedDate = DailyChallengeCompletedDate,
            CaptainExamPassed = CaptainExamPassed,
            CaptainExamBestScore = CaptainExamBestScore,
            CaptainExamPassedDate = CaptainExamPassedDate
        };

        private void ApplyAccountRecord(AccountRecord record)
        {
            CurrentAccountEmail = record.Email;
            IsLoggedIn = true;
            ApplySnapshot(record.State);
            Stats.Email = record.Email;
        }

        private void ApplySnapshot(PersistedUserState? snapshot)
        {
            if (snapshot == null) return;
            Stats = snapshot.Stats ?? CreateDefaultStats();
            CompletedLessons = new HashSet<int>(snapshot.CompletedLessons ?? new List<int>());
            CompletedSimulators = new HashSet<int>(snapshot.CompletedSimulators ?? new List<int>());
            UnlockedSkins = new HashSet<string>(snapshot.UnlockedSkins ?? new List<string> { "classic" });
            UnlockedSkins.Add("classic");
            UnlockedCostumes = new HashSet<string>(snapshot.UnlockedCostumes ?? new List<string> { "classic" });
            UnlockedCostumes.Add("classic");
            CheckedGalleyItems = new HashSet<string>(snapshot.CheckedGalleyItems ?? new List<string>());
            MiniGameHighScores = snapshot.MiniGameHighScores ?? new Dictionary<string, int>();
            CompletedEmergencyDrills = new HashSet<string>(snapshot.CompletedEmergencyDrills ?? new List<string>());
            LogbookEntries = snapshot.LogbookEntries ?? new List<VoyageLogEntry>();
            EquippedBoatSkin = string.IsNullOrWhiteSpace(snapshot.EquippedBoatSkin) ? "classic" : snapshot.EquippedBoatSkin;
            EquippedSaltyCostume = string.IsNullOrWhiteSpace(snapshot.EquippedSaltyCostume) ? "classic" : snapshot.EquippedSaltyCostume;
            StreakFreezes = snapshot.StreakFreezes;
            SaltyChatCount = snapshot.SaltyChatCount;
            SoundEnabled = snapshot.SoundEnabled;
            PreferredLanguage = snapshot.PreferredLanguage == "en" ? "en" : "tr";
            DailyChallengeCompletedDate = snapshot.DailyChallengeCompletedDate;
            CaptainExamPassed = snapshot.CaptainExamPassed;
            CaptainExamBestScore = snapshot.CaptainExamBestScore;
            CaptainExamPassedDate = snapshot.CaptainExamPassedDate;
        }

        private void EnsureGuestSessionInternal()
        {
            if (!_accounts.TryGetValue(GuestEmail, out var guest))
            {
                var stats = CreateDefaultStats();
                stats.Email = GuestEmail;
                guest = new AccountRecord
                {
                    Email = GuestEmail,
                    PasswordHash = string.Empty,
                    IsGuest = true,
                    CreatedAtUtc = DateTime.UtcNow,
                    LastLoginUtc = DateTime.UtcNow,
                    State = BuildCurrentSnapshot()
                };
                guest.State.Stats ??= stats;
                guest.State.Stats.Email = GuestEmail;
                _accounts[GuestEmail] = guest;
            }
            CurrentAccountEmail = GuestEmail;
            IsLoggedIn = true;
            _storage.SetString(ActiveSessionKey, GuestEmail);
        }

        private void SaveState()
        {
            if (!IsLoggedIn || string.IsNullOrEmpty(CurrentAccountEmail))
            {
                EnsureGuestSessionInternal();
            }
            if (_accounts.TryGetValue(CurrentAccountEmail, out var record))
            {
                record.State = BuildCurrentSnapshot();
                record.LastLoginUtc = DateTime.UtcNow;
                SaveAccountsRegistry();
            }
        }

        private void SaveAccountsRegistry()
        {
            try
            {
                var list = _accounts.Values.ToList();
                var json = JsonSerializer.Serialize(list);
                _storage.SetString(AccountsRegistryKey, json);
            }
            catch
            {
                // Ignore storage write errors gracefully
            }
        }

        private void LoadAccountsRegistry()
        {
            try
            {
                var json = _storage.GetString(AccountsRegistryKey);
                if (!string.IsNullOrWhiteSpace(json))
                {
                    var list = JsonSerializer.Deserialize<List<AccountRecord>>(json);
                    if (list != null)
                    {
                        _accounts = new Dictionary<string, AccountRecord>(StringComparer.OrdinalIgnoreCase);
                        foreach (var acc in list)
                        {
                            if (!string.IsNullOrWhiteSpace(acc.Email))
                                _accounts[acc.Email] = acc;
                        }
                    }
                    return;
                }

                // Migrate legacy single-user state if present
                var legacy = _storage.GetString(LegacyStorageKey);
                if (!string.IsNullOrWhiteSpace(legacy))
                {
                    var snap = JsonSerializer.Deserialize<PersistedUserState>(legacy);
                    if (snap != null)
                    {
                        _accounts[GuestEmail] = new AccountRecord
                        {
                            Email = GuestEmail,
                            IsGuest = true,
                            CreatedAtUtc = DateTime.UtcNow,
                            LastLoginUtc = DateTime.UtcNow,
                            State = snap
                        };
                        _storage.SetString(ActiveSessionKey, GuestEmail);
                        SaveAccountsRegistry();
                    }
                }
            }
            catch
            {
                _accounts = new(StringComparer.OrdinalIgnoreCase);
            }
        }

        private void RestoreActiveSession()
        {
            var activeEmail = _storage.GetString(ActiveSessionKey);
            if (!string.IsNullOrWhiteSpace(activeEmail) && _accounts.TryGetValue(activeEmail, out var record))
            {
                ApplyAccountRecord(record);
                return;
            }

            // Default to persistent guest mode so the app works 100% seamlessly without login!
            if (_accounts.TryGetValue(GuestEmail, out var guest))
            {
                ApplyAccountRecord(guest);
                _storage.SetString(ActiveSessionKey, GuestEmail);
            }
            else
            {
                EnsureGuestSessionInternal();
                SaveAccountsRegistry();
            }
        }

        private void NotifyStateChanged() => OnChange?.Invoke();

        private class AccountRecord
        {
            public string Email { get; set; } = string.Empty;
            public string PasswordHash { get; set; } = string.Empty;
            public bool IsGuest { get; set; }
            public DateTime CreatedAtUtc { get; set; }
            public DateTime LastLoginUtc { get; set; }
            public PersistedUserState State { get; set; } = new();
        }

        private class PersistedUserState
        {
            public UserStatsDto? Stats { get; set; }
            public List<int>? CompletedLessons { get; set; }
            public List<int>? CompletedSimulators { get; set; }
            public List<string>? UnlockedSkins { get; set; }
            public List<string>? UnlockedCostumes { get; set; }
            public List<string>? CheckedGalleyItems { get; set; }
            public Dictionary<string, int>? MiniGameHighScores { get; set; }
            public List<string>? CompletedEmergencyDrills { get; set; }
            public List<VoyageLogEntry>? LogbookEntries { get; set; }
            public string EquippedBoatSkin { get; set; } = "classic";
            public string EquippedSaltyCostume { get; set; } = "classic";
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
