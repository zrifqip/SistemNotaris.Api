using System.ComponentModel.DataAnnotations;
using SistemNotaris.Api.Abstraction;

namespace SistemNotaris.Api.Entities;

public class AktaFiles : Entity<Guid>
{
    [Key]
    public Guid id { get; set; }
    [Required]
    public string name { get; set; }
    [Required]
    public string filePath { get; set; }
    public Akta Akta { get; set; } = null!;
    
    private AktaFiles(Guid id, string name, string filePath) : base(id)
    {
        Id = id;
        this.name = name;
        this.filePath = filePath;
    }

    public AktaFiles() : base(Guid.Empty){}
    
}