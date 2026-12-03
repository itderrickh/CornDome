using System.ComponentModel.DataAnnotations.Schema;

namespace CornDome.Models.Cards
{
    public enum CardImageTypeEnum
    {
        Small = 1,
        Regular = 2,
    }

    [Table("cardImageType")]
    public class CardImageType
    {
        public int Id { get; set; }
        public string Descriptor { get; set; } = string.Empty;

        public static string GetFromEnum(CardImageTypeEnum value)
        {
            switch (value)
            {
                case CardImageTypeEnum.Small:
                    return "Small";
                case CardImageTypeEnum.Regular:
                    return "Regular";
                default:
                    return "";
            }
        }
    }
}
