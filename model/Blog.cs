using System;

namespace blogweb.model;

public class Blog
{
    public int? Id { get; set; }
    public required string Name { get; set; }

    public required string Description { get; set; }
}
