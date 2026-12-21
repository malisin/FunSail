using System;
using System.Collections.Generic;

namespace FunSail.Client.Shared.Services
{
    public class LessonData
    {
        public string Title { get; set; } = "";
        public string ContentTitle { get; set; } = "";
        public string ContentEmoji { get; set; } = "";
        public string ContentMarkdown { get; set; } = "";
        public string KeyTakeaway { get; set; } = "";
        public List<LessonSlide> Slides { get; set; } = new();
        public List<LessonQuestion> Questions { get; set; } = new();
    }

    public class LessonQuestion
    {
        public string QuestionText { get; set; } = "";
        public List<string> Options { get; set; } = new();
        public string CorrectOption { get; set; } = "";
        public string ImageUrl { get; set; } = "";
        public string ExplanationAnalogy { get; set; } = "";
        public int XpReward { get; set; } = 15;
    }

    public class DailyRiddleData
    {
        public string Title { get; set; } = "";
        public string Question { get; set; } = "";
        public List<string> Options { get; set; } = new();
        public string CorrectOption { get; set; } = "";
        public string Explanation { get; set; } = "";
    }

    public class VoyageNode
    {
        public string Title { get; }
        public string Description { get; }
        public string FullGoalDescription { get; }
        public string Emoji { get; }
        public string ThemeColor { get; }

        public VoyageNode(string title, string description, string fullGoal, string emoji = "🏝️", string themeColor = "#0ea5e9")
        {
            Title = title;
            Description = description;
            FullGoalDescription = fullGoal;
            Emoji = emoji;
            ThemeColor = themeColor;
        }
    }

    public class BadgeItem
    {
        public string Code { get; }
        public Guid Id { get; } = Guid.NewGuid();
        public string Title { get; }
        public string Description { get; }
        public string Icon { get; }
        public int XpThreshold { get; }
        public Func<UserStateStore, bool> UnlockRule { get; }

        public BadgeItem(string code, string title, string description, string icon, int threshold, Func<UserStateStore, bool>? unlockRule = null)
        {
            Code = code;
            Title = title;
            Description = description;
            Icon = icon;
            XpThreshold = threshold;
            UnlockRule = unlockRule ?? (store => store.Stats.TotalXp >= threshold);
        }
    }

    public class LocalizationService
    {
        private readonly UserStateStore? _stateStore;
        private string _currentLanguage = "tr";

        public LocalizationService(UserStateStore? stateStore = null)
        {
            _stateStore = stateStore;
            if (_stateStore != null && (_stateStore.PreferredLanguage == "tr" || _stateStore.PreferredLanguage == "en"))
            {
                _currentLanguage = _stateStore.PreferredLanguage;
            }
        }

        public string CurrentLanguage
        {
            get => _currentLanguage;
            private set
            {
                if (_currentLanguage != value)
                {
                    _currentLanguage = value;
                    _stateStore?.SetPreferredLanguage(value);
                    NotifyStateChanged();
                }
            }
        }

        public event Action? OnChange;

        public void SetLanguage(string langCode)
        {
            if (langCode == "tr" || langCode == "en")
            {
                CurrentLanguage = langCode;
            }
        }

        public string this[string key] => Translate(key);

        public string Get(string key, params object[] args)
        {
            return string.Format(Translate(key), args);
        }

        private void NotifyStateChanged() => OnChange?.Invoke();

        private string Translate(string key)
        {
            if (_translations.TryGetValue(CurrentLanguage, out var langDict) && langDict.TryGetValue(key, out var val))
            {
                return val;
            }

            if (CurrentLanguage != "en" && _translations.TryGetValue("en", out var enDict) && enDict.TryGetValue(key, out var enVal))
            {
                return enVal;
            }

            return key;
        }

        // Rank translations
        public string GetRank(int level)
        {
            if (CurrentLanguage == "tr")
            {
                return level switch
                {
                    1 => "Miço",
                    2 => "Rüzgar Avcısı",
                    3 => "Dümenci",
                    4 => "Rotalayıcı",
                    5 => "Yat Kaptanı",
                    6 => "Açık Deniz Kaptanı",
                    7 => "Filo Komodoru",
                    _ => "Efsane Amiral"
                };
            }
            else
            {
                return level switch
                {
                    1 => "Deckhand",
                    2 => "Wind Chaser",
                    3 => "Helmsman",
                    4 => "Navigator",
                    5 => "Skipper",
                    6 => "Offshore Captain",
                    7 => "Fleet Commodore",
                    _ => "Master Admiral"
                };
            }
        }

        // 8-Island Full Beginner Sailing Curriculum (ASA 101 / RYA / TYF aligned)
        public List<VoyageNode> GetVoyageNodes()
        {
            if (CurrentLanguage == "tr")
            {
                return new List<VoyageNode>
                {
                    new("Ada 1: Tekne Temelleri", "Gövde, direk, iskele ve sancak.", "Görsel hafıza ipuçlarıyla teknenin bölümlerini ve iskele/sancak yönlerini keşfedin.", "⛵", "#0ea5e9"),
                    new("Ada 2: Rüzgar & Seyirler", "Orsa, apaz, pupa ve kör nokta.", "Rüzgarı okuma sanatını öğrenin ve yelkenleri en verimli açıya göre ayarlayın!", "🌬️", "#06b6d4"),
                    new("Ada 3: Denizci Bağları", "Sekizli, camadan ve izbarço.", "Tekneyi güvenle bağlamak için her denizcinin bilmesi gereken 4 altın bağı öğrenin.", "🪢", "#f59e0b"),
                    new("Ada 4: Dümen & Güvenlik", "Bumba, can yeleği ve acil durum.", "Güvertede güvende kalma kurallarını, bumbadan korunmayı ve denize adam düştü prosedürünü öğrenin.", "🦺", "#f43f5e"),
                    new("Ada 5: Geçiş Üstünlüğü", "Denizde trafik kuralları (COLREGs).", "İki yelkenli karşılaştığında kim yol verir? Sancak kontra ve rüzgar altı kurallarını çözün.", "🧭", "#8b5cf6"),
                    new("Ada 6: Tramola & Kavança", "Rüzgara karşı ve pupada dönüş.", "Zikzak çizerek rüzgara karşı ilerlemeyi (tramola) ve kontrollü kavança atmayı ustalaşın.", "🔄", "#10b981"),
                    new("Ada 7: Hava & Beaufort", "Rüzgar şiddeti, sağanak ve camadan.", "Beaufort ölçeğini, Ege rüzgarlarını (Meltem, Poyraz, Lodos) ve yelken küçültmeyi öğrenin.", "⛅", "#0284c7"),
                    new("Ada 8: Fenerler & Demirleme", "Şamandıralar, seyir fenerleri ve demir.", "Gece kırmızı-yeşil fenerleri okuyun, IALA şamandıralarını tanıyın ve 5:1 kaloma ile demir atın!", "⚓", "#1d4ed8")
                };
            }
            else
            {
                return new List<VoyageNode>
                {
                    new("Island 1: Boat Basics", "Hull, mast, port & starboard.", "Discover sailboat anatomy and port/starboard directions using unforgettable memory tricks.", "⛵", "#0ea5e9"),
                    new("Island 2: Wind & Points of Sail", "Close hauled, reach, run & irons.", "Learn to read the wind window and trim your sails into the fast green groove!", "🌬️", "#06b6d4"),
                    new("Island 3: Essential Knots", "Figure-8, reef, bowline & cleat.", "Master the 4 golden knots every beginner sailor uses to secure sails and dock lines.", "🪢", "#f59e0b"),
                    new("Island 4: Helm & Safety", "Boom safety, PFDs & MOB rules.", "Learn golden rules of deck safety, ducking the boom, and Man Overboard basics.", "🦺", "#f43f5e"),
                    new("Island 5: Rules of the Road", "Right of way (COLREGs).", "Who gives way when two boats meet? Master Starboard Tack and Leeward priority rules.", "🧭", "#8b5cf6"),
                    new("Island 6: Tacking & Jibing", "Turning bow vs stern through wind.", "Zig-zag upwind with crisp tacks and perform safe, controlled downwind jibes.", "🔄", "#10b981"),
                    new("Island 7: Weather & Beaufort", "Wind knots, gusts & reefing.", "Read the Beaufort wind scale, spot gusts on the water, and know when to reef sails.", "⛅", "#0284c7"),
                    new("Island 8: Buoys & Anchoring", "Nav lights, IALA buoys & scope.", "Read red/green night navigation lights, buoy channels, and drop anchor with 5:1 scope!", "⚓", "#1d4ed8")
                };
            }
        }

        // 10 Unlockable Badges
        public List<BadgeItem> GetBadges()
        {
            if (CurrentLanguage == "tr")
            {
                return new List<BadgeItem>
                {
                    new("anchor_dropper", "İlk Demir", "Oryantasyonu tamamlayıp denize açıldın.", "⚓", 20, s => s.Stats.OnboardingCompleted),
                    new("first_island", "Ada Kaşifi", "İlk eğitim adasını başarıyla tamamladın.", "🏝️", 40, s => s.CompletedLessons.Count >= 1),
                    new("salty_buddy", "Martı Dostu", "Salty AI koçuna denizcilik sorusu sordun.", "🐦", 5, s => s.SaltyChatCount >= 1),
                    new("harbor_pilot", "Liman Pilotu", "Simülatörde ilk yanaşma manevranı tamamladın.", "🎯", 25, s => s.CompletedSimulators.Count >= 1),
                    new("arcade_ace", "Oyun Ustası", "Mini oyunlardan birinde skor kaydettin.", "🎮", 20, s => s.MiniGameHighScores.Count >= 1),
                    new("streak_3", "3 Günlük Seri", "Üst üste 3 gün denizcilik pratiği yaptın.", "🔥", 50, s => s.Stats.LongestStreak >= 3),
                    new("halfway_hero", "Yarı Yol Kaptanı", "En az 4 eğitim adasını tamamladın.", "🧭", 200, s => s.CompletedLessons.Count >= 4),
                    new("custom_ship", "Tersane Tasarımcısı", "Mağazadan yeni bir tekne görünümü açtın.", "🏴‍☠️", 120, s => s.UnlockedSkins.Count > 1),
                    new("sim_master", "Manevra Dehası", "4 farklı simülatör senaryosunu başardın.", "⛵", 250, s => s.CompletedSimulators.Count >= 4),
                    new("grand_admiral", "Büyük Amiral", "Tüm 8 eğitim adasını bitirdin!", "👑", 500, s => s.CompletedLessons.Count >= 8),
                    new("certified_captain", "Sertifikalı Kaptan", "FunSail Kaptanlık Sınavında %80+ başarı sağladın!", "🎓", 100, s => s.CaptainExamPassed),
                    new("emergency_hero", "Acil Durum Kahramanı", "MOB, Fırtına ve Motor Arızası tatbikatlarını tamamladın!", "🆘", 120, s => s.CompletedEmergencyDrills.Count >= 3),
                    new("sea_logger", "Seyir Günlüğü", "Kaptan Seyir Defterine ilk seyir kaydını girdin.", "📓", 15, s => s.LogbookEntries.Count >= 1)
                };
            }
            else
            {
                return new List<BadgeItem>
                {
                    new("anchor_dropper", "First Anchor", "Completed onboarding and set sail.", "⚓", 20, s => s.Stats.OnboardingCompleted),
                    new("first_island", "Island Explorer", "Completed your very first sailing island.", "🏝️", 40, s => s.CompletedLessons.Count >= 1),
                    new("salty_buddy", "Seagull Buddy", "Chatted with Salty the AI sailing coach.", "🐦", 5, s => s.SaltyChatCount >= 1),
                    new("harbor_pilot", "Harbor Pilot", "Completed your first docking simulator.", "🎯", 25, s => s.CompletedSimulators.Count >= 1),
                    new("arcade_ace", "Arcade Ace", "Scored points in a sailing mini-game.", "🎮", 20, s => s.MiniGameHighScores.Count >= 1),
                    new("streak_3", "3-Day Streak", "Practiced sailing 3 days in a row.", "🔥", 50, s => s.Stats.LongestStreak >= 3),
                    new("halfway_hero", "Mid-Voyage Skipper", "Completed at least 4 sailing islands.", "🧭", 200, s => s.CompletedLessons.Count >= 4),
                    new("custom_ship", "Shipyard Stylist", "Unlocked a custom boat skin in the shop.", "🏴‍☠️", 120, s => s.UnlockedSkins.Count > 1),
                    new("sim_master", "Maneuver Master", "Completed 4 different simulator scenarios.", "⛵", 250, s => s.CompletedSimulators.Count >= 4),
                    new("grand_admiral", "Grand Admiral", "Conquered all 8 sailing islands!", "👑", 500, s => s.CompletedLessons.Count >= 8),
                    new("certified_captain", "Certified Captain", "Scored 80%+ on the FunSail Captain's Exam!", "🎓", 100, s => s.CaptainExamPassed),
                    new("emergency_hero", "Emergency Hero", "Mastered MOB, Squall Reefing & Engine Failure drills!", "🆘", 120, s => s.CompletedEmergencyDrills.Count >= 3),
                    new("sea_logger", "Sea Logger", "Recorded your first voyage in the Captain's Logbook.", "📓", 15, s => s.LogbookEntries.Count >= 1)
                };
            }
        }

        // Rotating Daily Riddles (fully localized TR/EN!)
        public DailyRiddleData GetDailyRiddle()
        {
            var riddles = CurrentLanguage == "tr" ? GetTurkishRiddles() : GetEnglishRiddles();
            int index = DateTime.Today.DayOfYear % riddles.Count;
            return riddles[index];
        }

        private List<DailyRiddleData> GetTurkishRiddles() => new()
        {
            new()
            {
                Title = "Salty'nin Rüzgar Bilmecesi",
                Question = "Rüzgar tam yelkenlinin arkasından (pupadan) estiğinde bu seyre ne ad verilir?",
                Options = new() { "Orsa (Close Hauled)", "Apaz (Beam Reach)", "Pupa (Running)", "Kör Nokta (In Irons)" },
                CorrectOption = "Pupa (Running)",
                Explanation = "Rüzgar arkadan iter! Yelkenler sonuna kadar açılır ve tekne rüzgarla birlikte süzülür. 🌬️"
            },
            new()
            {
                Title = "Salty'nin Işık Bilmecesi",
                Question = "Gece seyir yaparken bir teknenin İSKELE (sol) tarafındaki seyir feneri ne renktir?",
                Options = new() { "Yeşil", "Kırmızı", "Mavi", "Sarı" },
                CorrectOption = "Kırmızı",
                Explanation = "İskele = Sol = Kırmızı! Tıpkı 'Kırmızı şarap (Port wine)' gibi aklında tutabilirsin! 🔴"
            },
            new()
            {
                Title = "Salty'nin Trafik Bilmecesi",
                Question = "İki yelkenli tekne farklı kontralarda karşılaşırsa hangisinin geçiş üstünlüğü vardır?",
                Options = new() { "İskele Kontra (Rüzgar soldan)", "Sancak Kontra (Rüzgar sağdan)", "Daha büyük olan tekne", "Daha hızlı giden tekne" },
                CorrectOption = "Sancak Kontra (Rüzgar sağdan)",
                Explanation = "Altın kural: Sancak kontra daima önceliklidir! Rüzgarı sağından alan tekne rotasını korur. 🧭"
            },
            new()
            {
                Title = "Salty'nin Düğüm Bilmecesi",
                Question = "Yük binse bile sıkışmayan ve kolayca çözülebilen 'düğümlerin kralı' hangisidir?",
                Options = new() { "İzbarço Bağı (Bowline)", "Kördüğüm", "Basit Fiyonk", "Sadece Bant" },
                CorrectOption = "İzbarço Bağı (Bowline)",
                Explanation = "İzbarço bağı güvenli, kaymayan bir halka oluşturur ve büyük yükten sonra bile kolayca çözülür! 🪢"
            },
            new()
            {
                Title = "Salty'nin Güvenlik Bilmecesi",
                Question = "Kavança atarken (rüzgarı arkadan diğer tarafa geçirirken) başımızı hangi parçadan korumalıyız?",
                Options = new() { "Salma (Keel)", "Bumba (Boom)", "Çıpa (Anchor)", "Usturmaça (Fender)" },
                CorrectOption = "Bumba (Boom)",
                Explanation = "Kavançada bumba bir taraftan diğerine hızla savrulabilir — her zaman 'Bumba geliyor!' diye bağırıp başını eğ! 💥"
            },
            new()
            {
                Title = "Salty'nin Demir Bilmecesi",
                Question = "Sakin havada güvenli demirleme için su derinliğinin en az kaç katı zincir/halat (kaloma) bırakılmalıdır?",
                Options = new() { "1 katı", "2 katı", "4-5 katı", "Sadece 1 metre" },
                CorrectOption = "4-5 katı",
                Explanation = "Demirin dibe yatay tutunabilmesi için derinliğin en az 4-5 katı kaloma vermek gerekir! ⚓"
            }
        };

        private List<DailyRiddleData> GetEnglishRiddles() => new()
        {
            new()
            {
                Title = "Salty's Wind Riddle",
                Question = "What point of sail is it when the wind blows directly onto the back (stern) of your sailboat?",
                Options = new() { "Close Hauled", "Beam Reach", "Running", "In Irons" },
                CorrectOption = "Running",
                Explanation = "When running downwind, the wind pushes straight from behind and you let the sails all the way out! 🌬️"
            },
            new()
            {
                Title = "Salty's Night Light Riddle",
                Question = "At night, what color is the navigation light on the PORT (left) side of a boat?",
                Options = new() { "Green", "Red", "Blue", "Yellow" },
                CorrectOption = "Red",
                Explanation = "Port = Left = Red! Just remember: 'Red Port wine is Left in the bottle!' 🔴"
            },
            new()
            {
                Title = "Salty's Right-of-Way Riddle",
                Question = "When two sailboats meet on opposite tacks, which boat has the right of way?",
                Options = new() { "Port Tack (wind on left)", "Starboard Tack (wind on right)", "The bigger boat", "The faster boat" },
                CorrectOption = "Starboard Tack (wind on right)",
                Explanation = "Golden COLREGs rule: Starboard tack always stands on! Port tack gives way. 🧭"
            },
            new()
            {
                Title = "Salty's Knot Riddle",
                Question = "Which knot is called the 'King of Knots' because it makes a strong loop that never slips and unties easily?",
                Options = new() { "Bowline", "Granny Knot", "Shoelace Bow", "Duct Tape" },
                CorrectOption = "Bowline",
                Explanation = "The Bowline creates a rock-solid loop and breaks open easily even after heavy loads! 🪢"
            },
            new()
            {
                Title = "Salty's Safety Riddle",
                Question = "When performing a jibe (turning stern through the wind), what swinging spar must everyone duck under?",
                Options = new() { "The Keel", "The Boom", "The Anchor", "The Fender" },
                CorrectOption = "The Boom",
                Explanation = "During a jibe, the boom swings rapidly across the cockpit—always yell 'Jibe-Ho!' and duck! 💥"
            },
            new()
            {
                Title = "Salty's Anchoring Riddle",
                Question = "In calm weather, what is the standard minimum anchor scope ratio (line length to water depth)?",
                Options = new() { "1:1", "2:1", "5:1", "Just 1 meter" },
                CorrectOption = "5:1",
                Explanation = "A 5:1 scope pulls the anchor horizontally so its flukes dig firmly into the seabed! ⚓"
            }
        };

        // Dynamic 8-Island Visual Curriculum Loader (3 visual slides + 5 questions per island)
        public List<LessonData> GetLessons() => SailingCurriculumProvider.GetLessons(CurrentLanguage);

        // Expanded Offline-First Salty AI Sailing Coach Knowledge Base
        public string GenerateSaltyReply(string query)
        {
            query = query.ToLowerInvariant();

            if (CurrentLanguage == "tr")
            {
                if (ContainsAny(query, "fırtına", "tehlike", "gerçek su", "açık deniz", "storm", "acil", "mayday", "vhf"))
                {
                    return "Ciyak! Önce güvenlik, Kaptan! ⚠️<br/><br/><b>SALTY'NİN ALTIN KURALI:</b> Gerçek suya çıkmadan önce mutlaka onaylı can yeleği giy, güncel deniz hava tahminini kontrol et ve VHF Kanal 16'yı acil durumlar için açık tut. Eğitimlerimiz karada temel refleks kazanmak içindir; suda daima sertifikalı bir eğitmenle pratik yap! 🦺📻";
                }
                if (ContainsAny(query, "iskele", "sancak", "port", "starboard", "sol", "sağ"))
                {
                    return "Yönleri asla karıştırmaman için harika bir hile! 🧭<br/><br/>• <b>İSKELE (Port)</b> = <b>SOL</b> taraf — Kırmızı ışık! (İngilizce <i>PORT</i> ve <i>LEFT</i> ikisi de 4 harflidir!)<br/>• <b>SANCAK (Starboard)</b> = <b>SAĞ</b> taraf — Yeşil ışık!<br/><br/>Gaganı hep pruvaya (öne) çevir, yönlerin hiç şaşmasın! 🐦";
                }
                if (ContainsAny(query, "durdur", "kör nokta", "irons", "fren", "yavaşla"))
                {
                    return "Ahoy! Yelkenlinin fren pedalı yok ama <b>rüzgar freni</b> var! 💨<br/><br/>Teknenin burnunu doğrudan rüzgarın geldiği yöne çevirirsen yelkenler bayrak gibi çırpınır ve <b>Kör Nokta (In Irons)</b> içine girip hızla durursun. Yeniden hareket etmek için dümeni sağa/sola kırıp rüzgarı 45° yandan yakalaman yeterli!";
                }
                if (ContainsAny(query, "tramola", "kavança", "tack", "jibe", "dönüş", "zikzak"))
                {
                    return "Dönüş zamanı! İki temel dönüşümüz var 🔄:<br/><br/>• <b>Tramola (Tack)</b>: Burnunu rüzgarın içinden geçirirsin. Sakin ve güvenlidir; rüzgara karşı zikzak çizerek ilerlemeni sağlar!<br/>• <b>Kavança (Jibe)</b>: Kıçı rüzgardan geçirirsin. Bumba hızla karşıya savrulabilir! Önce ana yelken iskotanı ortaya çek, 'Kavança!' diye bağır ve kafanı eğ! 💥";
                }
                if (ContainsAny(query, "bağ", "düğüm", "halat", "izbarço", "sekizli", "camadan", "knot"))
                {
                    return "Denizciliğin sihri düğümlerdedir! 🪢 İşte başlangıç için 4 kahraman:<br/><br/>1. <b>Sekizli Bağı</b>: Halat makaradan kaçmasın diye uca atılır.<br/>2. <b>Camadan Bağı</b>: Eşit iki halatı birleştirir.<br/>3. <b>İzbarço Bağı</b>: Kaymayan, yük binse bile kolay çözülen kasa bağı!<br/>4. <b>Koçboynuzu</b>: İskeledeki babaya 8 çizerek sabitler.<br/><br/>İpucu: <b>Oyunlar → Düğüm Atölyesi</b> bölümünde hepsini görsel olarak deneyebilirsin!";
                }
                if (ContainsAny(query, "geçiş", "öncelik", "yol ver", "colreg", "trafik", "çarpışma"))
                {
                    return "Denizde trafik ışığı yok ama 3 süper kolay kural var 🧭:<br/><br/>1. <b>Sancak Kontra Kraldır</b>: Rüzgarı sağından alan yelkenli önceliklidir!<br/>2. <b>Rüzgar Altı Önceliklidir</b>: Aynı kontradaysanız, rüzgar üstündeki yol verir!<br/>3. <b>Yelkenli vs Motorlu</b>: Açık denizde motorlu tekne yelkenliye yol verir (dev tanker ve gemilerden daima uzak dur!).<br/><br/>Hemen <b>Oyunlar → Geçiş Üstünlüğü</b> refleks oyununda test et!";
                }
                if (ContainsAny(query, "demir", "çıpa", "kaloma", "anchor", "koy"))
                {
                    return "Bir koyda huzurla demir atmanın sırrı <b>5:1 Kaloma Kuralı</b>dır! ⚓<br/><br/>1. Burnunu rüzgara çevir ve tekneyi durdur.<br/>2. Sakin havada su derinliğinin en az <b>4-5 katı</b> zincir/halat bırak (4m derinlik → 20m zincir!).<br/>3. Hafifçe geri vitese alıp demirin dibe saplandığını kontrol et!<br/><br/>Böylece gece rahat bir uyku çekersin! 🌙";
                }
                if (ContainsAny(query, "hava", "beaufort", "rüzgar", "meltem", "poyraz", "lodos", "knot", "camadan"))
                {
                    return "Rüzgarı okumak kaptanın süper gücüdür! ⛅<br/><br/>• <b>8–15 Knot (3–4 Beaufort)</b> yeni başlayanlar için harika yelken havasıdır.<br/>• Denizde yaklaşan <b>koyu renkli lekeler</b> ani sağanak (gust) demektir.<br/>• Rüzgar sertleştiğinde yelkeni küçültmeye <b>Camadan Vurmak</b> denir.<br/>• Türkiye'de <b>Poyraz</b> kuzeydoğudan serin, <b>Lodos</b> güneybatıdan sıcak ve dalgalı eser!";
                }
                if (ContainsAny(query, "fener", "şamandıra", "gece", "kırmızı", "yeşil", "buoy"))
                {
                    return "Gece denizde renkler konuşur! 🔴🟢<br/><br/>• <b>Kırmızı</b> = İskele (Sol), <b>Yeşil</b> = Sancak (Sağ), <b>Beyaz</b> = Pupa (Arka).<br/>• Türkiye ve Avrupa'da (IALA-A) limana <b>girerken</b> kırmızı şamandırayı solda (iskelede), yeşili sağda (sancakta) bırakırsın!<br/>• Hem kırmızı hem yeşili aynı anda görüyorsan o tekne tam sana doğru geliyor demektir — hemen yol aç!";
                }
                if (ContainsAny(query, "tutma", "mide", "kusma", "seasick", "yemek", "mutfak"))
                {
                    return "Deniz tutması en usta kaptanların bile başına gelebilir! 🌊<br/><br/>• Kamaraya inmek yerine güvertede kal ve <b>ufuk çizgisine</b> bak.<br/>• Dümene geçmek beyninin hareketi tahmin etmesini sağlar, çok işe yarar!<br/>• Zencefil, tuzlu kraker ve bol su harika gelir. <b>Keşfet → Mutfak</b> sekmesinde sallantılı denizler için pratik menüler var! 🍳";
                }
                if (ContainsAny(query, "yanaş", "marina", "liman", "dock", "park"))
                {
                    return "Marinaya yanaşmanın altın kuralı: <b>'Yalnızca çarpmaya razı olduğun hızla yaklaş!'</b> 🎯<br/><br/>• Hızını 1 Knot civarında tut, usturmaçaları ve halatları önceden hazırla.<br/>• Rüzgarın seni hangi yöne ittiğini (sürüklenme) mutlaka hesaba kat!<br/>• <b>Yolculuk Haritası</b> üzerinden her adanın <b>Pratik Simülatörü</b> ile risksiz bol bol yanaşma pratiği yapabilirsin! ⛵";
                }

                return "Ciyaaak! Harika bir denizcilik sorusu! ⛵<br/><br/>Bana şunlar hakkında her şeyi sorabilirsin:<br/>• <b>İskele & Sancak</b> yönleri<br/>• <b>Tramola & Kavança</b> dönüşleri<br/>• <b>Geçiş Üstünlüğü (COLREGs)</b> kuralları<br/>• <b>Denizci Bağları</b> (İzbarço, Sekizli...)<br/>• <b>Demirleme, Fenerler, Hava & Yanaşma</b>!<br/><br/>Hangisini keşfedelim Kaptan? 🐦";
            }
            else
            {
                if (ContainsAny(query, "storm", "danger", "real water", "open sea", "emergency", "mayday", "vhf"))
                {
                    return "Squeak! Safety first, Captain! ⚠️<br/><br/><b>SALTY'S GOLDEN RULE:</b> Before stepping onto real water, always wear a certified lifejacket (PFD), check marine weather forecasts, monitor VHF Channel 16 for emergencies, and sail with a certified instructor! FunSail builds your land-based reflexes first! 🦺📻";
                }
                if (ContainsAny(query, "port", "starboard", "left", "right", "side"))
                {
                    return "Here's my favorite memory trick so you never mix sides up! 🧭<br/><br/>• <b>PORT</b> = <b>LEFT</b> — Red light! (Both <i>PORT</i> and <i>LEFT</i> have 4 letters!)<br/>• <b>STARBOARD</b> = <b>RIGHT</b> — Green light!<br/><br/>Always keep your beak facing the Bow (front) and you'll nail it every time! 🐦";
                }
                if (ContainsAny(query, "stop", "in irons", "brake", "slow"))
                {
                    return "Ahoy! Sailboats don't have brake pedals—they have a <b>wind brake</b>! 💨<br/><br/>Steer your bow straight into the wind so your sails luff (flap) like flags—that's <b>In Irons</b>, and you'll coast to a smooth stop! To sail again, turn 45° left or right to catch the breeze!";
                }
                if (ContainsAny(query, "tack", "jibe", "gybe", "turn", "zigzag"))
                {
                    return "Time to turn! Two essential maneuvers 🔄:<br/><br/>• <b>Tacking</b>: Turning your bow through the wind. Smooth and controlled—used to zig-zag upwind!<br/>• <b>Jibing</b>: Turning your stern through the wind. The boom can whip across fast, so sheet in to center first, call 'Jibe-Ho!', and duck! 💥";
                }
                if (ContainsAny(query, "knot", "rope", "line", "bowline", "cleat", "figure"))
                {
                    return "Knots are a sailor's superpower! 🪢 Start with these 4:<br/><br/>1. <b>Figure-Eight</b>: Stopper knot so lines don't slip out of pulleys.<br/>2. <b>Reef (Square) Knot</b>: Joins two equal lines.<br/>3. <b>Bowline</b>: King of Knots—non-slip loop that unties easily!<br/>4. <b>Cleat Hitch</b>: Figure-8 wraps securing your boat to the dock.<br/><br/>Tip: Practice them visually in <b>Games → Knot Studio</b>!";
                }
                if (ContainsAny(query, "right of way", "colreg", "priority", "give way", "traffic"))
                {
                    return "No traffic lights on the ocean—just 3 golden rules 🧭:<br/><br/>1. <b>Starboard over Port</b>: Wind on right side has priority!<br/>2. <b>Leeward over Windward</b>: Same tack? The upwind boat gives way!<br/>3. <b>Sail over Power</b>: Powerboats yield to sailboats (but always stay far clear of giant ships!).<br/><br/>Test your reflexes in <b>Games → Right-of-Way Reflex</b>!";
                }
                if (ContainsAny(query, "anchor", "scope", "cove", "drop"))
                {
                    return "The secret to peaceful anchoring is the <b>5:1 Scope Rule</b>! ⚓<br/><br/>1. Head into the wind and stop completely.<br/>2. Lower the anchor and let out at least <b>5 times the water depth</b> in calm seas (4m deep → 20m rode!).<br/>3. Gently back down in reverse to dig the anchor in!<br/><br/>Sweet dreams at anchor! 🌙";
                }
                if (ContainsAny(query, "weather", "beaufort", "gust", "reef", "knot", "wind"))
                {
                    return "Reading the wind is pure sailing magic! ⛅<br/><br/>• <b>8–15 Knots (Beaufort 3–4)</b> is the sweet spot for beginners.<br/>• <b>Dark ruffled patches</b> moving on water mean a gust is arriving.<br/>• Shrinking your sail in high wind is called <b>Reefing</b>—if you wonder whether to reef, do it now!";
                }
                if (ContainsAny(query, "light", "buoy", "night", "red", "green"))
                {
                    return "At night, lights tell the whole story! 🔴🟢<br/><br/>• <b>Red</b> = Port (Left), <b>Green</b> = Starboard (Right), <b>White</b> = Stern (Back).<br/>• Seeing BOTH red and green lights at once means that vessel is coming straight at you—steer clear early!<br/>• Remember IALA-A (Europe/Med): Red on Port when entering harbor!";
                }
                if (ContainsAny(query, "seasick", "sick", "nausea", "food", "galley"))
                {
                    return "Even seasoned captains feel green sometimes! 🌊<br/><br/>• Stay up on deck in fresh air and look at the <b>horizon</b>.<br/>• Taking the helm helps your brain anticipate motion!<br/>• Ginger, salted crackers, and water work wonders—check <b>Explore → Galley</b> for rough-sea snacks! 🍳";
                }
                if (ContainsAny(query, "dock", "marina", "park", "moor"))
                {
                    return "Docking golden rule: <b>'Never approach a dock faster than you're willing to hit it!'</b> 🎯<br/><br/>• Keep speed under 1 Knot, prep fenders & dock lines early, and account for crosswind drift.<br/>• Practice risk-free in the <b>Docking Simulator</b> on every island! ⛵";
                }

                return "Squeeeak! Great sailing question! ⛵<br/><br/>Ask me anything about:<br/>• <b>Port & Starboard</b> directions<br/>• <b>Tacking & Jibing</b> turns<br/>• <b>Right of Way (COLREGs)</b> rules<br/>• <b>Essential Knots</b> (Bowline, Figure-8...)<br/>• <b>Anchoring, Nav Lights, Weather & Docking</b>!<br/><br/>What shall we master next, Captain? 🐦";
            }
        }

        private static bool ContainsAny(string text, params string[] terms)
        {
            foreach (var term in terms)
            {
                if (text.Contains(term, StringComparison.OrdinalIgnoreCase)) return true;
            }
            return false;
        }

        private static readonly Dictionary<string, Dictionary<string, string>> _translations = new()
        {
            {
                "tr", new Dictionary<string, string>
                {
                    { "onboarding_title", "Ahoy, Geleceğin Kaptanı!" },
                    { "onboarding_subtitle", "Ben yelken yardımcın <b>Kaptan Salty</b>. Günde sadece 5 dakika oyun oynayarak yelkenli kullanmayı öğren!" },
                    { "onboarding_button_start", "Yelken Açalım! ⛵" },
                    { "onboarding_profile_title", "Kaptan Profilini Oluştur!" },
                    { "onboarding_profile_subtitle", "Salty'nin anlatımını ve hedeflerini sana göre ayarlayalım." },
                    { "onboarding_name_label", "Kaptan Adın (isteğe bağlı)" },
                    { "onboarding_name_placeholder", "Örn. Deniz" },
                    { "onboarding_age_question", "Yaş grubun hangisi?" },
                    { "onboarding_age_child", "👦 Çocuk" },
                    { "onboarding_age_teen", "🎒 Genç" },
                    { "onboarding_age_adult", "💼 Yetişkin" },
                    { "onboarding_boat_question", "Hayalindeki tekne hangisi?" },
                    { "onboarding_boat_dinghy_title", "Küçük Dingi" },
                    { "onboarding_boat_dinghy_desc", "Çevik, eğlenceli ve öğrenmesi çok keyifli!" },
                    { "onboarding_boat_catamaran_title", "Katamaran" },
                    { "onboarding_boat_catamaran_desc", "Çift gövdeli, dengeli ve hızlı seyir teknesi." },
                    { "onboarding_boat_yacht_title", "Gezi Yatı" },
                    { "onboarding_boat_yacht_desc", "Koy koy mavi yolculuklar için büyük yelkenli." },
                    { "onboarding_button_confirm", "Devam Et 🚀" },
                    { "onboarding_challenge_title", "İlk Yelken Ayarın!" },
                    { "onboarding_challenge_desc", "Rüzgarı yakalamak için yelkeni yeşil alana ayarla ve ilk 25 Düğüm XP'ni kap!" },
                    { "onboarding_button_claim", "Ödülü Al & Haritaya Geç! 🏆" },
                    { "onboarding_trim_success", "Yelkenler mükemmel doldu! Rüzgar seninle! 🌬️" },

                    { "layout_days", "{0} Gün" },
                    { "layout_knots", "{0} Düğüm" },
                    { "layout_level", "Sv {0}" },
                    { "nav_voyage", "Yolculuk" },
                    { "nav_games", "Oyunlar" },
                    { "nav_chat", "Salty AI" },
                    { "nav_explore", "Keşfet" },
                    { "nav_marinas", "Limanlar" },
                    { "nav_galley", "Mutfak" },
                    { "nav_logbook", "Profil" },

                    { "map_title", "Yelken Akademisi" },
                    { "map_current", "Sıradaki ada: <b>{0}</b>" },
                    { "map_progress_badge", "{0}/{1} Ada" },
                    { "map_arcade_banner_title", "Eğlenceli Mini Oyunlar 🎮" },
                    { "map_arcade_banner_desc", "Tekne Avı, Geçiş Üstünlüğü, Düğüm Atölyesi & Rüzgar Testi!" },
                    { "map_challenge_riddle", "Salty'nin Günlük Bilmecesi" },
                    { "map_challenge_desc", "Günün sorusunu çöz, ekstra +25 XP ve seri kazan!" },
                    { "map_locked_warning", "Bu ada kilitli! Açmak için önceki adanın dersini veya simülatörünü tamamla. 🔒" },
                    { "map_challenge_completed_snackbar", "Harika! Günlük Bilmece tamamlandı! (+25 XP, Seri Korundu!) ⚓" },
                    { "map_challenge_incorrect_snackbar", "Yanlış cevap ama sorun değil, Salty'nin ipucuna bak ve tekrar dene! 🐦" },
                    { "map_riddle_modal_title", "⚓ Günlük Denizci Bilmecesi" },

                    { "lesson_game_over_title", "Sığlığa oturduk! 🏝️" },
                    { "lesson_game_over_desc", "\"Merak etme Kaptan! En iyi denizciler bile bazen karaya oturur. İpuçlarına göz atıp tekrar deneyelim!\" — Salty" },
                    { "lesson_game_over_try_again", "Tekrar Dene ⛵" },
                    { "lesson_game_over_back", "Haritaya Dön" },
                    { "lesson_ready_quiz", "Teste Hazırım! 🚀" },
                    { "lesson_takeaway_title", "Kaptanın Altın Notu" },
                    { "lesson_victory_title", "Harikasın, Kaptan!" },
                    { "lesson_victory_desc", "\"Rüzgarda mükemmel yol aldın! Bir sonraki ada ve simülatör seni bekliyor!\" — Salty" },
                    { "lesson_victory_xp", "Kazanılan Düğüm" },
                    { "lesson_victory_streak", "Aktif Seri" },
                    { "lesson_victory_return", "Yolculuk Haritasına Dön 🧭" },
                    { "lesson_victory_sim", "Simülatörde Pratik Yap ⛵" },
                    { "lesson_snackbar_correct", "Süpersin! Doğru bildin! (+15 XP) 🎉" },
                    { "lesson_snackbar_incorrect", "Yaklaştın! Salty'nin ipucuna göz at." },

                    { "games_title", "Denizci Oyun Merkezi" },
                    { "games_subtitle", "Oynayarak gerçek yelken refleksleri kazan ve Düğüm XP topla!" },
                    { "games_play_btn", "Oyna! 🚀" },
                    { "games_best_score", "Rekor: {0}" },
                    { "games_back_hub", "Oyunlara Dön" },

                    { "explore_title", "Denizci Rehberi" },
                    { "explore_subtitle", "Dünya marinaları, VHF kanalları ve tekne mutfağı menüleri." },

                    { "profile_member_since", "FunSail Akademisi Kaptanı" },
                    { "profile_rank", "Rütbe: {0}" },
                    { "profile_current_streak", "Aktif Seri" },
                    { "profile_total_knots", "Toplam Düğüm" },
                    { "profile_badges_unlocked", "Rozetler" },
                    { "profile_badges_title", "🏆 Kaptanın Rozetleri" },
                    { "profile_shipyard_title", "⚓ Tersane & Tekne Görünümleri" },
                    { "profile_knots_available", "{0} Düğüm" },
                    { "profile_streak_freeze_title", "Seri Dondurucu" },
                    { "profile_streak_freeze_desc", "Bir gün kaçırırsan serini otomatik korur. (Mevcut: {0})" },
                    { "profile_equipped", "Seçili ✓" },
                    { "profile_equip", "Kullan" },
                    { "profile_purchase_success", "'{0}' başarıyla alındı! 🎁" },
                    { "profile_skin_equipped", "'{0}' tekne görünümü aktif edildi! ⛵" },
                    { "profile_purchase_insufficient", "Ciyak! Bunun için biraz daha Düğüm (XP) biriktirmen gerekiyor!" },
                    { "profile_language_setting", "Dil & Uygulama Ayarları" },
                    { "profile_sound_label", "Oyun Sesleri & Titreşim" },
                    { "profile_safety_title", "Güvenlik & Gizlilik Bildirimi" },
                    { "profile_safety_desc", "FunSail eğitim ve simülasyon amaçlı bir oyundur. Gerçek suda seyir öncesi mutlaka onaylı can yeleği kullanın ve sertifikalı eğitmen eşliğinde pratik yapın. Tüm ilerlemeniz cihazınızda güvenle saklanır." },
                    { "profile_reset_btn", "İlerlemeyi Sıfırla" },
                    { "profile_reset_confirm", "Tüm ilerleme sıfırlandı. Yeni bir yolculuğa hazırsın! ⛵" },

                    { "chat_header_title", "Kaptan Salty AI" },
                    { "chat_header_subtitle", "Rüzgar, bağlar, kurallar veya yanaşma hakkında sor!" },
                    { "chat_welcome_msg", "Ciyaaak! Ahoy Kaptan! Ben yelken koçun <b>Salty</b>. Aklına takılan her şeyi sorabilirsin; karmaşık terimler olmadan, eğlenceli örneklerle anlatacağım!" },
                    { "chat_try_asking", "Hızlı konular:" },
                    { "chat_input_placeholder", "Salty'ye bir soru sor..." },
                    { "chat_snackbar_xp", "Salty ile öğrendiğin için +5 Düğüm kazandın! 🐦" },

                    { "wind_widget_trim_title", "Yelkeni Ayarla!" },
                    { "wind_widget_trim_desc", "Tekne yönüne göre yelkeni yeşil tatlı noktaya getir." },
                    { "wind_widget_wind_desc", "Rüzgar: Kuzeyden (↓)" },
                    { "wind_widget_boat_speed", "Tekne Hızı" },
                    { "wind_widget_heading_label", "Seyir Yönü: {0}" },
                    { "wind_widget_angle_label", "Açı: {0}°" },
                    { "wind_widget_trim_label", "Yelken Trim: {0}" },
                    { "wind_widget_trim_angle", "Açı: {0}°" },
                    { "wind_widget_perfect", "Mükemmel Trim! Tekne tam hızda süzülüyor! ⛵" },
                    { "wind_widget_irons", "Kör Nokta! Rüzgara tam karşı dönmek tekneyi durdurur." },
                    { "wind_widget_info", "Bu rota için yelken açısını ayarlayıp hızı maksimize et." },

                    { "challenge_badge_title", "⚡ Günlük Görev" },
                    { "challenge_completed", "Günün Görevi Tamam!" },
                    { "challenge_reward_claimed", "Ödül Alındı 🎁" },
                    { "challenge_active_duration", "Bugün aktif • +25 XP" },
                    { "challenge_start", "Çöz & Kazan! 🚀" },
                    { "lesson_minutes_label", "{0} dk" },
                    { "lesson_locked", "Kilitli" },
                    { "lesson_review", "Tekrar Et" },
                    { "lesson_start_btn", "Eğitime Başla 📚" },
                    { "quiz_check_answer", "Cevabı Kontrol Et" },
                    { "quiz_correct_title", "Ciyak! Doğru Cevap!" },
                    { "quiz_correct_reward", "+{0} Düğüm XP Kazandın!" },
                    { "quiz_incorrect_title", "Salty'nin İpucu:" },
                    { "quiz_continue", "Devam Et" },

                    { "marinas_title", "Dünya & Ege Limanları" },
                    { "marinas_subtitle", "Popüler yelken marinaları, VHF kanalları ve tesis bilgileri." },
                    { "marinas_search_placeholder", "Marina, şehir veya ülke ara..." },
                    { "marinas_list_view", "Liste" },
                    { "marinas_map_view", "Harita" },
                    { "marinas_category_all", "Tümü" },
                    { "marinas_category_marina", "Marina" },
                    { "marinas_category_port", "Liman" },
                    { "marinas_category_yachtclub", "Yat Kulübü" },
                    { "marinas_details", "Detaylar" },
                    { "marinas_specs", "Teknik Bilgiler" },
                    { "marinas_max_draft", "Maks. Draft" },
                    { "marinas_capacity", "Kapasite" },
                    { "marinas_contact", "İletişim" },
                    { "marinas_vhf", "VHF Kanalı" },
                    { "marinas_phone", "Telefon" },
                    { "marinas_email", "E-posta" },
                    { "marinas_amenities", "Hizmetler & İmkanlar" },
                    { "marinas_copied", "Kopyalandı!" },
                    { "marinas_close", "Kapat" },
                    { "marinas_show_on_map", "Haritada Gör" },
                    { "marinas_coordinates", "Koordinatlar" },
                    { "marinas_website", "Web Sitesi" },

                    { "galley_title", "Tekne Mutfağı" },
                    { "galley_subtitle", "Denizde pratik menüler ve çevrimdışı alışveriş listesi." },
                    { "galley_breakfast", "Kahvaltı" },
                    { "galley_lunch", "Öğle Yemeği" },
                    { "galley_dinner", "Akşam Yemeği" },
                    { "galley_snack", "Atıştırmalık" },
                    { "galley_focus", "Pişirme Odağı" },
                    { "galley_ingredients", "Malzemeler" },
                    { "galley_recipe", "Hazırlanışı" },
                    { "galley_safety_tip", "💡 Mutfak İpucu & Güvenlik" },
                    { "galley_safety_tip_title", "Kaptan Aşçı İpucu" },
                    { "galley_day_label", "Gün {0}" },

                    { "sim_btn_practical", "Pratik Simülatör ⛵" },
                    { "sim_title", "Yelken & Manevra Simülatörü" },
                    { "sim_scenarios_title", "Senaryolar" },
                    { "sim_objective", "{0}" },
                    { "sim_wind_dir", "{0} ({1}°)" },
                    { "sim_wind_force", "{0} Kn" },
                    { "sim_speed", "{0:0.0} Kn" },
                    { "sim_rudder", "Dümen" },
                    { "sim_throttle", "Motor / Gaz" },
                    { "sim_sail", "Yelken Trim" },
                    { "sim_success", "Tebrikler Kaptan! Mükemmel manevra! 🎉" },
                    { "sim_crash", "Çarpışma! Tekne iskeleye veya engele dokundu. 💥" },
                    { "sim_out_of_bounds", "Seyir alanının dışına çıktın! Salty seni rotaya döndürdü. 🗺️" },
                    { "sim_restart", "Tekrar Dene ⛵" },
                    { "sim_exit", "Haritaya Dön" },
                    { "sim_claim_continue", "Ödülü Al & Devam Et 🏆" },
                    { "sim_brake", "Fren / Boşta" },
                    { "sim_speed_warning", "Çok hızlısın! Yavaşla!" },
                    { "sim_irons_warning", "Kör Nokta! Rüzgara karşı kaldın." }
                }
            },
            {
                "en", new Dictionary<string, string>
                {
                    { "onboarding_title", "Ahoy, Future Captain!" },
                    { "onboarding_subtitle", "I'm <b>Captain Salty</b>. Learn real sailing skills in just 5 playful minutes a day!" },
                    { "onboarding_button_start", "Let's Set Sail! ⛵" },
                    { "onboarding_profile_title", "Create Your Captain Profile!" },
                    { "onboarding_profile_subtitle", "We'll tailor Salty's tips and goals just for you." },
                    { "onboarding_name_label", "Captain Name (optional)" },
                    { "onboarding_name_placeholder", "e.g. Alex" },
                    { "onboarding_age_question", "What's your age group?" },
                    { "onboarding_age_child", "👦 Kid" },
                    { "onboarding_age_teen", "🎒 Teen" },
                    { "onboarding_age_adult", "💼 Adult" },
                    { "onboarding_boat_question", "Pick your dream sailboat!" },
                    { "onboarding_boat_dinghy_title", "Agile Dinghy" },
                    { "onboarding_boat_dinghy_desc", "Fast, playful, and the best boat to learn on!" },
                    { "onboarding_boat_catamaran_title", "Catamaran" },
                    { "onboarding_boat_catamaran_desc", "Twin-hulled, flat, stable, and speedy cruiser." },
                    { "onboarding_boat_yacht_title", "Cruising Yacht" },
                    { "onboarding_boat_yacht_desc", "Island-hopping sailboat for coastal voyages." },
                    { "onboarding_button_confirm", "Continue 🚀" },
                    { "onboarding_challenge_title", "Your First Sail Trim!" },
                    { "onboarding_challenge_desc", "Trim the sail into the green groove to earn your first 25 Knots XP!" },
                    { "onboarding_button_claim", "Claim Reward & Explore Map! 🏆" },
                    { "onboarding_trim_success", "Sails filled cleanly! You caught the breeze! 🌬️" },

                    { "layout_days", "{0} Days" },
                    { "layout_knots", "{0} Knots" },
                    { "layout_level", "Lv {0}" },
                    { "nav_voyage", "Voyage" },
                    { "nav_games", "Games" },
                    { "nav_chat", "Salty AI" },
                    { "nav_explore", "Explore" },
                    { "nav_marinas", "Marinas" },
                    { "nav_galley", "Galley" },
                    { "nav_logbook", "Profile" },

                    { "map_title", "Sailing Academy" },
                    { "map_current", "Next island: <b>{0}</b>" },
                    { "map_progress_badge", "{0}/{1} Islands" },
                    { "map_arcade_banner_title", "Playful Sailing Mini-Games 🎮" },
                    { "map_arcade_banner_desc", "Boat Hunt, Right-of-Way Reflex, Knot Studio & Wind Trim!" },
                    { "map_challenge_riddle", "Salty's Daily Riddle" },
                    { "map_challenge_desc", "Solve today's nautical riddle for +25 XP & streak boost!" },
                    { "map_locked_warning", "This island is locked! Complete the previous island's lesson or simulator first. 🔒" },
                    { "map_challenge_completed_snackbar", "Awesome! Daily Riddle solved! (+25 XP & Streak boosted!) ⚓" },
                    { "map_challenge_incorrect_snackbar", "Not quite—check Salty's tip and try again! 🐦" },
                    { "map_riddle_modal_title", "⚓ Daily Sailor Riddle" },

                    { "lesson_game_over_title", "Ran Aground! 🏝️" },
                    { "lesson_game_over_desc", "\"Don't worry Captain! Even pros bump a sandbar sometimes. Review the notes and sail again!\" — Salty" },
                    { "lesson_game_over_try_again", "Try Again ⛵" },
                    { "lesson_game_over_back", "Back to Map" },
                    { "lesson_ready_quiz", "Ready for Quiz! 🚀" },
                    { "lesson_takeaway_title", "Captain's Golden Rule" },
                    { "lesson_victory_title", "Victory, Captain!" },
                    { "lesson_victory_desc", "\"You read the wind like a natural! The next island and simulator await!\" — Salty" },
                    { "lesson_victory_xp", "Knots Earned" },
                    { "lesson_victory_streak", "Active Streak" },
                    { "lesson_victory_return", "Return to Voyage Map 🧭" },
                    { "lesson_victory_sim", "Practice in Simulator ⛵" },
                    { "lesson_snackbar_correct", "Superb! Spot on! (+15 XP) 🎉" },
                    { "lesson_snackbar_incorrect", "Close! Check Salty's explanation below." },

                    { "games_title", "Sailor Arcade Hub" },
                    { "games_subtitle", "Build real sailing instincts through quick, fun mini-games!" },
                    { "games_play_btn", "Play! 🚀" },
                    { "games_best_score", "Best: {0}" },
                    { "games_back_hub", "Back to Games" },

                    { "explore_title", "Sailor's Guide" },
                    { "explore_subtitle", "World marinas, VHF channels, and onboard galley menus." },

                    { "profile_member_since", "FunSail Academy Captain" },
                    { "profile_rank", "Rank: {0}" },
                    { "profile_current_streak", "Active Streak" },
                    { "profile_total_knots", "Total Knots" },
                    { "profile_badges_unlocked", "Badges" },
                    { "profile_badges_title", "🏆 Captain's Badges" },
                    { "profile_shipyard_title", "⚓ Shipyard & Boat Skins" },
                    { "profile_knots_available", "{0} Knots" },
                    { "profile_streak_freeze_title", "Streak Freeze" },
                    { "profile_streak_freeze_desc", "Automatically protects your streak if you miss a day. (Owned: {0})" },
                    { "profile_equipped", "Equipped ✓" },
                    { "profile_equip", "Equip" },
                    { "profile_purchase_success", "Unlocked '{0}'! 🎁" },
                    { "profile_skin_equipped", "Equipped '{0}' hull skin! ⛵" },
                    { "profile_purchase_insufficient", "Squeak! Earn a few more Knots (XP) first!" },
                    { "profile_language_setting", "Language & App Settings" },
                    { "profile_sound_label", "Game Sound FX & Haptics" },
                    { "profile_safety_title", "Safety & Privacy Notice" },
                    { "profile_safety_desc", "FunSail is an educational game and simulator. Always wear a certified lifejacket and train with a qualified instructor on real water. All progress is stored privately on your device." },
                    { "profile_reset_btn", "Reset Progress" },
                    { "profile_reset_confirm", "Progress reset. Ready for a fresh voyage! ⛵" },

                    { "chat_header_title", "Captain Salty AI" },
                    { "chat_header_subtitle", "Ask about wind, knots, rules, or docking!" },
                    { "chat_welcome_msg", "Squeeeak! Ahoy Captain! I'm <b>Salty</b>, your sailing coach. Ask me anything—I explain sailing with simple, fun analogies and zero scary math!" },
                    { "chat_try_asking", "Quick topics:" },
                    { "chat_input_placeholder", "Ask Salty a sailing question..." },
                    { "chat_snackbar_xp", "Earned +5 Knots for learning with Salty! 🐦" },

                    { "wind_widget_trim_title", "Trim the Sail!" },
                    { "wind_widget_trim_desc", "Adjust the sail angle to hit the fast green groove." },
                    { "wind_widget_wind_desc", "Wind: North (↓)" },
                    { "wind_widget_boat_speed", "Boat Speed" },
                    { "wind_widget_heading_label", "Heading: {0}" },
                    { "wind_widget_angle_label", "Angle: {0}°" },
                    { "wind_widget_trim_label", "Sail Trim: {0}" },
                    { "wind_widget_trim_angle", "Angle: {0}°" },
                    { "wind_widget_perfect", "Perfect Trim! Gliding at full speed! ⛵" },
                    { "wind_widget_irons", "In Irons! Pointing straight into the wind stops the boat." },
                    { "wind_widget_info", "Adjust sail trim to find the green sweet spot for this heading." },

                    { "challenge_badge_title", "⚡ Daily Quest" },
                    { "challenge_completed", "Daily Quest Complete!" },
                    { "challenge_reward_claimed", "Reward Claimed 🎁" },
                    { "challenge_active_duration", "Active today • +25 XP" },
                    { "challenge_start", "Solve & Earn! 🚀" },
                    { "lesson_minutes_label", "{0} mins" },
                    { "lesson_locked", "Locked" },
                    { "lesson_review", "Review" },
                    { "lesson_start_btn", "Start Lesson 📚" },
                    { "quiz_check_answer", "Check Answer" },
                    { "quiz_correct_title", "Squeak! Spot On!" },
                    { "quiz_correct_reward", "+{0} Knots XP Earned!" },
                    { "quiz_incorrect_title", "Salty's Tip:" },
                    { "quiz_continue", "Continue" },

                    { "marinas_title", "World & Med Marinas" },
                    { "marinas_subtitle", "Explore iconic sailing harbors, VHF channels, and facilities." },
                    { "marinas_search_placeholder", "Search marina, city, or country..." },
                    { "marinas_list_view", "List" },
                    { "marinas_map_view", "Map" },
                    { "marinas_category_all", "All" },
                    { "marinas_category_marina", "Marina" },
                    { "marinas_category_port", "Port" },
                    { "marinas_category_yachtclub", "Yacht Club" },
                    { "marinas_details", "Details" },
                    { "marinas_specs", "Specifications" },
                    { "marinas_max_draft", "Max Draft" },
                    { "marinas_capacity", "Berths" },
                    { "marinas_contact", "Contact" },
                    { "marinas_vhf", "VHF Channel" },
                    { "marinas_phone", "Phone" },
                    { "marinas_email", "Email" },
                    { "marinas_amenities", "Amenities & Services" },
                    { "marinas_copied", "Copied!" },
                    { "marinas_close", "Close" },
                    { "marinas_show_on_map", "Show on Map" },
                    { "marinas_coordinates", "Coordinates" },
                    { "marinas_website", "Website" },

                    { "galley_title", "Sailor's Galley" },
                    { "galley_subtitle", "Practical sea menus & offline provisioning checklist." },
                    { "galley_breakfast", "Breakfast" },
                    { "galley_lunch", "Lunch" },
                    { "galley_dinner", "Dinner" },
                    { "galley_snack", "Snack" },
                    { "galley_focus", "Cooking Focus" },
                    { "galley_ingredients", "Ingredients" },
                    { "galley_recipe", "Preparation" },
                    { "galley_safety_tip", "💡 Galley Tip & Safety" },
                    { "galley_safety_tip_title", "Galley Chef Tip" },
                    { "galley_day_label", "Day {0}" },

                    { "sim_btn_practical", "Practical Simulator ⛵" },
                    { "sim_title", "Sailing & Maneuver Simulator" },
                    { "sim_scenarios_title", "Scenarios" },
                    { "sim_objective", "{0}" },
                    { "sim_wind_dir", "{0} ({1}°)" },
                    { "sim_wind_force", "{0} Kn" },
                    { "sim_speed", "{0:0.0} Kn" },
                    { "sim_rudder", "Helm" },
                    { "sim_throttle", "Engine / Throttle" },
                    { "sim_sail", "Sail Trim" },
                    { "sim_success", "Congratulations Captain! Superb maneuver! 🎉" },
                    { "sim_crash", "Collision! Hull bumped into an obstacle. 💥" },
                    { "sim_out_of_bounds", "You sailed out of bounds! Salty steered you back. 🗺️" },
                    { "sim_restart", "Retry Maneuver ⛵" },
                    { "sim_exit", "Exit to Map" },
                    { "sim_claim_continue", "Claim Reward & Continue 🏆" },
                    { "sim_brake", "Brake / Neutral" },
                    { "sim_speed_warning", "Too fast! Slow down!" },
                    { "sim_irons_warning", "In Irons! Facing into wind." }
                }
            }
        };
    }
}
