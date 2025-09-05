using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WisePath.Infrastracture.Migrations
{
    /// <inheritdoc />
    public partial class seedRoles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
               table: "AspNetRoles",
               columns: new[] { "Id", "Name", "NormalizedName", "ConcurrencyStamp" },
               values: new object[,]
               {
                    { Guid.NewGuid().ToString(), "Admin", "ADMIN", Guid.NewGuid().ToString() },
                    { Guid.NewGuid().ToString(), "Moderator", "MODERATOR", Guid.NewGuid().ToString() },
                    { Guid.NewGuid().ToString(), "Contributor", "CONTRIBUTOR", Guid.NewGuid().ToString() },
                      { Guid.NewGuid().ToString(), "Reviewer", "REVIEWER", Guid.NewGuid().ToString() },
                    { Guid.NewGuid().ToString(), "User", "USER", Guid.NewGuid().ToString() },
                     { Guid.NewGuid().ToString(), "PremiumUser", "PREMIUMUSER", Guid.NewGuid().ToString() }
               }
           );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
              table: "AspNetRoles",
              keyColumn: "Name",
              keyValues: new object[] { "Admin", "Moderator", "Contributor", "Reviewer" , "User" , "PremiumUser" }
          );
        }
    }
}
