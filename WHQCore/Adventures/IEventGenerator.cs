namespace WHQCore.Adventures;

public interface IEventGenerator
{
    EventGenerationResult Generate(
        AdventureSettings settings);
}
