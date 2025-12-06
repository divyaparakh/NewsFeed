using Microsoft.EntityFrameworkCore;

namespace NewsFeed.Context
{
    public class NewsDBContext: DbContext
    {
        public NewsDBContext(DbContextOptions<NewsDBContext> options) : base(options)
        {
        }
    }
}
