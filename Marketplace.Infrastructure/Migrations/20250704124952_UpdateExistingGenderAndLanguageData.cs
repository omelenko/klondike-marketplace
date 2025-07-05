using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Marketplace.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateExistingGenderAndLanguageData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Оновлюємо існуючі значення Gender: Male (0) -> Male (1), Female (1) -> Female (2)
            migrationBuilder.Sql("UPDATE \"Users\" SET \"Gender\" = CAST(CAST(\"Gender\" AS INTEGER) + 1 AS TEXT) WHERE \"Gender\" IS NOT NULL AND \"Gender\" != ''");

            // Оновлюємо існуючі значення Language: Ukrainian (0) -> Ukrainian (1), English (1) -> English (2), Russian (2) -> Russian (3)
            migrationBuilder.Sql("UPDATE \"Users\" SET \"Language\" = CAST(CAST(\"Language\" AS INTEGER) + 1 AS TEXT) WHERE \"Language\" IS NOT NULL AND \"Language\" != ''");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Повертаємо значення Gender назад: Male (1) -> Male (0), Female (2) -> Female (1)
            migrationBuilder.Sql("UPDATE \"Users\" SET \"Gender\" = CAST(CAST(\"Gender\" AS INTEGER) - 1 AS TEXT) WHERE \"Gender\" IS NOT NULL AND \"Gender\" != '' AND CAST(\"Gender\" AS INTEGER) > 0");

            // Повертаємо значення Language назад: Ukrainian (1) -> Ukrainian (0), English (2) -> English (1), Russian (3) -> Russian (2)
            migrationBuilder.Sql("UPDATE \"Users\" SET \"Language\" = CAST(CAST(\"Language\" AS INTEGER) - 1 AS TEXT) WHERE \"Language\" IS NOT NULL AND \"Language\" != '' AND CAST(\"Language\" AS INTEGER) > 0");
        }
    }
}
