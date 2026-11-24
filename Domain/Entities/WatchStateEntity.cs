using Domain.Enums;

namespace Domain.Entities
{
    public class WatchStateEntity
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int TitleId { get; set; }
        public WatchState State { get; set; }
        public DateTime UpdatedAt { get; set; }

        public UserEntity User { get; set; } = null!;
        public TitleEntity Title { get; set; } = null!;
    }
}
