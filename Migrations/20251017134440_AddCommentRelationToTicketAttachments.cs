using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DoAnTotNghiep.Migrations
{
    /// <inheritdoc />
    public partial class AddCommentRelationToTicketAttachments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TicketAttachments_TicketComments_TicketCommentId",
                table: "TicketAttachments");

            migrationBuilder.RenameColumn(
                name: "TicketCommentId",
                table: "TicketAttachments",
                newName: "CommentId");

            migrationBuilder.RenameIndex(
                name: "IX_TicketAttachments_TicketCommentId",
                table: "TicketAttachments",
                newName: "IX_TicketAttachments_CommentId");

            migrationBuilder.AlterColumn<string>(
                name: "FilePath",
                table: "TicketAttachments",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FileName",
                table: "TicketAttachments",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_TicketAttachments_TicketComments_CommentId",
                table: "TicketAttachments",
                column: "CommentId",
                principalTable: "TicketComments",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TicketAttachments_TicketComments_CommentId",
                table: "TicketAttachments");

            migrationBuilder.RenameColumn(
                name: "CommentId",
                table: "TicketAttachments",
                newName: "TicketCommentId");

            migrationBuilder.RenameIndex(
                name: "IX_TicketAttachments_CommentId",
                table: "TicketAttachments",
                newName: "IX_TicketAttachments_TicketCommentId");

            migrationBuilder.AlterColumn<string>(
                name: "FilePath",
                table: "TicketAttachments",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "FileName",
                table: "TicketAttachments",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255);

            migrationBuilder.AddForeignKey(
                name: "FK_TicketAttachments_TicketComments_TicketCommentId",
                table: "TicketAttachments",
                column: "TicketCommentId",
                principalTable: "TicketComments",
                principalColumn: "Id");
        }
    }
}
