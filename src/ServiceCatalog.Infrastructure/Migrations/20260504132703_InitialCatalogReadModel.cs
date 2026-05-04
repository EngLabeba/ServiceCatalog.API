using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceCatalog.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCatalogReadModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "public");

            migrationBuilder.CreateTable(
                name: "service_details",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<decimal>(type: "numeric", nullable: false),
                    main_code = table.Column<decimal>(type: "numeric", nullable: false),
                    sub_code = table.Column<decimal>(type: "numeric", nullable: false),
                    name_ar = table.Column<string>(type: "text", nullable: true),
                    name_en = table.Column<string>(type: "text", nullable: true),
                    short_description_ar = table.Column<string>(type: "text", nullable: true),
                    short_description_en = table.Column<string>(type: "text", nullable: true),
                    description_ar = table.Column<string>(type: "text", nullable: true),
                    description_en = table.Column<string>(type: "text", nullable: true),
                    icon_url = table.Column<string>(type: "text", nullable: true),
                    require_location = table.Column<bool>(type: "boolean", nullable: false),
                    is_new = table.Column<bool>(type: "boolean", nullable: false),
                    url = table.Column<string>(type: "text", nullable: true),
                    entry_service_url = table.Column<string>(type: "text", nullable: true),
                    is_published = table.Column<bool>(type: "boolean", nullable: false),
                    order_display = table.Column<decimal>(type: "numeric", nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_service_details", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "service_main_classification",
                schema: "public",
                columns: table => new
                {
                    code = table.Column<decimal>(type: "numeric", nullable: false),
                    name_ar = table.Column<string>(type: "text", nullable: true),
                    name_en = table.Column<string>(type: "text", nullable: true),
                    service_description = table.Column<string>(type: "text", nullable: true),
                    service_order = table.Column<decimal>(type: "numeric", nullable: false),
                    is_general = table.Column<decimal>(type: "numeric", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_service_main_classification", x => x.code);
                });

            migrationBuilder.CreateTable(
                name: "service_beneficiaries",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    service_id = table.Column<decimal>(type: "numeric", nullable: false),
                    beneficiary_type_ar = table.Column<string>(type: "text", nullable: false),
                    beneficiary_type_en = table.Column<string>(type: "text", nullable: false),
                    description_ar = table.Column<string>(type: "text", nullable: true),
                    description_en = table.Column<string>(type: "text", nullable: true),
                    order_display = table.Column<decimal>(type: "numeric", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_service_beneficiaries", x => x.id);
                    table.ForeignKey(
                        name: "FK_service_beneficiaries_service_details_service_id",
                        column: x => x.service_id,
                        principalSchema: "public",
                        principalTable: "service_details",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "service_contact",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<decimal>(type: "numeric", nullable: false),
                    service_id = table.Column<decimal>(type: "numeric", nullable: false),
                    contact_type = table.Column<string>(type: "text", nullable: true),
                    contact_value = table.Column<string>(type: "text", nullable: true),
                    display_name_ar = table.Column<string>(type: "text", nullable: true),
                    display_name_en = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_service_contact", x => x.id);
                    table.ForeignKey(
                        name: "FK_service_contact_service_details_service_id",
                        column: x => x.service_id,
                        principalSchema: "public",
                        principalTable: "service_details",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "service_delivery_channel",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<decimal>(type: "numeric", nullable: false),
                    service_id = table.Column<decimal>(type: "numeric", nullable: false),
                    name_ar = table.Column<string>(type: "text", nullable: true),
                    name_en = table.Column<string>(type: "text", nullable: true),
                    map_url = table.Column<string>(type: "text", nullable: true),
                    activated_on = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_service_delivery_channel", x => x.id);
                    table.ForeignKey(
                        name: "FK_service_delivery_channel_service_details_service_id",
                        column: x => x.service_id,
                        principalSchema: "public",
                        principalTable: "service_details",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "service_documents",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<decimal>(type: "numeric", nullable: false),
                    service_id = table.Column<decimal>(type: "numeric", nullable: false),
                    document_name_ar = table.Column<string>(type: "text", nullable: true),
                    document_name_en = table.Column<string>(type: "text", nullable: true),
                    description_ar = table.Column<string>(type: "text", nullable: true),
                    description_en = table.Column<string>(type: "text", nullable: true),
                    is_mandatory = table.Column<bool>(type: "boolean", nullable: false),
                    order_display = table.Column<decimal>(type: "numeric", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_service_documents", x => x.id);
                    table.ForeignKey(
                        name: "FK_service_documents_service_details_service_id",
                        column: x => x.service_id,
                        principalSchema: "public",
                        principalTable: "service_details",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "service_faq",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<decimal>(type: "numeric", nullable: false),
                    service_id = table.Column<decimal>(type: "numeric", nullable: false),
                    question_ar = table.Column<string>(type: "text", nullable: true),
                    question_en = table.Column<string>(type: "text", nullable: true),
                    answer_ar = table.Column<string>(type: "text", nullable: true),
                    answer_en = table.Column<string>(type: "text", nullable: true),
                    order_display = table.Column<decimal>(type: "numeric", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_service_faq", x => x.id);
                    table.ForeignKey(
                        name: "FK_service_faq_service_details_service_id",
                        column: x => x.service_id,
                        principalSchema: "public",
                        principalTable: "service_details",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "service_fees",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    service_id = table.Column<decimal>(type: "numeric", nullable: false),
                    fee_amount = table.Column<decimal>(type: "numeric", nullable: true),
                    currency = table.Column<string>(type: "text", nullable: true),
                    fee_description_ar = table.Column<string>(type: "text", nullable: false),
                    fee_description_en = table.Column<string>(type: "text", nullable: false),
                    order_display = table.Column<decimal>(type: "numeric", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_service_fees", x => x.id);
                    table.ForeignKey(
                        name: "FK_service_fees_service_details_service_id",
                        column: x => x.service_id,
                        principalSchema: "public",
                        principalTable: "service_details",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "service_requirements",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<decimal>(type: "numeric", nullable: false),
                    service_id = table.Column<decimal>(type: "numeric", nullable: false),
                    requirement_ar = table.Column<string>(type: "text", nullable: true),
                    requirement_en = table.Column<string>(type: "text", nullable: true),
                    order_display = table.Column<decimal>(type: "numeric", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_service_requirements", x => x.id);
                    table.ForeignKey(
                        name: "FK_service_requirements_service_details_service_id",
                        column: x => x.service_id,
                        principalSchema: "public",
                        principalTable: "service_details",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "service_slas",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    service_id = table.Column<decimal>(type: "numeric", nullable: false),
                    duration_value = table.Column<decimal>(type: "numeric", nullable: true),
                    duration_unit_ar = table.Column<string>(type: "text", nullable: true),
                    duration_unit_en = table.Column<string>(type: "text", nullable: true),
                    description_ar = table.Column<string>(type: "text", nullable: true),
                    description_en = table.Column<string>(type: "text", nullable: true),
                    order_display = table.Column<decimal>(type: "numeric", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_service_slas", x => x.id);
                    table.ForeignKey(
                        name: "FK_service_slas_service_details_service_id",
                        column: x => x.service_id,
                        principalSchema: "public",
                        principalTable: "service_details",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "service_steps",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<decimal>(type: "numeric", nullable: false),
                    service_id = table.Column<decimal>(type: "numeric", nullable: false),
                    step_ar = table.Column<string>(type: "text", nullable: true),
                    step_en = table.Column<string>(type: "text", nullable: true),
                    order_display = table.Column<decimal>(type: "numeric", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_service_steps", x => x.id);
                    table.ForeignKey(
                        name: "FK_service_steps_service_details_service_id",
                        column: x => x.service_id,
                        principalSchema: "public",
                        principalTable: "service_details",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_service_beneficiaries_service_id",
                schema: "public",
                table: "service_beneficiaries",
                column: "service_id");

            migrationBuilder.CreateIndex(
                name: "IX_service_contact_service_id",
                schema: "public",
                table: "service_contact",
                column: "service_id");

            migrationBuilder.CreateIndex(
                name: "IX_service_delivery_channel_service_id",
                schema: "public",
                table: "service_delivery_channel",
                column: "service_id");

            migrationBuilder.CreateIndex(
                name: "IX_service_documents_service_id",
                schema: "public",
                table: "service_documents",
                column: "service_id");

            migrationBuilder.CreateIndex(
                name: "IX_service_faq_service_id",
                schema: "public",
                table: "service_faq",
                column: "service_id");

            migrationBuilder.CreateIndex(
                name: "IX_service_fees_service_id",
                schema: "public",
                table: "service_fees",
                column: "service_id");

            migrationBuilder.CreateIndex(
                name: "IX_service_requirements_service_id",
                schema: "public",
                table: "service_requirements",
                column: "service_id");

            migrationBuilder.CreateIndex(
                name: "IX_service_slas_service_id",
                schema: "public",
                table: "service_slas",
                column: "service_id");

            migrationBuilder.CreateIndex(
                name: "IX_service_steps_service_id",
                schema: "public",
                table: "service_steps",
                column: "service_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "service_beneficiaries",
                schema: "public");

            migrationBuilder.DropTable(
                name: "service_contact",
                schema: "public");

            migrationBuilder.DropTable(
                name: "service_delivery_channel",
                schema: "public");

            migrationBuilder.DropTable(
                name: "service_documents",
                schema: "public");

            migrationBuilder.DropTable(
                name: "service_faq",
                schema: "public");

            migrationBuilder.DropTable(
                name: "service_fees",
                schema: "public");

            migrationBuilder.DropTable(
                name: "service_main_classification",
                schema: "public");

            migrationBuilder.DropTable(
                name: "service_requirements",
                schema: "public");

            migrationBuilder.DropTable(
                name: "service_slas",
                schema: "public");

            migrationBuilder.DropTable(
                name: "service_steps",
                schema: "public");

            migrationBuilder.DropTable(
                name: "service_details",
                schema: "public");
        }
    }
}
