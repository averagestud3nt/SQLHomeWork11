using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;


internal class HomeWork3
{
    static void Main(string[] args)
    {
        using(ApplicationContext db = new ApplicationContext())
        {
            db.Database.EnsureDeleted();
            db.Database.EnsureCreated();

            Library library = new Library { Name = "The Great Library" };
            db.Libraries.Add(library);

            int options = 0;
            do
            {
                Console.WriteLine("1 - view books\n2 - add book\n3 - remove book\n0 - exit");
                options = int.Parse(Console.ReadLine());
                switch (options)
                {
                    case 1:
                        ShowBooks(db);
                        break;
                    case 2:
                        Console.WriteLine("Name:");
                        string Name = Console.ReadLine();
                        Book book = new Book { Name = Name, Library = library };
                        AddBook(db, book);
                        break;
                    case 3:
                        Console.WriteLine("Id of book:");
                        int BookId = int.Parse(Console.ReadLine());
                        removeBook(db, BookId);
                        break;
                }

            } while (options != 0); 
        }
    }
    //# 1
    static void ShowBooks(ApplicationContext db)
    {
        var data = db.Books.ToList();
        foreach(var item in data)
        {
            Console.WriteLine("- " + item.Name + "; Id:" + item.Id.ToString());
        }
    }

    static void AddBook(ApplicationContext db, Book data)
    {
        db.Books.Add(data);
    }

    static void removeBook(ApplicationContext db, int Id)
    {
        Book data = db.Books.FirstOrDefault(e => e.Id == Id);

        if (data != null)
        {
            db.Books.Remove(data);
        }
    }
}

//public class Product
//{
//    public int Id { get; set; }
//    public string Name { get; set; }
//    public decimal Price { get; set; }
//    public int StockQuantity { get; set; } = 0;
//    public string? Description { get; set; }
//    public string? TemporaryData { get; set; }
//}

// Additional Work
// # 1
public class Library
{ 
    public int Id { get; set; }
    public string Name { get; set; }
    public List<Book> Books { get; set; }
}

public class Book
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int LibraryId { get; set; }
    public Library Library { get; set; }

}




class ApplicationContext : DbContext
{
    //public DbSet<Product> Products { get; set; }

    // # 1
    public DbSet<Library> Libraries { get; set; }
    public DbSet<Book> Books { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=testdb;Trusted_Connection=True;TrustServerCertificate=True;");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //modelBuilder.Entity<Product>(product =>
        //{
        //    product.HasKey(e => e.Id);
        //    product.Property(e => e.Name).HasMaxLength(100);
        //    product.Property(e => e.Name).IsRequired();
        //    product.Property(e => e.Price).HasColumnType("decimal(10,2)");
        //    product.Property(e => e.StockQuantity).HasDefaultValue(0);
        //    product.Property(e => e.Description).IsRequired(false);
        //    product.HasAlternateKey(e => e.Name);
        //    product.Ignore(e => e.TemporaryData);
        //    product.ToTable("StoreProducts");
        //    product.HasCheckConstraint("Price", "Price >= 0");
        //});

        // # 1
        modelBuilder.Entity<Library>().HasMany(e => e.Books).WithOne(e => e.Library).HasForeignKey(e => e.LibraryId).HasPrincipalKey(e => e.Id);
    }
}
