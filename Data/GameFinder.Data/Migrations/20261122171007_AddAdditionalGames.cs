using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GameFinder.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddAdditionalGames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "GamePlayerOption",
                columns: new[] { "GameId", "PlayerOption" },
                values: new object[,]
                {
                    { 14, 3 },
                    { 15, 3 }
                });

            migrationBuilder.InsertData(
                table: "Games",
                columns: new[] { "Id", "CreatedByUserId", "Description", "GenreId", "ImageUrl", "Name", "ReleaseDate" },
                values: new object[,]
                {
                    { 16, null, ".", 1, "https://upload.wikimedia.org/wikipedia/en/1/15/The_Elder_Scrolls_V_Skyrim_cover.png?utm_source=en.wikipedia.org&utm_campaign=index&utm_content=original", "For The King", new DateOnly(2018, 4, 19) },
                    { 17, null, "Attention! Do you like mining, dwarves, and killing loads of alien bugs? Then congratulations, miner, you've been assigned to the Deep Rock Galactic space rig to help your fellow dwarves in their mission - to dig where no other dwarf could before you, and obtain any and all valuables. Now, it's time for you to ROCK AND STONE!", 2, "https://assets1.ignimgs.com/2017/06/29/black-rock-galactic-button-1-1498762536061.jpg", "Deep Rock Galactic", new DateOnly(2020, 5, 13) },
                    { 18, null, "You're a man on a mission. And your mission is to save your daughter's life. And to do that, you have to work for the mafia and to their dirty work. Literally. ", 5, "https://store-images.s-microsoft.com/image/apps.62899.13641013102004887.bf107aae-94c4-457f-a84e-5bd21f71f809.e0e97ecd-de05-428b-8a35-d2cc77d7e574", "Crime Scene Cleaner", new DateOnly(2024, 8, 14) },
                    { 19, null, "Big robots, big guns, and big action. Titanfall 2 features an unforgettable single-player campaign, as well as an active multiplayer base even 10+ years past its release date. Jump into your Titan, Pilot, and experience combat like never before.", 2, "https://upload.wikimedia.org/wikipedia/en/1/13/Titanfall_2.jpg?utm_source=en.wikipedia.org&utm_campaign=index&utm_content=original", "Titanfall 2", new DateOnly(2016, 10, 28) },
                    { 20, null, "Do you dare venture into the lands of Baldur's Gate, and emerge as it's savior? Or perhaps its worst nightmare? Gather your party, or give in to the Dark Urge and murder everyone in your path. Choose your side, play how you want, and experience an adventure beyond your wildest fantasies.", 1, "https://m.media-amazon.com/images/M/MV5BN2I0N2Y3MWUtNjJiNy00NjRjLWE4ZTctOTQ2YWVhM2VhMTM4XkEyXkFqcGc@._V1_FMjpg_UX1000_.jpg", "Baldur's Gate 3", new DateOnly(2023, 8, 3) },
                    { 21, null, "Do you like teamplay? Do you like to play shooters that also have multiple classes? But most importantly, do you like hats? Play this bizarre, incredible, and hat-filled gem of a game and see what you've been missing all your life.", 2, "https://upload.wikimedia.org/wikipedia/en/5/5f/Tf2_standalonebox.jpg?utm_source=en.wikipedia.org&utm_campaign=index&utm_content=original", "Team Fortress 2", new DateOnly(2007, 10, 10) },
                    { 22, null, "Were you a kid obsessed with dinosaurs? Then look no further, because you can finally live out your childhood dreams of riding anything from a raptor to a T-rex, all while shooting a gun.", 4, "https://store-images.s-microsoft.com/image/apps.59714.13510798887668935.dd5aba3c-2510-4856-87c8-291c488c036b.dd69ce1c-581f-4517-9e9e-977fb6394b87", "ARK: Survival Evolved", new DateOnly(2017, 8, 27) },
                    { 23, null, "Magical, roguelike, and full of crazy action. Grab a friend and jump into this action-packed, spell-slinging adventure of a lifetime!", 3, "https://howlongtobeat.com/games/26294_Wizard_of_legend.jpg", "Wizard of Legend", new DateOnly(2018, 5, 15) },
                    { 24, null, "Tactics and teamplay is everything in this team shooter - find your operator, grab your weapon of choice, and outsmart your enemy as you navigate through the destruction and chaos.", 2, "https://upload.wikimedia.org/wikipedia/en/4/47/Tom_Clancy%27s_Rainbow_Six_Siege_cover_art.jpg?utm_source=en.wikipedia.org&utm_campaign=index&utm_content=original", "Tom Clancy's Rainbow Sig Siege", new DateOnly(2015, 12, 1) },
                    { 25, null, "Reject. Prisoner. And final hope of Tertium. This is what you are. Now go forth, gather your fellow prisoners, and squash the rising Chaos.", 2, "https://upload.wikimedia.org/wikipedia/en/6/6f/Darktide_art.jpg?utm_source=en.wikipedia.org&utm_campaign=index&utm_content=original", "Warhammer 40,000: Darktide", new DateOnly(2022, 11, 30) },
                    { 26, null, "Lead the members of Expedition 33, explore an unforgettable tale, and prepare to cry a lot in this award-winning game of interwoven hope and despair.", 1, "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQC51ObPrpGXz3fInxrDCppczdfexgXkeAwTsYXHWaFgJwE2SRfBFLgRg1m&s=10", "Clair Obscur: Expedition 33", new DateOnly(2025, 4, 24) },
                    { 27, null, "Drive. Survive. Repeat. Experience horror, the thrill of driving under pressure, and keep your car intact within the anomaly-infested Pacific Northwest.", 4, "https://store-images.s-microsoft.com/image/apps.9028.14342694787118182.96ac9113-88e6-4c27-822e-b852c773b5cc.479a98da-1b02-4315-86a1-a5df93ed489a", "Pacific Drive", new DateOnly(2024, 2, 22) },
                    { 28, null, "Stranded upon a floating piece of debris, in the middle of a flooded planet Earth, with only an old plastic hook, and a shark circling around you, can you make it out intact? Survive alone, or with your friends, but don't dally; because that shark is hungry, and you're looking mighty delicious.", 4, "https://m.media-amazon.com/images/M/MV5BZGY0NzU1NjktZDI0Yy00MDk5LWE1MGEtYTdjNGRmOTdjYTI5XkEyXkFqcGc@._V1_.jpg", "Raft", new DateOnly(2018, 5, 23) },
                    { 29, null, "Run fast. Soar through the air. Master your landings. Haste is all about outrunning the end of the universe as you know it, all while grabbing upgrades and doing it in style!", 3, "https://thumb.wikimedia.org/wikipedia/en/thumb/0/0c/Witcher_3_cover_art.jpg/250px-Witcher_3_cover_art.jpg?utm_source=en.wikipedia.org&utm_campaign=parser&utm_content=thumbnail", "Haste", new DateOnly(2025, 4, 1) },
                    { 30, null, "Take your family on a trip!.. To save the world from Corruption! Pick the family member that you want to tackle this unforgiving world with, and go forth! But are you willing to sacrifice everything, no matter the cost?", 3, "https://store-images.s-microsoft.com/image/apps.31185.14624995180811495.ed8baa2c-5b60-4b87-b24d-f01c862ad94c.f7523191-7163-419b-b7cd-9f70c3b86c16", "Children of Morta", new DateOnly(2019, 9, 3) },
                    { 31, null, "If you were a dinosaur kid, but also into archaeology - well this should be your jam! Grab some bones, build up a proper dinosaur skeleton, and showcase it in a museum! Indiana Jones would be proud.", 5, "https://cdn.impress.games/presskits/908bafdc521ffbcc7f808627c75e882b/box-art.jpg?t=1789748659552&w=640", "DinoBones: Tidy Up the Museum", new DateOnly(2026, 9, 25) },
                    { 32, null, "The ocean is polluted with garbage! But not to worry, because you're assigned as its cleaner and custodian! Pick up all the trash, recycle it, and feed axolotls in this adorable ocean clean-up adventure!", 5, "https://assets-prd.ignimgs.com/2022/12/06/loddlenaut-button-1670371038915.jpg", "Loddlenaut", new DateOnly(2023, 11, 16) },
                    { 33, null, "Ever watch those TV shows about house renovation and think 'pfft I can do that' - well now you can, and prove it to boot! Become a one-man house renovation crew, and sell the house at a profit! Show those wanna-be TV people how it's done!", 5, "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcRpKYXT_frdWBFZ36p_iWxNQJYsNzRDPqRRp7JAQOHWSQjvmxclXHQ1kDQ&s=10", "House Flipper", new DateOnly(2018, 5, 17) },
                    { 34, null, "An arsenal of weapons, a myriad of monsters, and one hunter(or up to 4) to fight them(the monsters, that is). Also, there are cats that cook amazing-looking food.", 1, "https://upload.wikimedia.org/wikipedia/en/1/1b/Monster_Hunter_World_cover_art.jpg?utm_source=en.wikipedia.org&utm_campaign=index&utm_content=original", "Monster Hunter World", new DateOnly(2018, 8, 8) },
                    { 35, null, "A steampunk world where Bioshock meets communist Russia, and for some reason has a very thirsty talking fridge. Plus, robot ballerinas.", 2, "https://thumb.wikimedia.org/wikipedia/en/thumb/d/d3/Atomic_Heart_cover.jpg/250px-Atomic_Heart_cover.jpg?utm_source=en.wikipedia.org&utm_campaign=parser&utm_content=thumbnail", "Atomic Heart", new DateOnly(2023, 2, 21) },
                    { 36, null, "It's crazy, it's time-stopping, it makes you feel like John Wick, it's SUPER.HOT.", 2, "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcT0ac08dWw9Mfj8yqjmnQQHsR3YiYXFtj-F9bDUUE44hMiah7G9Vn23y7B9&s=10", "SUPERHOT", new DateOnly(2016, 2, 25) },
                    { 37, null, "In the world of the Constant, you play as a character that speaks in music tones, and try not to.. Well, starve. But also not go insane. And also fight the encroaching darkness. And you could do it alone, or with friends.", 4, "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcRFvRxyRSoh6lst3ITtMpqnc-kS1qnBRCxMxF7Auy-UEP5dJRFwqT7nIa9A&s=10", "Don't Starve Together", new DateOnly(2014, 12, 15) },
                    { 38, null, "A small game about cleaning up the ocean's oil waste. Recycle, earn money, and upgrade your little tugboat as you fix the mistakes of evil oil companies and save the sea life!", 5, "https://cdn.impress.games/presskits/734c34cac3271f1cc6fe3aed1aac7e0a/logos/6.png?t=1740750272&w=1920", "Spilled!", new DateOnly(2025, 3, 26) },
                    { 39, null, "Gamble with your life to escape, or die trying. Collect trinkets to help even the odds, or at least attempt to do so; but don't forget - the house always wins.", 3, "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSI9_aZ2O7mapnp5iXXvIC4aEJNi6AiR3OU_4cPJv5psw&s=10", "Cloverpit", new DateOnly(2025, 4, 10) },
                    { 40, null, "Tactics, retro-style graphics, and tons of roguelike(or lite) elements. Find your favorite combos, defend the Mainframe, and destroy the intruders.", 3, "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQiZ14x-mlkbKwqzdy60E4muqYtMwkjiQScAaVTcf9w8yl5Agf82lMjY4I&s=10", "Mainframe Defenders", new DateOnly(2020, 2, 25) }
                });

            migrationBuilder.InsertData(
                table: "GameDifficulty",
                columns: new[] { "Difficulty", "GameId" },
                values: new object[,]
                {
                    { 1, 16 },
                    { 2, 16 },
                    { 3, 16 },
                    { 1, 17 },
                    { 2, 17 },
                    { 3, 17 },
                    { 4, 17 },
                    { 0, 18 },
                    { 1, 18 },
                    { 2, 18 },
                    { 3, 18 },
                    { 1, 19 },
                    { 2, 19 },
                    { 3, 19 },
                    { 4, 19 },
                    { 1, 20 },
                    { 2, 20 },
                    { 3, 20 },
                    { 4, 20 },
                    { 2, 21 },
                    { 1, 22 },
                    { 2, 22 },
                    { 3, 22 },
                    { 2, 23 },
                    { 3, 23 },
                    { 3, 24 },
                    { 1, 25 },
                    { 2, 25 },
                    { 3, 25 },
                    { 2, 26 },
                    { 1, 27 },
                    { 2, 27 },
                    { 3, 27 },
                    { 0, 28 },
                    { 1, 28 },
                    { 2, 28 },
                    { 3, 28 },
                    { 1, 29 },
                    { 2, 29 },
                    { 3, 29 },
                    { 2, 30 },
                    { 3, 30 },
                    { 0, 31 },
                    { 1, 31 },
                    { 2, 31 },
                    { 3, 31 },
                    { 0, 32 },
                    { 0, 33 },
                    { 1, 33 },
                    { 2, 34 },
                    { 3, 34 },
                    { 4, 34 },
                    { 1, 35 },
                    { 2, 35 },
                    { 3, 35 },
                    { 2, 36 },
                    { 3, 36 },
                    { 2, 37 },
                    { 3, 37 },
                    { 0, 38 },
                    { 2, 39 },
                    { 3, 39 },
                    { 2, 40 },
                    { 3, 40 }
                });

            migrationBuilder.InsertData(
                table: "GameMode",
                columns: new[] { "GameId", "Mode" },
                values: new object[,]
                {
                    { 16, 0 },
                    { 17, 0 },
                    { 18, 0 },
                    { 19, 0 },
                    { 19, 1 },
                    { 20, 0 },
                    { 21, 0 },
                    { 21, 1 },
                    { 22, 0 },
                    { 22, 1 },
                    { 22, 2 },
                    { 23, 0 },
                    { 23, 1 },
                    { 24, 0 },
                    { 24, 1 },
                    { 25, 0 },
                    { 26, 0 },
                    { 27, 0 },
                    { 28, 0 },
                    { 29, 0 },
                    { 30, 0 },
                    { 31, 0 },
                    { 32, 0 },
                    { 33, 0 },
                    { 34, 0 },
                    { 35, 0 },
                    { 36, 0 },
                    { 37, 0 },
                    { 38, 0 },
                    { 39, 0 },
                    { 40, 0 }
                });

            migrationBuilder.InsertData(
                table: "GamePlayerOption",
                columns: new[] { "GameId", "PlayerOption" },
                values: new object[,]
                {
                    { 16, 0 },
                    { 16, 1 },
                    { 16, 2 },
                    { 16, 3 },
                    { 17, 0 },
                    { 17, 2 },
                    { 17, 3 },
                    { 18, 0 },
                    { 19, 0 },
                    { 19, 3 },
                    { 20, 0 },
                    { 20, 1 },
                    { 20, 2 },
                    { 20, 3 },
                    { 21, 3 },
                    { 22, 0 },
                    { 22, 3 },
                    { 23, 0 },
                    { 23, 1 },
                    { 24, 3 },
                    { 25, 3 },
                    { 26, 0 },
                    { 27, 0 },
                    { 28, 0 },
                    { 28, 2 },
                    { 28, 3 },
                    { 29, 0 },
                    { 29, 2 },
                    { 29, 3 },
                    { 30, 0 },
                    { 30, 1 },
                    { 30, 2 },
                    { 31, 0 },
                    { 32, 0 },
                    { 33, 0 },
                    { 34, 0 },
                    { 34, 2 },
                    { 34, 3 },
                    { 35, 0 },
                    { 36, 0 },
                    { 37, 0 },
                    { 37, 2 },
                    { 37, 3 },
                    { 38, 0 },
                    { 39, 0 },
                    { 40, 0 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 1, 16 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 2, 16 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 3, 16 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 1, 17 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 2, 17 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 3, 17 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 4, 17 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 0, 18 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 1, 18 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 2, 18 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 3, 18 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 1, 19 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 2, 19 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 3, 19 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 4, 19 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 1, 20 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 2, 20 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 3, 20 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 4, 20 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 2, 21 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 1, 22 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 2, 22 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 3, 22 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 2, 23 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 3, 23 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 3, 24 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 1, 25 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 2, 25 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 3, 25 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 2, 26 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 1, 27 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 2, 27 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 3, 27 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 0, 28 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 1, 28 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 2, 28 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 3, 28 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 1, 29 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 2, 29 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 3, 29 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 2, 30 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 3, 30 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 0, 31 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 1, 31 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 2, 31 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 3, 31 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 0, 32 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 0, 33 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 1, 33 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 2, 34 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 3, 34 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 4, 34 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 1, 35 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 2, 35 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 3, 35 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 2, 36 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 3, 36 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 2, 37 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 3, 37 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 0, 38 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 2, 39 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 3, 39 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 2, 40 });

            migrationBuilder.DeleteData(
                table: "GameDifficulty",
                keyColumns: new[] { "Difficulty", "GameId" },
                keyValues: new object[] { 3, 40 });

            migrationBuilder.DeleteData(
                table: "GameMode",
                keyColumns: new[] { "GameId", "Mode" },
                keyValues: new object[] { 16, 0 });

            migrationBuilder.DeleteData(
                table: "GameMode",
                keyColumns: new[] { "GameId", "Mode" },
                keyValues: new object[] { 17, 0 });

            migrationBuilder.DeleteData(
                table: "GameMode",
                keyColumns: new[] { "GameId", "Mode" },
                keyValues: new object[] { 18, 0 });

            migrationBuilder.DeleteData(
                table: "GameMode",
                keyColumns: new[] { "GameId", "Mode" },
                keyValues: new object[] { 19, 0 });

            migrationBuilder.DeleteData(
                table: "GameMode",
                keyColumns: new[] { "GameId", "Mode" },
                keyValues: new object[] { 19, 1 });

            migrationBuilder.DeleteData(
                table: "GameMode",
                keyColumns: new[] { "GameId", "Mode" },
                keyValues: new object[] { 20, 0 });

            migrationBuilder.DeleteData(
                table: "GameMode",
                keyColumns: new[] { "GameId", "Mode" },
                keyValues: new object[] { 21, 0 });

            migrationBuilder.DeleteData(
                table: "GameMode",
                keyColumns: new[] { "GameId", "Mode" },
                keyValues: new object[] { 21, 1 });

            migrationBuilder.DeleteData(
                table: "GameMode",
                keyColumns: new[] { "GameId", "Mode" },
                keyValues: new object[] { 22, 0 });

            migrationBuilder.DeleteData(
                table: "GameMode",
                keyColumns: new[] { "GameId", "Mode" },
                keyValues: new object[] { 22, 1 });

            migrationBuilder.DeleteData(
                table: "GameMode",
                keyColumns: new[] { "GameId", "Mode" },
                keyValues: new object[] { 22, 2 });

            migrationBuilder.DeleteData(
                table: "GameMode",
                keyColumns: new[] { "GameId", "Mode" },
                keyValues: new object[] { 23, 0 });

            migrationBuilder.DeleteData(
                table: "GameMode",
                keyColumns: new[] { "GameId", "Mode" },
                keyValues: new object[] { 23, 1 });

            migrationBuilder.DeleteData(
                table: "GameMode",
                keyColumns: new[] { "GameId", "Mode" },
                keyValues: new object[] { 24, 0 });

            migrationBuilder.DeleteData(
                table: "GameMode",
                keyColumns: new[] { "GameId", "Mode" },
                keyValues: new object[] { 24, 1 });

            migrationBuilder.DeleteData(
                table: "GameMode",
                keyColumns: new[] { "GameId", "Mode" },
                keyValues: new object[] { 25, 0 });

            migrationBuilder.DeleteData(
                table: "GameMode",
                keyColumns: new[] { "GameId", "Mode" },
                keyValues: new object[] { 26, 0 });

            migrationBuilder.DeleteData(
                table: "GameMode",
                keyColumns: new[] { "GameId", "Mode" },
                keyValues: new object[] { 27, 0 });

            migrationBuilder.DeleteData(
                table: "GameMode",
                keyColumns: new[] { "GameId", "Mode" },
                keyValues: new object[] { 28, 0 });

            migrationBuilder.DeleteData(
                table: "GameMode",
                keyColumns: new[] { "GameId", "Mode" },
                keyValues: new object[] { 29, 0 });

            migrationBuilder.DeleteData(
                table: "GameMode",
                keyColumns: new[] { "GameId", "Mode" },
                keyValues: new object[] { 30, 0 });

            migrationBuilder.DeleteData(
                table: "GameMode",
                keyColumns: new[] { "GameId", "Mode" },
                keyValues: new object[] { 31, 0 });

            migrationBuilder.DeleteData(
                table: "GameMode",
                keyColumns: new[] { "GameId", "Mode" },
                keyValues: new object[] { 32, 0 });

            migrationBuilder.DeleteData(
                table: "GameMode",
                keyColumns: new[] { "GameId", "Mode" },
                keyValues: new object[] { 33, 0 });

            migrationBuilder.DeleteData(
                table: "GameMode",
                keyColumns: new[] { "GameId", "Mode" },
                keyValues: new object[] { 34, 0 });

            migrationBuilder.DeleteData(
                table: "GameMode",
                keyColumns: new[] { "GameId", "Mode" },
                keyValues: new object[] { 35, 0 });

            migrationBuilder.DeleteData(
                table: "GameMode",
                keyColumns: new[] { "GameId", "Mode" },
                keyValues: new object[] { 36, 0 });

            migrationBuilder.DeleteData(
                table: "GameMode",
                keyColumns: new[] { "GameId", "Mode" },
                keyValues: new object[] { 37, 0 });

            migrationBuilder.DeleteData(
                table: "GameMode",
                keyColumns: new[] { "GameId", "Mode" },
                keyValues: new object[] { 38, 0 });

            migrationBuilder.DeleteData(
                table: "GameMode",
                keyColumns: new[] { "GameId", "Mode" },
                keyValues: new object[] { 39, 0 });

            migrationBuilder.DeleteData(
                table: "GameMode",
                keyColumns: new[] { "GameId", "Mode" },
                keyValues: new object[] { 40, 0 });

            migrationBuilder.DeleteData(
                table: "GamePlayerOption",
                keyColumns: new[] { "GameId", "PlayerOption" },
                keyValues: new object[] { 14, 3 });

            migrationBuilder.DeleteData(
                table: "GamePlayerOption",
                keyColumns: new[] { "GameId", "PlayerOption" },
                keyValues: new object[] { 15, 3 });

            migrationBuilder.DeleteData(
                table: "GamePlayerOption",
                keyColumns: new[] { "GameId", "PlayerOption" },
                keyValues: new object[] { 16, 0 });

            migrationBuilder.DeleteData(
                table: "GamePlayerOption",
                keyColumns: new[] { "GameId", "PlayerOption" },
                keyValues: new object[] { 16, 1 });

            migrationBuilder.DeleteData(
                table: "GamePlayerOption",
                keyColumns: new[] { "GameId", "PlayerOption" },
                keyValues: new object[] { 16, 2 });

            migrationBuilder.DeleteData(
                table: "GamePlayerOption",
                keyColumns: new[] { "GameId", "PlayerOption" },
                keyValues: new object[] { 16, 3 });

            migrationBuilder.DeleteData(
                table: "GamePlayerOption",
                keyColumns: new[] { "GameId", "PlayerOption" },
                keyValues: new object[] { 17, 0 });

            migrationBuilder.DeleteData(
                table: "GamePlayerOption",
                keyColumns: new[] { "GameId", "PlayerOption" },
                keyValues: new object[] { 17, 2 });

            migrationBuilder.DeleteData(
                table: "GamePlayerOption",
                keyColumns: new[] { "GameId", "PlayerOption" },
                keyValues: new object[] { 17, 3 });

            migrationBuilder.DeleteData(
                table: "GamePlayerOption",
                keyColumns: new[] { "GameId", "PlayerOption" },
                keyValues: new object[] { 18, 0 });

            migrationBuilder.DeleteData(
                table: "GamePlayerOption",
                keyColumns: new[] { "GameId", "PlayerOption" },
                keyValues: new object[] { 19, 0 });

            migrationBuilder.DeleteData(
                table: "GamePlayerOption",
                keyColumns: new[] { "GameId", "PlayerOption" },
                keyValues: new object[] { 19, 3 });

            migrationBuilder.DeleteData(
                table: "GamePlayerOption",
                keyColumns: new[] { "GameId", "PlayerOption" },
                keyValues: new object[] { 20, 0 });

            migrationBuilder.DeleteData(
                table: "GamePlayerOption",
                keyColumns: new[] { "GameId", "PlayerOption" },
                keyValues: new object[] { 20, 1 });

            migrationBuilder.DeleteData(
                table: "GamePlayerOption",
                keyColumns: new[] { "GameId", "PlayerOption" },
                keyValues: new object[] { 20, 2 });

            migrationBuilder.DeleteData(
                table: "GamePlayerOption",
                keyColumns: new[] { "GameId", "PlayerOption" },
                keyValues: new object[] { 20, 3 });

            migrationBuilder.DeleteData(
                table: "GamePlayerOption",
                keyColumns: new[] { "GameId", "PlayerOption" },
                keyValues: new object[] { 21, 3 });

            migrationBuilder.DeleteData(
                table: "GamePlayerOption",
                keyColumns: new[] { "GameId", "PlayerOption" },
                keyValues: new object[] { 22, 0 });

            migrationBuilder.DeleteData(
                table: "GamePlayerOption",
                keyColumns: new[] { "GameId", "PlayerOption" },
                keyValues: new object[] { 22, 3 });

            migrationBuilder.DeleteData(
                table: "GamePlayerOption",
                keyColumns: new[] { "GameId", "PlayerOption" },
                keyValues: new object[] { 23, 0 });

            migrationBuilder.DeleteData(
                table: "GamePlayerOption",
                keyColumns: new[] { "GameId", "PlayerOption" },
                keyValues: new object[] { 23, 1 });

            migrationBuilder.DeleteData(
                table: "GamePlayerOption",
                keyColumns: new[] { "GameId", "PlayerOption" },
                keyValues: new object[] { 24, 3 });

            migrationBuilder.DeleteData(
                table: "GamePlayerOption",
                keyColumns: new[] { "GameId", "PlayerOption" },
                keyValues: new object[] { 25, 3 });

            migrationBuilder.DeleteData(
                table: "GamePlayerOption",
                keyColumns: new[] { "GameId", "PlayerOption" },
                keyValues: new object[] { 26, 0 });

            migrationBuilder.DeleteData(
                table: "GamePlayerOption",
                keyColumns: new[] { "GameId", "PlayerOption" },
                keyValues: new object[] { 27, 0 });

            migrationBuilder.DeleteData(
                table: "GamePlayerOption",
                keyColumns: new[] { "GameId", "PlayerOption" },
                keyValues: new object[] { 28, 0 });

            migrationBuilder.DeleteData(
                table: "GamePlayerOption",
                keyColumns: new[] { "GameId", "PlayerOption" },
                keyValues: new object[] { 28, 2 });

            migrationBuilder.DeleteData(
                table: "GamePlayerOption",
                keyColumns: new[] { "GameId", "PlayerOption" },
                keyValues: new object[] { 28, 3 });

            migrationBuilder.DeleteData(
                table: "GamePlayerOption",
                keyColumns: new[] { "GameId", "PlayerOption" },
                keyValues: new object[] { 29, 0 });

            migrationBuilder.DeleteData(
                table: "GamePlayerOption",
                keyColumns: new[] { "GameId", "PlayerOption" },
                keyValues: new object[] { 29, 2 });

            migrationBuilder.DeleteData(
                table: "GamePlayerOption",
                keyColumns: new[] { "GameId", "PlayerOption" },
                keyValues: new object[] { 29, 3 });

            migrationBuilder.DeleteData(
                table: "GamePlayerOption",
                keyColumns: new[] { "GameId", "PlayerOption" },
                keyValues: new object[] { 30, 0 });

            migrationBuilder.DeleteData(
                table: "GamePlayerOption",
                keyColumns: new[] { "GameId", "PlayerOption" },
                keyValues: new object[] { 30, 1 });

            migrationBuilder.DeleteData(
                table: "GamePlayerOption",
                keyColumns: new[] { "GameId", "PlayerOption" },
                keyValues: new object[] { 30, 2 });

            migrationBuilder.DeleteData(
                table: "GamePlayerOption",
                keyColumns: new[] { "GameId", "PlayerOption" },
                keyValues: new object[] { 31, 0 });

            migrationBuilder.DeleteData(
                table: "GamePlayerOption",
                keyColumns: new[] { "GameId", "PlayerOption" },
                keyValues: new object[] { 32, 0 });

            migrationBuilder.DeleteData(
                table: "GamePlayerOption",
                keyColumns: new[] { "GameId", "PlayerOption" },
                keyValues: new object[] { 33, 0 });

            migrationBuilder.DeleteData(
                table: "GamePlayerOption",
                keyColumns: new[] { "GameId", "PlayerOption" },
                keyValues: new object[] { 34, 0 });

            migrationBuilder.DeleteData(
                table: "GamePlayerOption",
                keyColumns: new[] { "GameId", "PlayerOption" },
                keyValues: new object[] { 34, 2 });

            migrationBuilder.DeleteData(
                table: "GamePlayerOption",
                keyColumns: new[] { "GameId", "PlayerOption" },
                keyValues: new object[] { 34, 3 });

            migrationBuilder.DeleteData(
                table: "GamePlayerOption",
                keyColumns: new[] { "GameId", "PlayerOption" },
                keyValues: new object[] { 35, 0 });

            migrationBuilder.DeleteData(
                table: "GamePlayerOption",
                keyColumns: new[] { "GameId", "PlayerOption" },
                keyValues: new object[] { 36, 0 });

            migrationBuilder.DeleteData(
                table: "GamePlayerOption",
                keyColumns: new[] { "GameId", "PlayerOption" },
                keyValues: new object[] { 37, 0 });

            migrationBuilder.DeleteData(
                table: "GamePlayerOption",
                keyColumns: new[] { "GameId", "PlayerOption" },
                keyValues: new object[] { 37, 2 });

            migrationBuilder.DeleteData(
                table: "GamePlayerOption",
                keyColumns: new[] { "GameId", "PlayerOption" },
                keyValues: new object[] { 37, 3 });

            migrationBuilder.DeleteData(
                table: "GamePlayerOption",
                keyColumns: new[] { "GameId", "PlayerOption" },
                keyValues: new object[] { 38, 0 });

            migrationBuilder.DeleteData(
                table: "GamePlayerOption",
                keyColumns: new[] { "GameId", "PlayerOption" },
                keyValues: new object[] { 39, 0 });

            migrationBuilder.DeleteData(
                table: "GamePlayerOption",
                keyColumns: new[] { "GameId", "PlayerOption" },
                keyValues: new object[] { 40, 0 });

            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 40);
        }
    }
}
