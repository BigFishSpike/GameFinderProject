namespace GameFinder.Data.Configuration
{
    using GameFinder.Data.Models;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class GameConfiguration : IEntityTypeConfiguration<Game>
    {
        public static readonly IEnumerable<Game> InitialSeedGames = new List<Game>()
        {
            new Game
            {
                Id = 1,
                Name = "The Elder Scrolls V: Skyrim",
                Description = "A fantastic journey through the cold North of Tamriel, where dragons have awoken once more to spread chaos upon the world.",
                ImageUrl = "https://upload.wikimedia.org/wikipedia/en/1/15/The_Elder_Scrolls_V_Skyrim_cover.png?utm_source=en.wikipedia.org&utm_campaign=index&utm_content=original",
                ReleaseDate = new DateOnly(2011, 11, 11),
                GenreId = 1,
            },
            new Game
            {
                Id = 2,
                Name = "The Witcher 3: Wild Hunt",
                Description = "Take upon the mantle of Witcher and play through the story of the legendary Geralt of Rivia, on his perilous quest through the Northern Realms to find his adopted daughter Ciri and stop the Wild Hunt, once and for all.",
                ImageUrl = "https://thumb.wikimedia.org/wikipedia/en/thumb/0/0c/Witcher_3_cover_art.jpg/250px-Witcher_3_cover_art.jpg?utm_source=en.wikipedia.org&utm_campaign=parser&utm_content=thumbnail",
                ReleaseDate = new DateOnly(2015, 05, 19),
                GenreId = 1,
            },
            new Game
            {
                Id = 3,
                Name = "Dark Souls",
                Description = "Death is all that awaits you, stranger. Yet, would you dare become a hero, and enter the hallowed world of Lordran? If so - prepare to die, hero.",
                ImageUrl = "https://upload.wikimedia.org/wikipedia/en/8/8d/Dark_Souls_Cover_Art.jpg?utm_source=en.wikipedia.org&utm_campaign=index&utm_content=original",
                ReleaseDate = new DateOnly(2012, 08, 24),
                GenreId = 1,
            },
            new Game
            {
                Id = 4,
                Name = "Jump Space",
                Description = "Assemble your crew, and jump into this space-faring adventure as you navigate various missions together as a unit.",
                ImageUrl = "https://clan.akamai.steamstatic.com/images/44958487/56046af861e0708f746cfe95674484b941293c7b.jpg",
                ReleaseDate = new DateOnly(2025, 09, 19),
                GenreId = 2,
            },
            new Game
            {
                Id = 5,
                Name = "Doom",
                Description = "The world is in ruin, overrun by the very spawn of hell itself. But one man alone stands against the terror, to rip and tear until it is done.",
                ImageUrl = "https://thumb.wikimedia.org/wikipedia/en/thumb/2/28/Doom_Cover.jpg/250px-Doom_Cover.jpg?utm_source=en.wikipedia.org&utm_campaign=parser&utm_content=thumbnail",
                ReleaseDate = new DateOnly(2016, 05, 13),
                GenreId = 2,
            },
            new Game
            {
                Id = 6,
                Name = "Counter-Strike 2",
                Description = "The classic competitive shooter, now with improved graphics and physics like never before. Enter the new era of Counter-Strike today, and prove that you're still worthy!",
                ImageUrl = "https://upload.wikimedia.org/wikipedia/en/f/f2/CS2_Cover_Art.jpg?utm_source=en.wikipedia.org&utm_campaign=imageinfo&utm_content=thumbnail_unscaled",
                ReleaseDate = new DateOnly(2023, 09, 27),
                GenreId = 2,
            },
            new Game
            {
                Id = 7,
                Name = "Hades",
                Description = "Escape the Underworld(and your responsibilties) in this Godlike-Roguelike!",
                ImageUrl = "https://upload.wikimedia.org/wikipedia/en/c/cc/Hades_cover_art.jpg?utm_source=en.wikipedia.org&utm_campaign=index&utm_content=original",
                ReleaseDate = new DateOnly(2020, 09, 17),
                GenreId = 3,
            },
            new Game
            {
                Id = 8,
                Name = "Dead Cells",
                Description = "Live. Die. Repeat. Fight your way out, or die trying. Then do it again. Also, make sure to deposit your cells before dying or you will be very mad at yourself!",
                ImageUrl = "https://upload.wikimedia.org/wikipedia/en/1/1f/Dead_cells_cover_art.png?utm_source=en.wikipedia.org&utm_campaign=index&utm_content=original",
                ReleaseDate = new DateOnly(2019, 08, 07),
                GenreId = 3,
            },
            new Game
            {
                Id = 9,
                Name = "Binding of Isaac",
                Description = "Help Isaac overcome his Mother's fury in the classic, groundbreaking, and still difficult-as-ever game.",
                ImageUrl = "https://thumb.wikimedia.org/wikipedia/en/thumb/f/fa/Binding_of_isaac_header.jpg/250px-Binding_of_isaac_header.jpg?utm_source=en.wikipedia.org&utm_campaign=parser&utm_content=thumbnail",
                ReleaseDate = new DateOnly(2011, 09, 28),
                GenreId = 3,
            },
            new Game
            {
                Id = 10,
                Name = "Subnautica",
                Description = "An underwater adventure awaits in this unforgettable, and terrifying, survival game.",
                ImageUrl = "https://m.media-amazon.com/images/M/MV5BZGIzMzI4NjMtNzZlYi00MDBiLTliN2QtYjk4M2FmODA0NDBhXkEyXkFqcGc@._V1_.jpg",
                ReleaseDate = new DateOnly(2018, 01, 23),
                GenreId = 4,
            },
            new Game
            {
                Id = 11,
                Name = "Valheim",
                Description = "Hail, warrior. Your time among the living has passed, but your duty has not. You are of Odyn's chosen, blessed with the task to help unite the Tenth World. Fulfill your destiny, brave warrior, and help banish the chaos.",
                ImageUrl = "https://store-images.s-microsoft.com/image/apps.18542.13571084888216164.64efec07-99a1-43e6-9f9f-994d4517a3a8.f7b6b5f5-12b9-45ee-94de-f768e09e9fce",
                ReleaseDate = new DateOnly(2026, 09, 09),
                GenreId = 4,
            },
            new Game
            {
                Id = 12,
                Name = "Project Zomboid",
                Description = "Survival. Crafting. Zombies. And also a lot of difficulty that glues it all together. This is the ultimate survival experience, but the question is - how long can YOU survive?",
                ImageUrl = "https://m.media-amazon.com/images/M/MV5BNTA5ZDJkMzAtZGZkZC00MDk3LTkyZTktZTBjZjZiZDZmZjAxXkEyXkFqcGc@._V1_.jpg",
                ReleaseDate = new DateOnly(2026, 09, 09),
                GenreId = 4,
            },
            new Game
            {
                Id = 13,
                Name = "Powerwash Simulator",
                Description = "Experience the thrill of owning a powerwasher, and using it to clean the world of fiflth. The soothing sounds of the water are a bonus.",
                ImageUrl = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcT8NYzktmOLpOkce2-OwOXWPtYmWzDD7eeeNTFxza9img&s=10",
                ReleaseDate = new DateOnly(2026, 09, 09),
                GenreId = 5,
            },
            new Game
            {
                Id = 14,
                Name = "Goblin Cleanup",
                Description = "First of all, no, it's not what you think it is. Second - SOMEONE has to clean-up after all those nosy adventurers wreaking havoc on the dungeon. And third, yes you can wear a maid outfit. Yes, even as a male goblin.",
                ImageUrl = "https://store-images.s-microsoft.com/image/apps.48927.14635753444392084.1a3c9a06-6b28-4fa0-8222-4f5d9347a752.9e307ef5-3086-4a35-b5f7-c377b5bac34f",
                ReleaseDate = new DateOnly(2025, 09, 18),
                GenreId = 5,
            },
            new Game
            {
                Id = 15,
                Name = "Viscera Cleanup Detail",
                Description = "The original clean-up game, the one to inspire many others, and the one that is still hardest to play because someone just can't stop kicking down the blood-filled buckets. You know who you are.",
                ImageUrl = "https://m.media-amazon.com/images/M/MV5BMGIwMWJmYmEtMGZlMy00ZDc3LWI5YTktYWM0NjkxMDkyZjNjXkEyXkFqcGc@._V1_.jpg",
                ReleaseDate = new DateOnly(2015, 10, 23),
                GenreId = 5,
            },
            new Game
            {
                Id = 16,
                Name = "For The King",
                Description = "You are the chosen three, sworn to avenge your fallen king, and remove the chaos from this land once and for all. Venture forth, heroes - battle, level up, and even die only to rise again. Do all of it, FOR THE KING!",
                ImageUrl = "https://store-images.s-microsoft.com/image/apps.16651.67711513064732812.145475d0-7ca9-46cd-80c8-14a5857a18e2.cd24e81c-f3aa-449d-a3ab-7127f9227ba3",
                ReleaseDate = new DateOnly(2018, 04, 19),
                GenreId = 1,
            },
            new Game
            {
                Id = 17,
                Name = "Deep Rock Galactic",
                Description = "Attention! Do you like mining, dwarves, and killing loads of alien bugs? Then congratulations, miner, you've been assigned to the Deep Rock Galactic space rig to help your fellow dwarves in their mission - to dig where no other dwarf could before you, and obtain any and all valuables. Now, it's time for you to ROCK AND STONE!",
                ImageUrl = "https://assets1.ignimgs.com/2017/06/29/black-rock-galactic-button-1-1498762536061.jpg",
                ReleaseDate = new DateOnly(2020, 05, 13),
                GenreId = 2,
            },
            new Game
            {
                Id = 18,
                Name = "Crime Scene Cleaner",
                Description = "You're a man on a mission. And your mission is to save your daughter's life. And to do that, you have to work for the mafia and to their dirty work. Literally. ",
                ImageUrl = "https://store-images.s-microsoft.com/image/apps.62899.13641013102004887.bf107aae-94c4-457f-a84e-5bd21f71f809.e0e97ecd-de05-428b-8a35-d2cc77d7e574",
                ReleaseDate = new DateOnly(2024, 08, 14),
                GenreId = 5,
            },
            new Game
            {
                Id = 19,
                Name = "Titanfall 2",
                Description = "Big robots, big guns, and big action. Titanfall 2 features an unforgettable single-player campaign, as well as an active multiplayer base even 10+ years past its release date. Jump into your Titan, Pilot, and experience combat like never before.",
                ImageUrl = "https://upload.wikimedia.org/wikipedia/en/1/13/Titanfall_2.jpg?utm_source=en.wikipedia.org&utm_campaign=index&utm_content=original",
                ReleaseDate = new DateOnly(2016, 10, 28),
                GenreId = 2,
            },
            new Game
            {
                Id = 20,
                Name = "Baldur's Gate 3",
                Description = "Do you dare venture into the lands of Baldur's Gate, and emerge as it's savior? Or perhaps its worst nightmare? Gather your party, or give in to the Dark Urge and murder everyone in your path. Choose your side, play how you want, and experience an adventure beyond your wildest fantasies.",
                ImageUrl = "https://m.media-amazon.com/images/M/MV5BN2I0N2Y3MWUtNjJiNy00NjRjLWE4ZTctOTQ2YWVhM2VhMTM4XkEyXkFqcGc@._V1_FMjpg_UX1000_.jpg",
                ReleaseDate = new DateOnly(2023, 08, 03),
                GenreId = 1,
            },
            new Game
            {
                Id = 21,
                Name = "Team Fortress 2",
                Description = "Do you like teamplay? Do you like to play shooters that also have multiple classes? But most importantly, do you like hats? Play this bizarre, incredible, and hat-filled gem of a game and see what you've been missing all your life.",
                ImageUrl = "https://upload.wikimedia.org/wikipedia/en/5/5f/Tf2_standalonebox.jpg?utm_source=en.wikipedia.org&utm_campaign=index&utm_content=original",
                ReleaseDate = new DateOnly(2007, 10, 10),
                GenreId = 2,
            },
            new Game
            {
                Id = 22,
                Name = "ARK: Survival Evolved",
                Description = "Were you a kid obsessed with dinosaurs? Then look no further, because you can finally live out your childhood dreams of riding anything from a raptor to a T-rex, all while shooting a gun.",
                ImageUrl = "https://store-images.s-microsoft.com/image/apps.59714.13510798887668935.dd5aba3c-2510-4856-87c8-291c488c036b.dd69ce1c-581f-4517-9e9e-977fb6394b87",
                ReleaseDate = new DateOnly(2017, 08, 27),
                GenreId = 4,
            },
            new Game
            {
                Id = 23,
                Name = "Wizard of Legend",
                Description = "Magical, roguelike, and full of crazy action. Grab a friend and jump into this action-packed, spell-slinging adventure of a lifetime!",
                ImageUrl = "https://howlongtobeat.com/games/26294_Wizard_of_legend.jpg",
                ReleaseDate = new DateOnly(2018, 05, 15),
                GenreId = 3,
            },
            new Game
            {
                Id = 24,
                Name = "Tom Clancy's Rainbow Sig Siege",
                Description = "Tactics and teamplay is everything in this team shooter - find your operator, grab your weapon of choice, and outsmart your enemy as you navigate through the destruction and chaos.",
                ImageUrl = "https://upload.wikimedia.org/wikipedia/en/4/47/Tom_Clancy%27s_Rainbow_Six_Siege_cover_art.jpg?utm_source=en.wikipedia.org&utm_campaign=index&utm_content=original",
                ReleaseDate = new DateOnly(2015, 12, 01),
                GenreId = 2,
            },
            new Game
            {
                Id = 25,
                Name = "Warhammer 40,000: Darktide",
                Description = "Reject. Prisoner. And final hope of Tertium. This is what you are. Now go forth, gather your fellow prisoners, and squash the rising Chaos.",
                ImageUrl = "https://upload.wikimedia.org/wikipedia/en/6/6f/Darktide_art.jpg?utm_source=en.wikipedia.org&utm_campaign=index&utm_content=original",
                ReleaseDate = new DateOnly(2022, 11, 30),
                GenreId = 2,
            },
            new Game
            {
                Id = 26,
                Name = "Clair Obscur: Expedition 33",
                Description = "Lead the members of Expedition 33, explore an unforgettable tale, and prepare to cry a lot in this award-winning game of interwoven hope and despair.",
                ImageUrl = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQC51ObPrpGXz3fInxrDCppczdfexgXkeAwTsYXHWaFgJwE2SRfBFLgRg1m&s=10",
                ReleaseDate = new DateOnly(2025, 04, 24),
                GenreId = 1,
            },
            new Game
            {
                Id = 27,
                Name = "Pacific Drive",
                Description = "Drive. Survive. Repeat. Experience horror, the thrill of driving under pressure, and keep your car intact within the anomaly-infested Pacific Northwest.",
                ImageUrl = "https://store-images.s-microsoft.com/image/apps.9028.14342694787118182.96ac9113-88e6-4c27-822e-b852c773b5cc.479a98da-1b02-4315-86a1-a5df93ed489a",
                ReleaseDate = new DateOnly(2024, 02, 22),
                GenreId = 4,
            },
            new Game
            {
                Id = 28,
                Name = "Raft",
                Description = "Stranded upon a floating piece of debris, in the middle of a flooded planet Earth, with only an old plastic hook, and a shark circling around you, can you make it out intact? Survive alone, or with your friends, but don't dally; because that shark is hungry, and you're looking mighty delicious.",
                ImageUrl = "https://m.media-amazon.com/images/M/MV5BZGY0NzU1NjktZDI0Yy00MDk5LWE1MGEtYTdjNGRmOTdjYTI5XkEyXkFqcGc@._V1_.jpg",
                ReleaseDate = new DateOnly(2018, 05, 23),
                GenreId = 4,
            },
            new Game
            {
                Id = 29,
                Name = "Haste",
                Description = "Run fast. Soar through the air. Master your landings. Haste is all about outrunning the end of the universe as you know it, all while grabbing upgrades and doing it in style!",
                ImageUrl = "https://thumb.wikimedia.org/wikipedia/en/thumb/0/0c/Witcher_3_cover_art.jpg/250px-Witcher_3_cover_art.jpg?utm_source=en.wikipedia.org&utm_campaign=parser&utm_content=thumbnail",
                ReleaseDate = new DateOnly(2025, 04, 01),
                GenreId = 3,
            },
            new Game
            {
                Id = 30,
                Name = "Children of Morta",
                Description = "Take your family on a trip!.. To save the world from Corruption! Pick the family member that you want to tackle this unforgiving world with, and go forth! But are you willing to sacrifice everything, no matter the cost?",
                ImageUrl = "https://store-images.s-microsoft.com/image/apps.31185.14624995180811495.ed8baa2c-5b60-4b87-b24d-f01c862ad94c.f7523191-7163-419b-b7cd-9f70c3b86c16",
                ReleaseDate = new DateOnly(2019, 09, 03),
                GenreId = 3,
            },
            new Game
            {
                Id = 31,
                Name = "DinoBones: Tidy Up the Museum",
                Description = "If you were a dinosaur kid, but also into archaeology - well this should be your jam! Grab some bones, build up a proper dinosaur skeleton, and showcase it in a museum! Indiana Jones would be proud.",
                ImageUrl = "https://cdn.impress.games/presskits/908bafdc521ffbcc7f808627c75e882b/box-art.jpg?t=1789748659552&w=640",
                ReleaseDate = new DateOnly(2026, 09, 25),
                GenreId = 5,
            },
            new Game
            {
                Id = 32,
                Name = "Loddlenaut",
                Description = "The ocean is polluted with garbage! But not to worry, because you're assigned as its cleaner and custodian! Pick up all the trash, recycle it, and feed axolotls in this adorable ocean clean-up adventure!",
                ImageUrl = "https://assets-prd.ignimgs.com/2022/12/06/loddlenaut-button-1670371038915.jpg",
                ReleaseDate = new DateOnly(2023, 11, 16),
                GenreId = 5,
            },
            new Game
            {
                Id = 33,
                Name = "House Flipper",
                Description = "Ever watch those TV shows about house renovation and think 'pfft I can do that' - well now you can, and prove it to boot! Become a one-man house renovation crew, and sell the house at a profit! Show those wanna-be TV people how it's done!",
                ImageUrl = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcRpKYXT_frdWBFZ36p_iWxNQJYsNzRDPqRRp7JAQOHWSQjvmxclXHQ1kDQ&s=10",
                ReleaseDate = new DateOnly(2018, 05, 17),
                GenreId = 5,
            },
            new Game
            {
                Id = 34,
                Name = "Monster Hunter World",
                Description = "An arsenal of weapons, a myriad of monsters, and one hunter(or up to 4) to fight them(the monsters, that is). Also, there are cats that cook amazing-looking food.",
                ImageUrl = "https://upload.wikimedia.org/wikipedia/en/1/1b/Monster_Hunter_World_cover_art.jpg?utm_source=en.wikipedia.org&utm_campaign=index&utm_content=original",
                ReleaseDate = new DateOnly(2018, 08, 08),
                GenreId = 1,
            },
            new Game
            {
                Id = 35,
                Name = "Atomic Heart",
                Description = "A steampunk world where Bioshock meets communist Russia, and for some reason has a very thirsty talking fridge. Plus, robot ballerinas.",
                ImageUrl = "https://thumb.wikimedia.org/wikipedia/en/thumb/d/d3/Atomic_Heart_cover.jpg/250px-Atomic_Heart_cover.jpg?utm_source=en.wikipedia.org&utm_campaign=parser&utm_content=thumbnail",
                ReleaseDate = new DateOnly(2023, 02, 21),
                GenreId = 2,
            },
            new Game
            {
                Id = 36,
                Name = "SUPERHOT",
                Description = "It's crazy, it's time-stopping, it makes you feel like John Wick, it's SUPER.HOT.",
                ImageUrl = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcT0ac08dWw9Mfj8yqjmnQQHsR3YiYXFtj-F9bDUUE44hMiah7G9Vn23y7B9&s=10",
                ReleaseDate = new DateOnly(2016, 02, 25),
                GenreId = 2,
            },
            new Game
            {
                Id = 37,
                Name = "Don't Starve Together",
                Description = "In the world of the Constant, you play as a character that speaks in music tones, and try not to.. Well, starve. But also not go insane. And also fight the encroaching darkness. And you could do it alone, or with friends.",
                ImageUrl = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcRFvRxyRSoh6lst3ITtMpqnc-kS1qnBRCxMxF7Auy-UEP5dJRFwqT7nIa9A&s=10",
                ReleaseDate = new DateOnly(2014, 12, 15),
                GenreId = 4,
            },
            new Game
            {
                Id = 38,
                Name = "Spilled!",
                Description = "A small game about cleaning up the ocean's oil waste. Recycle, earn money, and upgrade your little tugboat as you fix the mistakes of evil oil companies and save the sea life!",
                ImageUrl = "https://cdn.impress.games/presskits/734c34cac3271f1cc6fe3aed1aac7e0a/logos/6.png?t=1740750272&w=1920",
                ReleaseDate = new DateOnly(2025, 03, 26),
                GenreId = 5,
            },
            new Game
            {
                Id = 39,
                Name = "Cloverpit",
                Description = "Gamble with your life to escape, or die trying. Collect trinkets to help even the odds, or at least attempt to do so; but don't forget - the house always wins.",
                ImageUrl = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSI9_aZ2O7mapnp5iXXvIC4aEJNi6AiR3OU_4cPJv5psw&s=10",
                ReleaseDate = new DateOnly(2025, 04, 10),
                GenreId = 3,
            },
            new Game
            {
                Id = 40,
                Name = "Mainframe Defenders",
                Description = "Tactics, retro-style graphics, and tons of roguelike(or lite) elements. Find your favorite combos, defend the Mainframe, and destroy the intruders.",
                ImageUrl = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQiZ14x-mlkbKwqzdy60E4muqYtMwkjiQScAaVTcf9w8yl5Agf82lMjY4I&s=10",
                ReleaseDate = new DateOnly(2020, 02, 25),
                GenreId = 3,
            },
        };

        public void Configure(EntityTypeBuilder<Game> builder)
        {
            builder.HasOne(g => g.CreatedByUser)
                .WithMany()
                .HasForeignKey(g => g.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasData(InitialSeedGames);
        }

    }
}
