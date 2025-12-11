namespace TodoDotNet.Models;

public record Event(int Id, string Name);
public record EventDto(int Id, string Name): Event(Id, Name);
public record EventUpdateDto(string Name);
public record EventCreateDto(string Name);
