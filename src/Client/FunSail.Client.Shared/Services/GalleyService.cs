using System;
using System.Collections.Generic;
using System.Linq;

namespace FunSail.Client.Shared.Services
{
    public class MealItem
    {
        public string TitleTr { get; set; } = string.Empty;
        public string TitleEn { get; set; } = string.Empty;
        public List<string> IngredientsTr { get; set; } = new();
        public List<string> IngredientsEn { get; set; } = new();
        public string InstructionTr { get; set; } = string.Empty;
        public string InstructionEn { get; set; } = string.Empty;

        public string GetTitle(string lang) => lang == "tr" ? TitleTr : TitleEn;
        public List<string> GetIngredients(string lang) => lang == "tr" ? IngredientsTr : IngredientsEn;
        public string GetInstruction(string lang) => lang == "tr" ? InstructionTr : InstructionEn;
    }

    public class DailyMenu
    {
        public int DayNumber { get; set; }
        public string MenuNameTr { get; set; } = string.Empty;
        public string MenuNameEn { get; set; } = string.Empty;
        public string FocusTr { get; set; } = string.Empty;
        public string FocusEn { get; set; } = string.Empty;
        public MealItem Breakfast { get; set; } = new();
        public MealItem Lunch { get; set; } = new();
        public MealItem Dinner { get; set; } = new();
        public MealItem Snack { get; set; } = new();
        public string GalleyTipTr { get; set; } = string.Empty;
        public string GalleyTipEn { get; set; } = string.Empty;

        public string GetMenuName(string lang) => lang == "tr" ? MenuNameTr : MenuNameEn;
        public string GetFocus(string lang) => lang == "tr" ? FocusTr : FocusEn;
        public string GetGalleyTip(string lang) => lang == "tr" ? GalleyTipTr : GalleyTipEn;
    }

    public class GalleyService
    {
        private readonly List<DailyMenu> _menus;

        public GalleyService()
        {
            _menus = new List<DailyMenu>
            {
                new DailyMenu
                {
                    DayNumber = 1,
                    MenuNameTr = "Sakin Seyir Lezzetleri",
                    MenuNameEn = "Calm Cruise Flavors",
                    FocusTr = "Taze ve kolay hazırlanabilen yemekler.",
                    FocusEn = "Fresh and quick-to-assemble meals.",
                    GalleyTipTr = "Salataları hazırlarken sallantıda kesme tahtasının altına nemli bir havlu koyarak kaymasını önleyin.",
                    GalleyTipEn = "When prepping salads, place a damp towel under your cutting board to prevent it from sliding in the swells.",
                    Breakfast = new MealItem
                    {
                        TitleTr = "Pratik Menemen",
                        TitleEn = "Quick Menemen (Scrambled Eggs with Veggies)",
                        IngredientsTr = new List<string> { "3 adet yumurta", "2 adet domates (veya konserve)", "2 adet yeşil biber", "1 yemek kaşığı tereyağı", "Tuz ve pul biber", "Kızarmış ekmek" },
                        IngredientsEn = new List<string> { "3 eggs", "2 tomatoes (or canned)", "2 green peppers", "1 tbsp butter", "Salt and red pepper flakes", "Toasted bread" },
                        InstructionTr = "Biberleri tereyağında soteleyin, doğranmış domatesleri ekleyip suyunu çekene kadar pişirin. Yumurtaları kırıp hafifçe karıştırın. Baharatları ekleyip ekmekle servis edin.",
                        InstructionEn = "Sauté peppers in butter, add chopped tomatoes and cook until soft. Crack eggs directly into the pan and stir gently. Season with salt and pepper flakes, serve with toasted bread."
                    },
                    Lunch = new MealItem
                    {
                        TitleTr = "Zeytinyağlı Ton Balığı Salatası",
                        TitleEn = "Olive Oil Tuna Salad",
                        IngredientsTr = new List<string> { "2 kutu konserve ton balığı", "1 adet marul", "1 kutu konserve mısır", "Siyah zeytin", "Zeytinyağı ve limon" },
                        IngredientsEn = new List<string> { "2 cans of tuna fish", "1 head of romaine lettuce", "1 can of sweet corn", "Black olives", "Olive oil and lemon juice" },
                        InstructionTr = "Marulu yıkayıp kabaca doğrayın. Üzerine süzülmüş ton balığı, mısır ve zeytinleri ekleyin. Zeytinyağı ve bol limonla soslayın.",
                        InstructionEn = "Wash and tear the lettuce. Top with drained tuna, corn, and black olives. Drizzle generously with olive oil and fresh lemon juice."
                    },
                    Dinner = new MealItem
                    {
                        TitleTr = "Deniz Suyuyla Sarımsaklı Makarna",
                        TitleEn = "Sea-Water Garlic Pasta",
                        IngredientsTr = new List<string> { "1 paket spagetti", "5 diş sarımsak (ince kıyılmış)", "Yarım çay bardağı zeytinyağı", "Kuru maydanoz", "Tuz (makarna suyuna eklemek için %30 deniz suyu)" },
                        IngredientsEn = new List<string> { "1 pack of spaghetti", "5 cloves garlic (thinly sliced)", "1/2 cup olive oil", "Dried parsley", "Salt (or 30% clean sea water mixed in boiling water)" },
                        InstructionTr = "Makarna suyunu %30 deniz suyu / %70 tatlı su olarak ayarlayıp kaynatın ve makarnayı haşlayın. Ayrı bir tavada zeytinyağı ve sarımsakları kokusu çıkana kadar ısıtın. Haşlanan makarnayı bu yağla karıştırıp kuru maydanozla servis edin.",
                        InstructionEn = "Boil spaghetti in a mix of 30% sea water and 70% fresh water to save fresh water. In a pan, warm olive oil and sliced garlic until fragrant. Toss the drained pasta in the garlic oil and garnish with dried parsley."
                    },
                    Snack = new MealItem
                    {
                        TitleTr = "Kuru Meyveli Enerji Tabağı",
                        TitleEn = "Dried Fruit & Nut Energy Mix",
                        IngredientsTr = new List<string> { "1 avuç ceviz içi", "1 avuç kuru kayısı", "1 avuç kuru üzüm", "Grisini" },
                        IngredientsEn = new List<string> { "1 handful of walnuts", "1 handful of dried apricots", "1 handful of raisins", "Breadsticks" },
                        InstructionTr = "Malzemeleri kasede karıştırın. Dümendeyken kolayca atıştırmak için harika bir enerji kaynağıdır.",
                        InstructionEn = "Mix all ingredients in a small bowl. A perfect hands-free energy booster while at the helm."
                    }
                },
                new DailyMenu
                {
                    DayNumber = 2,
                    MenuNameTr = "Tek Ocak Harikası",
                    MenuNameEn = "One-Burner Wonder",
                    FocusTr = "Tek ocak kullanarak gaz ve su tasarrufu sağlayan menü.",
                    FocusEn = "A fuel and water-saving menu cooked entirely on a single burner.",
                    GalleyTipTr = "Bulgur veya pirinç pilavını demlerken tencereyi kalın bir havluya sararak ocağı erken kapatıp gaz tasarrufu sağlayabilirsiniz.",
                    GalleyTipEn = "Save cooking gas by bringing your grains to a boil, then wrap the pot in a dry thick towel to let it steam finish off the burner.",
                    Breakfast = new MealItem
                    {
                        TitleTr = "Muzlu ve Ballı Yulaf Lapası",
                        TitleEn = "Honey Banana Oatmeal",
                        IngredientsTr = new List<string> { "1 su bardağı yulaf ezmesi", "2 su bardağı süt (veya süt tozu karışımı)", "1 adet muz", "2 yemek kaşığı bal", "Tarçın" },
                        IngredientsEn = new List<string> { "1 cup rolled oats", "2 cups milk (or reconstituted milk powder)", "1 banana", "2 tbsp honey", "Ground cinnamon" },
                        InstructionTr = "Yulaf ve sütü tek ocakta lapa kıvamına gelene kadar karıştırarak pişirin. Kaseye alıp üzerine dilimlenmiş muz, tarçın ve bal ekleyin.",
                        InstructionEn = "Stir oats and milk in a pot over medium heat until thickened. Transfer to a bowl, top with sliced bananas, a dust of cinnamon, and honey."
                    },
                    Lunch = new MealItem
                    {
                        TitleTr = "Tek Tencere Nohut Yahnisi",
                        TitleEn = "One-Pot Chickpea Stew",
                        IngredientsTr = new List<string> { "1 kutu konserve nohut (süzülmüş)", "1 adet soğan", "1 yemek kaşığı domates salçası", "2 adet sosis (isteğe bağlı)", "Zeytinyağı, kimyon ve tuz" },
                        IngredientsEn = new List<string> { "1 can chickpeas (drained)", "1 onion (chopped)", "1 tbsp tomato paste", "2 sausages (sliced, optional)", "Olive oil, cumin, and salt" },
                        InstructionTr = "Doğranmış soğanları ve sosisleri zeytinyağında soteleyin. Salçayı ekleyip kavurun. Nohutları, tuz, kimyon ve üzerini hafifçe geçecek kadar sıcak su ekleyip 15 dakika pişirin.",
                        InstructionEn = "Sauté chopped onions and sausages in olive oil. Stir in tomato paste, add chickpeas, cumin, salt, and enough water to cover. Simmer for 15 minutes."
                    },
                    Dinner = new MealItem
                    {
                        TitleTr = "Mercimekli Sailor Pilavı",
                        TitleEn = "Sailor's Lentil Bulgur Pilaf",
                        IngredientsTr = new List<string> { "1 su bardağı pilavlık bulgur", "1 kutu konserve yeşil mercimek", "1 adet büyük boy soğan (piyazlık)", "2 su bardağı sıcak su", "Tereyağı veya zeytinyağı, tuz" },
                        IngredientsEn = new List<string> { "1 cup coarse bulgur", "1 can green lentils (drained)", "1 large onion (sliced)", "2 cups hot water", "Butter or olive oil, salt" },
                        InstructionTr = "Bulguru yağda 2 dakika kavurun. Sıcak suyu ve tuzu ekleyin. Bulgur suyunu yarı yarıya çekince yeşil mercimeği ilave edin. Kısık ateşte suyunu çekene kadar pişirin. Üzerine karamelize edilmiş soğanları ekleyerek servis edin.",
                        InstructionEn = "Sauté bulgur in oil for 2 minutes. Add hot water and salt. When bulgur has absorbed half the water, stir in the green lentils. Cover and cook on low heat. Top with caramelized onions."
                    },
                    Snack = new MealItem
                    {
                        TitleTr = "Elma Dilimleri & Fıstık Ezmesi",
                        TitleEn = "Apple Slices with Peanut Butter",
                        IngredientsTr = new List<string> { "2 adet elma", "4 yemek kaşığı fıstık ezmesi" },
                        IngredientsEn = new List<string> { "2 apples", "4 tbsp peanut butter" },
                        InstructionTr = "Elmaları dilimleyin, fıstık ezmesine batırarak afiyetle yiyin. Protein ve lif deposudur.",
                        InstructionEn = "Slice apples and serve with peanut butter for dipping. Quick, crunchy, and packed with energy."
                    }
                },
                new DailyMenu
                {
                    DayNumber = 3,
                    MenuNameTr = "Sert Hava Enerjisi",
                    MenuNameEn = "Rough Weather Fuel",
                    FocusTr = "Sallantılı havalarda ocak kullanmadan hızlıca yenebilen yüksek kalorili menü.",
                    FocusEn = "High-energy, no-cook foods for heavy seas when stove cooking is unsafe.",
                    GalleyTipTr = "Tekne çok sallanıyorsa sıcak su taşma tehlikesine karşı ocağı asla yakmayın. Konserve ve kuru gıdalardan enerji depolayın.",
                    GalleyTipEn = "In rough seas, never light the stove due to liquid spill and fire hazards. Rely on canned and dry provisions for quick fuel.",
                    Breakfast = new MealItem
                    {
                        TitleTr = "Hazır Enerji Dürümleri",
                        TitleEn = "No-Cook Energy Wraps",
                        IngredientsTr = new List<string> { "4 adet lavaş ekmeği", "4 yemek kaşığı fıstık ezmesi veya kakaolu fındık kreması", "2 adet muz", "Haşlanmış yumurta (limandan çıkmadan önce haşlanmış)" },
                        IngredientsEn = new List<string> { "4 tortillas or flatbreads", "4 tbsp peanut butter or chocolate hazelnut spread", "2 bananas", "Hard-boiled eggs (pre-boiled before departure)" },
                        InstructionTr = "Lavaşların üzerine fıstık ezmesi sürün, muzları yerleştirip dürüm yapın. Önceden haşlanmış soğuk yumurtalarla birlikte dümende hızlıca tüketin.",
                        InstructionEn = "Spread peanut butter on tortillas, place a banana in the center, and roll it up. Eat with pre-boiled eggs for a solid protein intake without lighting the stove."
                    },
                    Lunch = new MealItem
                    {
                        TitleTr = "Soğuk Meksika Fasulyesi Salatası",
                        TitleEn = "Cold Kidneys & Corn Bowl",
                        IngredientsTr = new List<string> { "1 kutu konserve kırmızı fasulye", "1 kutu konserve mısır", "1 kutu konserve ton balığı", "Zeytinyağı ve tuz (kendi konservelerinden gelen lezzet yeterlidir)" },
                        IngredientsEn = new List<string> { "1 can red kidney beans (rinsed)", "1 can sweet corn", "1 can tuna fish", "Drizzle of olive oil and pinch of salt" },
                        InstructionTr = "Tüm konserveleri süzüp derin, sallantıda dökülmeyecek kapaklı bir kapta karıştırın. Çatalla hızlıca tüketin.",
                        InstructionEn = "Drain all canned ingredients and combine in a deep, spill-proof bowl. Toss with olive oil and eat immediately with a fork."
                    },
                    Dinner = new MealItem
                    {
                        TitleTr = "Hızlı Kuskus ve Et Konservesi",
                        TitleEn = "Quick Couscous & Canned Beef",
                        IngredientsTr = new List<string> { "1 su bardağı kuskus", "1 su bardağı kaynar su (termostan hazır)", "1 kutu et konservesi (kavurma veya hazır yahni)", "Tuz, karabiber" },
                        IngredientsEn = new List<string> { "1 cup couscous", "1 cup boiling water (from a pre-filled thermos)", "1 can of stewed beef or corned beef", "Salt, black pepper" },
                        InstructionTr = "Kuskusu bir kaba alın, termostan aldığınız kaynar suyu üzerine döküp kapağını kapatın. 5 dakika demlendirin. Et konservesini oda sıcaklığında kuskusa karıştırıp baharatlandırın.",
                        InstructionEn = "Put couscous in a bowl, pour hot water from your thermos, and cover. Let stand for 5 minutes. Stir in the canned beef at room temperature, season, and serve."
                    },
                    Snack = new MealItem
                    {
                        TitleTr = "Denizci Kurabiyesi & Çikolata",
                        TitleEn = "Hardtack Biscuit & Chocolate",
                        IngredientsTr = new List<string> { "Yulaflı bisküvi", "Bitter çikolata", "Su" },
                        IngredientsEn = new List<string> { "Oatmeal biscuits", "Dark chocolate", "Water" },
                        InstructionTr = "Sallantıda midenizi yatıştırmak için bisküvi ve bitter çikolatayı küçük ısırıklarla tüketin.",
                        InstructionEn = "Nibble on oat biscuits and dark chocolate to soothe your stomach and maintain blood sugar levels."
                    }
                },
                new DailyMenu
                {
                    DayNumber = 4,
                    MenuNameTr = "Denizden Sofraya",
                    MenuNameEn = "Catch of the Day",
                    FocusTr = "Taze balık veya balık konserveleri içeren Akdeniz usulü menü.",
                    FocusEn = "A Mediterranean style menu featuring fresh catch or quality canned seafood.",
                    GalleyTipTr = "Teknede taze balık temizlerken pulların güverteye yayılmaması için balığı deniz suyu dolu bir kovanın içinde temizleyin.",
                    GalleyTipEn = "When scaling fresh fish on board, clean them inside a bucket filled with sea water to prevent scales from flying around the deck.",
                    Breakfast = new MealItem
                    {
                        TitleTr = "Kolay Mutfak Krepleri",
                        TitleEn = "Easy Galley Pancakes",
                        IngredientsTr = new List<string> { "1 su bardağı un", "1 su bardağı su (veya süt)", "1 adet yumurta", "1 paket vanilya", "Sürülebilir çikolata veya reçel" },
                        IngredientsEn = new List<string> { "1 cup flour", "1 cup water (or milk)", "1 egg", "1 packet vanilla sugar (optional)", "Chocolate spread or jam" },
                        InstructionTr = "Un, su, yumurta ve vanilyayı pürüzsüz olana kadar çırpın. Isıtılmış yağlı tavaya ince bir tabaka döküp arkalı önlü pişirin. Reçelle servis edin.",
                        InstructionEn = "Whisk flour, water, egg, and vanilla until smooth. Pour a thin layer into a hot, greased skillet. Cook until golden on both sides. Serve with jam."
                    },
                    Lunch = new MealItem
                    {
                        TitleTr = "Akdeniz Sardalya Sandviçi",
                        TitleEn = "Mediterranean Sardine Sandwich",
                        IngredientsTr = new List<string> { "1 kutu konserve sardalya", "Yarım somun ekmek (veya sandviç ekmeği)", "1 adet domates", "Roka veya marul yaprakları", "Limon suyu" },
                        IngredientsEn = new List<string> { "1 can of sardines in olive oil", "1/2 loaf crusty bread (or sandwich buns)", "1 tomato (sliced)", "Fresh arugula or lettuce", "Squeeze of lemon juice" },
                        InstructionTr = "Ekmeği ikiye bölün. İçine sardalyaları dizin. Dilimlenmiş domates ve rokayı ekleyip üzerine limon sıkın.",
                        InstructionEn = "Slice bread open. Place sardines inside, top with tomato slices and fresh arugula. Squeeze fresh lemon juice over the fish."
                    },
                    Dinner = new MealItem
                    {
                        TitleTr = "Tava Balık veya Karidesli Makarna",
                        TitleEn = "Pan-Seared Catch or Shrimp Pasta",
                        IngredientsTr = new List<string> { "Taze tutulmuş balık (veya donmuş karides)", "Yarım paket makarna", "3 yemek kaşığı zeytinyağı", "2 diş sarımsak", "Tuz ve pul biber" },
                        IngredientsEn = new List<string> { "Freshly caught fish fillets (or frozen shrimp)", "1/2 pack of pasta", "3 tbsp olive oil", "2 cloves garlic (minced)", "Salt and chili flakes" },
                        InstructionTr = "Makarnayı haşlayıp süzün. Tavada zeytinyağı ve sarımsakları soteleyin. Balık filetosunu veya karidesleri ekleyip pişirin. Pişen deniz ürünlerini makarna ile birleştirip pul biber serpin.",
                        InstructionEn = "Boil and drain pasta. Sauté garlic in olive oil, add fish fillets or shrimp, and cook until done. Toss the pasta into the pan with the seafood, season, and serve."
                    },
                    Snack = new MealItem
                    {
                        TitleTr = "Tuzlu Kraker & Marine Zeytin",
                        TitleEn = "Salted Crackers & Herb Olives",
                        IngredientsTr = new List<string> { "Tuzlu kraker", "Baharatlı yeşil zeytin", "Peynir dilimleri" },
                        IngredientsEn = new List<string> { "Salted crackers", "Marinated green olives", "Cheese slices" },
                        InstructionTr = "Krakerleri, zeytin ve peynirle birlikte tabakta servis edin. Deniz tutmasına karşı tuzlu kraker harika gelir.",
                        InstructionEn = "Serve crackers with olives and cheese. Salted crackers are excellent for combating mild seasickness."
                    }
                },
                new DailyMenu
                {
                    DayNumber = 5,
                    MenuNameTr = "Kiler Klasikleri",
                    MenuNameEn = "Pantry Classics",
                    FocusTr = "Taze gıdaların tükendiği uzun seyirlerde kiler malzemeleriyle yapılan menü.",
                    FocusEn = "Meals prepared using long-shelf-life pantry items after fresh stock runs out.",
                    GalleyTipTr = "Patates ve soğanları karanlık, kuru ve hava alan file torbalarda saklarsanız haftalarca taze kalırlar.",
                    GalleyTipEn = "Keep potatoes and onions fresh for weeks by storing them in dark, dry, and well-ventilated hanging mesh bags.",
                    Breakfast = new MealItem
                    {
                        TitleTr = "Kiler Krepleri ve Bal",
                        TitleEn = "Pantry Crepes with Honey",
                        IngredientsTr = new List<string> { "1 su bardağı un", "1 su bardağı su", "1 çay kaşığı karbonat", "Bal veya pekmez" },
                        IngredientsEn = new List<string> { "1 cup flour", "1 cup water", "1 tsp baking powder", "Honey or molasses" },
                        InstructionTr = "Un, su ve karbonatı çırparak krep hamuru hazırlayın (süt ve yumurta olmadan da harika pişer). Tavada pişirip bal gezdirerek tüketin.",
                        InstructionEn = "Whisk flour, water, and baking powder into a smooth batter (works great even without milk or eggs). Cook in a skillet and serve with honey."
                    },
                    Lunch = new MealItem
                    {
                        TitleTr = "Kuru Soğanlı Patates Salatası",
                        TitleEn = "Galley Potato Salad",
                        IngredientsTr = new List<string> { "3 adet patates (haşlanmış)", "1 adet kuru soğan", "Zeytinyağı, limon suyu, kuru nane ve tuz" },
                        IngredientsEn = new List<string> { "3 potatoes (boiled)", "1 onion (chopped)", "Olive oil, lemon juice, dried mint, and salt" },
                        InstructionTr = "Haşlanan patatesleri küp küp doğrayın. İnce kıyılmış soğanı, kuru naneyi ekleyin. Zeytinyağı, limon ve tuzla soslayıp oda sıcaklığında servis edin.",
                        InstructionEn = "Chop boiled potatoes. Mix in chopped onions and dried mint. Drizzle with olive oil, lemon juice, and salt. Serve at room temperature."
                    },
                    Dinner = new MealItem
                    {
                        TitleTr = "Kiler Usulü Fasulyeli Risotto",
                        TitleEn = "Pantry Bean Risotto",
                        IngredientsTr = new List<string> { "1 su bardağı pirinç (veya bulgur)", "1 kutu konserve kuru fasulye (süzülmüş)", "1 adet et bulyon (sıcak suda eritilmiş)", "1 yemek kaşığı salça, zeytinyağı, tuz" },
                        IngredientsEn = new List<string> { "1 cup rice (or bulgur)", "1 can white beans (drained)", "1 beef bouillon cube (dissolved in 2 cups hot water)", "1 tbsp tomato paste, olive oil, salt" },
                        InstructionTr = "Salçayı zeytinyağında kavurun. Pirinci ekleyip kavurmaya devam edin. Bulyonlu sıcak suyu yavaş yavaş ekleyerek pişirin. Pirinçler yumuşayınca fasulyeleri ekleyip karıştırın ve demlendirin.",
                        InstructionEn = "Sauté tomato paste in olive oil. Stir in rice and toast for 1 minute. Slowly add bouillon water while stirring. When rice is tender, fold in the beans and let rest before serving."
                    },
                    Snack = new MealItem
                    {
                        TitleTr = "Kavrulmuş Nohut & Kuru Üzüm",
                        TitleEn = "Roasted Chickpeas & Raisins",
                        IngredientsTr = new List<string> { "1 kutu konserve nohut", "Baharatlar (kekik, toz biber)", "1 avuç kuru üzüm" },
                        IngredientsEn = new List<string> { "1 can chickpeas (rinsed and dried)", "Spices (thyme, paprika, salt)", "1 handful of raisins" },
                        InstructionTr = "Nohutları baharatlayıp tavada kuruyana kadar kavurun. Soğuyunca kuru üzümle karıştırıp atıştırmalık olarak kavanozda saklayın.",
                        InstructionEn = "Toss chickpeas in spices and roast in a dry pan until crispy. Cool, mix with raisins, and store in a jar for easy snacking."
                    }
                }
            };
        }

        public List<DailyMenu> GetAllMenus()
        {
            return _menus;
        }

        public DailyMenu? GetMenuByDay(int day)
        {
            return _menus.FirstOrDefault(m => m.DayNumber == day);
        }
    }
}
