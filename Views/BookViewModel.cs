using System.Windows;
using ReadWriteApp.Models;

namespace ReadWriteApp.Views
{
    /// <summary>
    /// Обёртка над Book для удобного биндинга в AuthorPage.
    /// </summary>
    public class BookViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public Visibility IsFrozen { get; set; }

        public static BookViewModel From(Book b) => new()
        {
            Id       = b.Id,
            Title    = b.Title,
            IsFrozen = b.FreezeStatus == FreezeStatus.Frozen
                           ? Visibility.Visible
                           : Visibility.Collapsed
        };
    }
}
