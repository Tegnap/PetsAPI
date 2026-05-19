using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace PetsAPI.Models;

public partial class Gazdum
{
    
    public int Id { get; set; }

    public string Nev { get; set; } = null!;

    public string Tel { get; set; } = null!;
    [JsonIgnore]
    public virtual ICollection<Kutya>? Kutyas { get; set; } = new List<Kutya>();
}
