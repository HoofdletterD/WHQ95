using WHQCore.Models;
using WHQCore.Models.Enums;

namespace WHQCore.Libraries.RoleplayHeroActions;

public static class RoleplayWarriorReactionLibrary
{
    private static readonly IReadOnlyList<RoleplayWarriorReaction> Reactions =
    [
        new()
        {
            Name = "Animosity",
            Description = "Some items or rooms may be cursed, so that being in or near them might put the Warriors under a spell which leads them to a paranoid suspicion each other. If he reacts badly to this, a Warrior perhaps becomes convinced that his companions are trying to stab him in the back or steal his treasure. As a result, he might attach the nearest Warrior. At other times, the curse might not take such a hold. It is up to the Gamesmaster to decide how long this state lasts, depending on the strength of the spell, but one turn is normal. Warriors suffering from Animosity might be controlled by the Gamesmaster. Any reaction to this kind of trap will be against Willpower.",
            Test = Characteristics.WP.ToString(),
            Notes = "Usually lasts 1 turn."
        },
        new()
        {
            Name = "Avoid Trap",
            Description = "As he explores, a Warrior may sometimes step on a trigger and set off a trap. The Warrior may then have a slim chance to avoid either the trap or its effects. Of course, the trap, if set off, may affect all the Warriors. Once more, there are degrees of success and failure - the trap could be sprung but the Warrior's lightning reactions allow him to avoid its worst effects, for example. Any reaction to this kind of situation will be made against Initiative.",
            Test = Characteristics.I.ToString(),
            Notes = "Trap may affect the whole party."
        },
        new()
        {
            Name = "Disease",
            Description = "Some rooms, items or traps may be infected with a disease such as Nurgle's Rot. Warriors who brazenly rifle through such objects are likely to be infected. The results of such plagues can vary as the Gamesmaster sees fit  perhaps the Warrior loses 1 point of Toughness until he can either visit a Settlement and pay 1D6 x 200 gold to be healed or he consumes a healing potion. If a Warrior's Toughness is reduced to zero, he is dead. Any reaction to this kind of situation will be against Toughness.",
            Test = Characteristics.T.ToString(),
            Notes = "The Gamesmaster decides the effect and recovery cost."
        },
        new()
        {
            Name = "Reaction",
            Description = "This is a 'catch-all test' and covers most situations not specifically dealt with elsewhere. The Gamesmaster can ask a Warrior to make an Initiative test to see if he notices some Monsters creeping up, a small gem on the floor, the fact that the cave floor has started to move down or that the dungeon is getting oppressively hot, etc. Any reaction to this kind of situation will be against Initiative.",
            Test = Characteristics.I.ToString(),
            Notes = "Only ask for this test if the Warrior has a chance to react."
        },
        new()
        {
            Name = "Resist Magic",
            Description = "Sometimes the Gamesmaster might set up a situation where, as the Warriors walk down a passageway or enter a room, they set off some kind of magical defence - a lightning bolt, a freeze spell, hypnotism or whatever. The source of the spell might be anything from an item acting as a static defence to a spell that has been cast secretly against the Warrior. Wizards and Dwarfs are better at resisting attacks of this nature than other Warriors - the Wizard because of his understanding of the nature of magic and his ability to master the powers thrown against him; the Dwarf because of his gruff and bad-tempered determination not to believe in the spell. Any reaction to this hind of situation will be against Willpower. Note that the Warriors do not automatically get to resist every spell. This rule only applies in special circumstances.",
            Test = Characteristics.WP.ToString(),
            Notes = "Does not apply automatically to every spell."
        },
        new()
        {
            Name = "Spot Lie",
            Description = "Sometimes, the Warriors might bump into one of the characters the Gamesmaster has created to populate the adventure. He might be friend or foe, who knows? (actually, the Gamesmaster does, but he isn't telling). These sorts of characters can sometimes lie to the Warriors, leading them off on a wild goose chase to achieve some nefarious goal of the character. The Gamesmaster might let the Warriors realise that the character is blatantly lying to them. If they fail to spot the lie, then they may believe what they are told. If they just fail, they may play along but be a bit suspicious. Note that this doesn't mean they will believe the character if he says something plainly ridiculous, like, for instance, he is an elephant in disguise! Any reaction to this kind of situation will be against Willpower and perhaps Initiative.",
            Test = $"{Characteristics.WP}/{Characteristics.I}",
            Notes = "A successful test does not make plainly ridiculous claims believable."
        },
        new()
        {
            Name = "Understand Speech",
            Description = "Just because a Warrior hears something through a door, it does not always mean that he will understand what he hears. The Gamesmaster can make the Warrior take an Initiative test to see if he understands what is being said. If he fails the test, then the Gamesmaster can either tell him a lot of nonsense, as the Warrior has completely misunderstood, or he can simply tell the player that he cannot understand the language.",
            Test = Characteristics.I.ToString(),
            Notes = "Can be made secretly."
        }
    ];

    public static IReadOnlyList<RoleplayWarriorReaction> All => Reactions;
}
