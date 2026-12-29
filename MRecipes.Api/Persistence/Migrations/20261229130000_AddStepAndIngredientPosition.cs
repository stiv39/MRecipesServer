using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MRecipes.Api.Persistence.Migrations
{
    /// <summary>
    /// Written by hand. The seed data uses Guid.NewGuid(), so a scaffolded version would delete and
    /// re-insert every seeded row, including users and recipes that were edited since.
    /// </summary>
    public partial class AddStepAndIngredientPosition : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Position",
                table: "Step",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Position",
                table: "Ingredient",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            // Seeded ingredients that were cut in two at a comma when their recipe was edited
            RejoinIngredient(migrationBuilder, "a2c30491-5461-4e7f-b13d-d1d9d268206f", "40 g nakrájaných olív Kalamata (ja som použila olivy Kalamata K-Favourites", "ktoré nájdete v Kauflande)");
            RejoinIngredient(migrationBuilder, "b83ebc52-d646-4ab1-94df-72582f0d8c5a", "1 bageta alebo iné pečivo (pre verziu bez lepku odporúčam použiť 1 balenie bezlepkových svetlých žemlí K-free", "ktoré nájdete v Kauflande)");

            // Restore the original order of the seeded recipes
            SetPosition(migrationBuilder, "Step", "a2c30491-5461-4e7f-b13d-d1d9d268206f", 0, "Predvarený cícer z k");
            SetPosition(migrationBuilder, "Step", "a2c30491-5461-4e7f-b13d-d1d9d268206f", 1, "Hummus pred podávaní");
            SetPosition(migrationBuilder, "Step", "11d5122f-8e94-485a-bf2c-8c432b254cc3", 0, "Paradajky nakrájame ");
            SetPosition(migrationBuilder, "Step", "11d5122f-8e94-485a-bf2c-8c432b254cc3", 1, "V menšom hrnci zohre");
            SetPosition(migrationBuilder, "Step", "11d5122f-8e94-485a-bf2c-8c432b254cc3", 2, "Kým sa vývar/voda zo");
            SetPosition(migrationBuilder, "Step", "11d5122f-8e94-485a-bf2c-8c432b254cc3", 3, "Prilejeme paradajkov");
            SetPosition(migrationBuilder, "Step", "11d5122f-8e94-485a-bf2c-8c432b254cc3", 4, "Rizoto stiahneme zo ");
            SetPosition(migrationBuilder, "Step", "b83ebc52-d646-4ab1-94df-72582f0d8c5a", 0, "Paradajky nakrájame ");
            SetPosition(migrationBuilder, "Step", "b83ebc52-d646-4ab1-94df-72582f0d8c5a", 1, "Bagetu alebo iné peč");

            SetPosition(migrationBuilder, "Ingredient", "a2c30491-5461-4e7f-b13d-d1d9d268206f", 0, "250 g predvareného c");
            SetPosition(migrationBuilder, "Ingredient", "a2c30491-5461-4e7f-b13d-d1d9d268206f", 1, "60 g sezamovej pasty");
            SetPosition(migrationBuilder, "Ingredient", "a2c30491-5461-4e7f-b13d-d1d9d268206f", 2, "40 g nakrájaných olí");
            SetPosition(migrationBuilder, "Ingredient", "a2c30491-5461-4e7f-b13d-d1d9d268206f", 3, "25 ml šťavy z citrón");
            SetPosition(migrationBuilder, "Ingredient", "a2c30491-5461-4e7f-b13d-d1d9d268206f", 4, "1 - 2 strúčiky cesna");
            SetPosition(migrationBuilder, "Ingredient", "a2c30491-5461-4e7f-b13d-d1d9d268206f", 5, "2 PL studenej vody'");
            SetPosition(migrationBuilder, "Ingredient", "a2c30491-5461-4e7f-b13d-d1d9d268206f", 6, "1 PL panenského oliv");
            SetPosition(migrationBuilder, "Ingredient", "a2c30491-5461-4e7f-b13d-d1d9d268206f", 7, "1/2 ČL rímskej rasce");
            SetPosition(migrationBuilder, "Ingredient", "a2c30491-5461-4e7f-b13d-d1d9d268206f", 8, "soľ a čierne korenie");
            SetPosition(migrationBuilder, "Ingredient", "11d5122f-8e94-485a-bf2c-8c432b254cc3", 0, "300 g ryže arborio");
            SetPosition(migrationBuilder, "Ingredient", "11d5122f-8e94-485a-bf2c-8c432b254cc3", 1, "1 cibuľa");
            SetPosition(migrationBuilder, "Ingredient", "11d5122f-8e94-485a-bf2c-8c432b254cc3", 2, "200 ml bieleho suché");
            SetPosition(migrationBuilder, "Ingredient", "11d5122f-8e94-485a-bf2c-8c432b254cc3", 3, "300 ml paradajkového");
            SetPosition(migrationBuilder, "Ingredient", "11d5122f-8e94-485a-bf2c-8c432b254cc3", 4, "700 ml vývaru/vody");
            SetPosition(migrationBuilder, "Ingredient", "11d5122f-8e94-485a-bf2c-8c432b254cc3", 5, "3 plátky masla");
            SetPosition(migrationBuilder, "Ingredient", "11d5122f-8e94-485a-bf2c-8c432b254cc3", 6, "100 g parmezánu");
            SetPosition(migrationBuilder, "Ingredient", "11d5122f-8e94-485a-bf2c-8c432b254cc3", 7, "panenský olivový ole");
            SetPosition(migrationBuilder, "Ingredient", "11d5122f-8e94-485a-bf2c-8c432b254cc3", 8, "soľ a čierne korenie");
            SetPosition(migrationBuilder, "Ingredient", "11d5122f-8e94-485a-bf2c-8c432b254cc3", 9, "sušená bazalka");
            SetPosition(migrationBuilder, "Ingredient", "11d5122f-8e94-485a-bf2c-8c432b254cc3", 10, "sušené oregano");
            SetPosition(migrationBuilder, "Ingredient", "11d5122f-8e94-485a-bf2c-8c432b254cc3", 11, "hrsť čerstvej bazalk");
            SetPosition(migrationBuilder, "Ingredient", "11d5122f-8e94-485a-bf2c-8c432b254cc3", 12, "500 g cherry paradaj");
            SetPosition(migrationBuilder, "Ingredient", "11d5122f-8e94-485a-bf2c-8c432b254cc3", 13, "4 strúčiky cesnaku");
            SetPosition(migrationBuilder, "Ingredient", "b83ebc52-d646-4ab1-94df-72582f0d8c5a", 0, "500 g cherry paradaj");
            SetPosition(migrationBuilder, "Ingredient", "b83ebc52-d646-4ab1-94df-72582f0d8c5a", 1, "7 PL panenského oliv");
            SetPosition(migrationBuilder, "Ingredient", "b83ebc52-d646-4ab1-94df-72582f0d8c5a", 2, "3 strúčiky cesnaku");
            SetPosition(migrationBuilder, "Ingredient", "b83ebc52-d646-4ab1-94df-72582f0d8c5a", 3, "1 bageta alebo iné p");
            SetPosition(migrationBuilder, "Ingredient", "b83ebc52-d646-4ab1-94df-72582f0d8c5a", 4, "mozzarella");
            SetPosition(migrationBuilder, "Ingredient", "b83ebc52-d646-4ab1-94df-72582f0d8c5a", 5, "bazalkové pesto");
            SetPosition(migrationBuilder, "Ingredient", "b83ebc52-d646-4ab1-94df-72582f0d8c5a", 6, "hrsť lístkov bazalky");
            SetPosition(migrationBuilder, "Ingredient", "b83ebc52-d646-4ab1-94df-72582f0d8c5a", 7, "soľ a čierne korenie");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Position",
                table: "Step");

            migrationBuilder.DropColumn(
                name: "Position",
                table: "Ingredient");
        }

        private static void SetPosition(MigrationBuilder migrationBuilder, string table, string articleId, int position, string nameStart)
        {
            migrationBuilder.Sql(
                $"UPDATE \"{table}\" SET \"Position\" = {position} " +
                $"WHERE \"ArticleId\" = '{articleId.ToUpperInvariant()}' AND substr(\"Name\", 1, {nameStart.Length}) = '{Escape(nameStart)}';");
        }

        private static void RejoinIngredient(MigrationBuilder migrationBuilder, string articleId, string firstPart, string secondPart)
        {
            var id = articleId.ToUpperInvariant();

            migrationBuilder.Sql(
                $"UPDATE \"Ingredient\" SET \"Name\" = '{Escape(firstPart)}, {Escape(secondPart)}' " +
                $"WHERE \"ArticleId\" = '{id}' AND \"Name\" = '{Escape(firstPart)}' " +
                $"AND EXISTS (SELECT 1 FROM \"Ingredient\" WHERE \"ArticleId\" = '{id}' AND \"Name\" = '{Escape(secondPart)}');");

            migrationBuilder.Sql(
                $"DELETE FROM \"Ingredient\" WHERE \"ArticleId\" = '{id}' AND \"Name\" = '{Escape(secondPart)}' " +
                $"AND EXISTS (SELECT 1 FROM \"Ingredient\" WHERE \"ArticleId\" = '{id}' AND \"Name\" = '{Escape(firstPart)}, {Escape(secondPart)}');");
        }

        private static string Escape(string value) => value.Replace("'", "''");
    }
}
