using Ilanga.InformationSystem.Domain.Contracts;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ilanga.InformationSystem.Domain.Models;

public class DataModelBase : IDataModel
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public string Id { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public DateTimeOffset? DeletedAt { get; set; }
    public string LUserUpdate { get; set; }
    public bool IsDeleted { get; set; }
    public int SeqNumber { get; set; }
}
