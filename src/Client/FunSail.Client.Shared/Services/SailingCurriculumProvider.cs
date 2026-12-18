using System.Collections.Generic;

namespace FunSail.Client.Shared.Services
{
    public class LessonSlide
    {
        public string Badge { get; set; } = "";
        public string Title { get; set; } = "";
        public string Emoji { get; set; } = "⛵";
        public string? DiagramKey { get; set; }
        public string BodyHtml { get; set; } = "";
        public string? RookieMistake { get; set; }
        public string? CaptainMove { get; set; }
    }

    public static class SailingCurriculumProvider
    {
        public static List<LessonData> GetLessons(string lang)
        {
            return lang == "tr" ? GetTurkishLessons() : GetEnglishLessons();
        }

        private static List<LessonData> GetTurkishLessons() => new()
        {
            // ==================== ADA 1 ====================
            new()
            {
                Title = "Ada 1: Tekne Temelleri",
                ContentTitle = "Yelkenli Teknenin Bölümleri",
                ContentEmoji = "⛵",
                KeyTakeaway = "İskele = Sol (Kırmızı), Sancak = Sağ (Yeşil). Pruva = Ön, Pupa = Arka. Salma tekneyi dik tutar!",
                Slides = new()
                {
                    new()
                    {
                        Badge = "KART 1 / 3 • GÖRSEL ŞEMA",
                        Title = "Yelkenlini Yakından Tanı",
                        Emoji = "⛵",
                        DiagramKey = "boat-parts",
                        BodyHtml = "<ul><li><b>Gövde (Hull):</b> Teknenin su üstünde yüzen ana yapısı.</li><li><b>Direk (Mast) & Bumba (Boom):</b> Direk dikey durur, bumba ana yelkenin altındaki yatay borudur.</li><li><b>Ana Yelken & Flok:</b> Ana yelken direğin arkasında, üçgen Flok yelkeni ise önündedir.</li><li><b>Salma (Keel):</b> Su altındaki ağır yüzgeç — rüzgar tekneyi yana yatırsa bile devrilmesini önler!</li></ul>"
                    },
                    new()
                    {
                        Badge = "KART 2 / 3 • GERÇEK HAYAT",
                        Title = "Denizde Neden 'Sol / Sağ' Demeyiz?",
                        Emoji = "🧭",
                        BodyHtml = "Teknede yüzünü arkaya döndüğünde 'solun' değişir ve tehlike anında karışıklık çıkar! Bu yüzden tüm dünyada sabit yönler kullanılır:<ul><li><b>Pruva (Bow):</b> Teknenin en ön sivri ucu.</li><li><b>Pupa (Stern):</b> Teknenin en arka kısmı.</li><li><b>İSKELE (Port):</b> Pruvaya bakarken <b>SOL</b> taraf. <i>(İpucu: İngilizce PORT ve LEFT ikisi de 4 harfli!)</i></li><li><b>SANCAK (Starboard):</b> Pruvaya bakarken <b>SAĞ</b> taraf.</li></ul>"
                    },
                    new()
                    {
                        Badge = "KART 3 / 3 • KAPTAN FARKI",
                        Title = "Acemi Hatası vs Kaptan Hareketi",
                        Emoji = "🏆",
                        BodyHtml = "Tekneye ilk kez bindiğinde bu küçük detaya dikkat etmek seni hemen profesyonel gibi gösterir:",
                        RookieMistake = "Kaptan 'İskele halatını çöz!' dediğinde 'Benim solum mu teknenin solu mu?' diye tereddüt etmek.",
                        CaptainMove = "Yüzün nereye dönük olursa olsun, İskele daima teknenin BURNUNA (Pruva) bakarken sol taraftır!"
                    }
                },
                Questions = new()
                {
                    new()
                    {
                        QuestionText = "Pruvaya (öne) bakarken teknenin 'İSKELE' (Port) tarafı hangisidir?",
                        Options = new() { "Sol Taraf", "Sağ Taraf", "Ön Taraf", "Arka Taraf" },
                        CorrectOption = "Sol Taraf",
                        ExplanationAnalogy = "PORT ve LEFT kelimelerinin ikisi de 4 harfli! İskele = Sol taraf! 🔴",
                        XpReward = 15
                    },
                    new()
                    {
                        QuestionText = "Su altında bulunan ve rüzgar tekneyi yatırsa bile devrilmesini önleyen ağır yüzgece ne denir?",
                        Options = new() { "Direk (Mast)", "Salma (Keel)", "Bumba (Boom)", "Flok (Jib)" },
                        CorrectOption = "Salma (Keel)",
                        ExplanationAnalogy = "Salma, hacıyatmaz oyuncağının tabanındaki ağırlık gibidir — tekneyi hep dik tutar! ⚖️",
                        XpReward = 15
                    },
                    new()
                    {
                        QuestionText = "Direğin ÖN tarafında yer alan üçgen yelkenin adı nedir?",
                        Options = new() { "Flok (Jib)", "Salma (Keel)", "Bumba (Boom)", "Dümen (Rudder)" },
                        CorrectOption = "Flok (Jib)",
                        ExplanationAnalogy = "Büyük yelken (Ana Yelken) direğin arkasında, üçgen yardımcı yelken (Flok) ise direğin önündedir! ⛵",
                        XpReward = 15
                    },
                    new()
                    {
                        QuestionText = "Teknenin en ön ucu ve en arka ucu sırasıyla hangileridir?",
                        Options = new() { "Pruva (Ön) ve Pupa (Arka)", "İskele ve Sancak", "Orsa ve Apaz", "Bumba ve Direk" },
                        CorrectOption = "Pruva (Ön) ve Pupa (Arka)",
                        ExplanationAnalogy = "Pruva burnumuz, Pupa kuyruğumuz! 'Pruva neta' önün açık olsun demektir! 🌊",
                        XpReward = 15
                    },
                    new()
                    {
                        QuestionText = "Teknede yüzün arkaya (Pupaya) dönükken kaptan 'Sancak tarafındaki usturmaçayı al!' derse hangi tarafa bakarsın?",
                        Options = new() { "Teknenin pruvasına göre sağ tarafına (senin şu an soluna)", "Kendi sağına", "Sadece direğe", "Teknenin altına" },
                        CorrectOption = "Teknenin pruvasına göre sağ tarafına (senin şu an soluna)",
                        ExplanationAnalogy = "Harika! İskele ve Sancak kişiye göre değil, DAİMA tekneye göre sabittir! 🧭",
                        XpReward = 15
                    }
                }
            },

            // ==================== ADA 2 ====================
            new()
            {
                Title = "Ada 2: Rüzgar & Seyirler",
                ContentTitle = "360° Seyir Çarkı ve Yelken Trim",
                ContentEmoji = "🌬️",
                KeyTakeaway = "Kör Noktaya (0°±45°) girme! Orsa = Sıkı, Apaz = Yarı Açık (En Hızlı!), Pupa = Tam Açık!",
                Slides = new()
                {
                    new()
                    {
                        Badge = "KART 1 / 3 • GÖRSEL ŞEMA",
                        Title = "Rüzgar Çarkı (Points of Sail)",
                        Emoji = "🌬️",
                        DiagramKey = "wind-rose",
                        BodyHtml = "Yelkenliler rüzgarın tam içine gidemez; buna <b>Kör Nokta (No-Go Zone / In Irons)</b> denir. Rüzgarla yaptığın açıya göre yelkenini ayarlarsın:<ul><li><b>Orsa (~45°):</b> Rüzgara en yakın seyir — yelkenler <b>sıkı</b> çekilir.</li><li><b>Apaz (90°):</b> Rüzgar tam yandan — <b>en hızlı ve keyifli seyir!</b></li><li><b>Pupa (180°):</b> Rüzgar tam arkadan — yelkenler <b>sonuna kadar açık!</b></li></ul>"
                    },
                    new()
                    {
                        Badge = "KART 2 / 3 • ALTIN KURAL",
                        Title = "Yelkeni Nasıl Ayarlayacağını Unutma!",
                        Emoji = "💨",
                        BodyHtml = "Karmaşık açı hesaplarına gerek yok! Tüm dünyada öğretilen <b>'Çırpınana Kadar Sal'</b> tekniği yeter:<ul><li>1. Yelken iskotanı yavaşça gevşet; yelkenin ön kenarı hafifçe <b>çırpınmaya (yapraklanma)</b> başladığı anı gör.</li><li>2. Hemen çırpınmanın durduğu noktaya kadar hafifçe geri çek!</li><li>3. İşte o nokta yelkenin <b>uçak kanadı gibi</b> en fazla güç ürettiği mükemmel trim noktasıdır! ✈️</li></ul>"
                    },
                    new()
                    {
                        Badge = "KART 3 / 3 • KAPTAN FARKI",
                        Title = "Acemi Hatası vs Kaptan Hareketi",
                        Emoji = "🏆",
                        BodyHtml = "Yeni başlayanların %90'ı yelkeni gereğinden fazla sıkar (over-trim):",
                        RookieMistake = "Rüzgar yandan (Apaz) eserken bile yelkeni sonuna kadar sıkı tutup tekneyi gereksiz yere yan yatırmak.",
                        CaptainMove = "Yelkeni çırpınmanın hemen durduğu noktaya kadar sal; tekne hem daha dik gider hem çok daha hızlanır!"
                    }
                },
                Questions = new()
                {
                    new()
                    {
                        QuestionText = "Teknenin burnunu doğrudan rüzgarın içine çevirirsen ne olur?",
                        Options = new() { "Yelkenler bayrak gibi çırpınır ve 'Kör Nokta'da durursun", "Maksimum hıza ulaşırsın", "Tekne uçar", "Rüzgar yön değiştirir" },
                        CorrectOption = "Yelkenler bayrak gibi çırpınır ve 'Kör Nokta'da durursun",
                        ExplanationAnalogy = "Kör Nokta (0°±45°) yelkenlinin doğal frenidir! Hareket için 45° açı ver! 🌬️",
                        XpReward = 15
                    },
                    new()
                    {
                        QuestionText = "Rüzgarı tam yandan (90°) aldığımız, en hızlı ve öğrenmesi en kolay seyir hangisidir?",
                        Options = new() { "Apaz (Beam Reach)", "Orsa (Close Hauled)", "Pupa (Running)", "Kör Nokta" },
                        CorrectOption = "Apaz (Beam Reach)",
                        ExplanationAnalogy = "Apaz seyrinde yelken uçak kanadı gibi kaldırma kuvveti üretir ve tekne süzülür! ⚡",
                        XpReward = 15
                    },
                    new()
                    {
                        QuestionText = "Rüzgarı tam arkadan (Pupa — 180°) alırken yelkenler nasıl olmalıdır?",
                        Options = new() { "Sonuna kadar dışarı salınmış (açık)", "Sonuna kadar içeri sıkılmış", "Yarıya kadar çekilmiş", "Tamamen indirilmiş" },
                        CorrectOption = "Sonuna kadar dışarı salınmış (açık)",
                        ExplanationAnalogy = "Rüzgar arkadan itiyor — yelkeni kocaman bir paraşüt gibi aç! 🪂",
                        XpReward = 15
                    },
                    new()
                    {
                        QuestionText = "Doğru yelken ayarını (trim) bulmak için kullanılan en pratik kural nedir?",
                        Options = new() { "Ön kenar çırpınana kadar sal, çırpınma durduğu an sabitle", "Daima sonuna kadar sık", "Daima sonuna kadar bırak", "Sadece motoru çalıştır" },
                        CorrectOption = "Ön kenar çırpınana kadar sal, çırpınma durduğu an sabitle",
                        ExplanationAnalogy = "'Şüphedeysen sal!' Çırpınmanın bittiği an en verimli hız noktasıdır! 🎯",
                        XpReward = 15
                    },
                    new()
                    {
                        QuestionText = "Kör Nokta (In Irons) içinde takılıp durduğunda tekneyi tekrar nasıl yürütürsün?",
                        Options = new() { "Burnu rüzgardan en az 45° sağa veya sola çevirerek", "Yelkenleri daha da sıkarak", "Olduğun yerde bekleyerek", "Demir atarak" },
                        CorrectOption = "Burnu rüzgardan en az 45° sağa veya sola çevirerek",
                        ExplanationAnalogy = "Burnu hafifçe rüzgardan düşür (kafayı aç), yelken rüzgarı yakalar yakalamaz hızlanırsın! ⛵",
                        XpReward = 15
                    }
                }
            },

            // ==================== ADA 3 ====================
            new()
            {
                Title = "Ada 3: Denizci Bağları",
                ContentTitle = "Her Denizcinin 4 Altın Bağı",
                ContentEmoji = "🪢",
                KeyTakeaway = "Sekizli durdurur, Camadan ekler, İzbarço kasa yapar, Koçboynuzu iskeleye sabitler!",
                Slides = new()
                {
                    new()
                    {
                        Badge = "KART 1 / 3 • GÖRSEL ŞEMA",
                        Title = "4 Altın Denizci Bağı",
                        Emoji = "🪢",
                        DiagramKey = "knots-chart",
                        BodyHtml = "Denizde yüzlerce bağ vardır ama başlangıçta bu <b>4 bağ işinin %95'ini çözer</b>:<ul><li><b>Sekizli Bağı:</b> İskota ucuna atılan durdurucu düğüm.</li><li><b>Camadan Bağı:</b> Eşit iki halatı birleştirir.</li><li><b>İzbarço (Bowline):</b> Kaymayan, yük altında bile kolay çözülen kasa bağı!</li><li><b>Koçboynuzu (Cleat Hitch):</b> İskeledeki metal babaya 8 çizerek sabitler.</li></ul>"
                    },
                    new()
                    {
                        Badge = "KART 2 / 3 • HAFIZA HİLESİ",
                        Title = "İzbarço Bağının 'Tavşan' Hikayesi 🐇",
                        Emoji = "🐇",
                        BodyHtml = "Dünyadaki tüm yelken okullarında İzbarço bağı bu 3 saniyelik masalla öğretilir:<ul><li>1. Halatta küçük bir <b>tavşan deliği</b> (halka) yap.</li><li>2. <b>Tavşan</b> (kısa uç) delikten yukarı çıkar.</li><li>3. <b>Ağacın</b> (uzun ana halat) etrafından dolanır ve <b>aynı delikten aşağı geri girer!</b></li><li>Sıkıştırdığında dünyadaki en güvenilir denizci halkası hazırdır!</li></ul>"
                    },
                    new()
                    {
                        Badge = "KART 3 / 3 • KAPTAN FARKI",
                        Title = "Acemi Hatası vs Kaptan Hareketi",
                        Emoji = "🏆",
                        BodyHtml = "İyi bir denizci düğümünün iki şartı vardır: <b>asla kaymamak</b> ve <b>işi bitince 2 saniyede çözülmek!</b>",
                        RookieMistake = "İskeledeki koçboynuzuna üst üste rastgele 5-6 kördüğüm atıp ayrılırken bıçakla kesmek zorunda kalmak.",
                        CaptainMove = "Koçboynuzuna 1 taban turu + 2 adet '8' sarımı + 1 ters kilit at. Tonlarca yükü tutar, tek hamlede çözülür!"
                    }
                },
                Questions = new()
                {
                    new()
                    {
                        QuestionText = "İskota halatının makaranın içinden kayıp kaçmasını önlemek için ucuna hangi bağ atılır?",
                        Options = new() { "Sekizli Bağı (Figure-Eight)", "Camadan Bağı", "İzbarço Bağı", "Kazık Bağı" },
                        CorrectOption = "Sekizli Bağı (Figure-Eight)",
                        ExplanationAnalogy = "8 şeklindeki kalın düğüm makaranın ağzında takılır ve halatı yakalar! 🪢",
                        XpReward = 15
                    },
                    new()
                    {
                        QuestionText = "'Düğümlerin Kralı' olarak bilinen, kaymayan ve yük altında bile sıkışıp kilitlenmeyen halka bağı hangisidir?",
                        Options = new() { "İzbarço Bağı (Bowline)", "Sekizli Bağı", "Kördüğüm", "Camadan Bağı" },
                        CorrectOption = "İzbarço Bağı (Bowline)",
                        ExplanationAnalogy = "Tavşan delikten çıkar, ağacın etrafından dolanır, deliğe geri girer — İzbarço! 🐇",
                        XpReward = 15
                    },
                    new()
                    {
                        QuestionText = "Tekneyi iskeledeki T şeklindeki koçboynuzuna (cleat) bağlarken halat nasıl sarılır?",
                        Options = new() { "1 taban turu sonrası 8 (sekiz) çizerek ve kilitleyerek", "Üst üste 5 kördüğüm atarak", "Sadece tek halka geçirerek", "Halatı bağlamadan bırakarak" },
                        CorrectOption = "1 taban turu sonrası 8 (sekiz) çizerek ve kilitleyerek",
                        ExplanationAnalogy = "8 sarımı sürtünmeyle tekneyi sımsıkı tutar ve çözmesi 1 saniye sürer! ⚓",
                        XpReward = 15
                    },
                    new()
                    {
                        QuestionText = "Camadan Bağı (Reef Knot) hangi amaçla kullanılır?",
                        Options = new() { "Eşit kalınlıktaki iki halatı birbirine eklemek", "Tekneyi demirlemek", "Halatı makarada durdurmak", "Ağır yük kaldırmak" },
                        CorrectOption = "Eşit kalınlıktaki iki halatı birbirine eklemek",
                        ExplanationAnalogy = "'Sağ solun üstüne, sol sağın üstüne' — düz ve derli toplu iki halat birleştirme bağı! 🪢",
                        XpReward = 15
                    },
                    new()
                    {
                        QuestionText = "İyi bir denizci bağında aranan en önemli iki özellik nedir?",
                        Options = new() { "Yük altında kaymaması ve istenince kolayca çözülmesi", "Bir daha asla çözülememesi", "Çok uzun halat harcaması", "Sadece kalın görünmesi" },
                        CorrectOption = "Yük altında kaymaması ve istenince kolayca çözülmesi",
                        ExplanationAnalogy = "Acil bir durumda halatı saniyeler içinde çözebilmek hayat kurtarır! ⏱️",
                        XpReward = 15
                    }
                }
            },

            // ==================== ADA 4 ====================
            new()
            {
                Title = "Ada 4: Dümen & Güvenlik",
                ContentTitle = "Güvertede Güvenlik ve Acil Durumlar",
                ContentEmoji = "🦺",
                KeyTakeaway = "Can yeleğini giy, bumbada başını eğ, 'Bir el tekne için'! MOB'da işaretçi gözünü asla ayırmaz!",
                Slides = new()
                {
                    new()
                    {
                        Badge = "KART 1 / 3 • GÖRSEL ŞEMA",
                        Title = "Güvertedeki 3 Altın Kural",
                        Emoji = "🦺",
                        DiagramKey = "safety-boom",
                        BodyHtml = "Denizde keyif güvenlikle başlar:<ul><li><b>Can Yeleği (PFD):</b> Çocuklar, yüzme bilmeyenler ve sert havada herkes mutlaka takar.</li><li><b>Bumba Salınım Alanı:</b> Dönüşlerde bumba baş hizasında hızla geçer — daima eğil!</li><li><b>Bir El Tekne İçin:</b> Yürürken bir elin her zaman tutamakta veya vardevelada olsun.</li></ul>"
                    },
                    new()
                    {
                        Badge = "KART 2 / 3 • ACİL DURUM",
                        Title = "Denize Adam Düştü (MOB) — İlk 10 Saniye!",
                        Emoji = "🆘",
                        BodyHtml = "Birisi suya düşerse panik yok, şu 4 sırayı uygula:<ul><li>1. Yüksek sesle <b>'DENİZE ADAM DÜŞTÜ (İskele/Sancak)!'</b> diye bağır.</li><li>2. Hemen can simidi veya yüzen bir minder at (konumu işaretlemek için de yarar!).</li><li>3. Bir kişi <b>'İşaretçi'</b> olsun: Parmağıyla sudaki kişiyi göstersin ve <b>gözünü bir saniye bile ayırmasın!</b></li><li>4. GPS/Haritada MOB tuşuna bas ve rüzgar altına doğru kontrollü dönüş yap.</li></ul>"
                    },
                    new()
                    {
                        Badge = "KART 3 / 3 • KAPTAN FARKI",
                        Title = "Acemi Hatası vs Kaptan Hareketi",
                        Emoji = "🏆",
                        BodyHtml = "Gerçek marinada en çok yaralanma tekneye binerken veya halat tutarken olur:",
                        RookieMistake = "Yanaşırken tekneyi durdurmak için elini veya ayağını tekne ile beton iskele arasına sokmak!",
                        CaptainMove = "Asla el/ayak koyma! Usturmaça (fender) veya bot kancası kullan — fiber tamir olur ama kemikler kıymetlidir!"
                    }
                },
                Questions = new()
                {
                    new()
                    {
                        QuestionText = "Dönüşlerde baş hizasında hızla savrulabilen yatay metal boruya ne ad verilir?",
                        Options = new() { "Bumba (Boom)", "Salma (Keel)", "Pruva (Bow)", "Usturmaça (Fender)" },
                        CorrectOption = "Bumba (Boom)",
                        ExplanationAnalogy = "Başınıza çarparsa 'BUM!' der — her dönüşte başını eğ! 💥",
                        XpReward = 15
                    },
                    new()
                    {
                        QuestionText = "Denize Adam Düştü (MOB) durumunda 'İşaretçi' kişinin en kritik görevi nedir?",
                        Options = new() { "Sudaki kişiyi parmağıyla göstermek ve gözünü asla ayırmamak", "Kamaraya inip battaniye getirmek", "Yelkenleri toplamak", "Fotoğraf çekmek" },
                        CorrectOption = "Sudaki kişiyi parmağıyla göstermek ve gözünü asla ayırmamak",
                        ExplanationAnalogy = "Dalgalar arasında bir kişiyi gözden kaçırırsan tekrar bulmak çok zordur! 👀",
                        XpReward = 15
                    },
                    new()
                    {
                        QuestionText = "Tekne iskeleye sertçe yaklaşırken çarpışmayı önlemek için ne ASLA yapılmamalıdır?",
                        Options = new() { "Elini veya ayağını tekne ile iskele arasına koymak", "Usturmaça (fender) indirmek", "Motoru hafif geri vitese almak", "Kaptana mesafe söylemek" },
                        CorrectOption = "Elini veya ayağını tekne ile iskele arasına koymak",
                        ExplanationAnalogy = "Tonlarca ağırlıktaki bir tekneyi elinle durduramazsın! Bırak işi usturmaçalar yapsın! 🛡️",
                        XpReward = 15
                    },
                    new()
                    {
                        QuestionText = "'Bir el tekne için, bir el kendin için' denizci sözü neyi öğütler?",
                        Options = new() { "Güvertede hareket ederken daima bir elinle sabit bir yere tutun", "Aynı anda iki halat çek", "Tek elle yüz", "İki dümen kullan" },
                        CorrectOption = "Güvertede hareket ederken daima bir elinle sabit bir yere tutun",
                        ExplanationAnalogy = "Ani bir dalgada dengeni kaybetmeni önleyen en basit güvenlik alışkanlığıdır! 🤝",
                        XpReward = 15
                    },
                    new()
                    {
                        QuestionText = "Denize çıkan bir başlangıç teknesinde acil durum çağrıları için hangi VHF telsiz kanalı dinlenir?",
                        Options = new() { "Kanal 16", "Kanal 1", "Kanal 99", "FM Radyo" },
                        CorrectOption = "Kanal 16",
                        ExplanationAnalogy = "VHF Kanal 16, tüm dünyada denizlerin '112 Acil Hattı'dır! 📻",
                        XpReward = 15
                    }
                }
            },

            // ==================== ADA 5 ====================
            new()
            {
                Title = "Ada 5: Geçiş Üstünlüğü",
                ContentTitle = "Denizde Trafik Kuralları (COLREGs)",
                ContentEmoji = "🧭",
                KeyTakeaway = "Sancak Kontra > İskele Kontra | Rüzgar Altı > Rüzgar Üstü | Yelken > Motor | Yetişen Yol Verir!",
                Slides = new()
                {
                    new()
                    {
                        Badge = "KART 1 / 3 • GÖRSEL ŞEMA",
                        Title = "2 Temel Yelkenli Öncelik Kuralı",
                        Emoji = "🧭",
                        DiagramKey = "colregs-rules",
                        BodyHtml = "Denizde trafik ışığı yok ama tüm dünyada aynı 2 temel yelkenli kuralı geçerli:<ul><li><b>Farklı Kontralar:</b> Rüzgarı <b>sağından (Sancak Kontra)</b> alan tekne (bumbası solda) önceliklidir!</li><li><b>Aynı Kontra:</b> Rüzgardan uzakta olan <b>Rüzgar Altı (Leeward)</b> tekne önceliklidir; Rüzgar Üstü yol verir!</li></ul>"
                    },
                    new()
                    {
                        Badge = "KART 2 / 3 • HİYERARŞİ",
                        Title = "Yelkenli, Motorlu ve Dev Gemiler",
                        Emoji = "🚢",
                        BodyHtml = "Kimin kime yol vereceğini <b>manevra kabiliyeti</b> belirler (daha zor dönen önceliklidir):<ul><li>1. <b>Dev Ticari Gemiler / Feribotlar</b> (dar kanalda manevra kısıtlı — daima uzak dur!)</li><li>2. <b>Ağ Çeken Balıkçı Tekneleri</b></li><li>3. <b>Yelkenliler</b> (yalnızca yelkenle giderken; motor çalışıyorsa motorlu tekne sayılır!)</li><li>4. <b>Motorlu Tekneler</b> ve <b>Yetişen Tüm Tekneler</b> (arkadan geçen her zaman yol verir!).</li></ul>"
                    },
                    new()
                    {
                        Badge = "KART 3 / 3 • KAPTAN FARKI",
                        Title = "Acemi Hatası vs Kaptan Hareketi",
                        Emoji = "🏆",
                        BodyHtml = "Haklı olmak çarpışmaya izin vermez! COLREGs Kural 2 der ki çarpışmayı önlemek her kuraldan üstündür:",
                        RookieMistake = "'Ben Sancak kontradayım, o bana yol vermeli!' deyip diğer tekne seni görmediği halde üstüne sürmek.",
                        CaptainMove = "Yol verme manevranı ERKEN ve BARİZ yap; diğer tekne seni görmüyorsa haklı olsan bile çarpışmayı önle!"
                    }
                },
                Questions = new()
                {
                    new()
                    {
                        QuestionText = "İki yelkenli farklı kontralarda karşılaşıyor. Hangisi rotasını korur (önceliklidir)?",
                        Options = new() { "Sancak kontra (rüzgarı sağdan alan)", "İskele kontra (rüzgarı soldan alan)", "Daha büyük olan", "Daha hızlı olan" },
                        CorrectOption = "Sancak kontra (rüzgarı sağdan alan)",
                        ExplanationAnalogy = "Altın kural: Sancak kontra daima önceliklidir — bumban soldaysa Sancak kontradasın! 👑",
                        XpReward = 20
                    },
                    new()
                    {
                        QuestionText = "Aynı kontrada yan yana giden iki yelkenliden hangisi yol vermek zorundadır?",
                        Options = new() { "Rüzgar üstündeki (windward) tekne", "Rüzgar altındaki (leeward) tekne", "İkisi de durur", "Kırmızı yelkenli olan" },
                        CorrectOption = "Rüzgar üstündeki (windward) tekne",
                        ExplanationAnalogy = "Rüzgar üstündeki teknenin temiz rüzgarı ve manevra alanı vardır, o yüzden yol verir! 🌬️",
                        XpReward = 20
                    },
                    new()
                    {
                        QuestionText = "Yelkenlerin açık ama aynı zamanda MOTORUN DA çalışıyorsa COLREGs'e göre ne sayılırsın?",
                        Options = new() { "Motorlu tekne sayılırsın!", "Yelkenli sayılırsın", "Öncelikli gemi sayılırsın", "Demirli sayılırsın" },
                        CorrectOption = "Motorlu tekne sayılırsın!",
                        ExplanationAnalogy = "Motor çalıştığı an istediğin yöne dönebildiğin için hukuken motorlu tekne kurallarına tabisin! ⚙️",
                        XpReward = 20
                    },
                    new()
                    {
                        QuestionText = "Arkadan gelip önündeki daha yavaş bir motorlu tekneyi geçen bir yelkenli için kural nedir?",
                        Options = new() { "Yetişen tekne (yelkenli) yol vermek zorundadır!", "Motorlu tekne yol verir", "Korna çalan geçer", "İkisi de sağa döner" },
                        CorrectOption = "Yetişen tekne (yelkenli) yol vermek zorundadır!",
                        ExplanationAnalogy = "Yetişme kuralı tüm kuralları ezer: Arkadan geçen tekne türü ne olursa olsun yol verir! 🏃",
                        XpReward = 20
                    },
                    new()
                    {
                        QuestionText = "Dar bir boğazda dev bir kargo gemisiyle karşılaşan yelkenli ne yapmalıdır?",
                        Options = new() { "Geminin rotasından erkenden uzaklaşıp yol vermelidir", "Yelkenli olduğu için geminin önüne geçmelidir", "Yelkenleri indirmeden durmalıdır", "Geminin yanına yanaşmalıdır" },
                        CorrectOption = "Geminin rotasından erkenden uzaklaşıp yol vermelidir",
                        ExplanationAnalogy = "Dev gemilerin durması kilometreler sürer ve önlerini göremezler — daima uzak dur! 🚢",
                        XpReward = 20
                    }
                }
            },

            // ==================== ADA 6 ====================
            new()
            {
                Title = "Ada 6: Tramola & Kavança",
                ContentTitle = "Yelkenliyle Profesyonel Dönüşler",
                ContentEmoji = "🔄",
                KeyTakeaway = "Tramola = Burun rüzgardan geçer (güvenli zikzak). Kavança = Kıç geçer (önce iskotayı ortaya topla!).",
                Slides = new()
                {
                    new()
                    {
                        Badge = "KART 1 / 3 • GÖRSEL ŞEMA",
                        Title = "Tramola mı, Kavança mı?",
                        Emoji = "🔄",
                        DiagramKey = "tack-jibe",
                        BodyHtml = "Yelkenlinin rüzgara göre yön değiştirmesinin iki yolu vardır:<ul><li><b>Tramola (Tacking):</b> Burnu rüzgarın içinden geçirirsin. Rüzgara karşı hedefe zikzak çizerek ulaşmanın tek yoludur!</li><li><b>Kavança (Jibing):</b> Pupa giderken kıçı rüzgardan geçirirsin. Bumba hızla karşıya geçebileceği için kontrollü yapılır!</li></ul>"
                    },
                    new()
                    {
                        Badge = "KART 2 / 3 • 3 ADIMDA UYGULAMA",
                        Title = "Kontrollü Kavança Nasıl Atılır?",
                        Emoji = "⚡",
                        BodyHtml = "Kavançadan korkmaya hiç gerek yok — şu 3 adımı uygula, pamuk gibi geçer:<ul><li><b>1. Uyar:</b> 'Kavança hazır! Bumbaya dikkat!' diye bağır.</li><li><b>2. İskotayı Ortaya Çek:</b> Ana yelken iskotanı merkeze yakın topla ki bumba hız kazanıp çarpamasın!</li><li><b>3. Nazikçe Dön & Sal:</b> Dümeni hafifçe kır, bumba kontrollüce diğer tarafa geçince iskotayı tekrar yavaşça sal!</li></ul>"
                    },
                    new()
                    {
                        Badge = "KART 3 / 3 • KAPTAN FARKI",
                        Title = "Acemi Hatası vs Kaptan Hareketi",
                        Emoji = "🏆",
                        BodyHtml = "Tramola atarken en sık yapılan hata çok yavaş dönmektir:",
                        RookieMistake = "Hızın çok düşükken tramola atmaya çalışıp tam rüzgarın içinde (Kör Nokta) takılı kalmak.",
                        CaptainMove = "Tramola öncesi hızını koru, dümeni kararlıca çevir ve flok yelkeni yeni tarafta rüzgarı yakalayana kadar dönmeye devam et!"
                    }
                },
                Questions = new()
                {
                    new()
                    {
                        QuestionText = "Teknenin burnunu (pruvasını) rüzgarın içinden geçirerek diğer kontraya dönmeye ne denir?",
                        Options = new() { "Tramola (Tacking)", "Kavança (Jibing)", "Demirleme", "Camadan" },
                        CorrectOption = "Tramola (Tacking)",
                        ExplanationAnalogy = "Tramola = Burun rüzgarı keser! Rüzgara karşı tepeye zikzak tırmanışı! 🔄",
                        XpReward = 20
                    },
                    new()
                    {
                        QuestionText = "Kavança (Jibe) sırasında bumbanın tehlikeli şekilde savrulmasını önlemek için dönüşten hemen önce ne yapılır?",
                        Options = new() { "Ana yelken iskotası ortaya doğru toplanır", "İskota sonuna kadar bırakılır", "Direk yatırılır", "Dümen bırakılır" },
                        CorrectOption = "Ana yelken iskotası ortaya doğru toplanır",
                        ExplanationAnalogy = "Bumba ne kadar kısa mesafe kat ederse o kadar yumuşak geçer — önce ortaya çek! 🎯",
                        XpReward = 20
                    },
                    new()
                    {
                        QuestionText = "Tam rüzgarın geldiği yöndeki bir adaya yelkenle ulaşmak için hangi rota izlenir?",
                        Options = new() { "Orsa seyrinde tramolalarla zikzak çizmek", "Burnu tam adaya çevirmek", "Pupa gitmek", "Yelkeni indirmek" },
                        CorrectOption = "Orsa seyrinde tramolalarla zikzak çizmek",
                        ExplanationAnalogy = "Dağ yolundaki virajlar gibi 45° açılarla zikzak çizerek rüzgar üstündeki adaya varırsın! ⛰️",
                        XpReward = 20
                    },
                    new()
                    {
                        QuestionText = "Dümenci 'Tramola hazır!' dediğinde mürettebat ne yapmalıdır?",
                        Options = new() { "Halatların başına geçip 'Hazır!' diye yanıt vermeli ve bumbaya dikkat etmeli", "Kamaraya inmeli", "Halatları denize atmalı", "Sessizce beklemeli" },
                        CorrectOption = "Halatların başına geçip 'Hazır!' diye yanıt vermeli ve bumbaya dikkat etmeli",
                        ExplanationAnalogy = "Teknede takım iletişimi her şeydir: 'Hazır!' onayı gelmeden dümenci dönmez! 🗣️",
                        XpReward = 20
                    },
                    new()
                    {
                        QuestionText = "Pupa seyrinde giderken rüzgar aniden yelkenin arka yüzüne dolarsa oluşan tehlikeli duruma ne denir?",
                        Options = new() { "Kontrolsüz (İstemsiz) Kavança", "Kör Nokta", "Mükemmel Apaz", "Demir Tarama" },
                        CorrectOption = "Kontrolsüz (İstemsiz) Kavança",
                        ExplanationAnalogy = "Pupa giderken dalgalar kıçı savurursa istemsiz kavança olabilir — gözün hep rüzgar gülünde olsun! ⚠️",
                        XpReward = 20
                    }
                }
            },

            // ==================== ADA 7 ====================
            new()
            {
                Title = "Ada 7: Hava & Beaufort",
                ContentTitle = "Rüzgar Şiddeti, Sağanak ve Camadan",
                ContentEmoji = "⛅",
                KeyTakeaway = "8–15 Kn ideal! Denizdeki koyu lekeler sağanaktır. 'Camadan vursam mı?' dediğin an VUR!",
                Slides = new()
                {
                    new()
                    {
                        Badge = "KART 1 / 3 • GÖRSEL ŞEMA",
                        Title = "Beaufort Ölçeği ve Knot Rehberi",
                        Emoji = "⛅",
                        DiagramKey = "beaufort-scale",
                        BodyHtml = "Denizde rüzgar <b>Knot</b> (1 Kn ≈ 1.85 km/s) ve <b>Beaufort (0–12)</b> ile ölçülür:<ul><li><b>8–15 Knot (3–4 Bft):</b> Yeni başlayanlar için cennet gibi ideal yelken havası!</li><li><b>16–22 Knot (5 Bft):</b> Köpüklü dalgalar başlar — <b>Camadan vurma (yelkeni küçültme)</b> zamanı!</li><li><b>25+ Knot (6+ Bft):</b> Yeni başlayanlar için limanda kahve içme günü! ☕</li></ul>"
                    },
                    new()
                    {
                        Badge = "KART 2 / 3 • RÜZGARI GÖRMEK",
                        Title = "Sağanak Gelmeden 10 Saniye Önce Anla!",
                        Emoji = "👀",
                        BodyHtml = "Rüzgar görünmez ama <b>denizde ayak izlerini bırakır!</b><ul><li>Rüzgar üstüne (rüzgarın geldiği yöne) bak: Suyun üzerinde sana doğru hızla yaklaşan <b>koyu renkli, kırışık lekeler</b> görürsen sert bir <b>Sağanak (Gust)</b> geliyor demektir!</li><li>Sağanak vurduğunda tekne fazla yatarsa panik yapma: <b>Ana yelken iskotanı hafifçe sal</b> (rüzgarı boşalt), tekne anında düzelir!</li></ul>"
                    },
                    new()
                    {
                        Badge = "KART 3 / 3 • KAPTAN FARKI",
                        Title = "Acemi Hatası vs Kaptan Hareketi",
                        Emoji = "🏆",
                        BodyHtml = "Yelkenciliğin en meşhur atasözü: <i>'Acaba camadan vursam mı?' diye aklından geçtiği an, tam zamanıdır!</i>",
                        RookieMistake = "Rüzgar 20 Knot'a çıkıp tekne aşırı yan yatana kadar tam yelkenle inat edip kontrolü zorlaştırmak.",
                        CaptainMove = "Hava sertleşmeden erken camadan vur (yelkeni küçült). Daha az yatan tekne şaşırtıcı şekilde DAHA HIZLI ve güvenli gider!"
                    }
                },
                Questions = new()
                {
                    new()
                    {
                        QuestionText = "Deniz yüzeyinde rüzgar yönünden hızla yaklaşan koyu renkli kırışık lekeler neyin işaretidir?",
                        Options = new() { "Yaklaşan ani rüzgar artışı (Sağanak / Gust)", "Sığ kayalık", "Rüzgarın biteceği", "Sıcak su akıntısı" },
                        CorrectOption = "Yaklaşan ani rüzgar artışı (Sağanak / Gust)",
                        ExplanationAnalogy = "Koyu su lekeleri rüzgarın ayak izleridir — sağanak gelmeden iskotaya hazır ol! 💨",
                        XpReward = 20
                    },
                    new()
                    {
                        QuestionText = "Rüzgar şiddetlendiğinde yelken alanını küçültme işlemine ne ad verilir?",
                        Options = new() { "Camadan Vurmak (Reefing)", "Tramola Atmak", "Kavança Atmak", "Pupa Gitmek" },
                        CorrectOption = "Camadan Vurmak (Reefing)",
                        ExplanationAnalogy = "Fırtınada dev şemsiye yerine küçük şemsiye açmak gibi — kontrol sende kalır! ☂️",
                        XpReward = 20
                    },
                    new()
                    {
                        QuestionText = "Yeni başlayan bir yelkenci için en ideal ve keyifli rüzgar aralığı hangisidir?",
                        Options = new() { "8 - 15 Knot (3-4 Beaufort)", "0 Knot (Tam durgun)", "30 - 40 Knot (7-8 Beaufort)", "60+ Knot (Kasırga)" },
                        CorrectOption = "8 - 15 Knot (3-4 Beaufort)",
                        ExplanationAnalogy = "8-15 Knot yelkeni tatlıca doldurur, tekneyi yormadan harika seyir verir! 🌤️",
                        XpReward = 20
                    },
                    new()
                    {
                        QuestionText = "Ani bir sağanakta tekne çok fazla yana yattığında tekneyi saniyeler içinde düzeltmek için ne yaparsın?",
                        Options = new() { "Ana yelken iskotanı hafifçe salarak rüzgarı boşaltırsın", "Yelkeni daha da sıkarsın", "Demir atarsın", "Tüm mürettebatı alt tarafa geçirirsin" },
                        CorrectOption = "Ana yelken iskotanı hafifçe salarak rüzgarı boşaltırsın",
                        ExplanationAnalogy = "İskotayı salmak gaz pedalından ayağını çekmek gibidir — tekne anında nefes alır ve doğrulur! ⛵",
                        XpReward = 20
                    },
                    new()
                    {
                        QuestionText = "Türkiye denizlerinde güneybatıdan esen, ılık ama ani dalga ve fırtına getirebilen ünlü rüzgar hangisidir?",
                        Options = new() { "Lodos", "Poyraz", "Yıldız", "Karayel" },
                        CorrectOption = "Lodos",
                        ExplanationAnalogy = "'Lodosun gözü yaşlıdır' der denizciler! Güneybatıdan eser, dalgayı hızla büyütür! 🌊",
                        XpReward = 20
                    }
                }
            },

            // ==================== ADA 8 ====================
            new()
            {
                Title = "Ada 8: Fenerler & Demirleme",
                ContentTitle = "Gece Fenerleri, Şamandıralar ve Demir",
                ContentEmoji = "⚓",
                KeyTakeaway = "İskele = Kırmızı, Sancak = Yeşil, Pupa = Beyaz. IALA-A'da girerken Kırmızı Solda! 5:1 Kaloma!",
                Slides = new()
                {
                    new()
                    {
                        Badge = "KART 1 / 3 • GÖRSEL ŞEMA",
                        Title = "Gece Işıklarını ve 5:1 Demirlemeyi Çöz",
                        Emoji = "⚓",
                        DiagramKey = "buoys-lights",
                        BodyHtml = "<ul><li><b>Seyir Fenerleri:</b> İskele (Sol) = <b>Kırmızı</b>, Sancak (Sağ) = <b>Yeşil</b>, Pupa (Arka) = <b>Beyaz</b>.</li><li><b>IALA-A Şamandıraları (Türkiye & Avrupa):</b> Limana <b>girerken</b> Kırmızı şamandıralar solda, Yeşil şamandıralar sağda kalır!</li><li><b>5:1 Kaloma:</b> 4m derinlikte en az <b>20m</b> zincir/halat bırak ki demir dibe yatay saplansın!</li></ul>"
                    },
                    new()
                    {
                        Badge = "KART 2 / 3 • ADIM ADIM DEMİRLEME",
                        Title = "Turkuaz Bir Koyda Kusursuz Demirleme",
                        Emoji = "🏝️",
                        BodyHtml = "Ege koylarında huzurla demir atmanın 4 adımı:<ul><li><b>1. Rüzgara Dön & Dur:</b> Burnunu rüzgara çevir, teknenin tamamen durmasını bekle.</li><li><b>2. Demiri İndir:</b> Demiri fırlatma — dibe değene kadar indir, tekne geriye süzüldükçe derinliğin <b>5 katı</b> zincir ver.</li><li><b>3. Geri Vitesle Test Et:</b> Kısa süre hafif geri vites ver; tekne geriye kaymıyorsa demir dibe sağlam oturmuştur!</li><li><b>4. Kıyı Referansı Al:</b> Sahilde iki sabit noktaya bak; gece yerin değişmiyorsa demir taramıyordur! 🌙</li></ul>"
                    },
                    new()
                    {
                        Badge = "KART 3 / 3 • KAPTAN FARKI",
                        Title = "Acemi Hatası vs Kaptan Hareketi",
                        Emoji = "🏆",
                        BodyHtml = "Gece denizde sadece ışıklara bakarak diğer teknenin yönünü 1 saniyede anlayabilirsin:",
                        RookieMistake = "Demiri dibe bıraktıktan sonra derinlik kadar (1:1) kısa zincir verip gece demirin taramasına sebep olmak.",
                        CaptainMove = "Sakin havada en az 4-5 katı (rüzgarlı havada 7 katı!) kaloma ver ve geri vitesle mutlaka tuttuğunu test et!"
                    }
                },
                Questions = new()
                {
                    new()
                    {
                        QuestionText = "Türkiye ve Avrupa sularında (IALA-A) bir limana GİRERKEN kırmızı şamandıra hangi tarafında kalmalıdır?",
                        Options = new() { "İskele (Sol) tarafında", "Sancak (Sağ) tarafında", "Tam arkanda", "Üzerinden geçilir" },
                        CorrectOption = "İskele (Sol) tarafında",
                        ExplanationAnalogy = "Kendi kırmızı iskele fenerini kırmızı şamandırayla eşleştirerek güvenle gir! 🔴=🔴",
                        XpReward = 25
                    },
                    new()
                    {
                        QuestionText = "5 metre derinlikteki sakin bir koyda 5:1 kaloma kuralına göre kaç metre zincir/halat bırakılmalıdır?",
                        Options = new() { "25 metre", "5 metre", "10 metre", "2 metre" },
                        CorrectOption = "25 metre",
                        ExplanationAnalogy = "5m × 5 = 25 metre! Uzun zincir yatay çekiş sağlar ve demiri kuma gömer! ⚓",
                        XpReward = 25
                    },
                    new()
                    {
                        QuestionText = "Gece başka bir teknenin hem KIRMIZI hem YEŞİL fenerini aynı anda görüyorsan bu ne anlama gelir?",
                        Options = new() { "Tekne doğrudan sana doğru geliyor!", "Tekne senden uzaklaşıyor", "Tekne demirlemiş", "Tekne arızalı" },
                        CorrectOption = "Tekne doğrudan sana doğru geliyor!",
                        ExplanationAnalogy = "İki yan ışığı birden görüyorsan pruvası tam sana bakıyor — erkenden yol aç! 🚨",
                        XpReward = 25
                    },
                    new()
                    {
                        QuestionText = "Gece karanlıkta başka bir teknenin yalnızca TEK BİR BEYAZ fenerini görüyorsan muhtemelen ne görüyorsun?",
                        Options = new() { "Teknenin arkasını (pupa feneri) veya demirli bir tekneyi", "Teknenin iskele yanını", "Teknenin sancak yanını", "Liman girişini" },
                        CorrectOption = "Teknenin arkasını (pupa feneri) veya demirli bir tekneyi",
                        ExplanationAnalogy = "Pupa feneri ve demir feneri beyazdır — yani o tekne ya senden uzaklaşıyor ya da demirde! ⚪",
                        XpReward = 25
                    },
                    new()
                    {
                        QuestionText = "Demiri ve zinciri bıraktıktan sonra demirin dibe gerçekten tutunduğunu nasıl anlarsın?",
                        Options = new() { "Hafifçe geri vites verip teknenin sabit kaldığını görerek", "Sadece zincire bakarak", "Yelken açarak", "Bekleyip şansına güvenerek" },
                        CorrectOption = "Hafifçe geri vites verip teknenin sabit kaldığını görerek",
                        ExplanationAnalogy = "Kısa bir geri vites testi (setting the anchor) gece rüzgar çıktığında gönül rahatlığıyla uyumanı sağlar! 🌙",
                        XpReward = 25
                    }
                }
            }
        };

        private static List<LessonData> GetEnglishLessons() => new()
        {
            // ==================== ISLAND 1 ====================
            new()
            {
                Title = "Island 1: Boat Basics",
                ContentTitle = "Parts of a Sailboat",
                ContentEmoji = "⛵",
                KeyTakeaway = "PORT = Left (Red, 4 letters!), STARBOARD = Right (Green). BOW = Front, STERN = Back!",
                Slides = new()
                {
                    new()
                    {
                        Badge = "CARD 1 / 3 • VISUAL DIAGRAM",
                        Title = "Meet Your Sailboat",
                        Emoji = "⛵",
                        DiagramKey = "boat-parts",
                        BodyHtml = "<ul><li><b>Hull:</b> The floating main body of the boat.</li><li><b>Mast & Boom:</b> The tall vertical mast holds sails up; the horizontal boom holds the bottom of the mainsail.</li><li><b>Mainsail & Jib:</b> Big mainsail behind the mast; triangular jib in front.</li><li><b>Keel:</b> Heavy underwater fin that keeps the boat from tipping over!</li></ul>"
                    },
                    new()
                    {
                        Badge = "CARD 2 / 3 • REAL WORLD",
                        Title = "Why Sailors Never Say 'Left' or 'Right'",
                        Emoji = "🧭",
                        BodyHtml = "If you face backward on deck, your personal 'left' flips! So sailors use fixed boat sides:<ul><li><b>Bow:</b> The pointy front tip.</li><li><b>Stern:</b> The back end.</li><li><b>PORT:</b> Always the <b>LEFT</b> side when facing the bow (<i>PORT</i> and <i>LEFT</i> both have 4 letters!).</li><li><b>STARBOARD:</b> Always the <b>RIGHT</b> side when facing the bow.</li></ul>"
                    },
                    new()
                    {
                        Badge = "CARD 3 / 3 • CAPTAIN'S EDGE",
                        Title = "Rookie Mistake vs Captain Move",
                        Emoji = "🏆",
                        BodyHtml = "Knowing fixed boat sides immediately makes you sound and react like a seasoned crew member:",
                        RookieMistake = "Asking 'My left or your left?' when the skipper calls to release the port dock line.",
                        CaptainMove = "No matter which way you face, Port is ALWAYS the left side of the boat when looking toward the Bow!"
                    }
                },
                Questions = new()
                {
                    new()
                    {
                        QuestionText = "Which side of the boat is the 'PORT' side when facing forward?",
                        Options = new() { "Left Side", "Right Side", "Front Side", "Back Side" },
                        CorrectOption = "Left Side",
                        ExplanationAnalogy = "PORT and LEFT both have 4 letters! Easy-peasy! 🔴",
                        XpReward = 15
                    },
                    new()
                    {
                        QuestionText = "What heavy underwater fin stops a sailboat from capsizing when the wind heels it over?",
                        Options = new() { "The Keel", "The Mast", "The Boom", "The Jib" },
                        CorrectOption = "The Keel",
                        ExplanationAnalogy = "The keel works like the weighted bottom of a Weeble toy—it keeps you upright! ⚖️",
                        XpReward = 15
                    },
                    new()
                    {
                        QuestionText = "What is the triangular sail located IN FRONT of the mast called?",
                        Options = new() { "The Jib", "The Keel", "The Boom", "The Rudder" },
                        CorrectOption = "The Jib",
                        ExplanationAnalogy = "The Mainsail sits behind the mast; the triangular Jib leads the way at the front! ⛵",
                        XpReward = 15
                    },
                    new()
                    {
                        QuestionText = "What are the front and back ends of a sailboat called?",
                        Options = new() { "Bow (Front) and Stern (Back)", "Port and Starboard", "Tack and Jibe", "Mast and Boom" },
                        CorrectOption = "Bow (Front) and Stern (Back)",
                        ExplanationAnalogy = "You take a 'bow' in the front, and sit in the 'stern' at the back! 🌊",
                        XpReward = 15
                    },
                    new()
                    {
                        QuestionText = "If you are facing backward (toward the Stern) and the captain calls 'Grab the Starboard fender!', which side is it?",
                        Options = new() { "The boat's right side (which is currently to your left)", "Your personal right side", "Only the mast", "Under the keel" },
                        CorrectOption = "The boat's right side (which is currently to your left)",
                        ExplanationAnalogy = "Spot on! Port and Starboard are fixed to the BOAT, never to which way you face! 🧭",
                        XpReward = 15
                    }
                }
            },

            // ==================== ISLAND 2 ====================
            new()
            {
                Title = "Island 2: Wind & Points of Sail",
                ContentTitle = "The 360° Wind Wheel & Sail Trim",
                ContentEmoji = "🌬️",
                KeyTakeaway = "Avoid the No-Go Zone (0°±45°). Close Hauled = Tight, Beam Reach = Halfway (Fastest!), Running = Full Out!",
                Slides = new()
                {
                    new()
                    {
                        Badge = "CARD 1 / 3 • VISUAL DIAGRAM",
                        Title = "Points of Sail Wheel",
                        Emoji = "🌬️",
                        DiagramKey = "wind-rose",
                        BodyHtml = "Sailboats can't sail straight into the wind—that's the <b>No-Go Zone (In Irons)</b>. Instead, trim sails to match your wind angle:<ul><li><b>Close Hauled (~45°):</b> Closest angle upwind — sails pulled <b>tight</b>.</li><li><b>Beam Reach (90°):</b> Wind across your side — <b>fastest & easiest point of sail!</b></li><li><b>Running (180°):</b> Wind straight behind — sails <b>all the way out!</b></li></ul>"
                    },
                    new()
                    {
                        Badge = "CARD 2 / 3 • GOLDEN RULE",
                        Title = "The 'When in Doubt, Let It Out' Trick",
                        Emoji = "💨",
                        BodyHtml = "No math needed to trim like a pro! Just watch the front edge (luff) of your sail:<ul><li>1. Ease the sheet out slowly until the front edge starts to <b>flutter (luff)</b>.</li><li>2. Pull it back in JUST until the fluttering stops.</li><li>3. Boom! Your sail is now shaped like an <b>airplane wing</b> generating maximum forward lift! ✈️</li></ul>"
                    },
                    new()
                    {
                        Badge = "CARD 3 / 3 • CAPTAIN'S EDGE",
                        Title = "Rookie Mistake vs Captain Move",
                        Emoji = "🏆",
                        BodyHtml = "90% of beginners pull their sails in way too tight (over-trimming):",
                        RookieMistake = "Keeping sails cranked in tight on a Beam Reach, making the boat heel wildly and slow down.",
                        CaptainMove = "Ease the sheet until the luff barely flutters, then snug it slightly—flatter, faster, smoother sailing!"
                    }
                },
                Questions = new()
                {
                    new()
                    {
                        QuestionText = "What happens if you steer your bow straight into the wind?",
                        Options = new() { "Your sails flap and you stall 'In Irons'", "You hit top speed", "The boat flies", "The wind reverses" },
                        CorrectOption = "Your sails flap and you stall 'In Irons'",
                        ExplanationAnalogy = "The No-Go Zone (0°±45°) is your natural wind brake—turn 45° away to start moving! 🌬️",
                        XpReward = 15
                    },
                    new()
                    {
                        QuestionText = "Which point of sail has wind blowing at 90° across your side and is the fastest & easiest?",
                        Options = new() { "Beam Reach", "Close Hauled", "Running", "In Irons" },
                        CorrectOption = "Beam Reach",
                        ExplanationAnalogy = "On a Beam Reach your sail acts like a turbo airplane wing! ⚡",
                        XpReward = 15
                    },
                    new()
                    {
                        QuestionText = "When Running directly downwind (180°), how should your mainsail be trimmed?",
                        Options = new() { "Let all the way out", "Pulled in tight", "Halfway out", "Lowered to the deck" },
                        CorrectOption = "Let all the way out",
                        ExplanationAnalogy = "Open your sail wide like a parachute so the breeze pushes you forward! 🪂",
                        XpReward = 15
                    },
                    new()
                    {
                        QuestionText = "What is the easiest real-world rule for finding optimal sail trim?",
                        Options = new() { "Ease out until the front edge flutters, then pull in just until it stops", "Always pull as tight as possible", "Always let all ropes go", "Only use the engine" },
                        CorrectOption = "Ease out until the front edge flutters, then pull in just until it stops",
                        ExplanationAnalogy = "'When in doubt, let it out!' Just past the flutter is the fast sweet spot! 🎯",
                        XpReward = 15
                    },
                    new()
                    {
                        QuestionText = "If you get stuck 'In Irons', how do you start sailing forward again?",
                        Options = new() { "Steer the bow at least 45° left or right away from the wind", "Pull the sail tighter", "Wait without steering", "Drop the anchor" },
                        CorrectOption = "Steer the bow at least 45° left or right away from the wind",
                        ExplanationAnalogy = "Bear away 45° so the sail fills cleanly and powers you right out! ⛵",
                        XpReward = 15
                    }
                }
            },

            // ==================== ISLAND 3 ====================
            new()
            {
                Title = "Island 3: Essential Knots",
                ContentTitle = "The 4 Golden Sailing Knots",
                ContentEmoji = "🪢",
                KeyTakeaway = "Figure-8 stops, Reef joins, Bowline loops, Cleat Hitch locks to docks!",
                Slides = new()
                {
                    new()
                    {
                        Badge = "CARD 1 / 3 • VISUAL DIAGRAM",
                        Title = "4 Knots That Cover 95% of Sailing",
                        Emoji = "🪢",
                        DiagramKey = "knots-chart",
                        BodyHtml = "You don't need 100 knots—just master these <b>4 everyday heroes</b>:<ul><li><b>Figure-Eight:</b> Stopper knot at the end of a sheet.</li><li><b>Reef (Square) Knot:</b> Joins two equal lines.</li><li><b>Bowline:</b> Non-slip loop that never jams!</li><li><b>Cleat Hitch:</b> Figure-8 wraps securing dock lines.</li></ul>"
                    },
                    new()
                    {
                        Badge = "CARD 2 / 3 • MEMORY TRICK",
                        Title = "The Bowline 'Rabbit' Story 🐇",
                        Emoji = "🐇",
                        BodyHtml = "Every sailing school teaches the Bowline with this 3-second story:<ul><li>1. Make a small <b>rabbit hole</b> (loop) in the line.</li><li>2. The <b>rabbit</b> (short end) pops UP out of the hole.</li><li>3. Runs AROUND the <b>tree</b> (standing line) and dives BACK DOWN the hole!</li><li>Pull snug—rock-solid loop that breaks open effortlessly!</li></ul>"
                    },
                    new()
                    {
                        Badge = "CARD 3 / 3 • CAPTAIN'S EDGE",
                        Title = "Rookie Mistake vs Captain Move",
                        Emoji = "🏆",
                        BodyHtml = "A real sailor's knot has two qualities: <b>holds tight under load</b> and <b>unties in 2 seconds!</b>",
                        RookieMistake = "Tying 5 random granny knots onto a dock cleat so tightly you have to cut the rope to leave.",
                        CaptainMove = "1 base wrap + 2 figure-8 wraps + 1 locking hitch on a cleat—holds tons, releases in a snap!"
                    }
                },
                Questions = new()
                {
                    new()
                    {
                        QuestionText = "Which stopper knot keeps a sheet from slipping out through a pulley?",
                        Options = new() { "Figure-Eight Knot", "Reef Knot", "Bowline", "Clove Hitch" },
                        CorrectOption = "Figure-Eight Knot",
                        ExplanationAnalogy = "Shaped like an 8, it makes a chunky stopper at the line's tip! 🪢",
                        XpReward = 15
                    },
                    new()
                    {
                        QuestionText = "Which knot is called the 'King of Knots' for making a secure loop that never jams?",
                        Options = new() { "Bowline", "Figure-Eight", "Granny Knot", "Reef Knot" },
                        CorrectOption = "Bowline",
                        ExplanationAnalogy = "Up the rabbit hole, around the tree, back down the hole—that's the Bowline! 🐇",
                        XpReward = 15
                    },
                    new()
                    {
                        QuestionText = "How do you wrap a dock line around a T-shaped harbor cleat?",
                        Options = new() { "One base wrap, figure-8 wraps, and a locking hitch", "Five random granny knots", "A single loose loop", "Don't tie it" },
                        CorrectOption = "One base wrap, figure-8 wraps, and a locking hitch",
                        ExplanationAnalogy = "Cleat Hitch friction holds enormous tension yet releases in one second! ⚓",
                        XpReward = 15
                    },
                    new()
                    {
                        QuestionText = "What is the Reef (Square) Knot primarily used for?",
                        Options = new() { "Joining two lines of equal thickness together", "Anchoring a boat", "Stopping a line at a pulley", "Lifting heavy cargo" },
                        CorrectOption = "Joining two lines of equal thickness together",
                        ExplanationAnalogy = "'Right over left, left over right'—flat, tidy, and classic! 🪢",
                        XpReward = 15
                    },
                    new()
                    {
                        QuestionText = "What are the two most important traits of a great maritime knot?",
                        Options = new() { "Never slips under load and unties easily when needed", "Can never be untied again", "Uses the longest rope possible", "Looks bulky" },
                        CorrectOption = "Never slips under load and unties easily when needed",
                        ExplanationAnalogy = "Quick release in an emergency can save both boat and crew! ⏱️",
                        XpReward = 15
                    }
                }
            },

            // ==================== ISLAND 4 ====================
            new()
            {
                Title = "Island 4: Helm & Safety",
                ContentTitle = "Deck Safety & Emergency Drills",
                ContentEmoji = "🦺",
                KeyTakeaway = "Wear your PFD, duck the boom, 'One hand for the boat'! In MOB, spotter NEVER looks away!",
                Slides = new()
                {
                    new()
                    {
                        Badge = "CARD 1 / 3 • VISUAL DIAGRAM",
                        Title = "3 Golden Rules of Deck Safety",
                        Emoji = "🦺",
                        DiagramKey = "safety-boom",
                        BodyHtml = "Great captains make safety second nature:<ul><li><b>Wear a Lifejacket (PFD):</b> Essential for kids, beginners, and choppy seas.</li><li><b>Watch the Boom Arc:</b> Duck whenever the boom swings across during turns!</li><li><b>One Hand for the Boat:</b> Always hold a rail or grab handle while moving on deck.</li></ul>"
                    },
                    new()
                    {
                        Badge = "CARD 2 / 3 • EMERGENCY DRILL",
                        Title = "Man Overboard (MOB) — First 10 Seconds!",
                        Emoji = "🆘",
                        BodyHtml = "Stay calm and follow these 4 life-saving steps:<ul><li>1. Shout <b>'MAN OVERBOARD (Port/Starboard)!'</b></li><li>2. Toss a floating ring or cushion immediately to help them & mark the spot.</li><li>3. Assign ONE <b>Spotter</b> to point continuously and <b>never look away for even a second!</b></li><li>4. Hit the GPS MOB button and circle back under control.</li></ul>"
                    },
                    new()
                    {
                        Badge = "CARD 3 / 3 • CAPTAIN'S EDGE",
                        Title = "Rookie Mistake vs Captain Move",
                        Emoji = "🏆",
                        BodyHtml = "Most beginner injuries happen right at the dock—not out at sea:",
                        RookieMistake = "Sticking a hand or foot between the moving boat and the concrete dock to cushion a bump!",
                        CaptainMove = "NEVER put limbs between boat and dock! Use fenders or a boat hook—fiberglass heals cheaply, bones don't!"
                    }
                },
                Questions = new()
                {
                    new()
                    {
                        QuestionText = "What heavy horizontal spar swings across head-height during turns?",
                        Options = new() { "The Boom", "The Keel", "The Bow", "The Fender" },
                        CorrectOption = "The Boom",
                        ExplanationAnalogy = "It's called the 'Boom' because of the sound it makes if you forget to duck! 💥",
                        XpReward = 15
                    },
                    new()
                    {
                        QuestionText = "During a Man Overboard (MOB), what is the Spotter's #1 job?",
                        Options = new() { "Point continuously at the person in the water and never look away", "Go below deck for towels", "Drop the sails immediately", "Record a video" },
                        CorrectOption = "Point continuously at the person in the water and never look away",
                        ExplanationAnalogy = "Waves can hide a swimmer in seconds—continuous visual contact saves lives! 👀",
                        XpReward = 15
                    },
                    new()
                    {
                        QuestionText = "When approaching a dock slightly too fast, what must you NEVER do?",
                        Options = new() { "Put your hand or foot between the boat and the dock", "Lower a fender", "Shift briefly into reverse", "Call out distance to the helm" },
                        CorrectOption = "Put your hand or foot between the boat and the dock",
                        ExplanationAnalogy = "A multi-ton hull will crush a foot instantly—let fenders absorb the bump! 🛡️",
                        XpReward = 15
                    },
                    new()
                    {
                        QuestionText = "What does 'One hand for the boat, one hand for yourself' mean?",
                        Options = new() { "Always hold onto a sturdy part of the boat while moving on deck", "Pull two ropes at once", "Swim with one arm", "Steer with both hands off" },
                        CorrectOption = "Always hold onto a sturdy part of the boat while moving on deck",
                        ExplanationAnalogy = "One steady grip keeps you safely aboard when an unexpected wave hits! 🤝",
                        XpReward = 15
                    },
                    new()
                    {
                        QuestionText = "Which marine VHF radio channel is monitored worldwide for distress and emergency calls?",
                        Options = new() { "Channel 16", "Channel 1", "Channel 99", "FM Radio" },
                        CorrectOption = "Channel 16",
                        ExplanationAnalogy = "VHF Channel 16 is the universal 911 / 112 emergency lifeline of the seas! 📻",
                        XpReward = 15
                    }
                }
            },

            // ==================== ISLAND 5 ====================
            new()
            {
                Title = "Island 5: Rules of the Road",
                ContentTitle = "Maritime Right of Way (COLREGs)",
                ContentEmoji = "🧭",
                KeyTakeaway = "Starboard > Port | Leeward > Windward | Sail > Power | Overtaking Gives Way!",
                Slides = new()
                {
                    new()
                    {
                        Badge = "CARD 1 / 3 • VISUAL DIAGRAM",
                        Title = "2 Core Sailboat Priority Rules",
                        Emoji = "🧭",
                        DiagramKey = "colregs-rules",
                        BodyHtml = "No traffic lights at sea—just 2 crystal-clear sailboat rules:<ul><li><b>Opposite Tacks:</b> Boat on <b>Starboard Tack</b> (wind hitting right side, boom on left) stands on!</li><li><b>Same Tack:</b> The <b>Leeward</b> (downwind) boat stands on; the Windward boat gives way!</li></ul>"
                    },
                    new()
                    {
                        Badge = "CARD 2 / 3 • PECKING ORDER",
                        Title = "Sail, Power & Giant Ships",
                        Emoji = "🚢",
                        BodyHtml = "Priority follows <b>maneuverability</b> (harder to steer = higher priority):<ul><li>1. <b>Huge Commercial Ships / Ferries</b> in channels (always keep far clear!)</li><li>2. <b>Fishing Vessels</b> with nets deployed</li><li>3. <b>Sailboats</b> (under sail ONLY—turn on the engine and you become a powerboat!)</li><li>4. <b>Powerboats</b> and <b>ANY Overtaking Vessel</b> (passing from behind always gives way!).</li></ul>"
                    },
                    new()
                    {
                        Badge = "CARD 3 / 3 • CAPTAIN'S EDGE",
                        Title = "Rookie Mistake vs Captain Move",
                        Emoji = "🏆",
                        BodyHtml = "Being 'right' never justifies a collision—COLREGs Rule 2 puts collision avoidance above all else:",
                        RookieMistake = "Insisting 'I'm on Starboard tack!' and holding course even when the other boat clearly doesn't see you.",
                        CaptainMove = "Make give-way turns EARLY and OBVIOUS; and if someone fails to yield, steer clear anyway to stay safe!"
                    }
                },
                Questions = new()
                {
                    new()
                    {
                        QuestionText = "Two sailboats approach on opposite tacks. Which boat has the right of way?",
                        Options = new() { "Starboard tack (wind on right side)", "Port tack (wind on left side)", "The bigger boat", "The faster boat" },
                        CorrectOption = "Starboard tack (wind on right side)",
                        ExplanationAnalogy = "Starboard is king! If your boom is on the left, you're on Starboard tack! 👑",
                        XpReward = 20
                    },
                    new()
                    {
                        QuestionText = "When two sailboats are on the SAME tack, which boat must give way?",
                        Options = new() { "The Windward (upwind) boat", "The Leeward (downwind) boat", "Both must stop", "The boat with red sails" },
                        CorrectOption = "The Windward (upwind) boat",
                        ExplanationAnalogy = "The windward boat has clean wind and room to maneuver—it always yields to leeward! 🌬️",
                        XpReward = 20
                    },
                    new()
                    {
                        QuestionText = "If your sails are up AND your engine is running in gear, what are you legally under COLREGs?",
                        Options = new() { "A power-driven vessel!", "A sailboat", "A priority ship", "An anchored vessel" },
                        CorrectOption = "A power-driven vessel!",
                        ExplanationAnalogy = "The moment the engine pushes you, you lose sailboat priority and follow powerboat rules! ⚙️",
                        XpReward = 20
                    },
                    new()
                    {
                        QuestionText = "A fast sailboat is catching up from behind a slow powerboat. Who must give way?",
                        Options = new() { "The overtaking sailboat must give way!", "The powerboat gives way", "Whoever honks first", "Both turn right" },
                        CorrectOption = "The overtaking sailboat must give way!",
                        ExplanationAnalogy = "The overtaking rule beats everything: passing from behind ALWAYS keeps clear! 🏃",
                        XpReward = 20
                    },
                    new()
                    {
                        QuestionText = "In a narrow shipping channel, what should a sailboat do when a giant cargo ship approaches?",
                        Options = new() { "Keep well clear and give the big ship plenty of room", "Sail across its bow claiming sail priority", "Stop in the middle", "Pull alongside it" },
                        CorrectOption = "Keep well clear and give the big ship plenty of room",
                        ExplanationAnalogy = "Ships need miles to stop and can't see small boats close ahead—always stay clear! 🚢",
                        XpReward = 20
                    }
                }
            },

            // ==================== ISLAND 6 ====================
            new()
            {
                Title = "Island 6: Tacking & Jibing",
                ContentTitle = "Mastering Sailboat Turns",
                ContentEmoji = "🔄",
                KeyTakeaway = "Tacking = Bow through wind (zig-zag upwind). Jibing = Stern through wind (center mainsheet first!).",
                Slides = new()
                {
                    new()
                    {
                        Badge = "CARD 1 / 3 • VISUAL DIAGRAM",
                        Title = "Tacking vs Jibing",
                        Emoji = "🔄",
                        DiagramKey = "tack-jibe",
                        BodyHtml = "Two ways to switch which side the wind hits:<ul><li><b>Tacking:</b> Turn your <b>bow</b> through the wind. Smooth, gentle, and how we zig-zag upwind!</li><li><b>Jibing:</b> Turn your <b>stern</b> through the wind while going downwind. Requires controlling the boom!</li></ul>"
                    },
                    new()
                    {
                        Badge = "CARD 2 / 3 • 3-STEP TECHNIQUE",
                        Title = "How to Execute a Silky-Smooth Jibe",
                        Emoji = "⚡",
                        BodyHtml = "Never fear a jibe—just follow these 3 calm steps:<ul><li><b>1. Alert Crew:</b> Call 'Prepare to Jibe! Watch the boom!'</li><li><b>2. Center the Mainsheet:</b> Pull the boom near center so it can't build up whip speed!</li><li><b>3. Turn Gently & Ease:</b> Steer smoothly across; once the sail crosses, ease the sheet gently onto the new side!</li></ul>"
                    },
                    new()
                    {
                        Badge = "CARD 3 / 3 • CAPTAIN'S EDGE",
                        Title = "Rookie Mistake vs Captain Move",
                        Emoji = "🏆",
                        BodyHtml = "Stalling halfway through a tack is super common for beginners—here's the fix:",
                        RookieMistake = "Turning the helm too timidly at low speed and getting stuck head-to-wind (In Irons).",
                        CaptainMove = "Keep good boat speed before tacking, turn smoothly and decisively until the jib fills on the new side!"
                    }
                },
                Questions = new()
                {
                    new()
                    {
                        QuestionText = "Turning the BOW (front) of your sailboat through the wind is called what?",
                        Options = new() { "Tacking", "Jibing", "Anchoring", "Reefing" },
                        CorrectOption = "Tacking",
                        ExplanationAnalogy = "Tacking slices your nose cleanly through the wind to climb upwind! 🔄",
                        XpReward = 20
                    },
                    new()
                    {
                        QuestionText = "Just before performing a Jibe, what should you do with the mainsheet to keep the boom safe?",
                        Options = new() { "Pull it in toward the center of the boat", "Let it all the way out", "Untie it completely", "Release the rudder" },
                        CorrectOption = "Pull it in toward the center of the boat",
                        ExplanationAnalogy = "Less travel distance = gentle swing! Centering the boom prevents slamming! 🎯",
                        XpReward = 20
                    },
                    new()
                    {
                        QuestionText = "How do you reach an island directly upwind of your sailboat?",
                        Options = new() { "Zig-zag upwind using Close-Hauled tacks", "Point straight at it", "Run downwind", "Drop the sails" },
                        CorrectOption = "Zig-zag upwind using Close-Hauled tacks",
                        ExplanationAnalogy = "Like mountain switchbacks, 45° tacks carry you straight to upwind destinations! ⛰️",
                        XpReward = 20
                    },
                    new()
                    {
                        QuestionText = "When the skipper shouts 'Ready About!', what should the crew do?",
                        Options = new() { "Get ready on the sheets, reply 'Ready!', and watch the boom", "Go below deck", "Drop the lines overboard", "Stay silent" },
                        CorrectOption = "Get ready on the sheets, reply 'Ready!', and watch the boom",
                        ExplanationAnalogy = "Clear call-and-response keeps every maneuver smooth and safe! 🗣️",
                        XpReward = 20
                    },
                    new()
                    {
                        QuestionText = "When running downwind, if wind catches the wrong side of your mainsail unexpectedly, what happens?",
                        Options = new() { "An accidental (uncontrolled) Jibe!", "Going In Irons", "Perfect Beam Reach", "Anchor dragging" },
                        CorrectOption = "An accidental (uncontrolled) Jibe!",
                        ExplanationAnalogy = "Always watch your wind indicator downwind so a wave doesn't trigger a surprise jibe! ⚠️",
                        XpReward = 20
                    }
                }
            },

            // ==================== ISLAND 7 ====================
            new()
            {
                Title = "Island 7: Weather & Beaufort",
                ContentTitle = "Reading Wind, Gusts & Reefing",
                ContentEmoji = "⛅",
                KeyTakeaway = "8–15 Kn is ideal! Dark ripples = gust arriving. If you wonder whether to reef, REEF NOW!",
                Slides = new()
                {
                    new()
                    {
                        Badge = "CARD 1 / 3 • VISUAL DIAGRAM",
                        Title = "Beaufort Wind Scale Guide",
                        Emoji = "⛅",
                        DiagramKey = "beaufort-scale",
                        BodyHtml = "Wind is measured in <b>Knots</b> (1 Kn ≈ 1.85 km/h) and the <b>Beaufort Scale (0–12)</b>:<ul><li><b>8–15 Knots (Force 3–4):</b> Dream conditions for beginner sailing!</li><li><b>16–22 Knots (Force 5):</b> Whitecaps form—time to <b>Reef</b> (shrink your sail)!</li><li><b>25+ Knots (Force 6+):</b> Stay in harbor and enjoy coffee! ☕</li></ul>"
                    },
                    new()
                    {
                        Badge = "CARD 2 / 3 • SPOTTING GUSTS",
                        Title = "See Gusts 10 Seconds Before They Hit!",
                        Emoji = "👀",
                        BodyHtml = "Wind is invisible, yet it paints clear footprints on the sea:<ul><li>Look upwind: <b>Dark, ruffled patches</b> racing across the water are gusts arriving!</li><li>If a gust heels your boat too hard, don't panic: simply <b>ease the mainsheet</b> to spill excess wind—the boat pops right back up!</li></ul>"
                    },
                    new()
                    {
                        Badge = "CARD 3 / 3 • CAPTAIN'S EDGE",
                        Title = "Rookie Mistake vs Captain Move",
                        Emoji = "🏆",
                        BodyHtml = "Sailing's most famous proverb: <i>'The first moment you wonder if you should reef is the exact time to reef!'</i>",
                        RookieMistake = "Carrying full sails in 20+ knots while heeling sideways and fighting heavy rudder pull.",
                        CaptainMove = "Reef early! A balanced, flatter sailboat actually sails FASTER and far more comfortably!"
                    }
                },
                Questions = new()
                {
                    new()
                    {
                        QuestionText = "A dark, ruffled patch racing across the water toward you signals what?",
                        Options = new() { "An approaching wind gust", "Shallow coral rocks", "Dead calm ahead", "Warm currents" },
                        CorrectOption = "An approaching wind gust",
                        ExplanationAnalogy = "Dark ripples are wind footprints on the sea—get ready on the mainsheet! 💨",
                        XpReward = 20
                    },
                    new()
                    {
                        QuestionText = "What is the nautical term for reducing your sail size when the wind gets strong?",
                        Options = new() { "Reefing", "Tacking", "Jibing", "Running" },
                        CorrectOption = "Reefing",
                        ExplanationAnalogy = "Like switching to a sturdy compact umbrella in a squall—reefing keeps you in control! ☂️",
                        XpReward = 20
                    },
                    new()
                    {
                        QuestionText = "Which wind range is the sweet spot for relaxed beginner sailing?",
                        Options = new() { "8 - 15 Knots (Force 3-4)", "0 Knots (Calm)", "30 - 40 Knots (Gale)", "65+ Knots (Hurricane)" },
                        CorrectOption = "8 - 15 Knots (Force 3-4)",
                        ExplanationAnalogy = "8–15 Knots fills sails crisply without overpowering the helm! 🌤️",
                        XpReward = 20
                    },
                    new()
                    {
                        QuestionText = "If a sudden gust makes the boat heel uncomfortably, what instantly flattens the boat back up?",
                        Options = new() { "Ease the mainsheet to spill extra wind", "Pull the mainsheet tighter", "Drop the anchor", "Move crew to the low side" },
                        CorrectOption = "Ease the mainsheet to spill extra wind",
                        ExplanationAnalogy = "Easing the sheet is like lifting off the gas pedal—instant balance! ⛵",
                        XpReward = 20
                    },
                    new()
                    {
                        QuestionText = "Roughly how fast is 10 Knots in kilometers per hour?",
                        Options = new() { "About 18.5 km/h", "About 5 km/h", "About 60 km/h", "About 100 km/h" },
                        CorrectOption = "About 18.5 km/h",
                        ExplanationAnalogy = "1 Knot = 1 nautical mile/hour ≈ 1.85 km/h (so 10 Kn ≈ 18.5 km/h)! 📏",
                        XpReward = 20
                    }
                }
            },

            // ==================== ISLAND 8 ====================
            new()
            {
                Title = "Island 8: Buoys & Anchoring",
                ContentTitle = "Nav Lights, Buoys & 5:1 Anchoring",
                ContentEmoji = "⚓",
                KeyTakeaway = "Port = Red, Starboard = Green, Stern = White. IALA-A: Red on Port entering! Drop 5:1 scope!",
                Slides = new()
                {
                    new()
                    {
                        Badge = "CARD 1 / 3 • VISUAL DIAGRAM",
                        Title = "Night Lights & 5:1 Anchor Scope",
                        Emoji = "⚓",
                        DiagramKey = "buoys-lights",
                        BodyHtml = "<ul><li><b>Navigation Lights:</b> Port (Left) = <b>Red</b>, Starboard (Right) = <b>Green</b>, Stern (Back) = <b>White</b>.</li><li><b>IALA-A Buoys (Europe & Med):</b> Entering harbor, keep <b>Red</b> on Port (Left) and <b>Green</b> on Starboard (Right)!</li><li><b>5:1 Anchor Scope:</b> In 4m depth, let out at least <b>20m</b> of rode so the pull is horizontal!</li></ul>"
                    },
                    new()
                    {
                        Badge = "CARD 2 / 3 • STEP-BY-STEP",
                        Title = "Anchoring Like a Pro in a Quiet Cove",
                        Emoji = "🏝️",
                        BodyHtml = "4 simple steps for a peaceful night on the hook:<ul><li><b>1. Head Into Wind & Stop:</b> Point bow upwind and wait until completely stopped.</li><li><b>2. Lower & Pay Out:</b> Lower (never throw!) anchor to seabed, then pay out <b>5× the depth</b> as you drift back.</li><li><b>3. Gently Reverse to Set:</b> Apply light reverse throttle to dig the anchor flukes firmly into sand/mud!</li><li><b>4. Pick Shore Landmarks:</b> Line up two points on shore—if they stay aligned, you're holding rock solid! 🌙</li></ul>"
                    },
                    new()
                    {
                        Badge = "CARD 3 / 3 • CAPTAIN'S EDGE",
                        Title = "Rookie Mistake vs Captain Move",
                        Emoji = "🏆",
                        BodyHtml = "A short anchor chain lifts the anchor straight off the bottom:",
                        RookieMistake = "Dropping only 1:1 or 2:1 scope in a bay and waking up drifting toward the rocks.",
                        CaptainMove = "Use at least 5:1 scope in calm weather (7:1 in strong wind) and ALWAYS test-set in gentle reverse!"
                    }
                },
                Questions = new()
                {
                    new()
                    {
                        QuestionText = "In European & Mediterranean waters (IALA-A), when ENTERING a harbor, which side do you keep Red buoys on?",
                        Options = new() { "Port (Left) side", "Starboard (Right) side", "Behind you", "Sail straight over them" },
                        CorrectOption = "Port (Left) side",
                        ExplanationAnalogy = "In Europe/Med (IALA-A), match your red Port light to the red Port buoy! 🔴=🔴",
                        XpReward = 25
                    },
                    new()
                    {
                        QuestionText = "In a calm 5-meter deep cove, how much anchor rode should you let out using the 5:1 scope rule?",
                        Options = new() { "25 meters", "5 meters", "10 meters", "2 meters" },
                        CorrectOption = "25 meters",
                        ExplanationAnalogy = "5m × 5 = 25 meters! Horizontal pull digs the flukes deep into the seabed! ⚓",
                        XpReward = 25
                    },
                    new()
                    {
                        QuestionText = "At night, if you see BOTH a Red and a Green light on another vessel at once, what does it mean?",
                        Options = new() { "It is heading straight toward you!", "It is moving away", "It is anchored", "It is disabled" },
                        CorrectOption = "It is heading straight toward you!",
                        ExplanationAnalogy = "Seeing both sidelights means its bow is pointed right at you—steer clear early! 🚨",
                        XpReward = 25
                    },
                    new()
                    {
                        QuestionText = "At night, if you see ONLY a single steady WHITE light on the water ahead, what are you likely looking at?",
                        Options = new() { "A boat's stern (moving away) or an anchored vessel", "A boat's port side", "A boat's starboard side", "A red channel buoy" },
                        CorrectOption = "A boat's stern (moving away) or an anchored vessel",
                        ExplanationAnalogy = "Both stern lights and anchor lights are white—pass carefully with plenty of room! ⚪",
                        XpReward = 25
                    },
                    new()
                    {
                        QuestionText = "After paying out 5:1 anchor scope, how do you verify the anchor has truly dug into the seabed?",
                        Options = new() { "Apply gentle reverse throttle and confirm the boat stops moving back", "Just look at the chain", "Hoist the mainsail", "Hope for the best" },
                        CorrectOption = "Apply gentle reverse throttle and confirm the boat stops moving back",
                        ExplanationAnalogy = "A gentle reverse test locks the anchor in so you sleep peacefully all night! 🌙",
                        XpReward = 25
                    }
                }
            }
        };
    }
}
