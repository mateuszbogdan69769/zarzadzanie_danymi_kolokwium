using System.ComponentModel.DataAnnotations.Schema;

namespace KolokwiumApi.Common;

public abstract class BaseEntity
{
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; protected set; }
}
