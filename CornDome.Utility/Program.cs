using CornDome.Models.Cards;
using CornDome.Repository;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

var connectionString = "Data Source=F:\\CornDome\\CardDweebDatabase\\carddatabase.db;Pooling=False";
var imagesFolder = "F:\\CornDome\\CardDweebData\\images";

DbContextOptionsBuilder<CardDatabaseContext> dbBuilder = new();
dbBuilder.UseSqlite(new SqliteConnection(connectionString));
var cardDatabaseContext = new CardDatabaseContext(dbBuilder.Options);

void Migrate()
{
    // Remove the regular images
    var regularImages = cardDatabaseContext.CardImages.Where(x => x.CardImageTypeId == (int)CardImageTypeEnum.Regular).ToList();
    Console.WriteLine($"Deleting {regularImages.Count} images");
    cardDatabaseContext.RemoveRange(regularImages);
    cardDatabaseContext.SaveChanges();
    Console.WriteLine($"Deleted {regularImages.Count} images");

    // Turn 4 (optimized into regular images)
    var optimizedImages = cardDatabaseContext.CardImages.Where(x => x.CardImageTypeId == (int)CardImageTypeEnum.Optimized).ToList();
    Console.WriteLine($"Converting Optimized to Regular {regularImages.Count} images");
    foreach (var optimg in optimizedImages)
    {
        optimg.CardImageTypeId = (int)CardImageTypeEnum.Regular;
    }
    cardDatabaseContext.SaveChanges();
    Console.WriteLine($"Converted Optimized to Regular {regularImages.Count} images");

    // Rewrite all URLs and rename files
    var cards = cardDatabaseContext.Cards.ToList();
    foreach (var card in cards)
    {
        Guid guid = Guid.NewGuid();
        foreach (var image in card.CardImages)
        {
            string extension = Path.GetExtension(image.ImageUrl);
            string newFileName = $"{guid}{extension}";

            var oldPath = Path.Combine(imagesFolder, image.ImageUrl);
            var prefix = image.CardImageTypeId == (int)CardImageTypeEnum.Regular ? "regular" : "small";
            string newPath = Path.Combine(imagesFolder, prefix, newFileName);
            string newDbPath = Path.Combine(prefix, newFileName);

            if (File.Exists(oldPath))
            {
                Console.WriteLine($"Moving {oldPath} to {newPath}");
                File.Move(oldPath, newPath);
                image.ImageUrl = newDbPath;
            }
        }
    }

    cardDatabaseContext.SaveChanges();
}

Migrate();