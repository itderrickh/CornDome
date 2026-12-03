using CornDome.Common.Repository;
using CornDome.Models.Cards;
using Microsoft.EntityFrameworkCore;

namespace CornDome.Repository.Cards
{
    public class DarklandsCardRepository(CardDatabaseContext context) : IDarklandsCardRepository
    {
        public async Task<IList<DarklandsCard>> GetAll(int limit, int offset)
        {
            return await context.DarklandsCards
                .AsNoTracking()
                .AsSplitQuery()
                .Include(x => x.CardType)
                .Include(x => x.Overlord)
                .Include(x => x.Images)
                .OrderBy(x => x.Id)
                .Skip(offset)
                .Take(limit)
                .ToListAsync();
        }

        public async Task<int> GetCount()
        {
            return await context.DarklandsCards.CountAsync();
        }

        public async Task<IList<DarklandsOverlord>> GetAllOverlords()
        {
            return await context.DarklandsOverlords.ToListAsync();
        }

        public async Task<IList<DarklandsCardType>> GetAllCardTypes()
        {
            return await context.DarklandsCardTypes.ToListAsync();
        }

        // Darklands Cards
        public async Task<DarklandsCard> GetDarklandsCard(int id)
        {
            return await context.DarklandsCards
                .AsNoTracking()
                .Include(x => x.CardType)
                .Include(x => x.Overlord)
                .Include(x => x.Images)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<IList<DarklandsCard>> GetDarklandsCards()
        {
            return await context.DarklandsCards
                .AsNoTracking()
                .Include(x => x.CardType)
                .Include(x => x.Overlord)
                .Include(x => x.Images)
                    .ThenInclude(x => x.CardImageType)
                .ToListAsync();
        }

        public async Task<DarklandsCard> AddDarklandsCard(DarklandsCard card)
        {
            context.DarklandsCards.Add(card);
            await context.SaveChangesAsync();

            return card;
        }

        public async Task<DarklandsCard> EditDarklandsCard(DarklandsCard card)
        {
            context.DarklandsCards.Update(card);
            await context.SaveChangesAsync();

            return card;
        }

        public async Task<bool> DeleteDarklandsCard(int id)
        {
            var card = await context.DarklandsCards.FindAsync(id);

            if (card == null)
                return false;

            context.DarklandsCards.Remove(card);
            await context.SaveChangesAsync();

            return true;
        }

        // Darklands Card Types

        public async Task<DarklandsCardType> GetDarklandsCardType(int id)
        {
            return await context.DarklandsCardTypes
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<IList<DarklandsCardType>> GetDarklandsCardTypes()
        {
            return await context.DarklandsCardTypes.AsNoTracking().ToListAsync();
        }

        public async Task<DarklandsCardType> AddDarklandsCardType(DarklandsCardType cardType)
        {
            context.DarklandsCardTypes.Add(cardType);
            await context.SaveChangesAsync();

            return cardType;
        }

        public async Task<DarklandsCardType> EditDarklandsCardType(DarklandsCardType cardType)
        {
            context.DarklandsCardTypes.Update(cardType);
            await context.SaveChangesAsync();

            return cardType;
        }

        public async Task<bool> DeleteDarklandsCardType(int id)
        {
            var cardType = await context.DarklandsCardTypes.FindAsync(id);

            if (cardType == null)
                return false;

            context.DarklandsCardTypes.Remove(cardType);
            await context.SaveChangesAsync();

            return true;
        }

        // Darklands Overlords

        public async Task<DarklandsOverlord> GetDarklandsOverlord(int id)
        {
            return await context.DarklandsOverlords
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<IList<DarklandsOverlord>> GetDarklandsOverlords()
        {
            return await context.DarklandsOverlords.AsNoTracking().ToListAsync();
        }

        public async Task<DarklandsOverlord> AddDarklandsOverlord(DarklandsOverlord overlord)
        {
            context.DarklandsOverlords.Add(overlord);
            await context.SaveChangesAsync();

            return overlord;
        }

        public async Task<DarklandsOverlord> EditDarklandsOverlord(DarklandsOverlord overlord)
        {
            context.DarklandsOverlords.Update(overlord);
            await context.SaveChangesAsync();

            return overlord;
        }

        public async Task<bool> DeleteDarklandsOverlord(int id)
        {
            var overlord = await context.DarklandsOverlords.FindAsync(id);

            if (overlord == null)
                return false;

            context.DarklandsOverlords.Remove(overlord);
            await context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> AddDarklandsCardImage(DarklandsCardImage image)
        {
            context.DarklandsCardImages.Add(image);
            return await context.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdateDarklandsCardImage(int cardId, string newImagePath, int cardImageTypeId)
        {
            try
            {
                var cardImage = context.DarklandsCardImages
                    .FirstOrDefault(x =>
                        x.CardId == cardId &&
                        x.CardImageTypeId == cardImageTypeId);

                if (cardImage == null)
                {
                    return false;
                }

                var oldPath = cardImage.ImageUrl;
                cardImage.ImageUrl = newImagePath;
                context.SaveChanges();

                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task DeleteDarklandsCardImages(int cardId)
        {
            var images = await context.DarklandsCardImages
                .Where(x => x.CardId == cardId)
                .ToListAsync();

            context.DarklandsCardImages.RemoveRange(images);

            await context.SaveChangesAsync();
        }
    }
}
