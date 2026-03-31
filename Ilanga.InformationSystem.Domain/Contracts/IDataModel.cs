namespace Ilanga.InformationSystem.Domain.Contracts
{
    public interface IDataModel
    {
        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset? UpdatedAt { get; set; }
        public DateTimeOffset? DeletedAt { get; set; }
        public bool IsDeleted { get; set; }
        public int SeqNumber { get; set; }
        public string LUserUpdate { get; set; }
    }
}
