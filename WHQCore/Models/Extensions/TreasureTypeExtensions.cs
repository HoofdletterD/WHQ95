namespace WHQCore.Models.Extensions;

public static class TreasureTypeExtensions
{
    public static string ToDisplayName(this Enums.TreasureType treasureType)
    {
        return treasureType switch
        {
            Enums.TreasureType.DungeonTreasureMagicWeaponsAndArmor => "Weapons and Armour Table",
            Enums.TreasureType.DungeonTreasureMagicItems => "Magic Items Table",
            Enums.TreasureType.ObjectiveRoomTreasure => "Objective Room Table",
            Enums.TreasureType.DifferentTreasure => "Different Treasure",
            Enums.TreasureType.WhiteDwarfDungeonRoomTreasureCard => "White Dwarf",
            Enums.TreasureType.CoreSetTreasureCard => "Core Game",
            Enums.TreasureType.CatacombsOfTerrorTreasureCard => "Catacombs of Terror",
            Enums.TreasureType.CatacombsOfTerrorObjectiveRoomCard => "Catacombs of Terror",
            Enums.TreasureType.LairOfTheOrcLordTreasureCard => "Lair of the Orc Lord",
            Enums.TreasureType.TreasurePackOneDungeonRoomCard => "Treasure Pack 1",
            Enums.TreasureType.TreasurePackOneObjectiveRoomCard => "Treasure Pack 1",
            Enums.TreasureType.TreasurePackTwoDungeonRoomCard => "Treasure Pack 2",
            Enums.TreasureType.TreasurePackTwoObjectiveRoomCard => "Treasure Pack 2",
            Enums.TreasureType.TreasurePackThreeDungeonRoomCard => "Treasure Pack 3",
            Enums.TreasureType.TreasurePackThreeObjectiveRoomCard => "Treasure Pack 3",
            _ => treasureType.ToString()
        };
    }
}
