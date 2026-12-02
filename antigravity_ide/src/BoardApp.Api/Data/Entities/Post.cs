using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BoardApp.Api.Data.Entities;

[Table("TB_POST")]
public class Post
{
    [Key]
    [Column("POST_ID")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long PostId { get; set; }

    [Required]
    [MaxLength(200)]
    [Column("TITLE")]
    public string Title { get; set; } = string.Empty;

    [Required]
    [Column("CONTENT", TypeName = "CLOB")]
    public string Content { get; set; } = string.Empty;

    [Required]
    [Column("USER_ID")]
    public long UserId { get; set; }

    [Column("VIEW_COUNT")]
    public long ViewCount { get; set; } = 0;

    [Column("CREATED_AT")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Column("UPDATED_AT")]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    [ForeignKey(nameof(UserId))]
    public virtual User? User { get; set; }
}
