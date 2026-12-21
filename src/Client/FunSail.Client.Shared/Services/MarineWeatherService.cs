using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace FunSail.Client.Shared.Services
{
    public record SailingWeatherSpot(string Id, string NameTr, string NameEn, double Lat, double Lon, string RegionFlag);

    public class HourlyWindPoint
    {
        public string HourLabel { get; set; } = "";
        public double WindKnots { get; set; }
        public double GustKnots { get; set; }
        public int DirectionDeg { get; set; }
    }

    public class LiveMarineReport
    {
        public bool IsSuccess { get; set; }
        public bool IsOffline { get; set; }
        public DateTime FetchedAt { get; set; }
        public string SpotName { get; set; } = "";
        public double WindKnots { get; set; }
        public double GustKnots { get; set; }
        public int WindDirectionDeg { get; set; }
        public double AirTempC { get; set; }
        public double PressureHpa { get; set; }
        public int HumidityPercent { get; set; }
        public int WeatherCode { get; set; }

        public bool HasMarineData { get; set; }
        public double WaveHeightMeters { get; set; }
        public double WavePeriodSec { get; set; }
        public double? SeaTempC { get; set; }

        public int BeaufortForce => MarineWeatherService.KnotsToBeaufort(WindKnots);
        public List<HourlyWindPoint> NextHours { get; set; } = new();
    }

    public record WindRoseInfo(
        string Id,
        int AngleDeg,
        string NameTr,
        string NameEn,
        string SectorLabel,
        string CharacterTr,
        string CharacterEn,
        string SeaEffectTr,
        string SeaEffectEn,
        string ShelterTipTr,
        string ShelterTipEn,
        string ColorHex);

    public record BeaufortLevelInfo(
        int Force,
        string KnotsRange,
        string WaveMeters,
        string NameTr,
        string NameEn,
        string SeaLookTr,
        string SeaLookEn,
        string SailAdviceTr,
        string SailAdviceEn,
        string SeverityColor);

    public class MarineWeatherService
    {
        private static readonly HttpClient _http = new()
        {
            Timeout = TimeSpan.FromSeconds(8)
        };

        public static IReadOnlyList<SailingWeatherSpot> Spots { get; } = new List<SailingWeatherSpot>
        {
            new("gocek", "Göcek Koyları", "Gocek Bays", 36.750, 28.940, "🇹🇷"),
            new("bodrum", "Bodrum / Turgutreis", "Bodrum / Turgutreis", 37.034, 27.430, "🇹🇷"),
            new("marmaris", "Marmaris Körfezi", "Marmaris Bay", 36.851, 28.274, "🇹🇷"),
            new("cesme", "Çeşme / Alaçatı", "Cesme / Alacati", 38.323, 26.306, "🇹🇷"),
            new("kas", "Kaş / Kekova", "Kas / Kekova", 36.201, 29.640, "🇹🇷"),
            new("fethiye", "Fethiye / Ölüdeniz", "Fethiye / Oludeniz", 36.622, 29.115, "🇹🇷"),
            new("datca", "Datça / Knidos", "Datca / Knidos", 36.723, 27.685, "🇹🇷"),
            new("kusadasi", "Kuşadası", "Kusadasi", 37.860, 27.260, "🇹🇷"),
            new("ayvalik", "Ayvalık / Cunda", "Ayvalik / Cunda", 39.319, 26.693, "🇹🇷"),
            new("istanbul", "İstanbul / Kalamış", "Istanbul / Kalamis", 40.975, 29.038, "🇹🇷"),
            new("athens", "Atina / Alimos", "Athens / Alimos", 37.912, 23.704, "🇬🇷"),
            new("split", "Split / Adriyatik", "Split / Adriatic", 43.504, 16.439, "🇭🇷")
        };

        public static IReadOnlyList<WindRoseInfo> WindRose { get; } = new List<WindRoseInfo>
        {
            new("yildiz", 0, "Yıldız", "North (Yildiz)", "N • 0°",
                "Kuzeyden eser; serin, kuru ve genelde kararlıdır.",
                "Blows from due North; cool, dry, and generally steady.",
                "Açık denizde düzenli dalga yapar, görüş mesafesi çok nettir.",
                "Creates regular waves offshore with crystal-clear visibility.",
                "Kuzeye kapalı güneye bakan koylarda (ör. Göcek kuzey koyları) süt limandır.",
                "Anchor on the south side of headlands sheltered from the North.", "#0284c7"),
            new("poyraz", 45, "Poyraz", "Northeast (Poyraz)", "NE • 45°",
                "Marmara ve Kuzey Ege'nin en yaygın, sert ve soğuk rüzgarıdır.",
                "Dominant brisk, cool wind of Marmara and the Northern Aegean.",
                "Kısa periyotlu, dik ve sık dalgalar oluşturur; öğleden sonra sertleşir.",
                "Builds steep, choppy short-period waves; strengthens in the afternoon.",
                "Kuzeydoğuya kapalı, güneybatıya bakan koyları seçin; burun çevresinde sağanaklara dikkat!",
                "Seek bays sheltered from NE; watch for accelerating gusts around headlands!", "#0369a1"),
            new("gundogusu", 90, "Gündoğusu", "East (Levante)", "E • 90°",
                "Doğudan eser; Ege'de daha nadirdir, genelde hava değişimi öncesinde görülür.",
                "Blows from the East; less frequent in the Aegean, often signals weather transitions.",
                "Sakin başlar ama uzun süre eserse doğuya açık marinalarda solugan (swell) yapar.",
                "Starts mild but sustained Easterlies send swell into East-facing harbors.",
                "Batıya bakan koylar ve ada arkaları tam koruma sağlar.",
                "West-facing coves and lee of islands provide full shelter.", "#0d9488"),
            new("kesisleme", 135, "Keşişleme (Sirokko)", "Southeast (Sirocco)", "SE • 135°",
                "Güneydoğudan gelen sıcak, nemli ve bazen çöl tozu taşıyan rüzgardır.",
                "Warm, humid wind from the Southeast; sometimes brings hazy skies.",
                "Uzun ve ağır dalgalar üretir, ardından yağmur cephesi gelebilir.",
                "Generates long rolling swells and often precedes a rain front.",
                "Kuzeybatıya açık koyları tercih edin; barometreyi takip edin.",
                "Anchor sheltered from SE and monitor barometer pressure drops.", "#d97706"),
            new("kible", 180, "Kıble", "South (Kible)", "S • 180°",
                "Güneyden eser; ılık, nemli ve hızla Lodos'a dönebilen rüzgardır.",
                "Warm, moist southerly wind that can quickly veer into strong Lodos (SW).",
                "Güneye bakan tüm Akdeniz koylarına doğrudan dalga sokar!",
                "Sends direct swell straight into South-facing Mediterranean anchorages!",
                "Kuzey yamaçların arkasına sığının; güneye açık koylarda gecelemeyin.",
                "Never overnight in open South-facing bays when Kible is forecast.", "#ea580c"),
            new("lodos", 225, "Lodos", "Southwest (Lodos)", "SW • 225°",
                "Güneydoğu-Güneybatı cephesinin en meşhur, sıcak ve fırtınalı rüzgarı! Kışın ve baharda tehlikelidir.",
                "Famous warm, gusty Southwestern storm wind! Especially dangerous in winter & spring.",
                "Aniden 25–40 Kn sağanaklarla gelir, büyük ve düzensiz dalgalar yapar.",
                "Arrives with sudden 25–40 Kn gusts and large, confused seas.",
                "Lodos öncesi barometre hızla düşer! Kesinlikle güneybatıya tamamen kapalı marinaya sığının.",
                "Barometer drops sharply before Lodos! Move into a SW-protected marina early.", "#dc2626"),
            new("gunbatisi", 270, "Günbatısı", "West (Ponente)", "W • 270°",
                "Batıdan eser; yazın Akdeniz kıyılarında ferahlatıcı deniz meltemi olarak keyiflidir.",
                "Blows from the West; pleasant cooling afternoon sea breeze along Med coasts.",
                "Genelde 10–18 Kn arası dengeli seyir sunar; güneş batarken zayıflar.",
                "Typically offers steady 10–18 Kn sailing and fades around sunset.",
                "Doğu yakasına bakan koylar sakin kalır; akşam üstü dalganın yatmasını bekleyin.",
                "East-facing bays remain calm; seas usually flatten after sunset.", "#7c3aed"),
            new("karayel", 315, "Karayel / Meltem", "Northwest (Meltemi)", "NW • 315°",
                "Ege yazlarının efsanesi! Karayel serin ve berraktır; yaz Meltemi (NW-N) sabah başlar, 15:00'te zirve yapar, akşam diner.",
                "The iconic Aegean summer wind! Meltemi (NW–N) builds late morning, peaks around 15:00, and drops at dusk.",
                "Güneşli ama 15–25 Kn sert rüzgar ve beyaz köpüklü dalgalar! Rüzgar altı adalarda sert sağanaklar (katabatik) iner.",
                "Sunny skies with 15–25 Kn gusts and whitecaps! Watch for strong katabatic gusts off high islands.",
                "Sabah 07:00–11:00 arası yola çıkıp 15:00'te korunaklı koya demirlemek altın Ege kuralıdır!",
                "Golden Aegean rule: sail early (07:00–11:00) and anchor before the 15:00 Meltemi peak!", "#2563eb")
        };

        public static IReadOnlyList<BeaufortLevelInfo> BeaufortScale { get; } = new List<BeaufortLevelInfo>
        {
            new(0, "0–1 Kn", "0.0 m", "Süt Liman (Sakin)", "Calm", "Deniz ayna gibi dümdüz, hiç kırışıklık yok.", "Sea is mirror-smooth with zero ripples.", "Yelken işlemez — motor seyri veya yüzme keyfi!", "No sailing wind—motor or enjoy a swim!", "#10b981"),
            new(1, "1–3 Kn", "0.1 m", "Esinti", "Light Air", "Balık pulu gibi ince kırışıklıklar, köpük yok.", "Tiny scale-like ripples, no foam.", "Çok hafif yelken — drifter/gennaker veya motor.", "Very light sailing—gennaker or motor.", "#10b981"),
            new(2, "4–6 Kn", "0.2–0.3 m", "Hafif Rüzgar", "Light Breeze", "Küçük dalgacıklar, tepeleri kırılmıyor.", "Small wavelets, glassy crests not breaking.", "Yeni başlayanlar için en keyifli tam yelken eğitimi!", "Ideal beginner full-sail practice breeze!", "#10b981"),
            new(3, "7–10 Kn", "0.6–1.0 m", "Tatlı Rüzgar", "Gentle Breeze", "Büyük dalgacıklar, tek tük beyaz köpük başlar.", "Large wavelets, scattered whitecaps appear.", "Mükemmel yelken havası! Tam ana yelken + tam cenova.", "Sweet-spot sailing! Full main + full jib.", "#0ea5e9"),
            new(4, "11–16 Kn", "1.0–1.5 m", "Mutedil (Orta) Rüzgar", "Moderate Breeze", "Uzayan dalgalar, beyaz köpükler sıklaşır.", "Longer waves, fairly frequent whitecaps.", "Harika süratli yelken! 15 Kn üzeri 1. Camadan düşün.", "Fast fun sailing! Consider Reef 1 above 15 Kn.", "#0284c7"),
            new(5, "17–21 Kn", "2.0–2.5 m", "Firik / Sertçe", "Fresh Breeze", "Orta boy dalgalar, her yerde beyaz köpük ve serpinti.", "Moderate waves, many whitecaps and some spray.", "1. Camadan vur, cenovayı %25 küçült, can yeleği giy!", "Take Reef 1, furl jib 25%, wear lifejackets!", "#f59e0b"),
            new(6, "22–27 Kn", "3.0–4.0 m", "Kuvvetli Rüzgar", "Strong Breeze", "Büyük dalgalar oluşur, köpük şeritleri ve yoğun serpinti.", "Large waves forming, extensive foam crests and spray.", "2. Camadan + küçük flok! Acemi kaptanlar limanda kalmalı.", "Reef 2 + small jib! Beginners stay in port.", "#ea580c"),
            new(7, "28–33 Kn", "4.0–5.5 m", "Fırtınamsı", "Near Gale", "Deniz kabarır, rüzgar yönünde beyaz köpük şeritleri uzar.", "Sea heaps up, white foam blown in streaks.", "Sadece tecrübeli açık deniz ekibi! Emniyet kemeri şart.", "Experienced offshore crew only! Harnesses mandatory.", "#dc2626"),
            new(8, "34–40 Kn", "5.5–7.5 m", "Fırtına", "Gale", "Yüksek dalgalar, kırılan tepeler ve yoğun su serpintisi.", "Moderately high waves, breaking crests & dense spindrift.", "FIRTINA! Fırtına floku / denize çıkma — güvenli marinada kal!", "GALE! Do not depart—stay moored with doubled dock lines!", "#b91c1c"),
            new(9, "41–47 Kn", "7.0–10.0 m", "Kuvvetli Fırtına", "Strong Gale", "Çok yüksek dalgalar, görüş serpintiden azalır.", "High waves, dense foam streaks, reduced visibility.", "TEHLİKE! Kesinlikle limanda kal, halat ve usturmaçaları çiftle.", "DANGER! Stay in port; double all lines & fenders.", "#991b1b"),
            new(10, "48–55 Kn", "9.0–12.5 m", "Tam Fırtına", "Storm", "Dev dalgalar, deniz yüzeyi neredeyse tamamen beyazlar.", "Very high overhanging waves; sea surface turns white.", "ACİL DURUM / TAM FIRTINA! Açık denizde seyir yasak.", "STORM ALERT! Extreme maritime hazard.", "#7f1d1d")
        };

        public static int KnotsToBeaufort(double knots) => knots switch
        {
            < 1 => 0,
            < 4 => 1,
            < 7 => 2,
            < 11 => 3,
            < 17 => 4,
            < 22 => 5,
            < 28 => 6,
            < 34 => 7,
            < 41 => 8,
            < 48 => 9,
            < 56 => 10,
            < 64 => 11,
            _ => 12
        };

        public static WindRoseInfo GetWindInfoForAngle(int deg)
        {
            int norm = ((deg % 360) + 360) % 360;
            int idx = ((int)Math.Round(norm / 45.0)) % 8;
            return WindRose[idx];
        }

        public static (string Level, string TitleTr, string TitleEn, string AdviceTr, string AdviceEn) EvaluateSailingAdvisory(LiveMarineReport r)
        {
            if (r.WindKnots >= 21 || r.GustKnots >= 27 || (r.HasMarineData && r.WaveHeightMeters >= 1.7))
            {
                return (
                    "danger",
                    "🔴 Sert Hava — Limanda Kal!",
                    "🔴 Strong Conditions — Stay in Port!",
                    "Rüzgar veya dalga acemi/orta seviye için yüksek. Çıkılacaksa 2. camadan, can yeleği ve emniyet kemeri şart!",
                    "Wind or waves are high for beginners. If departing, Reef 2, lifejackets, and harnesses are mandatory!"
                );
            }
            if (r.WindKnots >= 13 || r.GustKnots >= 18 || (r.HasMarineData && r.WaveHeightMeters >= 0.9))
            {
                return (
                    "caution",
                    "🟡 Keyifli Ama Canlı Hava — Dikkatli Seyir",
                    "🟡 Lively Breeze — Sail With Caution",
                    "Süratli ve keyifli yelken havası! Sağanaklara karşı 1. camadanı hazır tut, bumbaya dikkat et.",
                    "Brisk, exciting sailing breeze! Keep Reef 1 ready for gusts and watch the boom."
                );
            }
            return (
                "safe",
                "🟢 İdeal Yelken & Eğitim Havası!",
                "🟢 Ideal Sailing & Training Weather!",
                "Sakin deniz ve dengeli rüzgar. Yeni başlayanlar, limana yanaşma ve koyda demirleme için harika koşullar!",
                "Calm sea and gentle wind. Fantastic conditions for beginners, docking practice, and cove anchoring!"
            );
        }

        public async Task<LiveMarineReport> FetchLiveReportAsync(SailingWeatherSpot spot)
        {
            var report = new LiveMarineReport
            {
                SpotName = spot.NameTr,
                FetchedAt = DateTime.Now
            };

            string lat = spot.Lat.ToString("0.000", CultureInfo.InvariantCulture);
            string lon = spot.Lon.ToString("0.000", CultureInfo.InvariantCulture);

            string weatherUrl = $"https://api.open-meteo.com/v1/forecast?latitude={lat}&longitude={lon}&current=temperature_2m,relative_humidity_2m,surface_pressure,wind_speed_10m,wind_direction_10m,wind_gusts_10m,weather_code&hourly=wind_speed_10m,wind_direction_10m,wind_gusts_10m&wind_speed_unit=kn&forecast_days=1&timezone=auto";
            string marineUrl = $"https://marine-api.open-meteo.com/v1/marine?latitude={lat}&longitude={lon}&current=wave_height,wave_period,sea_surface_temperature&timezone=auto";

            try
            {
                var weatherTask = _http.GetStringAsync(weatherUrl);
                var marineTask = SafeGetStringAsync(marineUrl);
                await Task.WhenAll((Task)weatherTask, marineTask);

                using (var wDoc = JsonDocument.Parse(weatherTask.Result))
                {
                    if (wDoc.RootElement.TryGetProperty("current", out var cur))
                    {
                        report.AirTempC = GetDouble(cur, "temperature_2m");
                        report.HumidityPercent = (int)Math.Round(GetDouble(cur, "relative_humidity_2m"));
                        report.PressureHpa = Math.Round(GetDouble(cur, "surface_pressure"), 1);
                        report.WindKnots = Math.Round(GetDouble(cur, "wind_speed_10m"), 1);
                        report.WindDirectionDeg = (int)Math.Round(GetDouble(cur, "wind_direction_10m"));
                        report.GustKnots = Math.Round(GetDouble(cur, "wind_gusts_10m"), 1);
                        report.WeatherCode = (int)Math.Round(GetDouble(cur, "weather_code"));
                        report.IsSuccess = true;
                    }

                    if (wDoc.RootElement.TryGetProperty("hourly", out var hourly) &&
                        hourly.TryGetProperty("time", out var times) &&
                        hourly.TryGetProperty("wind_speed_10m", out var speeds) &&
                        hourly.TryGetProperty("wind_gusts_10m", out var gusts) &&
                        hourly.TryGetProperty("wind_direction_10m", out var dirs))
                    {
                        int nowHour = DateTime.Now.Hour;
                        int count = times.GetArrayLength();
                        for (int i = 0; i < count && report.NextHours.Count < 6; i++)
                        {
                            var tStr = times[i].GetString() ?? "";
                            if (tStr.Length >= 16 && int.TryParse(tStr.Substring(11, 2), out int hr) && hr >= nowHour)
                            {
                                report.NextHours.Add(new HourlyWindPoint
                                {
                                    HourLabel = $"{hr:00}:00",
                                    WindKnots = Math.Round(speeds[i].GetDouble(), 0),
                                    GustKnots = Math.Round(gusts[i].GetDouble(), 0),
                                    DirectionDeg = (int)Math.Round(dirs[i].GetDouble())
                                });
                            }
                        }
                    }
                }

                var marineJson = marineTask.Result;
                if (!string.IsNullOrWhiteSpace(marineJson))
                {
                    using var mDoc = JsonDocument.Parse(marineJson);
                    if (mDoc.RootElement.TryGetProperty("current", out var mCur))
                    {
                        if (mCur.TryGetProperty("wave_height", out var wh) && wh.ValueKind == JsonValueKind.Number)
                        {
                            report.HasMarineData = true;
                            report.WaveHeightMeters = Math.Round(wh.GetDouble(), 2);
                        }
                        if (mCur.TryGetProperty("wave_period", out var wp) && wp.ValueKind == JsonValueKind.Number)
                        {
                            report.WavePeriodSec = Math.Round(wp.GetDouble(), 1);
                        }
                        if (mCur.TryGetProperty("sea_surface_temperature", out var st) && st.ValueKind == JsonValueKind.Number)
                        {
                            report.SeaTempC = Math.Round(st.GetDouble(), 1);
                        }
                    }
                }
            }
            catch
            {
                report.IsSuccess = false;
                report.IsOffline = true;
            }

            return report;
        }

        private static async Task<string?> SafeGetStringAsync(string url)
        {
            try
            {
                return await _http.GetStringAsync(url);
            }
            catch
            {
                return null;
            }
        }

        private static double GetDouble(JsonElement obj, string prop)
        {
            if (obj.TryGetProperty(prop, out var el) && el.ValueKind == JsonValueKind.Number)
                return el.GetDouble();
            return 0;
        }
    }
}
