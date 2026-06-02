using CoffeeShop.Models;
using Microsoft.EntityFrameworkCore;

namespace CoffeeShop.Data
{
    public class CoffeeShopDbContext : DbContext
    {
        public CoffeeShopDbContext(DbContextOptions<CoffeeShopDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<ShoppingCartItem> ShoppingCartItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder) 
        { 
            base.OnModelCreating(modelBuilder); 
            modelBuilder.Entity<Product>().HasData( 
                new Product { Id = 1, Name = "America", Price = 25, Detail = "Người Mỹ tiêu thụ lượng lớn cà phê mỗi ngày. Văn hóa cà phê Mỹ chịu ảnh hưởng lớn bởi nhịp sống công nghiệp: nhanh, cỡ ly lớn (Size bự) và dịch vụ mang đi (Takeaway/Drive-thru).\n\nHạt cà phê đặc trưng: Phần lớn là Arabica được rang ở mức độ trung bình (Medium roast), hương vị thanh, nhẹ và ít đắng hơn Robusta.", ImageUrl = "https://insanelygoodrecipes.com/wp-content/uploads/2020/07/Cup-Of-Creamy-Coffee-1024x536.webp" }, 
                new Product { Id = 2, Name = "Vietnam", Price = 20, Detail = "Văn hóa cà phê Việt Nam gắn liền với sự kiên nhẫn, những chiếc phin nhỏ giọt và những quán cà phê vỉa hè góc phố. Cà phê tại đây không chỉ là thức uống mà là một cái cớ để gặp gỡ (\"Đi cà phê không?\").\n\nHạt cà phê đặc trưng: Chủ yếu là hạt Robusta (Việt Nam là nước xuất khẩu Robusta lớn nhất thế giới), mang vị đắng đậm, mạnh mẽ, lượng caffeine cao và hậu vị ngậy.", ImageUrl = "https://insanelygoodrecipes.com/wp-content/uploads/2020/07/Cup-Of-Creamy-Coffee-1024x536.webp" }, 
                new Product { Id = 3, Name = "United Kingdom", Price = 15, Detail = "Mặc dù nổi tiếng là quốc gia của trà, nhưng trong những năm gần đây, văn hóa cà phê tại Anh (đặc biệt là London) phát triển bùng nổ nhờ làn sóng cà phê đặc sản (Specialty Coffee). Người Anh thích những quán cà phê có không gian thẩm mỹ cao, phục vụ kèm bánh ngọt.", ImageUrl = "https://insanelygoodrecipes.com/wp-content/uploads/2020/07/Cup-Of-Creamy-Coffee-1024x536.webp" }, 
                new Product { Id = 4, Name = "India", Price = 15, Detail = "Cũng giống như Anh, Ấn Độ nổi tiếng với trà (Chai), nhưng ở miền Nam Ấn Độ (như Bangalore, Chennai), cà phê bộ lọc truyền thống đã có lịch sử hàng trăm năm và là một phần không thể thiếu trong đời sống.", ImageUrl = "https://insanelygoodrecipes.com/wp-content/uploads/2020/07/Cup-Of-Creamy-Coffee-1024x536.webp" }, 
                new Product { Id = 5, Name = "Russian", Price = 25, Detail = "Người Nga cực kỳ ưa chuộng các thức uống cà phê có vị ngọt, béo và ấm áp để chống chọi với mùa đông khắc nghiệt. Thị trường cà phê Nga rất sáng tạo với nhiều công thức pha chế độc quyền độc đáo.", ImageUrl = "https://insanelygoodrecipes.com/wp-content/uploads/2020/07/Cup-Of-Creamy-Coffee-1024x536.webp" }, 
                new Product { Id = 6, Name = "France", Price = 35, Detail = "Cà phê Pháp gắn liền với những chiếc bàn nhỏ kê san sát nhau hướng ra đường phố (Sidewalk cafe). Người Pháp thích ngồi nhâm nhi cà phê, trò chuyện hoặc đọc báo vào buổi sáng.", ImageUrl = "https://insanelygoodrecipes.com/wp-content/uploads/2020/07/Cup-Of-Creamy-Coffee-1024x536.webp" } 
            ); 
        }
    }
}