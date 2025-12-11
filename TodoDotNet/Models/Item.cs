namespace TodoDotNet.Models;

public class Item
{
    public int Id { get; set; } //  it is recognised as primary key automatically when named ID
    public string Name { get; set; }
    public DateTime DueDate { get; set; }
}