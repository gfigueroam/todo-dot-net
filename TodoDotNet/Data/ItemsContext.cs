using Microsoft.EntityFrameworkCore;
using TodoDotNet.Models;

namespace TodoDotNet.Data;

public class ItemsContext: DbContext
{
    public ItemsContext(DbContextOptions<ItemsContext> options): base(options)
    {
        DbPath = "my_items.db";
    }
    
    public string DbPath { get; private set; }
    public DbSet<Item>? Items { get; set; }
}