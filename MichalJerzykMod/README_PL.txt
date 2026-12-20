MICHAŁ JERZYK MOD v0.6.3 — tModLoader 1.4.4
============================================

KOMENDY TESTOWE (wpisz na czacie, Enter, potem komenda)
/anna spawn        przywołuje Annę obok ciebie (omija wymóg pokonania Oka Cthulhu)
/anna boss         oznacza Oko Cthulhu jako pokonane (Anna może się wprowadzić sama)
/anna quest        kończy wszystkie zadania przyjaźni (odblokowuje przycisk Serce)
/anna przyjazn N   dodaje N punktów przyjaźni (z nagrodami za poziomy)
/anna serca N      ustawia serca 0-10
/anna etap N       ustawia etap: 0 przyjaźń, 1 związek, 2 zaręczeni, 3 małżeństwo
/anna dzien        resetuje dzienne limity (rozmowa, randka, prezent, kąpiel)
/anna przedmioty   daje wszystkie przedmioty moda (bukiety, pierścionek, wanna, zaproszenie...)
/anna status       pokazuje stan przyjaźni i romansu
/anna reset        zeruje postęp z Anną

POPRAWKI W WERSJI 0.6.2 (audyt błędów, kod skompilowany i załadowany na prawdziwym tModLoaderze v2026.10.3.1)
- Limity dzienne (rozmowa, randka, prezent, kąpiel) liczone są teraz od licznika dni zapisanego w świecie. Wcześniej wyjście z gry w nocy i powrót rano mogło zostawić je zablokowane do następnego świtu. Sen w łóżku i zmiana czasu też są liczone poprawnie.
- Zmiana świata nie jest już karana tęsknotą (serca nie spadają po wejściu do innego świata).
- Tęsknota złagodzona: serce spada co 3 dni bez rozmowy (wcześniej codziennie po 3 dniach), nie poniżej 5.
- Wyznanie, oświadczyny i ślub wymagają teraz POTWIERDZENIA (drugie kliknięcie "Serce"), bo zużywają przedmioty i są nieodwracalne.
- Przedmiot w ręku, którego nie da się teraz podarować (prezent już dziś dany albo serca pełne), nie blokuje już codziennej randki.
- Przypadkowo trzymany Rotten Chunk / Vertebrae nie odbiera już serc (zły prezent trzeba położyć na kursorze).
- Zadania: przedmioty można oddać od razu, bez wcześniejszego klikania "przyjmij".
- Krótsze okno rozmowy (usunięta powtarzana linia statusu przyjaźni).
- Boss: odporny na lawę, zabezpieczenie przed błędem obliczeń gdy stoi dokładnie na graczu.
- Wanna: komunikaty odmowy nie spamują już czatu.
- Kod: zero błędów i zero ostrzeżeń kompilatora.

ZNANE OGRANICZENIA
- Postępy romansu są przypisane do POSTACI, nie do świata (ta sama postać ma ten sam związek w każdym świecie).
- Anna ma tylko klatki stania i chodu: gdy siada na krześle lub śpi w łóżku, wygląda jak stojąca.
- Zadania liczą przedmioty tylko z ekwipunku (nie ze skrzyń ani świnki).
- Boss nie ma worka skarbów dla Expert/Master ani własnej muzyki.

POPRAWKI W WERSJI 0.6.1 (po opiniach z Discorda)
- Anna chodziła tyłem: sprite był narysowany twarzą w prawo, a Terraria oczekuje patrzenia w lewo. Klatki odbito lustrzanie.
- Anna ma teraz rozmiar zbliżony do gracza i hitbox jak inne NPC (18x40; wcześniej 48x72, nie mieściła się w drzwiach).
- Animacja: stoi spokojnie na klatce 0, chodzi cyklem kroków (prędkość zależna od tempa), w powietrzu osobna poza.
- Ikona na mapie i w mieszkaniach: dodano atrybut [AutoloadHead] (bez niego głowa NPC nie była ładowana). Boss też ma ikonę na mapie.
- Serca: do wyznania maksimum to 5/10 (zamierzone), ale gra tego nie tłumaczyła. Teraz po każdym kliknięciu Serce pokazuje się podpowiedź, co zrobić dalej, a Bukiet i Pierścionek są wykrywane w całym ekwipunku (nie trzeba ich trzymać w ręku). Prezent może leżeć na kursorze.
- Wanna: dodano obrysy interakcji (TileID.Sets.HasOutlines). Jeśli nadal coś nie działa, potrzebny jest opis błędu lub log (Logs/client.log).

NOWOŚCI W WERSJI 0.6.0: LORD CIERŃ (BOSS) I EFEKTY WIZUALNE
Fabuła: Lord Cierń to odrzucony zalotnik Anny. Kocha ją, ona go nie chce, a wasz związek rozwścieczył go jeszcze bardziej.
- Zaproszenie na Pojedynek: Anna daje je raz, po 3 dniach związku (przy rozmowie). Można je dokupić u Anny w sklepie (od etapu Związek). Użycie przywołuje bossa.
- Boss Lord Cierń (przed Hardmode, sporo wytrzymały): lewituje i rzuca kwestie na czacie. Ataki: wachlarz cierniowych płatków (3, w fazie 2 po 5), szarża po zapowiedzi, a poniżej 50% życia dodatkowo deszcz cierni z góry.
- Łup: Tarcza Cierni (+3 obrony, kolce, -4% obrażeń), 3-6 złotych monet, 5-10 Healing Potion.
- Po pokonaniu Anna dziękuje (+2 serca, +3 pkt przyjaźni, 5 złota), w mieście jest cicho, a Anna ma nowe dialogi. Stan pokonania zapisuje się w świecie.
- Dialogi o zalotniku przed walką ("Znowu dostałam list od Lorda Cierń...").
Efekty wizualne:
- Opadające różowe płatki wokół Anny, serduszka przy rozmowie.
- Różowe iskry i płatki wokół pary w pobliżu Anny (buff Siła Miłości).
- Świecące smugi za Płatkami Róż (Różdżka Róż) i za cierniowymi pociskami bossa.
- Różowe bąbelki wokół gracza pod wpływem buffa Różana Kąpiel.

NOWOŚCI W WERSJI 0.5.0: WIĘCEJ MIŁOŚCI
- Medalion Serca (pet): dostajesz go przy wyznaniu (start związku), a Anna sprzedaje go parom, jeśli zgubisz. Przyzywa świecącego Duszka Serca, który podąża za tobą i oświetla okolicę.
- Randka pod gwiazdami: gdy jesteście w związku (lub wyżej) i wybierzesz "Serce" W NOCY, zamiast zwykłej randki odbywa się wspólne patrzenie w gwiazdy: +1 serce, Różany Nastrój oraz 2-4 Spadające Gwiazdy w prezencie (raz dziennie, jak randka).
- Rocznice: co 7 dni od wyznania Anna ma dla ciebie prezent (2 Bukiety i 3 złote monety), wręczany przy najbliższej rozmowie.
- Wanna i inne atrakcje związku z poprzedniej wersji działają bez zmian.

NOWOŚCI W WERSJI 0.4.0: RÓŻOWA WANNA I WSPÓLNA KĄPIEL
- Nowy mebel: Różowa Wanna Anny (4x3 kafelki) z różową wodą, pianą i Anną w środku. Wanna jest animowana (4 klatki: bąbelki, para) i delikatnie świeci.
- Jak zdobyć: Anna sprzedaje ją od poziomu przyjaźni 3 (Przyjaciółka) lub wytwórz przy Work Benchu: Bathtub + 20x Pink Gel + 3x Daybloom + Bottled Water.
- Wspólna kąpiel: kliknij wannę prawym przyciskiem. Wymaga ZWIĄZKU z Anną (etap Związek lub wyżej), działa raz dziennie.
- Efekt: natychmiast pełne życie i mana oraz buff RÓŻANA KĄPIEL na 20 minut:
  +10 regeneracji życia, +40 maks. życia i many, +8 obrony, +12% obrażeń, +8% szansy krytycznej, +25 regeneracji many, +15% prędkości, +1 stróż.
- Dla małżeństwa osobne teksty kąpieli. Bez związku Anna żartobliwie odmawia.

NOWOŚCI W WERSJI 0.3.0: SYSTEM MIŁOŚCI
Odblokowuje się po wykonaniu wszystkich Zadań przyjaźni (przycisk "Zadanie przyjaźni" zmienia się wtedy w "Serce").
Bukiet Anny i Pierścionek Zaręczynowy wystarczy mieć W EKWIPUNKU. Prezenty: przedmiot w ręku (zaznaczony na pasku) albo na kursorze.

Etapy: Przyjaźń -> Związek -> Zaręczeni -> Małżeństwo. Serca: 0-10 (do wyznania maks. 5).
1. Przyjaźń: raz dziennie "Serce" bez przedmiotu = spędzony czas (+1 serce). Prezenty (1 dziennie):
   - kochane (+3): Bukiet Anny, Diament
   - lubiane (+2): Rubin, Ametyst, Topaz, Szafir, Szmaragd
   - miłe (+1): kwiaty alchemiczne (Daybloom, Moonglow, Blinkroot, Waterleaf, Fireblossom, Shiverthorn), Silk, Pink Gel
   - niemiłe (-1): Rotten Chunk, Vertebrae
2. Wyznanie: przy 5 sercach zaznacz Bukiet Anny i wybierz "Serce" -> jesteście parą.
3. Związek: codzienna randka (+1 serce i buff Różany Nastrój 5 min). W pobliżu Anny działa buff Siła Miłości.
4. Zaręczyny: przy 10 sercach zaznacz Pierścionek Zaręczynowy (kowadło: 4x Gold/Platinum Bar + Diamond + 2x Pink Gel).
5. Ślub: najwcześniej następnego dnia po zaręczynach, z Bukietem Anny w ręku. Dostajesz Obrączkę Anny (akcesorium).
6. Małżeństwo: codzienny prezent od Anny, rabat 25% w sklepie, mocniejsza Siła Miłości, Różany Nastrój na 10 min.
Tęsknota: po 3 dniach bez rozmowy związek traci 1 serce (nie poniżej 5; małżeństwo jest odporne).

Nowe przedmioty: Pierścionek Zaręczynowy, Obrączka Anny. Nowy buff: Siła Miłości.

NOWOŚCI W WERSJI 0.2.0
- System przyjaźni z 5 poziomami: Nieznajoma -> Znajoma (3 pkt) -> Koleżanka (7) -> Przyjaciółka (13) -> Najlepsza przyjaciółka (20).
- +1 punkt za pierwszą rozmowę w danym dniu (odnawia się o świcie).
- Łańcuch 5 zadań "Zadanie przyjaźni" (Daybloom, Pink Gel, Silk, Glowing Mushroom, Life Crystal) z nagrodami w monetach i przedmiotach.
- Nagrody za poziomy: Różowa Wstążka (1), 5x Bukiet Anny (2), Różany Amulet (3), Różdżka Róż (4).
- Sklep Anny z asortymentem odblokowywanym przez poziom przyjaźni oraz rabat 10% od poziomu 3.
- Dialogi zależne od pory dnia, deszczu, Krwawego Księżyca, biomu (Hallow / śnieg / Corruption / Crimson), pokonanych bossów, Hardmode i poziomu przyjaźni.
- Nowe przedmioty z własnymi grafikami: Różany Amulet, Bukiet Anny (buff Różany Nastrój), Różdżka Róż (pociski Płatek Róży z lekkim naprowadzaniem), Różowa Wstążka (bez zmian, kosmetyczna).
- Anna broni miasta, rzucając płatkami róż.
- System zadowolenia (biomy i sąsiedzi), komentarze nastroju i wpis w bestiariuszu.
- Pełna lokalizacja PL i EN, wszystkie teksty (także dialogi i zadania) są w plikach .hjson.
- Zapis zgodny ze starą wersją (0.1.0): wstążka nie zostanie nadana drugi raz.

PRZEPIS NA PRZEDMIOTY
- Bukiet Anny: 3x Daybloom + 2x Pink Gel przy Work Benchu.
- Różowa Wstążka: 5x Silk + 1x Pink Gel przy Loomie.
- Różany Amulet i Różdżka Róż: tylko jako nagrody za przyjaźń.

JAK GRAĆ
1. Pokonaj Oko Cthulhu i zapewnij mieszkanie dla nowego NPC.
2. Rozmawiaj z Anną codziennie i wykonuj Zadania przyjaźni.
3. Przycisk "Sklep" otwiera sklep, drugi przycisk to Zadanie przyjaźni (po ukończeniu wszystkich: Status).

INSTALACJA Z KODU ŹRÓDŁOWEGO
1. Uruchom tModLoader co najmniej raz.
2. Otwórz folder Dokumenty/My Games/Terraria/tModLoader/ModSources.
3. Skopiuj tam cały folder MichalJerzykMod.
4. W tModLoader wybierz Workshop -> Develop Mods.
5. Kliknij Build + Reload przy MichalJerzykMod.

UWAGI
- Projekt jest źródłowy (nie gotowy .tmod).
- Kod pisany pod API tModLoader 1.4.4 stable i NIE był kompilowany w tej sesji (brak .NET i referencji gry). Jeśli Build zgłosi błąd, podeślij log, a poprawię.
- Rabat w sklepie i warunki sklepu liczone są po stronie gracza; system przyjaźni zapisuje się w danych postaci.
- Zadania i przyjaźń są lokalne (bez synchronizacji między graczami).
- Grafiki nowych przedmiotów to nowe assety pixel-art; sprite Anny pozostał bez zmian (4 klatki 48x72).
