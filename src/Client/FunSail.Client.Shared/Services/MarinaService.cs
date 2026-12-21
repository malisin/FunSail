using System;
using System.Collections.Generic;
using System.Linq;

namespace FunSail.Client.Shared.Services
{
    public class MarinaInfo
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string CityEn { get; set; } = string.Empty;
        public string CountryEn { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty; // "Marina", "Port", "YachtClub"
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public double MaxDraft { get; set; } // meters
        public int Capacity { get; set; } // berths
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Website { get; set; } = string.Empty;
        public string VhfChannel { get; set; } = string.Empty;
        public List<string> Amenities { get; set; } = new();
        public string DescriptionTr { get; set; } = string.Empty;
        public string DescriptionEn { get; set; } = string.Empty;

        public string GetDescription(string lang)
        {
            return lang == "tr" ? DescriptionTr : DescriptionEn;
        }

        public string GetLocationLabel(string lang)
        {
            if (lang == "tr") return $"{City}, {Country}";
            var c = string.IsNullOrWhiteSpace(CityEn) ? City : CityEn;
            var co = string.IsNullOrWhiteSpace(CountryEn) ? Country : CountryEn;
            return c.Equals(co, StringComparison.OrdinalIgnoreCase) ? co : $"{c}, {co}";
        }
    }

    public class MarinaService
    {
        private readonly List<MarinaInfo> _marinas;

        public MarinaService()
        {
            _marinas = new List<MarinaInfo>
            {
                new MarinaInfo
                {
                    Id = "yalikavak",
                    Name = "Yalıkavak Marina",
                    City = "Bodrum",
                    Country = "Türkiye",
                    CityEn = "Bodrum",
                    CountryEn = "Turkey",
                    Category = "Marina",
                    Latitude = 37.1030,
                    Longitude = 27.2870,
                    MaxDraft = 7.0,
                    Capacity = 620,
                    Phone = "+90 252 311 0600",
                    Email = "info@yalikavakmarina.com.tr",
                    Website = "https://yalikavakmarina.com.tr",
                    VhfChannel = "72",
                    Amenities = new List<string> { "Water", "Electricity", "Fuel", "WiFi", "Repair", "Restroom", "Security", "Helipad", "Shopping" },
                    DescriptionTr = "Dünyanın en iyi süper yat marinalarından biri olan Yalıkavak, Bodrum Yarımadası'nda lüks hizmetleri ve derin draft kapasitesi ile öne çıkıyor.",
                    DescriptionEn = "One of the world's best superyacht marinas, Yalıkavak stands out on the Bodrum Peninsula with its luxury services and deep draft capacity."
                },
                new MarinaInfo
                {
                    Id = "hercule",
                    Name = "Port Hercule",
                    City = "Monako",
                    Country = "Monako",
                    CityEn = "Monaco",
                    CountryEn = "Monaco",
                    Category = "Port",
                    Latitude = 43.7347,
                    Longitude = 7.4267,
                    MaxDraft = 30.0,
                    Capacity = 700,
                    Phone = "+377 97 77 30 00",
                    Email = "marina@ports-monaco.mc",
                    Website = "https://www.ports-monaco.mc",
                    VhfChannel = "12",
                    Amenities = new List<string> { "Water", "Electricity", "Fuel", "WiFi", "Restroom", "Security", "Helipad" },
                    DescriptionTr = "Monako Prensliği'nin kalbinde yer alan, Akdeniz'in en prestijli ve ikonik doğal limanlarından biri.",
                    DescriptionEn = "Located in the heart of the Principality of Monaco, one of the most prestigious and iconic natural harbors in the Mediterranean."
                },
                new MarinaInfo
                {
                    Id = "kalamis",
                    Name = "Setur Kalamış & Fenerbahçe Marina",
                    City = "İstanbul",
                    Country = "Türkiye",
                    CityEn = "Istanbul",
                    CountryEn = "Turkey",
                    Category = "Marina",
                    Latitude = 40.9780,
                    Longitude = 29.0350,
                    MaxDraft = 6.5,
                    Capacity = 1291,
                    Phone = "+90 216 414 4444",
                    Email = "kalamis@seturmarinas.com",
                    Website = "https://www.seturmarinas.com",
                    VhfChannel = "73",
                    Amenities = new List<string> { "Water", "Electricity", "Fuel", "WiFi", "Repair", "Restroom", "Security", "Laundry" },
                    DescriptionTr = "İstanbul'un en büyük marinası olup Kadıköy sahilinde asırlık denizcilik kültürü ile yelkencilere ev sahipliği yapmaktadır.",
                    DescriptionEn = "Istanbul's largest marina, hosting sailors on the Kadikoy coast with a century-old maritime culture."
                },
                new MarinaInfo
                {
                    Id = "portofino",
                    Name = "Marina di Portofino",
                    City = "Portofino",
                    Country = "İtalya",
                    CityEn = "Portofino",
                    CountryEn = "Italy",
                    Category = "YachtClub",
                    Latitude = 44.3033,
                    Longitude = 9.2092,
                    MaxDraft = 4.0,
                    Capacity = 16,
                    Phone = "+39 0185 269580",
                    Email = "info@marinadiportofino.com",
                    Website = "http://www.marinadiportofino.com",
                    VhfChannel = "12",
                    Amenities = new List<string> { "Water", "Electricity", "WiFi", "Restroom", "Security" },
                    DescriptionTr = "Sadece 16 bağlama yeri ile dünyanın en korunaklı ve seçkin yat kulübü limanlarından biridir.",
                    DescriptionEn = "One of the most sheltered and exclusive yacht club harbors in the world, with only 16 mooring berths."
                },
                new MarinaInfo
                {
                    Id = "miami",
                    Name = "Miami Beach Marina",
                    City = "Miami",
                    Country = "ABD",
                    CityEn = "Miami",
                    CountryEn = "USA",
                    Category = "Marina",
                    Latitude = 25.7690,
                    Longitude = -80.1330,
                    MaxDraft = 3.5,
                    Capacity = 400,
                    Phone = "+1 305 673 6770",
                    Email = "miamibeach@unmarinas.com",
                    Website = "https://www.miamibeachmarina.com",
                    VhfChannel = "16",
                    Amenities = new List<string> { "Water", "Electricity", "Fuel", "WiFi", "Repair", "Restroom", "Security", "Laundry", "Shopping" },
                    DescriptionTr = "Miami sahilinin güney ucunda yer alan, Atlantik Okyanusu ve Gulf Stream akıntısına doğrudan erişim sağlayan büyük marina.",
                    DescriptionEn = "Located at the southern tip of South Beach, providing direct access to the Atlantic Ocean and the Gulf Stream."
                },
                new MarinaInfo
                {
                    Id = "sydney",
                    Name = "Sydney Superyacht Marina",
                    City = "Sidney",
                    Country = "Avustralya",
                    CityEn = "Sydney",
                    CountryEn = "Australia",
                    Category = "Marina",
                    Latitude = -33.8710,
                    Longitude = 151.1850,
                    MaxDraft = 9.0,
                    Capacity = 24,
                    Phone = "+61 2 9006 1800",
                    Email = "info@superyachtmarina.com.au",
                    Website = "http://www.superyachtmarina.com.au",
                    VhfChannel = "73",
                    Amenities = new List<string> { "Water", "Electricity", "WiFi", "Restroom", "Security", "Helipad" },
                    DescriptionTr = "Sidney Liman Köprüsü manzarası eşliğinde güney yarım kürenin en prestijli süper yat ağırlama merkezlerinden biri.",
                    DescriptionEn = "One of the southern hemisphere's most prestigious superyacht hubs, set against the backdrop of the Sydney Harbour Bridge."
                },
                new MarinaInfo
                {
                    Id = "yokohama",
                    Name = "Yokohama Bayside Marina",
                    City = "Yokohama",
                    Country = "Japonya",
                    CityEn = "Yokohama",
                    CountryEn = "Japan",
                    Category = "Marina",
                    Latitude = 35.3800,
                    Longitude = 139.6450,
                    MaxDraft = 5.0,
                    Capacity = 1400,
                    Phone = "+81 45 776 7590",
                    Email = "info@yokohama-bayside-marina.co.jp",
                    Website = "https://www.yokohama-bayside-marina.co.jp",
                    VhfChannel = "16",
                    Amenities = new List<string> { "Water", "Electricity", "Fuel", "WiFi", "Repair", "Restroom", "Security", "Shopping" },
                    DescriptionTr = "Japonya'nın en geniş tekne kapasiteli marinası olup Tokyo Körfezi'nin girişinde güvenli bir sığınak sunar.",
                    DescriptionEn = "Japan's largest capacity marina, offering a safe harbor at the entrance of Tokyo Bay."
                },
                new MarinaInfo
                {
                    Id = "capetown",
                    Name = "V&A Waterfront Marina",
                    City = "Cape Town",
                    Country = "Güney Afrika",
                    CityEn = "Cape Town",
                    CountryEn = "South Africa",
                    Category = "Port",
                    Latitude = -33.9050,
                    Longitude = 18.4230,
                    MaxDraft = 8.0,
                    Capacity = 130,
                    Phone = "+27 21 408 7500",
                    Email = "marina@waterfront.co.za",
                    Website = "https://www.waterfront.co.za",
                    VhfChannel = "71",
                    Amenities = new List<string> { "Water", "Electricity", "Fuel", "WiFi", "Restroom", "Security", "Shopping" },
                    DescriptionTr = "Masa Dağı'nın eşsiz gölgesinde, Cape Town ticaret ve turizm limanının kalbinde modern bir yat sığınağı.",
                    DescriptionEn = "A modern residential marina in the heart of Cape Town's commercial and tourist port, under the shadow of Table Mountain."
                },
                new MarinaInfo
                {
                    Id = "tropez",
                    Name = "Port de Saint-Tropez",
                    City = "Saint-Tropez",
                    Country = "Fransa",
                    CityEn = "Saint-Tropez",
                    CountryEn = "France",
                    Category = "Port",
                    Latitude = 43.2720,
                    Longitude = 6.6380,
                    MaxDraft = 6.0,
                    Capacity = 734,
                    Phone = "+33 4 94 56 68 70",
                    Email = "info@port-de-saint-tropez.com",
                    Website = "https://www.ports-saint-tropez.com",
                    VhfChannel = "9",
                    Amenities = new List<string> { "Water", "Electricity", "Fuel", "WiFi", "Restroom", "Security", "Laundry" },
                    DescriptionTr = "Fransız Rivierası'nın merkezinde sanat, moda ve denizciliği bir araya getiren dünyaca ünlü klasik liman.",
                    DescriptionEn = "A world-famous classic harbor in the center of the French Riviera, combining art, fashion, and yachting."
                },
                new MarinaInfo
                {
                    Id = "gocek_dmarin",
                    Name = "D-Marin Göcek",
                    City = "Fethiye / Muğla",
                    Country = "Türkiye",
                    CityEn = "Fethiye / Muğla",
                    CountryEn = "Turkey",
                    Category = "Marina",
                    Latitude = 36.7485,
                    Longitude = 28.9436,
                    MaxDraft = 6.0,
                    Capacity = 380,
                    Phone = "+90 252 645 2760",
                    Email = "gocek@d-marin.com",
                    Website = "https://www.d-marin.com",
                    VhfChannel = "73",
                    Amenities = new List<string> { "Water", "Electricity", "Fuel", "WiFi", "Repair", "Restroom", "Security", "Shopping" },
                    DescriptionTr = "12 Adalar ve Göcek koylarının başlangıç noktası! Sakin suları nedeniyle yeni başlayan yelkencilerin Türkiye'deki en gözde cenneti.",
                    DescriptionEn = "Gateway to the 12 Islands and calm sheltered bays of Göcek—Turkey's favorite paradise for beginner and cruising sailors."
                },
                new MarinaInfo
                {
                    Id = "marmaris_netsel",
                    Name = "Marmaris Netsel Marina",
                    City = "Marmaris",
                    Country = "Türkiye",
                    CityEn = "Marmaris",
                    CountryEn = "Turkey",
                    Category = "Marina",
                    Latitude = 36.8505,
                    Longitude = 28.2768,
                    MaxDraft = 18.0,
                    Capacity = 720,
                    Phone = "+90 252 412 2708",
                    Email = "info@netselmarina.com",
                    Website = "https://www.netselmarina.com",
                    VhfChannel = "72",
                    Amenities = new List<string> { "Water", "Electricity", "Fuel", "WiFi", "Repair", "Restroom", "Security", "Shopping", "Laundry" },
                    DescriptionTr = "Marmaris Kalesi'nin hemen yanı başında, uluslararası yelken yarışlarına ev sahipliği yapan köklü ve korunaklı marina.",
                    DescriptionEn = "Right beside Marmaris Castle, a deeply sheltered historic marina hosting major international sailing regattas."
                },
                new MarinaInfo
                {
                    Id = "cesme_ic",
                    Name = "IC Çeşme Marina",
                    City = "İzmir / Çeşme",
                    Country = "Türkiye",
                    CityEn = "Izmir / Çeşme",
                    CountryEn = "Turkey",
                    Category = "Marina",
                    Latitude = 38.3228,
                    Longitude = 26.3005,
                    MaxDraft = 6.0,
                    Capacity = 400,
                    Phone = "+90 232 712 2500",
                    Email = "info@cesmemarina.com.tr",
                    Website = "https://www.cesmemarina.com.tr",
                    VhfChannel = "72",
                    Amenities = new List<string> { "Water", "Electricity", "Fuel", "WiFi", "Repair", "Restroom", "Security", "Shopping" },
                    DescriptionTr = "Ege'nin rüzgarlı yelken cenneti Çeşme ve Alaçatı'ya açılan, ödüllü sosyal alanlara sahip modern marina.",
                    DescriptionEn = "Modern award-winning marina opening to the steady Aegean breezes of Çeşme and Alaçatı."
                },
                new MarinaInfo
                {
                    Id = "kas_setur",
                    Name = "Setur Kaş Marina",
                    City = "Antalya / Kaş",
                    Country = "Türkiye",
                    CityEn = "Antalya / Kaş",
                    CountryEn = "Turkey",
                    Category = "Marina",
                    Latitude = 36.2016,
                    Longitude = 29.6226,
                    MaxDraft = 10.0,
                    Capacity = 472,
                    Phone = "+90 242 836 3333",
                    Email = "kas@seturmarinas.com",
                    Website = "https://www.seturmarinas.com",
                    VhfChannel = "73",
                    Amenities = new List<string> { "Water", "Electricity", "Fuel", "WiFi", "Repair", "Restroom", "Security", "Laundry" },
                    DescriptionTr = "Kekova batık şehri ve Meis Adası rotalarının vazgeçilmez durağı; turkuaz sularıyla büyüleyen Akdeniz marinası.",
                    DescriptionEn = "Essential stopover for Kekova sunken city voyages with crystal-clear turquoise Mediterranean waters."
                },
                new MarinaInfo
                {
                    Id = "alimos_athens",
                    Name = "Alimos Marina",
                    City = "Atina",
                    Country = "Yunanistan",
                    CityEn = "Athens",
                    CountryEn = "Greece",
                    Category = "Marina",
                    Latitude = 37.9125,
                    Longitude = 23.7022,
                    MaxDraft = 6.5,
                    Capacity = 1100,
                    Phone = "+30 210 988 0000",
                    Email = "info@alimos-marina.gr",
                    Website = "https://www.alimos-marina.gr",
                    VhfChannel = "71",
                    Amenities = new List<string> { "Water", "Electricity", "Fuel", "WiFi", "Repair", "Restroom", "Security" },
                    DescriptionTr = "Kiklad ve Saronik Adaları yelken rotalarının en büyük başlangıç limanı.",
                    DescriptionEn = "Greece's largest charter starting hub for Saronic and Cyclades island-hopping voyages."
                },
                new MarinaInfo
                {
                    Id = "aci_split",
                    Name = "ACI Marina Split",
                    City = "Split",
                    Country = "Hırvatistan",
                    CityEn = "Split",
                    CountryEn = "Croatia",
                    Category = "YachtClub",
                    Latitude = 43.5015,
                    Longitude = 16.4285,
                    MaxDraft = 8.0,
                    Capacity = 318,
                    Phone = "+385 21 398 599",
                    Email = "m.split@aci-club.hr",
                    Website = "https://aci-marinas.com",
                    VhfChannel = "17",
                    Amenities = new List<string> { "Water", "Electricity", "Fuel", "WiFi", "Repair", "Restroom", "Security", "Laundry" },
                    DescriptionTr = "Dalmaçya adalarına (Hvar, Brač, Vis) açılan Adriyatik'in ikonik yelken merkezi.",
                    DescriptionEn = "Iconic Adriatic sailing base opening straight to the Dalmatian islands of Hvar, Brač, and Vis."
                }
            };
        }

        public List<MarinaInfo> GetAllMarinas()
        {
            return _marinas;
        }

        public MarinaInfo? GetMarinaById(string id)
        {
            return _marinas.FirstOrDefault(m => m.Id.Equals(id, StringComparison.OrdinalIgnoreCase));
        }

        public List<MarinaInfo> SearchAndFilter(string query, string category)
        {
            var result = _marinas.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(query))
            {
                var q = query.Trim().ToLowerInvariant();
                result = result.Where(m => 
                    m.Name.ToLowerInvariant().Contains(q) ||
                    m.City.ToLowerInvariant().Contains(q) ||
                    m.Country.ToLowerInvariant().Contains(q) ||
                    m.CityEn.ToLowerInvariant().Contains(q) ||
                    m.CountryEn.ToLowerInvariant().Contains(q));
            }

            if (!string.IsNullOrWhiteSpace(category) && !category.Equals("All", StringComparison.OrdinalIgnoreCase))
            {
                result = result.Where(m => m.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
            }

            return result.ToList();
        }
    }
}
