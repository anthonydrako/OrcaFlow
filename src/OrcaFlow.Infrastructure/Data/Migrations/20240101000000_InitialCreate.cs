using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OrcaFlow.Infrastructure.Data.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Auth Tables (Identity)
            migrationBuilder.CreateTable(
                name: "auth_Roles",
                columns: table => new {
                    Id = table.Column<string>(nullable: false),
                    Name = table.Column<string>(maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(nullable: true)
                },
                constraints: t => t.PrimaryKey("PK_auth_Roles", x => x.Id));

            migrationBuilder.CreateTable(
                name: "auth_users",
                columns: table => new {
                    Id = table.Column<string>(nullable: false),
                    FullName = table.Column<string>(nullable: false),
                    Role = table.Column<int>(nullable: false),
                    IsActive = table.Column<bool>(nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(nullable: false),
                    UserName = table.Column<string>(maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(maxLength: 256, nullable: true),
                    Email = table.Column<string>(maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(nullable: false),
                    PasswordHash = table.Column<string>(nullable: true),
                    SecurityStamp = table.Column<string>(nullable: true),
                    ConcurrencyStamp = table.Column<string>(nullable: true),
                    PhoneNumber = table.Column<string>(nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(nullable: false),
                    TwoFactorEnabled = table.Column<bool>(nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(nullable: true),
                    LockoutEnabled = table.Column<bool>(nullable: false),
                    AccessFailedCount = table.Column<int>(nullable: false)
                },
                constraints: t => t.PrimaryKey("PK_auth_users", x => x.Id));

            // Clients
            migrationBuilder.CreateTable(
                name: "clients",
                columns: table => new {
                    Id = table.Column<Guid>(nullable: false),
                    Name = table.Column<string>(maxLength: 200, nullable: false),
                    CompanyName = table.Column<string>(maxLength: 200, nullable: true),
                    email = table.Column<string>(maxLength: 200, nullable: false),
                    phone = table.Column<string>(maxLength: 30, nullable: true),
                    document = table.Column<string>(maxLength: 50, nullable: true),
                    Notes = table.Column<string>(maxLength: 2000, nullable: true),
                    IsActive = table.Column<bool>(nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(nullable: false),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false, defaultValue: false),
                    CreatedBy = table.Column<string>(nullable: true)
                },
                constraints: t => t.PrimaryKey("PK_clients", x => x.Id));

            migrationBuilder.CreateIndex("IX_clients_email", "clients", "email", unique: true);

            // Products
            migrationBuilder.CreateTable(
                name: "products",
                columns: table => new {
                    Id = table.Column<Guid>(nullable: false),
                    Name = table.Column<string>(maxLength: 200, nullable: false),
                    Description = table.Column<string>(maxLength: 2000, nullable: true),
                    SKU = table.Column<string>(maxLength: 50, nullable: true),
                    UnitPrice = table.Column<decimal>(precision: 18, scale: 2, nullable: false),
                    Unit = table.Column<string>(maxLength: 20, nullable: false),
                    Category = table.Column<string>(maxLength: 100, nullable: true),
                    IsActive = table.Column<bool>(nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(nullable: false),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false, defaultValue: false),
                    CreatedBy = table.Column<string>(nullable: true)
                },
                constraints: t => t.PrimaryKey("PK_products", x => x.Id));

            // Quotes
            migrationBuilder.CreateTable(
                name: "quotes",
                columns: table => new {
                    Id = table.Column<Guid>(nullable: false),
                    Number = table.Column<string>(maxLength: 20, nullable: false),
                    ClientId = table.Column<Guid>(nullable: false),
                    SalesPersonId = table.Column<string>(nullable: true),
                    Status = table.Column<int>(nullable: false, defaultValue: 1),
                    ValidUntil = table.Column<DateTime>(nullable: false),
                    DiscountPercent = table.Column<decimal>(precision: 5, scale: 2, nullable: false, defaultValue: 0),
                    DiscountAmount = table.Column<decimal>(precision: 18, scale: 2, nullable: false, defaultValue: 0),
                    Notes = table.Column<string>(maxLength: 4000, nullable: true),
                    InternalNotes = table.Column<string>(maxLength: 4000, nullable: true),
                    TermsAndConditions = table.Column<string>(maxLength: 8000, nullable: true),
                    SentAt = table.Column<DateTime>(nullable: true),
                    ViewedAt = table.Column<DateTime>(nullable: true),
                    ClosedAt = table.Column<DateTime>(nullable: true),
                    CloseReason = table.Column<string>(maxLength: 1000, nullable: true),
                    ViewToken = table.Column<string>(maxLength: 50, nullable: true),
                    CreatedAt = table.Column<DateTime>(nullable: false),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false, defaultValue: false),
                    CreatedBy = table.Column<string>(nullable: true)
                },
                constraints: t => {
                    t.PrimaryKey("PK_quotes", x => x.Id);
                    t.ForeignKey("FK_quotes_clients_ClientId", x => x.ClientId, "clients", "Id", onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex("IX_quotes_Number", "quotes", "Number", unique: true);
            migrationBuilder.CreateIndex("IX_quotes_ClientId", "quotes", "ClientId");

            // Quote Items
            migrationBuilder.CreateTable(
                name: "quote_items",
                columns: table => new {
                    Id = table.Column<Guid>(nullable: false),
                    QuoteId = table.Column<Guid>(nullable: false),
                    ProductId = table.Column<Guid>(nullable: true),
                    ProductName = table.Column<string>(maxLength: 200, nullable: false),
                    Description = table.Column<string>(maxLength: 1000, nullable: true),
                    UnitPrice = table.Column<decimal>(precision: 18, scale: 2, nullable: false),
                    Quantity = table.Column<decimal>(precision: 10, scale: 3, nullable: false),
                    Unit = table.Column<string>(maxLength: 20, nullable: false),
                    DiscountPercent = table.Column<decimal>(precision: 5, scale: 2, nullable: false, defaultValue: 0),
                    SortOrder = table.Column<int>(nullable: false, defaultValue: 0),
                    CreatedAt = table.Column<DateTime>(nullable: false),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false, defaultValue: false)
                },
                constraints: t => {
                    t.PrimaryKey("PK_quote_items", x => x.Id);
                    t.ForeignKey("FK_quote_items_quotes_QuoteId", x => x.QuoteId, "quotes", "Id", onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex("IX_quote_items_QuoteId", "quote_items", "QuoteId");

            // Quote Activities
            migrationBuilder.CreateTable(
                name: "quote_activities",
                columns: table => new {
                    Id = table.Column<Guid>(nullable: false),
                    QuoteId = table.Column<Guid>(nullable: false),
                    Description = table.Column<string>(maxLength: 1000, nullable: false),
                    Type = table.Column<int>(nullable: false),
                    OccurredAt = table.Column<DateTime>(nullable: false),
                    UserId = table.Column<string>(nullable: true)
                },
                constraints: t => {
                    t.PrimaryKey("PK_quote_activities", x => x.Id);
                    t.ForeignKey("FK_quote_activities_quotes_QuoteId", x => x.QuoteId, "quotes", "Id", onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex("IX_quote_activities_QuoteId", "quote_activities", "QuoteId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable("quote_activities");
            migrationBuilder.DropTable("quote_items");
            migrationBuilder.DropTable("quotes");
            migrationBuilder.DropTable("products");
            migrationBuilder.DropTable("clients");
            migrationBuilder.DropTable("auth_users");
            migrationBuilder.DropTable("auth_Roles");
        }
    }
}
