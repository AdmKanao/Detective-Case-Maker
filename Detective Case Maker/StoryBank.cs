using System.Collections.Generic;

namespace DetectiveCaseMaker
{
    // 30 stories (funny, mystery, and missing items) for the random case generator.
    // Each story has 5 suspects, 1 culprit, and 6 places with 1 clue each:
    //   2 clues point to the culprit, and 4 clues clear the innocent suspects (alibis).
    // Some stories are inspired by famous movie/anime detective tricks and by real-life stories.
    class StoryBank
    {
        private List<Case> stories = new List<Case>();

        public StoryBank()
        {
            LoadStories();
        }

        // how many stories there are
        public int Count()
        {
            return stories.Count;
        }

        // get one story by its position in the list
        public Case GetStory(int index)
        {
            return stories[index];
        }

        // adds one story to the list
        private void AddStory(string title, string story, int culprit, string[] suspects, string[] placesAndClues)
        {
            Case c = new Case();
            c.Title = "[Random] " + title;
            c.Story = story;
            c.Culprit = culprit;
            c.Suspects.AddRange(suspects);

            for (int i = 0; i < placesAndClues.Length; i += 2)
            {
                c.Locations.Add(placesAndClues[i]);
                c.Clues.Add(placesAndClues[i + 1]);
            }

            stories.Add(c);
        }

        private void LoadStories()
        {
            // 1. inspired by the real 1911 theft of a famous painting by a museum worker
            AddStory("Ang Nawawalang Retrato ni Lola",
                "Sa gitna ng pista, nawala ang naka-frame na retrato ni Lola Ising sa bulwagan. Walang basag na bintana at walang sirang pinto!",
                1,
                new string[] { "Mang Tonyo (karpintero)", "Ate Charo (florist)", "Kuya Dodong (guwardiya)", "Aling Dolor (tindera)", "Totoy (estudyante)" },
                new string[] {
                    "Bulwagan", "Walang basag na bintana. Maayos na natanggal ang likod ng frame gamit ang tamang turnilyo, kaya marunong sa kahoy ang kumuha.",
                    "Bodega", "May sawdust at bakas ng barnis sa sahig, parang galing sa taong laging may hawak na lagari.",
                    "Tindahan ni Aling Dolor", "Nasa tindahan si Aling Dolor buong gabi at may resibo ng benta kada oras.",
                    "Gate", "Ayon sa logbook at CCTV, hindi umalis si Kuya Dodong sa gate buong gabi.",
                    "Pamilihan ng Bulaklak", "Nasa kabilang bayan si Ate Charo at nag-aayos ng bulaklak para sa kasal, may litrato at saksi.",
                    "Silid-Aralan", "Natutulog si Totoy sa klase sa gabi at nakunan pa ng video ng guro habang humihilik." });

            // 2. inspired by the real 1966 World Cup trophy that was found by a dog
            AddStory("Ang Tropeo na Nahanap ng Aso",
                "Nawala ang tropeo ng Liga ng Barangay isang araw bago ang finals. Makalipas ang ilang oras, nahukay ito ng asong si Bantay!",
                2,
                new string[] { "Coach Mario (coach)", "Kuya Bong (manlalaro)", "Ramil (referee)", "Ate Liza (scorekeeper)", "Mang Ruel (guwardiya)" },
                new string[] {
                    "Likod ng Court", "Nahukay ng asong si Bantay ang tropeo. Nakabalot ito sa jersey na may nakasulat na BONG sa likod.",
                    "Locker Room", "Lahat ng sapatos ay malinis maliban sa isang pares na may sariwang putik na kapareho ng lupa sa hukay. Kay Kuya Bong ito.",
                    "Klinika", "Nasa klinika si Coach Mario buong gabi dahil sumakit ang tiyan niya sa sobrang kain ng pansit.",
                    "Opisina ng Liga", "May video na nagpapakitang nasa kabilang barangay si Ramil at nagre-referee hanggang hatinggabi.",
                    "Videoke Bar", "Kumakanta si Ate Liza sa videoke hanggang madaling-araw. Kabisado na ng lahat ang sintunado niyang boses.",
                    "Guard Booth", "Naka-record sa CCTV ang malakas na hilik ni Mang Ruel. Hindi siya umalis sa booth buong gabi." });

            // 3. inspired by the "locked room" mystery trick
            AddStory("Ang Lechon sa Nakakandadong Kusina",
                "Nakakandado ang kusina ng barangay hall at nasa bulsa ng kapitan ang susi, pero nawala pa rin ang lechon!",
                2,
                new string[] { "Kapitan Ben", "Tita Baby (caterer)", "Mang Kiko (tricycle driver)", "Jun-Jun (kapitbahay)", "Aling Nena (tindera)" },
                new string[] {
                    "Kusina", "Walang sirang kandado o bintana. Pangalawang susi ang ginamit at may bakas ng mantika sa susian.",
                    "Gawaan ng Susi", "Ayon sa gumagawa ng susi, may caterer na nagpagawa ng duplicate ng susi ng kusina noong nakaraang linggo.",
                    "Barangay Hall", "Hawak ni Kapitan Ben ang kaisa-isang orihinal na susi at nasa pulong siya sa bayan buong gabi.",
                    "Terminal", "Nasa pila ng pasahero si Mang Kiko buong gabi, may sampung saksi at resibo ng biyahe.",
                    "Bahay ni Jun-Jun", "Nilalagnat at natutulog si Jun-Jun, sabi ng nanay niya at ng doktor na dumalaw.",
                    "Tindahan", "Nasa tindahan si Aling Nena hanggang alas-dos at may CCTV na nagpapatunay." });

            // 4. inspired by heist movies where a distraction hides the robbery
            AddStory("Ang Heist sa Perya",
                "Dalawang oras bago magsara ang perya, nawala ang cash box ng ticket booth sa harap ng maraming tao!",
                3,
                new string[] { "Mang Dindo (operator)", "Ate Jenny (kahera)", "Pepeng Payaso (clown)", "Kuya Bogart (bantay)", "Aling Pacita (tindera ng bola)" },
                new string[] {
                    "Ticket Booth", "Walang nakakita sa magnanakaw dahil may nagpapatawa sa harap ng booth gamit ang malalaking sapatos para ma-distract ang lahat.",
                    "Tent ng Payaso", "Sa ilalim ng mga props, may baryang basa ng matamis na syrup at bakas ng pulang pintura sa mukha.",
                    "Ferris Wheel", "Nasa control panel si Mang Dindo habang umiikot ang ferris wheel, may dalawampung pasaherong saksi.",
                    "Comfort Room", "Na-stuck si Ate Jenny sa loob ng comfort room at tatlong tao ang tumulong magbukas ng pinto.",
                    "Entrance Gate", "Nasa gate si Kuya Bogart at nagbibilang ng pumapasok. Nakunan pa siya ng litrato ng mga batang nagpapa-picture.",
                    "Palaro ng Bola", "Abala si Aling Pacita sa pag-awat sa dalawang batang nagdadayaan, nakunan ito ng video." });

            // 5. funny wedding mystery
            AddStory("Ang Nawawalang Sapatos ng Bride",
                "Ilang minuto bago ang kasal, nawala ang isang sapatos ng bride! Kapag walang sapatos, walang martsa!",
                4,
                new string[] { "Ate Beth (maid of honor)", "Tito Boy (ninong)", "Ma'am Cora (wedding planner)", "Bebang (flower girl)", "Kuya Dodong (photographer)" },
                new string[] {
                    "Hardin", "May maliliit na bakas ng putik na pang-bata papunta sa fountain, at may manikang nakasakay sa isang sapatos na lumulutang.",
                    "Silid ng Bride", "Sabi ng bride, ang huling humawak sa sapatos ay ang flower girl na gustong 'subukan' ito.",
                    "Salon", "Nasa salon si Ate Beth at inaayos ang buhok, may litrato at resibo.",
                    "Parking", "Nasa parking si Tito Boy at nakikipagtalo sa guwardiya, nakuhanan ito ng video.",
                    "Opisina ng Planner", "Kausap ni Ma'am Cora ang caterer sa telepono ng apatnapung minuto, may tala ng tawag.",
                    "Hagdan ng Simbahan", "Nasa hagdan si Kuya Dodong at kinukunan ng litrato ang groom, may time stamp ang mga litrato." });

            // 6. funny mystery
            AddStory("Ang Nawawalang Peluka ni Mayor",
                "Habang nagsasalita si Mayor sa entablado, biglang nawala ang kanyang peluka! Sabi ng lahat, hangin daw ang may gawa. Pero walang hangin.",
                1,
                new string[] { "Mang Tonyo (barbero)", "Ate Liza (reporter)", "Ka Ruding (emcee)", "Tita Beth (kalihim)", "Boss Rey (driver ni Mayor)" },
                new string[] {
                    "Entablado", "May manipis na pisi ng pangingisda na humila sa peluka mula sa likod ng kurtina, at amoy hair gel ng barbero.",
                    "Barberya", "May hindi pa nababayarang resibo ng 'Peluka ni Mayor' at nakasulat ito sa kamay ng may-ari ng barberya.",
                    "Harap ng Entablado", "Hawak ni Ate Liza ang camera buong programa. Kita sa video ang dalawa niyang kamay.",
                    "Mikropono Booth", "Hindi bumitaw si Ka Ruding sa mikropono at tuloy-tuloy ang boses niya sa buong programa.",
                    "Tent ng Registration", "Nasa registration si Tita Beth at may mahabang pila ng saksi.",
                    "Sasakyan ni Mayor", "Natutulog si Boss Rey sa loob ng sasakyan, nakunan ng dashcam na nakabukas ang radyo." });

            // 7. funny missing item
            AddStory("Ang Nawawalang Sinaing",
                "Sa feeding program ng barangay, nawala ang dalawampung kilong sinaing bago mag-tanghalian. Walang bakas ng kanin... maliban sa isang bakas.",
                2,
                new string[] { "Aling Dolor (kusinera)", "Mang Gardo (tanod)", "Totoy (estudyante)", "Tita Beth (volunteer)", "Lolo Berting (matanda)" },
                new string[] {
                    "Kusina ng Feeding Program", "May mga butil ng kanin sa sahig na papunta sa outpost ng tanod, parang Hansel at Gretel.",
                    "Outpost ng Tanod", "May malaking kaldero sa loob at may natirang kanin na dumikit sa kutsara.",
                    "Palengke", "Nasa palengke si Aling Dolor at namimili ng ulam, may resibo ng labindalawang paninda.",
                    "Paaralan", "Nasa eskwela si Totoy at may attendance sheet na pirmado ng guro.",
                    "Kabilang Barangay", "Nasa kabilang barangay si Tita Beth at may group photo ng mga volunteer.",
                    "Plaza", "Natutulog si Lolo Berting sa upuan sa plaza, nakuhanan ng mga apo na hawak pa ang tungkod." });

            // 8. funny mystery with a phone ringtone clue
            AddStory("Ang Selpon sa Videoke",
                "Habang nagkakantahan sa videoke, nawala ang selpon ni Tita Beth. Nang tawagan ito, tumunog ang 'Happy Birthday' mula sa kung saan!",
                1,
                new string[] { "Kuya Dodong (kumakanta)", "Ate Charo (kumakanta)", "Mang Ruel (nag-iihaw)", "Aling Pacita (tagahanda)", "Bebang (bata)" },
                new string[] {
                    "Mesa ng Videoke", "Nang tawagan ang selpon, tumunog ang 'Happy Birthday' mula sa bag na may nakasabit na keychain na mikropono.",
                    "Bag Area", "Kay Kuya Dodong ang bag na may keychain na mikropono. Kinabahan siya nang buksan ito.",
                    "Entablado ng Kantahan", "Kumakanta si Ate Charo sa harap ng tatlumpung tao, may video na tuloy-tuloy ang kanta niya.",
                    "Ihawan", "Hindi umalis si Mang Ruel sa ihawan at amoy-uling pa ang kamay niya.",
                    "Kusina", "Naghuhugas ng pinggan si Aling Pacita kasama ang dalawang tagahugas.",
                    "Duyan", "Natutulog si Bebang sa duyan at hindi nagising kahit sa lakas ng videoke." });

            // 9. inspired by the anime/movie trick of changing the clock to fake an alibi
            AddStory("Ang Pekeng Alibi ng Orasan",
                "Nawala ang antigong relo ni Lolo Berting. May isa sa pamilya na gumamit ng pekeng alibi at nakasalalay ang lahat sa isang orasan.",
                2,
                new string[] { "Ate Jenny (apo)", "Tito Boy (anak)", "Aling Dolor (kapitbahay)", "Mang Gardo (tanod)", "Totoy (pamangkin)" },
                new string[] {
                    "Sala", "Isang oras na mabagal ang orasan sa pader at may bakas ng daliri sa salamin nito na may singsing na may inisyal na TB.",
                    "Sanglaan", "May lalaking nagsangla ng antigong relo kaninang umaga at pirma niyang nagsisimula sa letrang T at B.",
                    "Ospital", "Nasa duty si Ate Jenny sa ospital at may attendance log na may oras.",
                    "Palengke", "Nasa palengke si Aling Dolor at may resibo na may oras.",
                    "Checkpoint ng Tanod", "Nasa checkpoint si Mang Gardo at nakasulat sa logbook ang bawat oras.",
                    "Computer Shop", "Nasa computer shop si Totoy at may printout ng oras na ginamit." });

            // 10. inspired by the twin / look-alike movie trick
            AddStory("Ang Kambal na Magkamukha",
                "Nawala ang kwintas ni Lola Pacing sa party ng kambal na sina Dodong at Dolfo. Walang makapagsabi kung sino sa kanila ang pumasok sa kwarto.",
                2,
                new string[] { "Dodong (kambal)", "Dolfo (kambal)", "Ate Charo (pinsan)", "Mang Tonyo (kapitbahay)", "Lola Pacing (may-ari)" },
                new string[] {
                    "Kwarto", "May bakas ng tsinelas na sira ang kaliwang sakong. Sirang tsinelas ang suot ni Dolfo sa litrato ng party.",
                    "Photo Booth", "Sa litrato, nakangiting nagpo-pose si Dolfo na may kumikinang na hugis kwintas sa bulsa.",
                    "Mesa ng Cake", "Nasa harap ng cake si Dodong at kumakanta ng Happy Birthday, may video at maraming saksi.",
                    "Kusina", "Nasa kusina si Ate Charo at nagluluto ng pansit kasama ang tatlong tao.",
                    "Hardin", "Nasa hardin si Mang Tonyo at nagdidilig ng halaman, basang-basa pa ang damit niya mula alas-siyete.",
                    "Sala", "Nasa sala si Lola Pacing at may sampung bisitang nakaupo sa tabi niya." });

            // 11. funny missing item
            AddStory("Ang Nawawalang Tsinelas ng Kapitan",
                "Pagkatapos ng laro sa court, isang tsinelas na lang ang natira. Nawawala ang kaliwang tsinelas ni Kapitan Ben!",
                1,
                new string[] { "Aling Nena (tindera)", "Kuya Bong (manlalaro)", "Ramil (referee)", "Totoy (estudyante)", "Mang Ruel (guwardiya)" },
                new string[] {
                    "Tindahan ni Aling Nena", "May tsinelas na ginagamit na pangharang sa pinto at may nakasulat na KAP BEN sa loob.",
                    "Gilid ng Court", "May bakas ng putik mula sa court papunta sa tindahan, kaliwang paa lang ang bakas.",
                    "Bench ng Manlalaro", "Nasa court si Kuya Bong at naglalaro hanggang matapos, apatnapung manonood ang saksi.",
                    "Gitna ng Court", "Hindi umalis si Ramil sa gitna ng court bilang referee.",
                    "Sorbetero", "Nasa tabi ng sorbetero si Totoy at nakunan pa ng litratong naka-sapatos.",
                    "Gate", "Nasa gate si Mang Ruel at nagtse-check ng mga pumapasok." });

            // 12. inspired by the "butler did it" mystery
            AddStory("Ang Nawawalang Pera ng Kooperatiba",
                "Nawala ang perang ipon ng kooperatiba mula sa vault. Walang sinirang pinto at walang basag na kandado.",
                3,
                new string[] { "Sir Dante (chairman)", "Ma'am Cora (treasurer)", "Kuya Dodong (assistant)", "Aling Pacita (auditor)", "Mang Gardo (guwardiya)" },
                new string[] {
                    "Vault", "Walang puwersang pagbukas. Tamang kombinasyon ang ginamit, at ang assistant na nag-aayos ng mga papeles ang laging nakakakita nito.",
                    "Opisina ng Assistant", "May bagong sapatos na hindi pa natatanggal ang tag at resibong mahigit sampung libo sa drawer.",
                    "Seminar Hall", "Nasa seminar sa Maynila si Sir Dante at may certificate na may petsa.",
                    "Parlor", "Nasa parlor si Ma'am Cora ng apat na oras at may resibo.",
                    "Opisina ng Audit", "Nasa kabilang bayan si Aling Pacita para sa audit, may sign-in sheet.",
                    "Dalampasigan", "Naka-day off si Mang Gardo at nasa dalampasigan, may litrato at saksi." });

            // 13. funny missing item
            AddStory("Ang Nawawalang Mangga ni Lolo Berting",
                "Isang gabi, nawala ang limampung hinog na mangga sa puno ni Lolo Berting. Walang nakitang umakyat sa puno.",
                5,
                new string[] { "Totoy (batang kapitbahay)", "Mang Kiko (tricycle driver)", "Aling Dolor (tindera)", "Ate Jenny (guro)", "Mang Tonyo (karpintero)" },
                new string[] {
                    "Ilalim ng Puno", "May dalawang butas ng hagdan sa lupa na magkalayo, mahabang hagdan na gawa sa kahoy ang ginamit.",
                    "Bakuran ni Mang Tonyo", "May bagong hagdang kahoy na may dumikit na dahon at katas ng mangga.",
                    "Bahay ng Lola ni Totoy", "Natulog si Totoy sa bahay ng lola niya sa bayan, may saksi.",
                    "Terminal", "Nasa terminal si Mang Kiko buong gabi at maraming pasahero ang nakakita sa kanya.",
                    "Tindahan", "Nagbantay sa tindahan si Aling Dolor hanggang hatinggabi, may CCTV.",
                    "Paaralan", "Nagche-check ng test papers sa paaralan si Ate Jenny kasama ang tatlong guro." });

            // 14. funny birthday mystery
            AddStory("Ang Nawawalang Cake ng Kaarawan",
                "Dalawang minuto lang tumalikod ang may kaarawan, nawala na ang limang palapag na cake!",
                4,
                new string[] { "Bebang (celebrant)", "Tita Beth (host)", "Kuya Bogart (clown)", "Tito Boy (ninong)", "Totoy (pamangkin)" },
                new string[] {
                    "Mesa ng Cake", "May bakas ng icing sa sahig na papunta sa silid ng ninong at may pares ng sapatos na may icing.",
                    "Silid ng Ninong", "May plato at tinidor na may icing at salamin na may icing sa lente. Kay Tito Boy ang salamin.",
                    "Bukasan ng Regalo", "Nagbubukas ng regalo si Bebang kasama ang dalawampung bata.",
                    "Kusina", "Nagpiprito si Tita Beth ng lumpia kasama ang dalawang kapitbahay.",
                    "Entablado ng Magic", "Nagpe-perform ng magic tricks si Kuya Bogart at nakunan ng video.",
                    "Bounce House", "Nasa bounce house si Totoy at hindi lumabas, labinlimang bata ang saksi." });

            // 15. funny missing item
            AddStory("Ang Nawawalang Sound System",
                "Isang gabi bago ang konsiyerto, nawala ang sound system ng barangay. May nagsabing napuyat daw ang isang tao sa ingay.",
                3,
                new string[] { "Mang Ruel (guwardiya)", "DJ Boyet (DJ)", "Aling Nena (panadera)", "Kuya Bong (manlalaro)", "Kapitan Ben" },
                new string[] {
                    "Entablado", "Pinutol ang mga kable gamit ang gunting at may bakas ng harina sa mga ito.",
                    "Likod-bahay ni Aling Nena", "Ang malaking speaker ay ginawang taniman ng pechay at may harina pa sa kamay ng may-ari ng bahay.",
                    "Guard House", "Naka-CCTV si Mang Ruel na nasa guard house buong gabi.",
                    "Kabilang Barangay", "Nagtugtog si DJ Boyet sa kabilang barangay at may tatlundaang saksi.",
                    "Health Center", "Nasa health center si Kuya Bong dahil natapilok sa laro, may record.",
                    "Barangay Hall", "Nasa pulong sa bayan si Kapitan Ben buong gabi." });

            // 16. inspired by the "only two people had the key" mystery
            AddStory("Ang Nawawalang Alkansya ng SK",
                "Nawala ang laman ng bakal na alkansya ng Sangguniang Kabataan. Buo ang alkansya at walang bakas ng pagbasag.",
                3,
                new string[] { "Totoy (SK treasurer)", "Ate Jenny (SK chairman)", "Kuya Dodong (kagawad)", "Bebang (miyembro)", "Mang Gardo (tanod)" },
                new string[] {
                    "Opisina ng SK", "Binuksan ang alkansya gamit ang susi. Dalawa lang ang may susi: ang chairman at ang kagawad.",
                    "Bahay ni Kuya Dodong", "May bagong gitara at resibong mas malaki sa kita niya.",
                    "Youth Summit Hall", "Nasa youth summit sa Maynila si Ate Jenny, may certificate at litrato.",
                    "Basketball Court", "Nasa laro ng basketball si Totoy at limampung tao ang saksi.",
                    "Paaralan", "Nasa paaralan si Bebang buong araw, may attendance sheet.",
                    "Outpost ng Tanod", "Nag-rounds si Mang Gardo kasama ang ibang tanod, may logbook." });

            // 17. funny missing pet
            AddStory("Ang Nawawalang Manok na si Bossing",
                "Nawala ang alagang manok na si Bossing ni Mang Gardo. Kilala ito sa kakaibang tilaok na parang umuubo.",
                4,
                new string[] { "Mang Gardo (may-ari)", "Aling Pacita (kapitbahay)", "Totoy (estudyante)", "Mang Dindo (nagbebenta ng manok)", "Ate Liza (beterinaryo)" },
                new string[] {
                    "Kulungan", "May sako at nakakalat na mais na papunta sa tricycle ng nagbebenta ng manok.",
                    "Tindahan ng Manok", "May manok na pinintahan ng itim pero tumitilaok na parang umuubo, kapareho ni Bossing.",
                    "Pulong ng Barangay", "Kausap ni Mang Gardo ang pulis sa pulong ng barangay, may mga saksi.",
                    "Palengke", "Nasa palengke si Aling Pacita at may resibo ng pinamili.",
                    "Paaralan", "Nasa paaralan si Totoy, may attendance sheet.",
                    "Klinika ng Beterinaryo", "Maraming kliyente si Ate Liza at hindi umalis ng klinika." });

            // 18. funny missing item
            AddStory("Ang Nawawalang Sorbetes ni Mang Ernie",
                "Habang binibilang ni Mang Ernie ang sukli, nawala ang buong lalagyan ng sorbetes niya!",
                2,
                new string[] { "Totoy (estudyante)", "Kuya Bong (manlalaro)", "Tita Beth (suki)", "Bebang (bata)", "Mang Ruel (guwardiya)" },
                new string[] {
                    "Plaza", "May tulo ng sorbetes na kulay ube na papunta sa gilid ng court.",
                    "Court", "May plastik na lalagyan na may natirang ube at isang manlalaro na namimilipit sa brain freeze.",
                    "Klinika ng Dentista", "Nasa dentista si Totoy at may resibo ng bayad.",
                    "Paaralan", "Nasa eskwela si Bebang buong umaga.",
                    "Parlor", "Nasa parlor si Tita Beth at may mga kasamang nagpapakulay ng buhok.",
                    "Guard House", "Nasa guard house si Mang Ruel at nagtse-check ng mga pumapasok." });

            // 19. funny missing key
            AddStory("Ang Nawawalang Susi ng Barangay Hall",
                "Nawala ang susi ng barangay hall at hindi makapasok ang mga empleyado. Basa pa ang sahig sa opisina.",
                3,
                new string[] { "Kapitan Ben", "Ma'am Cora (kalihim)", "Kuya Dodong (janitor)", "Mang Tonyo (karpintero)", "Aling Dolor (tindera)" },
                new string[] {
                    "Opisina", "Nakasabit dapat ang susi sa pako pero nawala nang linisin ang sahig. May basang bakas ng mop.",
                    "Silid ng Janitor", "Nasa loob ng balde ng mop ang susi at basa pa ang tali nito.",
                    "Pulong sa Bayan", "Nasa pulong sa bayan si Kapitan Ben at may attendance sheet.",
                    "Bangko", "Nasa bangko si Ma'am Cora, may resibo ng transaksiyon.",
                    "Gawaan ng Muwebles", "Nasa trabaho si Mang Tonyo kasama ang tatlong tauhan.",
                    "Tindahan", "Nasa tindahan si Aling Dolor buong umaga, may CCTV." });

            // 20. funny school mystery
            AddStory("Ang Laptop ni Ma'am",
                "Nawala ang laptop ni Ma'am na naglalaman ng sagot sa exam. Kakaiba, may iniwan itong papel na nagsasabing 'Hihiramin ko lang po'.",
                2,
                new string[] { "Sir Dante (guro)", "Totoy (estudyante)", "Bebang (estudyante)", "Kuya Dodong (janitor)", "Ate Jenny (guro)" },
                new string[] {
                    "Faculty Room", "May iniwang papel na maling-mali ang spelling ng 'hihiramin' at may drawing ng bituin sa dulo.",
                    "Computer Lab", "Biglang bumilis ang internet ng isang computer at nakabukas dito ang laptop ng guro na may sticker na bituin.",
                    "Seminar", "Nasa seminar sa ibang bayan si Sir Dante, may attendance sheet.",
                    "Canteen", "Nasa canteen si Bebang at kumakain ng pansit, nakunan ng CCTV.",
                    "Bakuran ng Paaralan", "Nagwawalis si Kuya Dodong ng bakuran, dalawang guro ang saksi.",
                    "Klinika", "Nasa klinika si Ate Jenny dahil nilalagnat, may nars na nagbantay." });

            // 21. funny missing item
            AddStory("Ang Nawawalang Pasalubong",
                "Pagbukas ng balikbayan box, nawala ang mga tsokolate na para sa buong pamilya!",
                1,
                new string[] { "Tito Boy (kapatid)", "Tita Beth (nanay)", "Ate Jenny (apo)", "Lolo Berting (lolo)", "Totoy (bunso)" },
                new string[] {
                    "Sala", "May mga balat ng tsokolate sa ilalim ng sofa at may bahid ng tsokolate ang pinakamalawak na ngiti sa litrato.",
                    "Photo Album", "Sa group selfie, ang may pinakamaitim na ngipin dahil sa tsokolate ay si Tito Boy.",
                    "Terminal ng Bus", "Nasa biyahe si Tita Beth at kababalik lang mula sa Maynila, may tiket.",
                    "Opisina", "Nasa trabaho si Ate Jenny at may time card.",
                    "Plaza", "Natutulog si Lolo Berting sa plaza at maraming saksi.",
                    "Paaralan", "Nasa school bus si Totoy at hindi pa nakauwi." });

            // 22. funny missing item
            AddStory("Ang Nawawalang Turon sa Kantina",
                "Nawala ang dalawampung turon sa kantina bago mag-recess. Ang natira lang ay mga asukal na dumikit sa tray.",
                3,
                new string[] { "Aling Dolor (kusinera)", "Mang Ruel (guwardiya)", "Sir Dante (guro)", "Bebang (estudyante)", "Totoy (estudyante)" },
                new string[] {
                    "Kantina", "Walang natira kundi asukal sa tray at may bakas ng daliri na may chalk.",
                    "Silid-Aralan ni Sir Dante", "May balat ng saging at lumpia wrapper sa drawer at puro asukal ang chalk.",
                    "Kusina", "Nasa kusina si Aling Dolor at nagluluto ng sopas, tatlong tagaluto ang saksi.",
                    "Guard House", "Nasa guard house si Mang Ruel at naka-CCTV.",
                    "Library", "Nasa library si Bebang at nagbabasa, may librarian na saksi.",
                    "Playground", "Nasa playground si Totoy at naglalaro ng taguan, maraming bata ang saksi." });

            // 23. inspired by the real fun-run cheater who took a ride to the finish line
            AddStory("Ang Medalya ng Fun Run",
                "Nawala ang medalya ng tunay na nanalo sa fun run. Kakaiba, ang nag-angking nanalo ay hindi pawisan at wala man lang hingal!",
                2,
                new string[] { "Ate Liza (runner)", "Totoy (runner)", "Kuya Bong (marshal)", "Ma'am Cora (organizer)", "Aling Nena (tindera sa ruta)" },
                new string[] {
                    "Finish Line", "Dumating si Totoy sa finish line na hindi pawisan at may tiket ng tricycle sa bulsa.",
                    "Tricycle Terminal", "Ayon sa driver, may batang naka-race bib na sumakay sa ikalawang kilometro at bumaba malapit sa finish line.",
                    "Ruta", "May GPS record ang relo ni Ate Liza na nagpapakitang tumakbo siya buong ruta.",
                    "Checkpoint", "Nasa checkpoint si Kuya Bong at nag-aabot ng tubig, may sandaang saksi.",
                    "Registration Table", "Nasa registration table si Ma'am Cora buong umaga, may litrato.",
                    "Tindahan sa Ruta", "Nagbantay sa tindahan si Aling Nena at nagbenta ng tubig, may CCTV." });

            // 24. inspired by famous jewel-thief movies
            AddStory("Ang Kwintas ni Lola Idang",
                "Nawala ang mamahaling kwintas ni Lola Idang habang may bisitang dayo sa bahay. Walang nakitang magnanakaw.",
                1,
                new string[] { "Madame Fifi (bisita)", "Mang Tonyo (karpintero)", "Ate Charo (kapitbahay)", "Kuya Dodong (guwardiya)", "Lola Idang (may-ari)" },
                new string[] {
                    "Kwarto ni Lola", "May bakas ng imported na pabango at isang guwantes na may nakaburdang letrang F.",
                    "Inn", "Ayon sa resepsyonista, nag-check out nang madaling-araw ang bisitang naka-balabal at may bitbit na maliit na kahon.",
                    "Gawaan ng Muwebles", "Nasa trabaho si Mang Tonyo kasama ang tatlong tauhan.",
                    "Palengke", "Nasa palengke si Ate Charo at may resibo ng pinamili.",
                    "Gate", "Hindi umalis si Kuya Dodong sa gate, may logbook at CCTV.",
                    "Sala", "Natutulog si Lola Idang at may dalawang apo na nagbantay sa kanya." });

            // 25. funny rivalry mystery
            AddStory("Ang Nawawalang Baterya ng Jeep",
                "Nawala ang baterya ng jeep ni Mang Kiko sa mismong araw ng biyahe. Sino ang ayaw makita siyang makakuha ng pasahero?",
                2,
                new string[] { "Mang Kiko (may-ari)", "Mang Gardo (kalaban sa ruta)", "Kuya Bong (mekaniko)", "Aling Nena (tindera)", "Totoy (estudyante)" },
                new string[] {
                    "Garahe", "May bakas ng gulong ng ibang jeep na may nakasulat na RUTA B.",
                    "Garahe ni Mang Gardo", "May baterya sa likod ng garahe na may sticker na KIKO.",
                    "Talyer", "Nasa talyer si Kuya Bong at nag-aayos ng gulong, may customer na saksi.",
                    "Tindahan", "Nasa tindahan si Aling Nena buong gabi, may CCTV.",
                    "Paaralan", "Nasa paaralan si Totoy at may attendance sheet.",
                    "Terminal", "Nasa pila ng pasahero si Mang Kiko at nagtatanong ng baterya, maraming saksi." });

            // 26. inspired by anime/K-pop fan culture
            AddStory("Ang Nawawalang Ticket sa Fan Meet",
                "Nawala ang tanging ticket ni Ate Jenny sa fan meet ng paborito niyang idol. Dalawang araw na lang bago ang event!",
                1,
                new string[] { "Bebang (kaibigan)", "Totoy (kapatid)", "Ate Charo (kasama sa bahay)", "Kuya Dodong (kapitbahay)", "Tita Beth (nanay)" },
                new string[] {
                    "Kwarto ni Ate Jenny", "May bakas ng glitter at isang light stick na nahulog at may pangalan ni Bebang.",
                    "Computer Shop", "Sa history ng computer, may post si Bebang na selfie sa hall ng fan meet kasama ang ticket, binura agad.",
                    "Internet Cafe", "Nasa online game si Totoy at may log ng oras.",
                    "Opisina", "Nasa trabaho si Ate Charo at may time card.",
                    "Palengke", "Nasa palengke si Kuya Dodong at may resibo ng pinamili.",
                    "Parlor", "Nasa parlor si Tita Beth buong hapon, may resibo." });

            // 27. funny missing item
            AddStory("Ang Nawawalang Costume ng Mascot",
                "Isang oras bago ang parada, nawala ang costume ng mascot ng barangay. Nakakandado pa rin ang aparador.",
                4,
                new string[] { "Mang Ruel (guwardiya)", "Aling Pacita (tindera)", "Ate Charo (emcee)", "Kuya Bogart (tagasuot ng mascot)", "Totoy (estudyante)" },
                new string[] {
                    "Bodega", "Nakakandado pa ang aparador pero walang laman. May maliit na butas sa likod na sakto sa payat na tao.",
                    "Ilalim ng Puno", "Nakatago ang costume sa malilim na lugar kasama ang isang bagong biling electric fan.",
                    "Guard House", "Nasa guard house si Mang Ruel, naka-CCTV.",
                    "Tindahan", "Nasa tindahan si Aling Pacita at maraming suki ang saksi.",
                    "Entablado", "Nasa entablado si Ate Charo at nagpa-practice ng spiels, may video.",
                    "Paaralan", "Nasa paaralan si Totoy, may attendance sheet." });

            // 28. funny small-item mystery
            AddStory("Ang Baterya ng Remote",
                "Sa gitna ng paboritong teleserye, nawala ang baterya ng remote. Walang tumayo, pero biglang walang laman ang remote!",
                2,
                new string[] { "Lolo Berting (lolo)", "Totoy (apo)", "Tita Beth (nanay)", "Kuya Dodong (kapitbahay)", "Bebang (pamangkin)" },
                new string[] {
                    "Sala", "Walang baterya ang remote at may maliliit na piraso ng laruan sa ilalim ng upuan.",
                    "Kwarto ni Totoy", "Ang laruang robot na dating tahimik ay biglang gumagalaw at tumutunog.",
                    "Hardin", "Nagdidilig si Lolo Berting at basa pa ang kamay at tsinelas.",
                    "Kusina", "Nagluluto si Tita Beth ng ulam, may amoy ng bawang at sibuyas sa damit.",
                    "Bahay ng Kapitbahay", "Nasa sarili niyang bahay si Kuya Dodong at nanonood din, may tatlong saksi.",
                    "Duyan", "Natutulog si Bebang sa duyan at hindi nagising." });

            // 29. funny sari-sari store mystery
            AddStory("Ang Nawawalang Listahan ng Utang",
                "Nawala ang notebook ng utang ni Aling Nena sa tindahan! Sino ang may pinakamalaking utang at ayaw magbayad?",
                3,
                new string[] { "Mang Kiko (may utang)", "Aling Dolor (may utang)", "Mang Tonyo (may utang)", "Ate Jenny (may utang)", "Aling Nena (tindera)" },
                new string[] {
                    "Sulok ng Tindahan", "May napunit na pahina sa notebook na amoy barnis at kahoy.",
                    "Bahay ni Mang Tonyo", "Sa basurahan, may sinunog na papel na may nakasulat na TONYO at 3,500 pesos.",
                    "Terminal", "Nasa terminal si Mang Kiko buong araw at maraming saksi.",
                    "Palengke", "Nasa palengke si Aling Dolor at may resibo ng pinamili.",
                    "Paaralan", "Nasa paaralan si Ate Jenny at nagtuturo, may attendance sheet.",
                    "Likod ng Tindahan", "Nasa likod ng tindahan si Aling Nena at nag-iinventory, may CCTV." });

            // 30. inspired by the "everyone is guilty" mystery, but funny
            AddStory("Ang Nawawalang Regalo sa Monito Monita",
                "Sa Christmas party, nawala ang regalo ni Kuya Bong sa Monito Monita. Lahat ay nagkunwaring walang alam.",
                4,
                new string[] { "Ate Jenny (monita)", "Kuya Bong (monito)", "Tita Beth (host)", "Mang Gardo (tanod)", "Bebang (bata)" },
                new string[] {
                    "Christmas Tree", "Nasa ilalim ng puno ang kahon pero iba na ang balot, at may pulang glitter sa gilid.",
                    "Bahay ni Mang Gardo", "May bagong relo sa mesa na may nakadikit pang pulang glitter na papel.",
                    "Kusina", "Nasa kusina si Ate Jenny at nagluluto ng spaghetti, may tatlong saksi.",
                    "Sala", "Nasa sala si Kuya Bong at nagkakantahan, may video ng party.",
                    "Garden", "Nasa garden si Tita Beth at nag-aayos ng ilaw, may litrato.",
                    "Silid ng mga Bata", "Naglalaro si Bebang at nakunan ng video na naghahabulan kasama ang ibang bata." });
        }
    }
}
