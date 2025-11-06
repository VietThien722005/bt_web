using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyBanHangWeb.Migrations
{
    /// <inheritdoc />
    public partial class InitialSetupFromExistingDB : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // TẤT CẢ CÁC LỆNH TẠO BẢNG ỨNG DỤNG ĐÃ TỒN TẠI ĐÃ BỊ XÓA BỎ.
            // Migration này KHÔNG làm gì cả ngoài việc đánh dấu đã áp dụng.
            // Điều này cho phép EF Core tin rằng các bảng đã tồn tại và không cố gắng tạo lại.

            // Nếu bạn có các bảng Identity trong một Migration khác, hãy đảm bảo
            // Migration đó sẽ chạy sau Migration này, HOẶC copy lệnh tạo các bảng
            // Identity vào đây (nếu bạn không tạo Migration Identity sau này).

            // Hiện tại, phương thức Up() được giữ TRỐNG để giải quyết lỗi Object Exists.

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Các lệnh DropTable được giữ lại trong trường hợp bạn cần Rollback Migration này.
            migrationBuilder.DropTable(
                name: "APPLICATIONS_MENU_FORM_RELATIONS");

            migrationBuilder.DropTable(
                name: "GENDER");

            migrationBuilder.DropTable(
                name: "GROUP_RELATIONSHIP_MENU_FORM");

            migrationBuilder.DropTable(
                name: "PERSON");

            migrationBuilder.DropTable(
                name: "tbCHITIETHOADON");

            migrationBuilder.DropTable(
                name: "APPLICATIONS");

            migrationBuilder.DropTable(
                name: "GENDER_TYPE");

            migrationBuilder.DropTable(
                name: "GROUP_USER_RELATIONSHIP_USER");

            migrationBuilder.DropTable(
                name: "MENU_FORM");

            migrationBuilder.DropTable(
                name: "tbHOADON");

            migrationBuilder.DropTable(
                name: "tbSANPHAM");

            migrationBuilder.DropTable(
                name: "GROUP_USER");

            migrationBuilder.DropTable(
                name: "PARTY");

            migrationBuilder.DropTable(
                name: "tbKHANHHANG");

            migrationBuilder.DropTable(
                name: "tbDANHMUC");
        }
    }
}