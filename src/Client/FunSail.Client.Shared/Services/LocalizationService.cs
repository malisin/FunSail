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
                    new("grand_admiral", "Büyük Amiral", "Tüm 8 eğitim adasını bitirdin!", "👑", 500, s => s.CompletedLessons.Count >= 8)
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
                    new("grand_admiral", "Grand Admiral", "Conquered all 8 sailing islands!", "👑", 500, s => s.CompletedLessons.Count >= 8)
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

        // Dynamic 8-Island Curriculum Loader
        public List<LessonData> GetLessons()
        {
            if (CurrentLanguage == "tr")
            {
                return new List<LessonData>
                {
                    // Island 1 (Index 0): Boat Basics
                    new()
                    {
                        Title = "Ada 1: Tekne Temelleri",
                        ContentTitle = "Yelkenli Teknenin Bölümleri",
                        ContentEmoji = "⛵",
                        KeyTakeaway = "İskele = Sol (4 harfli PORT/LEFT), Sancak = Sağ. Pruva = Ön, Pupa = Arka!",
                        ContentMarkdown = "Suya hoş geldin Kaptan! Teknemizin temel kısımlarını en basit haliyle tanıyalım:<br/><br/><ul><li><b>Gövde (Hull)</b>: Teknenin su üstünde yüzen ana yapısı.</li><li><b>Direk (Mast)</b>: Yelkenleri göğe doğru tutan uzun dikey direk.</li><li><b>Bumba (Boom)</b>: Ana yelkenin altındaki yatay boru.</li><li><b>Salma (Keel)</b>: Su altındaki ağır yüzgeç; teknenin yan yatıp devrilmesini önler!</li><li><b>Dümen (Helm)</b>: Suyun altındaki dümen palasını çevirerek yön vermemizi sağlar.</li></ul><br/><b>İskele & Sancak (Sol & Sağ):</b><br/>Teknede yüzün öne (<b>Pruva</b>) dönükken:<ul><li><b>İSKELE (Port)</b>: <b>Sol</b> taraf (Kırmızı fener).</li><li><b>SANCAK (Starboard)</b>: <b>Sağ</b> taraf (Yeşil fener).</li></ul>",
                        Questions = new List<LessonQuestion>
                        {
                            new()
                            {
                                QuestionText = "Pruvaya (öne) doğru bakarken teknenin 'İSKELE' (Port) tarafı hangisidir?",
                                Options = new() { "Sol Taraf", "Sağ Taraf", "Ön Taraf", "Arka Taraf" },
                                CorrectOption = "Sol Taraf",
                                ExplanationAnalogy = "Unutma: İngilizcede PORT ve LEFT ikisi de 4 harfli! İskele = Sol! 🐦",
                                XpReward = 15
                            },
                            new()
                            {
                                QuestionText = "Teknenin su altında bulunan ve devrilmesini önleyen ağır yüzgecine ne denir?",
                                Options = new() { "Direk (Mast)", "Salma (Keel)", "Bumba (Boom)", "İskota (Sheet)" },
                                CorrectOption = "Salma (Keel)",
                                ExplanationAnalogy = "Salma, hacıyatmaz oyuncağının altındaki ağırlık gibidir; tekneyi hep dik tutar! ⚖️",
                                XpReward = 15
                            },
                            new()
                            {
                                QuestionText = "Teknenin en ön ucuna ve en arka ucuna sırasıyla ne ad verilir?",
                                Options = new() { "Pruva (Ön) ve Pupa (Arka)", "İskele ve Sancak", "Orsa ve Apaz", "Direk ve Bumba" },
                                CorrectOption = "Pruva (Ön) ve Pupa (Arka)",
                                ExplanationAnalogy = "Pruva burnumuz, Pupa kuyruğumuz! 'Pruva neta' önün açık olsun demektir! ⛵",
                                XpReward = 15
                            }
                        }
                    },
                    // Island 2 (Index 1): Wind Directions
                    new()
                    {
                        Title = "Ada 2: Rüzgar & Seyirler",
                        ContentTitle = "Rüzgarı Okumak ve Seyir Yönleri",
                        ContentEmoji = "🌬️",
                        KeyTakeaway = "Tam rüzgara karşı gidilmez (Kör Nokta). Apaz (90°) en kolay ve hızlı seyirdir!",
                        ContentMarkdown = "Yelkenliler doğrudan rüzgarın içine doğru gidemezler. Burnunu tam rüzgara çevirirsen yelken bayrak gibi çırpınır ve <b>Kör Nokta (In Irons)</b> içinde durursun.<br/><br/>Rüzgarın geldiği açıya göre 3 temel seyir vardır:<ul><li><b>Orsa (Close Hauled — ~45°)</b>: Rüzgara çıkabileceğin en dar açı. Yelkenler <b>sonuna kadar sıkı</b> çekilir!</li><li><b>Apaz (Beam Reach — 90°)</b>: Rüzgarı tam yandan almak. En hızlı ve keyifli seyirdir! Yelkenler <b>yarıya kadar</b> açılır.</li><li><b>Pupa (Running — 180°)</b>: Rüzgar tam arkadan iter. Yelkenler <b>sonuna kadar</b> dışarı salınır.</li></ul>",
                        Questions = new List<LessonQuestion>
                        {
                            new()
                            {
                                QuestionText = "Yelkenlinin burnunu doğrudan rüzgarın geldiği yöne çevirirsen ne olur?",
                                Options = new() { "Maksimum hıza ulaşırsın", "Yelkenler çırpınır ve 'Kör Nokta'da (In Irons) durursun", "Tekne geri geri yarışır", "Rüzgar durur" },
                                CorrectOption = "Yelkenler çırpınır ve 'Kör Nokta'da (In Irons) durursun",
                                ExplanationAnalogy = "Buz kaydırağını yürüyerek yukarı çıkmaya çalışmak gibi! 45° açı verip rüzgarı yakala! 🌬️",
                                XpReward = 15
                            },
                            new()
                            {
                                QuestionText = "Rüzgarın teknenin tam yanından (90°) estiği en kolay ve hızlı seyir hangisidir?",
                                Options = new() { "Orsa (Close Hauled)", "Apaz (Beam Reach)", "Pupa (Running)", "Kör Nokta" },
                                CorrectOption = "Apaz (Beam Reach)",
                                ExplanationAnalogy = "Apaz seyrinde yelken uçak kanadı gibi çalışır ve seni uçurur! ✈️⛵",
                                XpReward = 15
                            },
                            new()
                            {
                                QuestionText = "Rüzgarı tam arkadan alırken (Pupa) yelkenler nasıl ayarlanmalıdır?",
                                Options = new() { "Sonuna kadar içeri çekilmeli", "Sonuna kadar dışarı salınmalı", "Tamamen indirilmeli", "Sadece direğe bağlanmalı" },
                                CorrectOption = "Sonuna kadar dışarı salınmalı",
                                ExplanationAnalogy = "Rüzgar arkadan itiyor — yelkeni kocaman bir paraşüt gibi aç ki tüm rüzgarı yakala! 🪂",
                                XpReward = 15
                            }
                        }
                    },
                    // Island 3 (Index 2): Essential Knots
                    new()
                    {
                        Title = "Ada 3: Denizci Bağları",
                        ContentTitle = "Her Denizcinin 4 Altın Bağı",
                        ContentEmoji = "🪢",
                        KeyTakeaway = "Sekizli durdurur, Camadan birleştirir, İzbarço kasa yapar, Koçboynuzu iskeleye bağlar!",
                        ContentMarkdown = "Teknedeki iplere <b>halat</b> veya <b>iskota</b> denir. İyi bir denizci düğümü hem çok sağlamdır hem de işi bitince kolayca çözülür:<br/><br/><ul><li><b>Sekizli Bağı (Figure-Eight)</b>: Halatın ucuna atılan durdurucu düğümdür; makaradan kaçmasını önler.</li><li><b>Camadan Bağı (Reef/Square Knot)</b>: Aynı kalınlıktaki iki halatı ekler. ('Sağ solun üstüne, sol sağın üstüne')</li><li><b>İzbarço Bağı (Bowline)</b>: Düğümlerin kralı! Kaymayan, sıkışmayan sağlam bir halka (kasa) oluşturur.</li><li><b>Koçboynuzu Bağı (Cleat Hitch)</b>: Tekneyi iskeledeki metal babaya 8 çizerek sabitler.</li></ul>",
                        Questions = new List<LessonQuestion>
                        {
                            new()
                            {
                                QuestionText = "Halatın makaradan kayıp kaçmasını önlemek için ucuna atılan durdurucu bağ hangisidir?",
                                Options = new() { "Camadan Bağı", "Sekizli Bağı", "İzbarço Bağı", "Koçboynuzu Bağı" },
                                CorrectOption = "Sekizli Bağı",
                                ExplanationAnalogy = "8 rakamı şeklindeki kalın düğüm makaranın deliğinden geçemez, halatı güvende tutar! 🪢",
                                XpReward = 15
                            },
                            new()
                            {
                                QuestionText = "'Düğümlerin Kralı' olarak bilinen, kaymayan halka yapan ve yük altında sıkışmayan bağ hangisidir?",
                                Options = new() { "İzbarço Bağı (Bowline)", "Sekizli Bağı", "Kördüğüm", "Camadan Bağı" },
                                CorrectOption = "İzbarço Bağı (Bowline)",
                                ExplanationAnalogy = "Tavşan delikten çıkar, ağacın etrafından dolanır, deliğe geri girer — işte İzbarço! 🐇",
                                XpReward = 15
                            },
                            new()
                            {
                                QuestionText = "Tekneyi iskeledeki T şeklindeki koçboynuzuna bağlarken halat hangi şekli çizerek sarılır?",
                                Options = new() { "8 (Sekiz) çizerek", "Sadece tek düğüm atarak", "Daire çizerek", "Üçgen yaparak" },
                                CorrectOption = "8 (Sekiz) çizerek",
                                ExplanationAnalogy = "Koçboynuzu etrafında 8 çizip son turda kilitlemek hem tonlarca yükü tutar hem saniyede çözülür! ⚓",
                                XpReward = 15
                            }
                        }
                    },
                    // Island 4 (Index 3): Steering & Safety
                    new()
                    {
                        Title = "Ada 4: Dümen & Güvenlik",
                        ContentTitle = "Güvertede Güvenlik Altın Kuralları",
                        ContentEmoji = "🦺",
                        KeyTakeaway = "Tek el kendin için, tek el tekne için! Can yeleğini giy ve bumbaya dikkat et!",
                        ContentMarkdown = "Deniz harikadır ama saygı ister. İşte tüm usta kaptanların uyduğu kurallar:<br/><br/><ul><li><b>Can Yeleği (PFD)</b>: Çocuklar ve acemiler güvertede her zaman, sert havada ise herkes can yeleği giyer.</li><li><b>Bumbaya Dikkat!</b>: Dönüşlerde bumba bir taraftan diğerine hızla geçer. 'Bumba geliyor!' uyarısında başını eğ.</li><li><b>Bir El Tekne İçin, Bir El Kendin İçin</b>: Güvertede yürürken daima sabit bir yere tutun.</li><li><b>Denize Adam Düştü (MOB)</b>: Hemen 'DENİZE ADAM DÜŞTÜ!' diye bağır, can simidi at ve bir kişi gözünü sudaki kişiden <b>asla</b> ayırmadan parmağıyla işaret etsin!</li></ul>",
                        Questions = new List<LessonQuestion>
                        {
                            new()
                            {
                                QuestionText = "Ana yelkenin altında bulunan ve dönüşlerde başımızı korumamız gereken ağır yatay boru nedir?",
                                Options = new() { "Direk (Mast)", "Bumba (Boom)", "Salma (Keel)", "Pruva (Bow)" },
                                CorrectOption = "Bumba (Boom)",
                                ExplanationAnalogy = "Başınıza değerse 'BUM!' diye ses çıkarır — dönüşlerde eğilmeyi asla unutma! 💥",
                                XpReward = 15
                            },
                            new()
                            {
                                QuestionText = "Biri denize düştüğünde (MOB) mürettebattan bir kişinin yapması gereken en kritik görev nedir?",
                                Options = new() { "Gözünü sudaki kişiden hiç ayırmadan sürekli parmağıyla göstermek", "Kamaraya inip havlu aramak", "Motoru kapatmak", "Sosyal medyada paylaşmak" },
                                CorrectOption = "Gözünü sudaki kişiden hiç ayırmadan sürekli parmağıyla göstermek",
                                ExplanationAnalogy = "Dalgalar arasında bir başı gözden kaçırmak saniyeler sürer! İşaretçi kişi gözünü asla ayırmaz! 👀",
                                XpReward = 15
                            },
                            new()
                            {
                                QuestionText = "Teknede hareket halindeyken 'Bir el tekne için, bir el kendin için' kuralı ne anlama gelir?",
                                Options = new() { "Daima bir elinle tekneye sıkıca tutun", "Aynı anda iki halat çek", "Tek elle yüz", "İki dümen kullan" },
                                CorrectOption = "Daima bir elinle tekneye sıkıca tutun",
                                ExplanationAnalogy = "Ani bir dalga geldiğinde dengeni kaybetmemek için bir elin hep vardevelada veya tutamakta olsun! 🤝",
                                XpReward = 15
                            }
                        }
                    },
                    // Island 5 (Index 4): COLREGs Rules of the Road
                    new()
                    {
                        Title = "Ada 5: Geçiş Üstünlüğü",
                        ContentTitle = "Denizde Trafik Kuralları (COLREGs)",
                        ContentEmoji = "🧭",
                        KeyTakeaway = "Sancak Kontra > İskele Kontra | Rüzgar Altı > Rüzgar Üstü | Yelkenli > Motorlu!",
                        ContentMarkdown = "Denizde trafik ışığı yok ama tüm dünyada geçerli çok basit 3 öncelik kuralı var:<br/><br/><ul><li><b>1. Sancak Kontra Önceliklidir</b>: İki yelkenli farklı taraftan rüzgar alıyorsa, rüzgarı <b>sağından (sancak)</b> alan tekne (bumbası solda) geçiş üstünlüğüne sahiptir!</li><li><b>2. Rüzgar Altı Önceliklidir</b>: İki yelkenli aynı taraftan rüzgar alıyorsa, rüzgardan <b>daha uzakta (rüzgar altı / leeward)</b> olan tekne önceliklidir; rüzgar üstündeki yol verir!</li><li><b>3. Yelkenli vs Motorlu</b>: Motorlu tekneler genellikle yelken altında giden teknelere yol verir (dev ticari gemiler ve dar kanallar hariç!).</li><li><b>4. Yetişen Tekne Yol Verir</b>: Arkadan gelip başka bir tekneyi geçen tekne daima yol vermek zorundadır.</li></ul>",
                        Questions = new List<LessonQuestion>
                        {
                            new()
                            {
                                QuestionText = "İki yelkenli farklı kontralarda çatışma rotasında ilerliyor. Hangisi yolunu korur (önceliklidir)?",
                                Options = new() { "Sancak kontra (rüzgarı sağdan alan)", "İskele kontra (rüzgarı soldan alan)", "Kırmızı tekne", "Daha yeni olan tekne" },
                                CorrectOption = "Sancak kontra (rüzgarı sağdan alan)",
                                ExplanationAnalogy = "Karada sağdan gelene yol verilir; denizde rüzgarı sağından (sancaktan) alan kraldır! 👑",
                                XpReward = 20
                            },
                            new()
                            {
                                QuestionText = "Aynı kontrada (rüzgar aynı yandan) yan yana giden iki yelkenliden hangisi yol vermelidir?",
                                Options = new() { "Rüzgar üstündeki (windward) tekne", "Rüzgar altındaki (leeward) tekne", "Her ikisi de durmalı", "Yelkeni büyük olan" },
                                CorrectOption = "Rüzgar üstündeki (windward) tekne",
                                ExplanationAnalogy = "Rüzgar üstündeki teknenin manevra alanı ve temiz rüzgarı vardır, bu yüzden rüzgar altındakine yol verir! 🌬️",
                                XpReward = 20
                            },
                            new()
                            {
                                QuestionText = "Açık denizde bir motorlu yat ile sadece yelkenle giden bir tekne karşılaşırsa kim yol verir?",
                                Options = new() { "Motorlu yat yelkenliye yol verir", "Yelkenli motorluya yol verir", "Korna çalan geçer", "Hızlı olan geçer" },
                                CorrectOption = "Motorlu yat yelkenliye yol verir",
                                ExplanationAnalogy = "Motorlu tekne istediği her yöne kolayca dönebilir, yelkenli ise rüzgara bağlıdır! (Tabii dev tankerlerden her zaman uzak dur!) ⛵",
                                XpReward = 20
                            }
                        }
                    },
                    // Island 6 (Index 5): Tacking & Jibing
                    new()
                    {
                        Title = "Ada 6: Tramola & Kavança",
                        ContentTitle = "Yelkenliyle Dönüş Sanatı",
                        ContentEmoji = "🔄",
                        KeyTakeaway = "Tramola = Burnu rüzgardan geçirmek (güvenli). Kavança = Kıçı rüzgardan geçirmek (bumbaya dikkat!).",
                        ContentMarkdown = "Rüzgara karşı doğrudan gidemediğimiz için zikzak çizerek ilerleriz! İşte iki temel dönüş:<br/><br/><ul><li><b>Tramola (Tacking)</b>: Teknenin <b>burnunu (pruva)</b> rüzgarın içinden geçirerek yön değiştirmek. Yelken kısa süre çırpınır ve nazikçe diğer tarafa geçer. 'Tramola hazır!' — 'Alabanda tramola!' komutlarıyla yapılır.</li><li><b>Kavança (Jibing)</b>: Pupa giderken teknenin <b>kıçını (pupa)</b> rüzgardan geçirmek. Yelken rüzgar dolu olduğu için bumba hızla karşıya geçer! Bu yüzden kavança öncesi ana yelken iskotası ortaya çekilerek bumbanın savrulması kontrol edilir.</li></ul>",
                        Questions = new List<LessonQuestion>
                        {
                            new()
                            {
                                QuestionText = "Teknenin burnunu (pruvasını) rüzgarın içinden geçirerek diğer kontraya dönmeye ne ad verilir?",
                                Options = new() { "Tramola (Tacking)", "Kavança (Jibing)", "Demirleme", "Pupa" },
                                CorrectOption = "Tramola (Tacking)",
                                ExplanationAnalogy = "Tramola zikzak yaparak rüzgara karşı tepeye tırmanmaktır — burun rüzgarı yarar geçer! 🔄",
                                XpReward = 20
                            },
                            new()
                            {
                                QuestionText = "Kavança (Jibe) yaparken neden ekstra dikkatli olunmalıdır?",
                                Options = new() { "Bumba rüzgarın gücüyle bir yandan diğerine çok hızlı savrulabilir", "Tekne aniden batar", "Dümen kilitlenir", "Rüzgar tersine döner" },
                                CorrectOption = "Bumba rüzgarın gücüyle bir yandan diğerine çok hızlı savrulabilir",
                                ExplanationAnalogy = "Kontrolsüz kavançada bumba dev bir beyzbol sopası gibi savrulur! Önce iskotayı ortaya topla! 🏏",
                                XpReward = 20
                            },
                            new()
                            {
                                QuestionText = "Rüzgarın geldiği yöndeki bir adaya yelkenle ulaşmak için hangi tekniği kullanırsın?",
                                Options = new() { "Orsa seyrinde tramolalar atarak zikzak çizmek", "Burnu tam rüzgara çevirip beklemek", "Pupa gitmek", "Yelkenleri indirmek" },
                                CorrectOption = "Orsa seyrinde tramolalar atarak zikzak çizmek",
                                ExplanationAnalogy = "Tıpkı dik bir dağı virajlı yollardan tırmanmak gibi, 45° açılarla zikzak çizerek hedefe ulaşırız! ⛰️",
                                XpReward = 20
                            }
                        }
                    },
                    // Island 7 (Index 6): Weather & Beaufort Scale
                    new()
                    {
                        Title = "Ada 7: Hava & Beaufort",
                        ContentTitle = "Rüzgarı ve Bulutları Okumak",
                        ContentEmoji = "⛅",
                        KeyTakeaway = "Denizdeki koyu lekeler sağanaktır! Rüzgar sertleşince 'Camadan Vur' (yelkeni küçült).",
                        ContentMarkdown = "Usta kaptanlar sadece uygulamaya değil gökyüzüne ve denizin rengine de bakar:<br/><br/><ul><li><b>Knot (Deniz Mili/Saat)</b>: Rüzgar ve tekne hızı birimidir. 1 Knot ≈ 1.85 km/saat.</li><li><b>Beaufort Ölçeği</b>: 0 (Süt liman) ile 12 (Kasırga) arası ölçek. Yeni başlayanlar için <b>2-4 Beaufort (6-16 Knot)</b> en keyifli yelken havasıdır!</li><li><b>Sağanak (Gust) Belirtisi</b>: Su yüzeyinde hızla yaklaşan <b>koyu renkli, kırışık lekeler</b> ani rüzgar artışı demektir.</li><li><b>Camadan Vurmak (Reefing)</b>: Rüzgar çok arttığında yelkenin alanını küçültmek. Altın kural: <i>'Acaba camadan vursam mı?' diye düşündüğün an, vurma zamanıdır!</i></li><li><b>Türkiye Rüzgarları</b>: <b>Poyraz</b> (Kuzeydoğu — serin ve sert), <b>Lodos</b> (Güneybatı — ılık ve dalgalı), <b>Meltem</b> (Yazın öğleden sonra esen keyifli rüzgar).</li></ul>",
                        Questions = new List<LessonQuestion>
                        {
                            new()
                            {
                                QuestionText = "Deniz yüzeyinde sana doğru yaklaşan koyu renkli ve kırışık su lekesi neyin habercisidir?",
                                Options = new() { "Sağanak (ani rüzgar artışı)", "Sığ kayalık", "Rüzgarın tamamen biteceği", "Suyun ısındığı" },
                                CorrectOption = "Sağanak (ani rüzgar artışı)",
                                ExplanationAnalogy = "Suyun üzerindeki o koyu gölge rüzgarın ayak izleridir! Sağanak gelmeden iskotaya hazır ol! 💨",
                                XpReward = 20
                            },
                            new()
                            {
                                QuestionText = "Rüzgar çok şiddetlendiğinde yelken alanını küçültme işlemine ne denir?",
                                Options = new() { "Camadan Vurmak (Reefing)", "Tramola Atmak", "Pupa Gitmek", "İskota Bırakmak" },
                                CorrectOption = "Camadan Vurmak (Reefing)",
                                ExplanationAnalogy = "Fırtınada büyük şemsiye yerine küçük şemsiye açmak gibi — kontrol sende kalır! ☂️",
                                XpReward = 20
                            },
                            new()
                            {
                                QuestionText = "Yeni başlayan bir yelkenci için en ideal rüzgar aralığı hangisidir?",
                                Options = new() { "8 - 15 Knot (3-4 Beaufort)", "0 Knot (Tam durgun)", "35 - 45 Knot (8 Beaufort)", "60+ Knot (Kasırga)" },
                                CorrectOption = "8 - 15 Knot (3-4 Beaufort)",
                                ExplanationAnalogy = "8-15 Knot hem yelkenleri güzelce doldurur hem de tekneyi sakin ve güvenli tutar! 🌤️",
                                XpReward = 20
                            }
                        }
                    },
                    // Island 8 (Index 7): Buoys, Lights & Anchoring
                    new()
                    {
                        Title = "Ada 8: Fenerler & Demirleme",
                        ContentTitle = "Şamandıralar, Gece Fenerleri ve Demir",
                        ContentEmoji = "⚓",
                        KeyTakeaway = "İskele = Kırmızı, Sancak = Yeşil, Pupa = Beyaz. Sakin havada 5:1 kaloma ile demir at!",
                        ContentMarkdown = "Artık limana girip koylarda gecelemeye hazırsın Kaptan!<br/><br/><ul><li><b>Gece Seyir Fenerleri</b>: İskele (sol) = <b>Kırmızı</b>, Sancak (sağ) = <b>Yeşil</b>, Pupa (arka) = <b>Beyaz</b>. Gece başka bir teknenin sadece kırmızı ışığını görüyorsan onun sol yanını görüyorsun demektir!</li><li><b>IALA-A Şamandıraları (Avrupa & Türkiye)</b>: Limana <b>girerken</b> <b>Kırmızı</b> şamandıralar iskelede (solda), <b>Yeşil</b> şamandıralar sancakta (sağda) bırakılır!</li><li><b>Demirleme (Anchoring)</b>: Rüzgara karşı burnunu çevirip dur, demiri indir ve sakin havada derinliğin en az <b>4-5 katı</b> (5:1 kaloma) zincir/halat bırak. Sonra hafifçe geri vitesle demirin tuttuğunu test et!</li></ul>",
                        Questions = new List<LessonQuestion>
                        {
                            new()
                            {
                                QuestionText = "Türkiye ve Avrupa sularında (IALA-A) bir limana GİRERKEN kırmızı şamandıra hangi tarafında kalmalıdır?",
                                Options = new() { "İskele (Sol) tarafında", "Sancak (Sağ) tarafında", "Tam arkanda", "Üzerinden geçilir" },
                                CorrectOption = "İskele (Sol) tarafında",
                                ExplanationAnalogy = "Avrupa ve Türkiye'de limana girerken kendi kırmızı iskele fenerini kırmızı şamandırayla eşleştir! 🔴=🔴",
                                XpReward = 25
                            },
                            new()
                            {
                                QuestionText = "4 metre derinlikteki sakin bir koyda 5:1 kaloma kuralıyla kaç metre zincir/halat bırakmalısın?",
                                Options = new() { "4 metre", "8 metre", "20 metre", "1 metre" },
                                CorrectOption = "20 metre",
                                ExplanationAnalogy = "4 metre x 5 = 20 metre! Uzun zincir demiri yatay çeker ve kumun içine saplanmasını sağlar! ⚓",
                                XpReward = 25
                            },
                            new()
                            {
                                QuestionText = "Gece karanlıkta başka bir teknenin hem KIRMIZI hem YEŞİL fenerini aynı anda görüyorsan ne anlama gelir?",
                                Options = new() { "Tekne doğrudan sana doğru geliyor!", "Tekne senden uzaklaşıyor", "Tekne demirlemiş duruyor", "Tekne balık tutuyor" },
                                CorrectOption = "Tekne doğrudan sana doğru geliyor!",
                                ExplanationAnalogy = "İki yan ışığı birden görüyorsan pruvası tam sana bakıyor demektir — hemen çarpışmayı önleyecek manevra yap! 🚨",
                                XpReward = 25
                            }
                        }
                    }
                };
            }
            else
            {
                return new List<LessonData>
                {
                    // Island 1 (Index 0)
                    new()
                    {
                        Title = "Island 1: Boat Basics",
                        ContentTitle = "Parts of a Sailboat",
                        ContentEmoji = "⛵",
                        KeyTakeaway = "PORT = Left (both 4 letters!), STARBOARD = Right. BOW = Front, STERN = Back!",
                        ContentMarkdown = "Welcome aboard, Captain! Let's learn the core parts of our vessel:<br/><br/><ul><li><b>The Hull</b>: The floating body of the boat.</li><li><b>The Mast</b>: The tall vertical pole holding up the sails.</li><li><b>The Boom</b>: The horizontal spar at the bottom of the mainsail.</li><li><b>The Keel</b>: The heavy underwater fin that stops the boat from tipping over!</li><li><b>The Helm</b>: The tiller or wheel connected to the rudder for steering.</li></ul><br/><b>Port & Starboard:</b><br/>When facing the front (<b>Bow</b>):<ul><li><b>PORT</b>: The <b>Left</b> side (Red light).</li><li><b>STARBOARD</b>: The <b>Right</b> side (Green light).</li></ul>",
                        Questions = new List<LessonQuestion>
                        {
                            new()
                            {
                                QuestionText = "Which side of the boat is the 'PORT' side when facing forward?",
                                Options = new() { "Left Side", "Right Side", "Front Side", "Back Side" },
                                CorrectOption = "Left Side",
                                ExplanationAnalogy = "PORT and LEFT both have 4 letters! Easy-peasy! 🐦",
                                XpReward = 15
                            },
                            new()
                            {
                                QuestionText = "What heavy underwater fin keeps the sailboat balanced and stops it from tipping over?",
                                Options = new() { "The Mast", "The Keel", "The Boom", "The Sheet" },
                                CorrectOption = "The Keel",
                                ExplanationAnalogy = "The keel works like the weight at the bottom of a Weeble toy—it keeps you upright! ⚖️",
                                XpReward = 15
                            },
                            new()
                            {
                                QuestionText = "What are the front and back ends of a boat called?",
                                Options = new() { "Bow (Front) and Stern (Back)", "Port and Starboard", "Tack and Jibe", "Mast and Boom" },
                                CorrectOption = "Bow (Front) and Stern (Back)",
                                ExplanationAnalogy = "You take a 'bow' in the front, and sit in the 'stern' at the back! ⛵",
                                XpReward = 15
                            }
                        }
                    },
                    // Island 2 (Index 1)
                    new()
                    {
                        Title = "Island 2: Wind & Points of Sail",
                        ContentTitle = "Understanding the Wind Window",
                        ContentEmoji = "🌬️",
                        KeyTakeaway = "Never point straight into the wind (In Irons). Beam Reach (90°) is fastest & easiest!",
                        ContentMarkdown = "Sailboats cannot sail straight into the wind—doing so puts you <b>In Irons</b> with flapping sails.<br/><br/>Instead, we sail at angles to the wind:<ul><li><b>Close Hauled (~45°)</b>: Sailing as close to the wind as possible. Pull sails <b>in tight</b>!</li><li><b>Beam Reach (90°)</b>: Wind blows across the side. Fastest and easiest point of sail! Sails <b>halfway out</b>.</li><li><b>Running (180°)</b>: Wind pushes from straight behind. Let sails <b>all the way out</b>.</li></ul>",
                        Questions = new List<LessonQuestion>
                        {
                            new()
                            {
                                QuestionText = "What happens if you steer your sailboat directly into the wind?",
                                Options = new() { "Maximum speed", "You stall 'In Irons' with flapping sails", "The boat flies", "The wind stops" },
                                CorrectOption = "You stall 'In Irons' with flapping sails",
                                ExplanationAnalogy = "Sailing straight into the wind is like walking up a glass slide—angle 45° to grab traction! 🌬️",
                                XpReward = 15
                            },
                            new()
                            {
                                QuestionText = "Which point of sail has the wind blowing at 90° across the side and is the fastest and easiest?",
                                Options = new() { "Close Hauled", "Beam Reach", "Running", "In Irons" },
                                CorrectOption = "Beam Reach",
                                ExplanationAnalogy = "A 'Beam' is the side of the boat—your sail acts like an airplane wing on a Beam Reach! ✈️⛵",
                                XpReward = 15
                            },
                            new()
                            {
                                QuestionText = "When Running directly downwind (180°), how should your mainsail be trimmed?",
                                Options = new() { "Pulled in tight", "Let all the way out", "Taken down", "Tied to the bow" },
                                CorrectOption = "Let all the way out",
                                ExplanationAnalogy = "Open the sail wide like a parachute so the wind pushes you forward! 🪂",
                                XpReward = 15
                            }
                        }
                    },
                    // Island 3 (Index 2)
                    new()
                    {
                        Title = "Island 3: Essential Knots",
                        ContentTitle = "The 4 Golden Sailing Knots",
                        ContentEmoji = "🪢",
                        KeyTakeaway = "Figure-8 stops, Reef joins, Bowline loops, Cleat Hitch secures to docks!",
                        ContentMarkdown = "Ropes on boats are called <b>lines</b>. Great sailing knots hold tight under load yet untie in seconds:<br/><br/><ul><li><b>Figure-Eight Knot</b>: A stopper knot at the end of a line so it won't slip through pulleys.</li><li><b>Reef (Square) Knot</b>: Joins two equal lines together ('Right over left, left over right').</li><li><b>Bowline</b>: The 'King of Knots'! Makes a secure, non-slipping loop that never jams.</li><li><b>Cleat Hitch</b>: Secures dock lines in a figure-8 pattern around a harbor cleat.</li></ul>",
                        Questions = new List<LessonQuestion>
                        {
                            new()
                            {
                                QuestionText = "Which stopper knot keeps a line from slipping through a pulley?",
                                Options = new() { "Square Knot", "Figure-Eight Knot", "Bowline", "Cleat Hitch" },
                                CorrectOption = "Figure-Eight Knot",
                                ExplanationAnalogy = "Shaped like the number 8, it creates a chunky stopper at the rope's tip! 🪢",
                                XpReward = 15
                            },
                            new()
                            {
                                QuestionText = "Which knot is called the 'King of Knots' for creating a non-slip loop that stays easy to untie?",
                                Options = new() { "Bowline", "Figure-Eight", "Granny Knot", "Reef Knot" },
                                CorrectOption = "Bowline",
                                ExplanationAnalogy = "The rabbit comes out of the hole, runs around the tree, and dives back in—that's the Bowline! 🐇",
                                XpReward = 15
                            },
                            new()
                            {
                                QuestionText = "What shape do you trace with the rope when tying a Cleat Hitch on a dock?",
                                Options = new() { "Figure-8 wraps", "A single knot", "Circles only", "A triangle" },
                                CorrectOption = "Figure-8 wraps",
                                ExplanationAnalogy = "Figure-8 wraps with a locking hitch hold tons of tension and release instantly! ⚓",
                                XpReward = 15
                            }
                        }
                    },
                    // Island 4 (Index 3)
                    new()
                    {
                        Title = "Island 4: Helm & Safety",
                        ContentTitle = "Golden Rules of Deck Safety",
                        ContentEmoji = "🦺",
                        KeyTakeaway = "One hand for the boat, one hand for yourself! Wear your PFD and duck the boom!",
                        ContentMarkdown = "Sailing is pure joy when everyone stays safe:<br/><br/><ul><li><b>Wear a Lifejacket (PFD)</b>: Always wear a certified lifejacket on deck as a beginner or in choppy seas.</li><li><b>Watch the Boom</b>: The heavy horizontal spar swings across during turns. Duck low!</li><li><b>One Hand for the Boat</b>: Always keep one hand holding a rail or grab handle while moving on deck.</li><li><b>Man Overboard (MOB)</b>: Shout 'MAN OVERBOARD!', toss a floating cushion/ring, and assign ONE spotter to point continuously without ever looking away!</li></ul>",
                        Questions = new List<LessonQuestion>
                        {
                            new()
                            {
                                QuestionText = "What heavy horizontal spar under the mainsail swings across during turns?",
                                Options = new() { "The Mast", "The Boom", "The Keel", "The Bow" },
                                CorrectOption = "The Boom",
                                ExplanationAnalogy = "It's called the 'Boom' because that's the sound it makes if you forget to duck! 💥",
                                XpReward = 15
                            },
                            new()
                            {
                                QuestionText = "If someone falls overboard (MOB), what is the spotter's #1 job?",
                                Options = new() { "Point continuously at the person and never take eyes off them", "Go below deck for towels", "Turn off the engine", "Take a video" },
                                CorrectOption = "Point continuously at the person and never take eyes off them",
                                ExplanationAnalogy = "Waves hide a swimmer in seconds—a dedicated spotter keeps them in sight until rescue! 👀",
                                XpReward = 15
                            },
                            new()
                            {
                                QuestionText = "What does 'One hand for the boat, one hand for yourself' mean?",
                                Options = new() { "Always hold onto the boat with one hand while moving", "Pull two ropes at once", "Swim one-handed", "Use two rudders" },
                                CorrectOption = "Always hold onto the boat with one hand while moving",
                                ExplanationAnalogy = "If an unexpected wake rocks the boat, your grip keeps you safely aboard! 🤝",
                                XpReward = 15
                            }
                        }
                    },
                    // Island 5 (Index 4)
                    new()
                    {
                        Title = "Island 5: Rules of the Road",
                        ContentTitle = "Maritime Right of Way (COLREGs)",
                        ContentEmoji = "🧭",
                        KeyTakeaway = "Starboard > Port | Leeward > Windward | Sail > Power (except huge ships)!",
                        ContentMarkdown = "There are no traffic lights at sea, just 4 crystal-clear global rules:<br/><br/><ul><li><b>1. Starboard Over Port</b>: If two sailboats have wind on opposite sides, the boat on <b>Starboard Tack</b> (wind coming over right side) has right of way!</li><li><b>2. Leeward Over Windward</b>: On the same tack, the <b>Leeward</b> (downwind) boat stands on; the Windward boat gives way!</li><li><b>3. Sail Over Power</b>: Powerboats generally give way to boats under sail (always stay clear of huge commercial ships!).</li><li><b>4. Overtaking Boat Gives Way</b>: Any vessel catching up from behind must keep clear.</li></ul>",
                        Questions = new List<LessonQuestion>
                        {
                            new()
                            {
                                QuestionText = "Two sailboats approach on opposite tacks. Which boat has the right of way?",
                                Options = new() { "Starboard tack (wind on right)", "Port tack (wind on left)", "The red boat", "The newer boat" },
                                CorrectOption = "Starboard tack (wind on right)",
                                ExplanationAnalogy = "Starboard is king! Remember: 'Port gives way to Starboard!' 👑",
                                XpReward = 20
                            },
                            new()
                            {
                                QuestionText = "When two sailboats are on the SAME tack, which boat must give way?",
                                Options = new() { "The Windward (upwind) boat", "The Leeward (downwind) boat", "Both must stop", "The bigger sail" },
                                CorrectOption = "The Windward (upwind) boat",
                                ExplanationAnalogy = "The windward boat gets first crack at the wind and has more room to steer away! 🌬️",
                                XpReward = 20
                            },
                            new()
                            {
                                QuestionText = "In open water, when a powerboat and a sailboat under sail meet, who normally gives way?",
                                Options = new() { "The powerboat gives way", "The sailboat gives way", "Whoever honks first", "The faster boat" },
                                CorrectOption = "The powerboat gives way",
                                ExplanationAnalogy = "Powerboats can steer anywhere effortlessly, while sailboats depend on the wind! ⛵",
                                XpReward = 20
                            }
                        }
                    },
                    // Island 6 (Index 5)
                    new()
                    {
                        Title = "Island 6: Tacking & Jibing",
                        ContentTitle = "Mastering Sailboat Turns",
                        ContentEmoji = "🔄",
                        KeyTakeaway = "Tacking = Bow through wind (gentle). Jibing = Stern through wind (control the boom!).",
                        ContentMarkdown = "Because we can't sail straight upwind, we zig-zag! Here are the two ways to switch sides:<br/><br/><ul><li><b>Tacking (Coming About)</b>: Turning the <b>bow</b> through the wind. Sails briefly luff and gently swing to the new side. Shout 'Ready About!' then 'Helm's A-Lee!'</li><li><b>Jibing</b>: Turning the <b>stern</b> through the wind while going downwind. Because the sail stays full of wind, the boom snaps across fast! Always center the mainsheet first for a controlled jibe and shout 'Jibe-Ho!'</li></ul>",
                        Questions = new List<LessonQuestion>
                        {
                            new()
                            {
                                QuestionText = "Turning the BOW (front) of the sailboat through the wind is called what?",
                                Options = new() { "Tacking", "Jibing", "Anchoring", "Running" },
                                CorrectOption = "Tacking",
                                ExplanationAnalogy = "Tacking is zig-zagging upwind—your nose slices cleanly across the wind! 🔄",
                                XpReward = 20
                            },
                            new()
                            {
                                QuestionText = "Why must you be extra careful when Jibing?",
                                Options = new() { "The boom can swing rapidly across the cockpit with force", "The boat sinks", "The rudder locks", "The wind reverses" },
                                CorrectOption = "The boom can swing rapidly across the cockpit with force",
                                ExplanationAnalogy = "An accidental jibe swings the boom like a giant bat—pull the mainsheet in first! 🏏",
                                XpReward = 20
                            },
                            new()
                            {
                                QuestionText = "How do you sail to an island located directly upwind of you?",
                                Options = new() { "Zig-zag upwind by tacking close-hauled", "Point straight at it and wait", "Run downwind", "Drop the sails" },
                                CorrectOption = "Zig-zag upwind by tacking close-hauled",
                                ExplanationAnalogy = "Just like switchbacks climbing a mountain, 45° tacks carry you straight to your upwind goal! ⛰️",
                                XpReward = 20
                            }
                        }
                    },
                    // Island 7 (Index 6)
                    new()
                    {
                        Title = "Island 7: Weather & Beaufort",
                        ContentTitle = "Reading Wind, Gusts & Reefing",
                        ContentEmoji = "⛅",
                        KeyTakeaway = "Dark ripples on water = incoming gust! If you wonder if you should reef, REEF NOW!",
                        ContentMarkdown = "Great sailors read both the sky and the water surface:<br/><br/><ul><li><b>Knots</b>: Nautical speed unit (1 Knot ≈ 1.85 km/h).</li><li><b>Beaufort Scale</b>: Rates wind from 0 (glass calm) to 12 (hurricane). Ideal beginner breeze is <b>Force 3–4 (8–15 Knots)</b>!</li><li><b>Spotting Gusts</b>: Look upwind for <b>dark, ruffled patches</b> racing across the water—that's a gust arriving!</li><li><b>Reefing</b>: Reducing sail size in strong wind. Golden proverb: <i>'The moment you first wonder if you should reef, it's time to reef!'</i></li></ul>",
                        Questions = new List<LessonQuestion>
                        {
                            new()
                            {
                                QuestionText = "A dark, ruffled patch moving across the water toward your boat signals what?",
                                Options = new() { "An approaching wind gust", "Shallow rocks", "Dead calm ahead", "Warm currents" },
                                CorrectOption = "An approaching wind gust",
                                ExplanationAnalogy = "Dark ripples are the wind's footprints on the sea—get ready to ease the sheet! 💨",
                                XpReward = 20
                            },
                            new()
                            {
                                QuestionText = "What is the nautical term for making your sail smaller when wind gets strong?",
                                Options = new() { "Reefing", "Tacking", "Running", "Luffing" },
                                CorrectOption = "Reefing",
                                ExplanationAnalogy = "Like switching to a compact umbrella in a squall—reefing keeps you fast and in control! ☂️",
                                XpReward = 20
                            },
                            new()
                            {
                                QuestionText = "Which wind range is ideal for a relaxed beginner sailing session?",
                                Options = new() { "8 - 15 Knots (Force 3-4)", "0 Knots (Calm)", "35 - 45 Knots (Gale)", "65+ Knots (Hurricane)" },
                                CorrectOption = "8 - 15 Knots (Force 3-4)",
                                ExplanationAnalogy = "8–15 Knots fills the sails smoothly without overpowering the boat! 🌤️",
                                XpReward = 20
                            }
                        }
                    },
                    // Island 8 (Index 7)
                    new()
                    {
                        Title = "Island 8: Buoys & Anchoring",
                        ContentTitle = "Nav Lights, Buoys & Anchoring",
                        ContentEmoji = "⚓",
                        KeyTakeaway = "Port = Red, Starboard = Green, Stern = White. Drop anchor with 5:1 scope!",
                        ContentMarkdown = "Time to master harbors, night lights, and peaceful coves!<br/><br/><ul><li><b>Navigation Lights</b>: Port (left) = <b>Red</b>, Starboard (right) = <b>Green</b>, Stern (back) = <b>White</b>.</li><li><b>IALA-A Buoys (Europe & Med)</b>: Returning from sea, keep <b>Red</b> buoys on your Port (left) and <b>Green</b> on Starboard (right). (Note: In the Americas/IALA-B, it's 'Red, Right, Returning'!)</li><li><b>Anchoring Scope</b>: Point into the wind, stop, lower the anchor, and let out at least <b>5 times the water depth (5:1 scope)</b> in calm weather. Gently reverse to set the anchor!</li></ul>",
                        Questions = new List<LessonQuestion>
                        {
                            new()
                            {
                                QuestionText = "In European & Mediterranean waters (IALA-A), when ENTERING a harbor, which side do you keep Red buoys on?",
                                Options = new() { "Port (Left) side", "Starboard (Right) side", "Behind you", "Sail straight over them" },
                                CorrectOption = "Port (Left) side",
                                ExplanationAnalogy = "In Europe/Med, match your red Port light to the red Port buoy on harbor entry! 🔴=🔴",
                                XpReward = 25
                            },
                            new()
                            {
                                QuestionText = "In a calm 4-meter deep cove, how much anchor rode should you let out using the 5:1 scope rule?",
                                Options = new() { "4 meters", "8 meters", "20 meters", "1 meter" },
                                CorrectOption = "20 meters",
                                ExplanationAnalogy = "4 meters × 5 = 20 meters! Long horizontal pull digs the anchor firmly into the seabed! ⚓",
                                XpReward = 25
                            },
                            new()
                            {
                                QuestionText = "At night, if you see BOTH a Red and a Green navigation light on another boat at once, what does it mean?",
                                Options = new() { "The boat is heading straight toward you!", "It is moving away", "It is anchored", "It is fishing" },
                                CorrectOption = "The boat is heading straight toward you!",
                                ExplanationAnalogy = "Seeing both sidelights means its bow is pointed right at you—take early collision avoidance action! 🚨",
                                XpReward = 25
                            }
                        }
                    }
                };
            }
        }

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
