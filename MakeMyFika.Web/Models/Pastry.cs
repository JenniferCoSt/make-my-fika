using System;

namespace MakeMyFika.Web.Models;

public class Pastry
{
    public string Id { get; set; }
    public string Name { get; set; }
    public List<string> Ingredients { get; set; }
    public int Rating { get; set; }
    
    public Topping Topping { get; set; }
}
