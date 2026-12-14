using System;
using System.Collections.Generic;

namespace LearnSystem.Models;

public partial class Discipline
{
    public int IdDiscipline { get; set; }

    public string NameDiscipline { get; set; } = null!;

    public string? DescriptionDiscipline { get; set; }

    public virtual ICollection<Topic> Topics { get; set; } = new List<Topic>();
}
