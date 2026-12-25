using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace StartupLab.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddLandingContent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "email",
                table: "user",
                type: "character varying(256)",
                maxLength: 256,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(256)",
                oldMaxLength: 256);

            migrationBuilder.AddColumn<string>(
                name: "status_label",
                table: "startup",
                type: "character varying(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "residency_step",
                columns: table => new
                {
                    residency_step_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    display_order = table.Column<int>(type: "integer", nullable: false),
                    date_label = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    title = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_residency_step", x => x.residency_step_id);
                });

            migrationBuilder.CreateTable(
                name: "site_text",
                columns: table => new
                {
                    text_key = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    value = table.Column<string>(type: "text", nullable: false),
                    date_modified = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_site_text", x => x.text_key);
                });

            migrationBuilder.InsertData(
                table: "residency_step",
                columns: new[] { "residency_step_id", "date_label", "description", "display_order", "title" },
                values: new object[,]
                {
                    { 1, "Nov 17 – Dec 7", "Share your idea, team and roadmap through the portal.", 1, "Apply" },
                    { 2, "Dec 8 – 12", "Shortlisted teams interview with the Startup.Lab crew.", 2, "Screening" },
                    { 3, "Dec 16", "The first cohort of incubatees is announced.", 3, "Announcement" },
                    { 4, "Jan 19", "Mentors, office hours and the toolkit unlock.", 4, "Kickoff" }
                });

            migrationBuilder.InsertData(
                table: "site_text",
                columns: new[] { "text_key", "date_modified", "value" },
                values: new object[,]
                {
                    { "about.image", null, "/images/landing/campus.jpg" },
                    { "about.label", null, "About Startup.Lab" },
                    { "about.link", null, "Read about the program" },
                    { "about.pills", null, "Functional prototypes\nIntellectual property\nCustomer validation\nGlobal competitions\nCommercialization" },
                    { "about.text", null, "Startup.Lab is the incubation program of Harbour.Space@UTCC. We help students and alumni turn innovative ideas into real products with global potential: building IP, validating with customers and preparing for international stages." },
                    { "about.title", null, "Where education, innovation and industry shape the future together." },
                    { "apply.button", null, "Apply to Startup.Lab" },
                    { "apply.text", null, "Open to HS@UTCC students and alumni, solo or in teams of up to 5." },
                    { "apply.title", null, "Your startup could be next" },
                    { "crew.label", null, "Team & Mentors" },
                    { "crew.link", null, "More about the crew" },
                    { "crew.title", null, "Meet the Crew" },
                    { "footer.copyright", null, "© 2026 Harbour.Space@UTCC · Startup.Lab" },
                    { "footer.text", null, "Startup.Lab Incubation Portal\ncampus.bangkok@harbour.space" },
                    { "hero.image", null, "/images/landing/hero-bangkok.jpg" },
                    { "hero.primary_button", null, "Join the program" },
                    { "hero.secondary_button", null, "Explore startups" },
                    { "hero.sign_in", null, "Sign in / Join" },
                    { "hero.text", null, "Startup.Lab is the Harbour.Space@UTCC incubation program. We help students and alumni turn ideas into real products, with mentors, office hours and a founders toolkit built in." },
                    { "hero.title", null, "From University\nto Unicorn" },
                    { "quick.office_hours.text", null, "Book a mentor" },
                    { "quick.office_hours.title", null, "Office Hours" },
                    { "quick.startups.text", null, "Portfolio & decks" },
                    { "quick.startups.title", null, "Startups" },
                    { "quick.toolkit.text", null, "Guides & glossary" },
                    { "quick.toolkit.title", null, "Founders Toolkit" },
                    { "quick.updates.text", null, "News & feed" },
                    { "quick.updates.title", null, "Updates" },
                    { "residency.label", null, "Residency & Journey · 1st Cohort" },
                    { "residency.link", null, "Founder pathways" },
                    { "residency.title", null, "Your path into the residency" },
                    { "startups.label", null, "Portfolio" },
                    { "startups.link", null, "More about startups" },
                    { "startups.title", null, "Highlighted startups" }
                });

            // The real startups and mentor shown on the home page in the Figma design. Rows are only added when they
            // don't exist yet, so running this on a database that already has them changes nothing but the highlight.
            // The startups have no founders yet (creator_id is null) and Ivan has no email yet; both can be added later.
            migrationBuilder.Sql("""
                INSERT INTO category (title, date_created, is_active)
                SELECT v.title, now(), TRUE
                FROM (VALUES ('ClimateTech'), ('Software Platform')) AS v(title)
                WHERE NOT EXISTS (SELECT 1 FROM category c WHERE lower(c.title) = lower(v.title));

                INSERT INTO startup (name, description, date_created, is_active, is_highlighted, status_label)
                SELECT v.name, v.description, now(), TRUE, TRUE, v.status
                FROM (VALUES
                    (1, 'Thalio', 'A marine-life tracking app for scuba divers. Think of it as a Pokédex for the ocean.', 'Live'),
                    (2, 'SabaiJob', 'Helps businesses hire ready-to-interview staff without paying a broker fee.', 'Cohort 1')
                ) AS v(position, name, description, status)
                WHERE NOT EXISTS (SELECT 1 FROM startup s WHERE lower(s.name) = lower(v.name))
                ORDER BY v.position;

                UPDATE startup SET is_highlighted = TRUE,
                    status_label = COALESCE(status_label, CASE lower(name) WHEN 'thalio' THEN 'Live' ELSE 'Cohort 1' END)
                WHERE lower(name) IN ('thalio', 'sabaijob');

                INSERT INTO startup_category (startup_id, category_id)
                SELECT s.startup_id, c.category_id
                FROM (VALUES ('thalio', 'climatetech'), ('sabaijob', 'software platform')) AS v(startup, category)
                JOIN startup s ON lower(s.name) = v.startup
                JOIN category c ON lower(c.title) = v.category
                WHERE NOT EXISTS (SELECT 1 FROM startup_category sc WHERE sc.startup_id = s.startup_id AND sc.category_id = c.category_id);

                INSERT INTO startup_photo (startup_id, address_key, display_order, is_primary, date_created)
                SELECT s.startup_id, v.address_key, 0, TRUE, now()
                FROM (VALUES ('thalio', 'seed/startups/thalio.jpg'), ('sabaijob', 'seed/startups/sabaijob.jpg')) AS v(startup, address_key)
                JOIN startup s ON lower(s.name) = v.startup
                WHERE NOT EXISTS (SELECT 1 FROM startup_photo p WHERE p.startup_id = s.startup_id AND p.is_primary);

                INSERT INTO "user" (name, surname, description, date_created, is_mentor, is_investor, is_admin, is_active,
                    is_highlighted, email_confirmed, phone_number_confirmed, two_factor_enabled, lockout_enabled,
                    access_failed_count, security_stamp, concurrency_stamp)
                SELECT 'Ivan', 'Bilugan', 'Incubation Lead', now(), TRUE, FALSE, FALSE, TRUE,
                    FALSE, FALSE, FALSE, TRUE, TRUE,
                    0, upper(replace(gen_random_uuid()::text, '-', '')), gen_random_uuid()::text
                WHERE NOT EXISTS (SELECT 1 FROM "user" u WHERE lower(u.name) = 'ivan' AND lower(u.surname) = 'bilugan');
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Only the rows this migration added and nobody has changed since: the seeded photos, and the startups and
            // mentor that still have no founder or email.
            migrationBuilder.Sql("""
                DELETE FROM startup_photo WHERE address_key LIKE 'seed/startups/%';
                DELETE FROM startup WHERE lower(name) IN ('thalio', 'sabaijob') AND creator_id IS NULL
                    AND NOT EXISTS (SELECT 1 FROM user_startup us WHERE us.startup_id = startup.startup_id);
                DELETE FROM "user" WHERE lower(name) = 'ivan' AND lower(surname) = 'bilugan' AND email IS NULL;
                """);

            migrationBuilder.DropTable(
                name: "residency_step");

            migrationBuilder.DropTable(
                name: "site_text");

            migrationBuilder.DropColumn(
                name: "status_label",
                table: "startup");

            migrationBuilder.AlterColumn<string>(
                name: "email",
                table: "user",
                type: "character varying(256)",
                maxLength: 256,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "character varying(256)",
                oldMaxLength: 256,
                oldNullable: true);
        }
    }
}
