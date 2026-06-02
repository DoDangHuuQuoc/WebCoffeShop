using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CoffeeShop.Migrations
{
    /// <inheritdoc />
    public partial class seeddata : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<double>(type: "float", nullable: false),
                    Detail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsTrendingProduct = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Detail", "ImageUrl", "IsTrendingProduct", "Name", "Price" },
                values: new object[,]
                {
                    { 1, "Người Mỹ tiêu thụ lượng lớn cà phê mỗi ngày. Văn hóa cà phê Mỹ chịu ảnh hưởng lớn bởi nhịp sống công nghiệp: nhanh, cỡ ly lớn (Size bự) và dịch vụ mang đi (Takeaway/Drive-thru).", "https://insanelygoodrecipes.com/wp-content/uploads/2020/07/Cup-Of-Creamy-Coffee-1024x536.webp", false, "America", 25.0 },
                    { 2, "Văn hóa cà phê Việt Nam gắn liền với sự kiên nhẫn, những chiếc phin nhỏ giọt và những quán cà phê vỉa hè góc phố. Cà phê tại đây không chỉ là thức uống mà là một cái cớ để gặp gỡ", "https://insanelygoodrecipes.com/wp-content/uploads/2020/07/Cup-Of-Creamy-Coffee-1024x536.webp", false, "Vietnam", 20.0 },
                    { 3, "Mặc dù nổi tiếng là quốc gia của trà, nhưng trong những năm gần đây, văn hóa cà phê tại Anh (đặc biệt là London) phát triển bùng nổ nhờ làn sóng cà phê đặc sản (Specialty Coffee). Người Anh thích những quán cà phê có không gian thẩm mỹ cao, phục vụ kèm bánh ngọt.", "https://insanelygoodrecipes.com/wp-content/uploads/2020/07/Cup-Of-Creamy-Coffee-1024x536.webp", false, "United Kingdom", 15.0 },
                    { 4, "Cũng giống như Anh, Ấn Độ nổi tiếng với trà (Chai), nhưng ở miền Nam Ấn Độ (như Bangalore, Chennai), cà phê bộ lọc truyền thống đã có lịch sử hàng trăm năm và là một phần không thể thiếu trong đời sống.", "https://insanelygoodrecipes.com/wp-content/uploads/2020/07/Cup-Of-Creamy-Coffee-1024x536.webp", false, "India", 15.0 },
                    { 5, "Người Nga cực kỳ ưa chuộng các thức uống cà phê có vị ngọt, béo và ấm áp để chống chọi với mùa đông khắc nghiệt. Thị trường cà phê Nga rất sáng tạo với nhiều công thức pha chế độc quyền độc đáo.", "https://insanelygoodrecipes.com/wp-content/uploads/2020/07/Cup-Of-Creamy-Coffee-1024x536.webp", false, "Russian", 25.0 },
                    { 6, "Cà phê Pháp gắn liền với những chiếc bàn nhỏ kê san sát nhau hướng ra đường phố (Sidewalk cafe). Người Pháp thích ngồi nhâm nhi cà phê, trò chuyện hoặc đọc báo vào buổi sáng.", "https://insanelygoodrecipes.com/wp-content/uploads/2020/07/Cup-Of-Creamy-Coffee-1024x536.webp", false, "France", 35.0 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");
        }
    }
}
