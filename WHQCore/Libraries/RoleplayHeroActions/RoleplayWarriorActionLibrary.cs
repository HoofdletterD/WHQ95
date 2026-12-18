using WHQCore.Models;
using WHQCore.Models.Enums;

namespace WHQCore.Libraries.RoleplayHeroActions;

public static class RoleplayWarriorActionLibrary
{
    public static RoleplayWarriorAction BargeAside => new()
    {
        Name = "Barge Aside",
        Description =
            "If he likes, a Warrior can try to barge a Monster to one side so that he can get past. Of course, the Warrior will have to break from pinning first! The Monster remains where it is, but if the Warrior wants to, he can move past it this turn, through the square the Monster is in. If the Warrior fails, then depending on how badly he fails, he may trip over and hit the floor, or just have to stay where he is and fight it out. Perhaps he loses an attack this turn or has minus modifiers on his to hit rolls as he is off balance after failing to get past the Monster. This action takes no time to complete and requires a Strength test",
        Test = Characteristics.S.ToString(),
        Notes = "-",
        SuggestedModifiers = new()
        {
            { HeroCode.B, 1 },
            { HeroCode.D, 0 },
            { HeroCode.E, -2 },
            { HeroCode.W, -2 }
        }
    };

    public static RoleplayWarriorAction BluffingEnemies => new()
    {
        Name = "Bluffing Enemies*",
        Description =
            "Sometimes, the players might decide that they are not going to simply hack all the Monsters to pieces, they are going to try and get the better of them through guile and wit instead. This sort of situation, such as when the players want to 'try and bluff our way past the guards' will usually only crop up in a prewritten adventure, when the Gamesmaster has set up the situation in advance. It's hard to say how long it takes to convince an enemy. It depends on how gullible he is, and how persuasive the Warriors are. Of course, if the Gamesmaster does not want the Monster to be 'bluffed', then he won't be! This sort of activity will require an Initiative (intellectual) test, modified as the Gamesmaster sees fit. If the Warriors fail, then perhaps the Monsters immediately get to make some extra attacks as they see through the ruse. Perhaps they call for reinforcements and more Monsters arrive!",
        Test = Characteristics.I.ToString(),
        Notes = "Less effective against large groups of Monsters, Effects last 1 turn.",
        SuggestedModifiers = new()
        {
            { HeroCode.B, -2 },
            { HeroCode.D, -2 },
            { HeroCode.E, 0 },
            { HeroCode.W, 1 }
        }
    };

    public static RoleplayWarriorAction ClimbOnShoulders => new()
    {
        Name = "Climb on Shoulders",
        Description =
            "Warriors can try to climb on one another's shoulders, perhaps to look over a high wall. So long as they are not moving around too much, this is not difficult and no tests need be made. If another Warrior wants to climb on top, and so on, all the Warriors must make an Initiative test to remain upright, with negative modifiers to the tests as more Warriors join in. If they fail, then they might fall off, warning the enemy or perhaps taking Wounds as they hit the floor. Perhaps they just get winded and can do nothing for a whole turn",
        Test = Characteristics.I.ToString(),
        Notes = "Deduct number of squares Warriors are moving from roll.",
        SuggestedModifiers = new()
        {
            { HeroCode.B, 1 },
            { HeroCode.D, -2 },
            { HeroCode.E, 2 },
            { HeroCode.W, 0 }
        }
    };

    public static RoleplayWarriorAction ClimbWall => new()
    {
        Name = "Climb Wall",
        Description =
            "It is possible for your Warrior to try and climb a wall. Make an Initiative test for every 10' your Warrior climbs. If he fails he falls, taking perhaps 1D6+2 Wounds for every 10' fallen. While climbing your Warrior cannot do anything else. The Initiative tests to climb could be modified depending on whether the wall is rough, smooth, glassy, wet and so on. To climb 10' takes 1 turn.",
        Test = Characteristics.I.ToString(),
        Notes = "Test every 10'. On fall take 1D6+2 Wounds per 10' fallen.",
        SuggestedModifiers = new()
        {
            { HeroCode.B, 2 },
            { HeroCode.D, -2 },
            { HeroCode.E, 0 },
            { HeroCode.W, 0 }
        }
    };

    public static RoleplayWarriorAction Construction => new()
    {
        Name = "Construction",
        Description =
            "An ingenious Warrior should sometimes be allowed to construct an item of equipment from raw materials that he has in his possession or could find lying around the dungeon. A plank bridge to get across a chasm, or a long pole to reach into the roof and release a gem or key are good examples of the sorts of things that can be hastily put together. A combined Initiative/Strength test is required for success. As Gamesmaster you should determine whether the task the Warrior is attempting is feasible or not, and decide how long it will take him. (X course, on top of the time required to construct the item, it also takes a certain amount of time to use it. If the Warrior fails in what he is doing, then he could just waste a turn or two, Or if the Gamesmaster is really mean, the constructed object could collapse at some vital moment!",
        Test = $"{Characteristics.I}/{Characteristics.S}",
        Notes = "Time to use item constructed is on top of making it.",
        SuggestedModifiers = new()
        {
            { HeroCode.B, -3 },
            { HeroCode.D, 2 },
            { HeroCode.E, -1 },
            { HeroCode.W, 0 }
        }
    };

    public static RoleplayWarriorAction Crawl => new()
    {
        Name = "Crawl",
        Description =
            "Rather than walking, a Warrior may crawl along the floor, hide behind objects and get out of the line of fire of missile weapons. While crawling your Warrior moves at half speed. This action does not require any characteristic test.",
        Test = "-",
        Notes = "Move at half speed or less while crawling.",
        SuggestedModifiers = new()
        {
            { HeroCode.B, 0 },
            { HeroCode.D, -1 },
            { HeroCode.E, 0 },
            { HeroCode.W, 0 }
        }
    };

    public static RoleplayWarriorAction DisarmEnemy => new()
    {
        Name = "Disarm Enemy",
        Description =
            "Your Warrior can try to disarm his foe rather than (or perhaps just before) killing him. To disarm a foe, make a normal to hit roll against the target, then make a successful Weapon Skill test to disarm rather than cause damage. If your Warrior succeeds the Monster is disarmed and must spend one turn regaining his weapon. While doing so the Monster is at Weapon Skill 1. If your Warrior fails to disarm the Monster the attack is wasted. This test should be modified as the Gamesmaster sees fit depending on the Monster your Warrior is trying to disarm, or whether you as Gamesmaster want the Monster to be disarmed at all!",
        Test = $"{Characteristics.WS}/{Characteristics.S}",
        Notes = "Opponent takes 1 turn to regain weapon, is at WS 1 until then.",
        SuggestedModifiers = new()
        {
            { HeroCode.B, 1 },
            { HeroCode.D, 0 },
            { HeroCode.E, 0 },
            { HeroCode.W, -3 }
        }
    };

    public static RoleplayWarriorAction DisarmTrap => new()
    {
        Name = "Disarm Trap",
        Description =
            "Sometimes, a Warrior may be in a position to try and dismantle a trap. Your Warrior may make a single “intellectual” Initiative test to attempt to disarm a trap. If your Warrior succeeds the trap is rendered harmless. If your Warrior fails the trap goes off. More difficult traps may have a modifier to the score required. Each attempt to disarm a trap takes 1 turn to complete.",
        Test = Characteristics.I.ToString(),
        Notes = "Takes 1 turn for each attempt.",
        SuggestedModifiers = new()
        {
            { HeroCode.B, -2 },
            { HeroCode.D, 3 },
            { HeroCode.E, -2 },
            { HeroCode.W, 0 }
        }
    };

    public static RoleplayWarriorAction DistractEnemy => new()
    {
        Name = "Distract Enemy",
        Description =
            "Sometimes it is better to try and get past a lone Monster (a sentry or a powerful dragon, for instance) without getting into a fight with it. In lieu of any other method, a Warrior may attempt to distract such a Monster by throwing a pebble or gold coin to one side to attract its attention. A Ballistic Skill test is required to throw the coin accurately to the place required, followed by an Initiative test to fool the Monster, modified if it is particularly alert or stupid. If successful, the Monster wanders over to This action may be carried out before or after your Warrior's movement, but not both.",
        Test = $"{Characteristics.I}, {Characteristics.BS}",
        Notes = "Action may be carried out either before or after Movement.",
        SuggestedModifiers = new()
        {
            { HeroCode.B, 0 },
            { HeroCode.D, 0 },
            { HeroCode.E, 0 },
            { HeroCode.W, 1 }
        }
    };

    public static RoleplayWarriorAction Duck => new()
    {
        Name = "Duck",
        Description =
            "Your Warrior may try and duck beneath another Warrior's Death-blow so that it carries on over your head and hits the next available Monster. If the test to do so fails, the blow hits your Warrior, and he suffers Wounds as normal. This action requires a “physical” Initiative test to complete.",
        Test = Characteristics.I.ToString(),
        Notes = "Allows Warrior to avoid companion's death-blow",
        SuggestedModifiers = new()
        {
            { HeroCode.B, 0 },
            { HeroCode.D, 1 },
            { HeroCode.E, 1 },
            { HeroCode.W, 0 }
        }
    };

    public static RoleplayWarriorAction FightDefensively => new()
    {
        Name = "Fight Defensively",
        Description =
            "A Warrior may give up 1 or more of his Attacks per turn, trading each one in for a -1 modifier on his opponent's to hit rolls. Having given up the attacks, you must make a Weapon Skill test to see if your defensive fighting is successful. If not, then you have given up the attacks for nothing!",
        Test = "-",
        Notes = "For each Attack Warrior sacrifices, enemy is at -1 to hit.",
        SuggestedModifiers = new()
    };

    public static RoleplayWarriorAction Hide => new()
    {
        Name = "Hide*",
        Description =
            "Under certain circumstances your Warrior may try to hide for a while, perhaps to recover Wounds. It is up to the Gamesmaster to determine whether there is anywhere to hide in this area of the dungeon. If there is, your Warrior must make an Initiative test to hide successfully. It is then up to the Gamesmaster to determine what happens if some Monsters walk by (perhaps there is a fifty/fifty chance that they walk right by without seeing the hidden Warrior). It might be possible for the Warrior to move whilst he is hiding, creeping along in the dark shadows, for example. Beware, however, if a Warrior keeps hiding at the first sign of danger and tries to avoid all the Monsters, it is quite within the Gamesmaster's rights to have the Monsters find him immediately",
        Test = "-",
        Notes = "While hidden may do nothing but watch and rest.",
        SuggestedModifiers = new()
        {
            { HeroCode.B, 0 },
            { HeroCode.D, 0 },
            { HeroCode.E, 0 },
            { HeroCode.W, 2 }
        }
    };

    public static RoleplayWarriorAction HoldDoorOpenClosed => new()
    {
        Name = "Hold Door Open/Closed",
        Description =
            "Your Warrior can try to stop a door, drawbridge, portcullis or whatever, and jam it open or shut. It requires a Strength test to succeed, modified by the size and weight of the door, and the power which is opening or closing it. If your Warrior fails the test, there might be a chance that he is trapped by the closing door. Depending on the situation, the Gamesmaster should determine whether propping the door open is quick and easy, allowing the Warrior to carry on with his move as usual after completing this action, or whether it takes a complete turn. This action requires a Strength test to complete.",
        Test = Characteristics.S.ToString(),
        Notes = "Action is used when holding door being shut against the Warrior.",
        SuggestedModifiers = new()
        {
            { HeroCode.B, 1 },
            { HeroCode.D, 1 },
            { HeroCode.E, 0 },
            { HeroCode.W, -2 }
        }
    };

    public static RoleplayWarriorAction Identify => new()
    {
        Name = "Identify*",
        Description =
            "Having found an object, a Warrior may want to try to find out what it is. His chances of doing so will depend on what sort of Warrior he is and what he is looking at. A Barbarian will have little chance of correctly identifying an Orb of Might, but he could have a good idea of what a Berserker Sword looks like. An 'intellectual' Initiative test, modified by the Warrior's ability and the item's obscurity, is required for success, and this will take one or more turns. If a Warrior fails to identify an object, then the Gamesmaster can either say, 'You have no idea what it is' or even 'You are convinced that it is a sword of blasphemy and damnation' or whatever else comes into his head.",
        Test = Characteristics.I.ToString(),
        Notes = "Warrior may use Luck tokens to improve his chance of success.",
        SuggestedModifiers = new()
        {
            { HeroCode.B, 0 },
            { HeroCode.D, 2 },
            { HeroCode.E, 0 },
            { HeroCode.W, 2 }
        }
    };

    public static RoleplayWarriorAction ImproviseWeapon => new()
    {
        Name = "Improvise Weapon",
        Description =
            "The Warriors may sometimes find themselves short of their trusty weapons. When this occurs the Warriors can try to improvise using something else (chairs, broken bottles, etc). Attacks with such weapons sometimes need a variety of tests to complete. For example, a Warrior attempting to kill a Giant Spider by dropping a chest on it will require a Strength test to lift the chest, followed by a Ballistic Skill roll to hit. The damage done by such an attack would depend on the size/weight/sharpness of the improvised weapon and should be determined by the Gamesmaster.",
        Test = "?",
        Notes = "Gamesmaster to determine.",
        SuggestedModifiers = new()
    };

    public static RoleplayWarriorAction Interrogate => new()
    {
        Name = "Interrogate",
        Description =
            "Having found, stunned and bound a prisoner, a Warrior may want to ask him a few questions. This process uses a combination of Strength, Initiative and Willpower tests, depending upon whether the Warrior uses brute force, animal cunning or stubborn browbeating to interrogate the prisoner. The Warrior should declare which method(s) he is using at the start of the interrogation and make the relevant test(s), modified by the prisoner's Toughness. A Strength Test when using brute force. An 'intellectual' Initiative test when using animal cunning. A Willpower test when using stubborn browbeating. If the roll succeeds the prisoner tells him what he wants to know. Of course, this sort of thing will only really work if the Gamesmaster has created the background for certain Monsters in the adventure, and presents the opportunity for the Warriors to capture a Monster and try and wheedle the vital information out of him. If they fail, then maybe the Monster tells them a convincing pack of lies, cannot understand a word they are saying, dies under their brutal torture or even gets free and raises the alarm. An interrogation may take 1 or more turns to complete.",
        Test = $"{Characteristics.I}, {Characteristics.S}, {Characteristics.WP}",
        Notes = "Str test for force: I test for cunning: Wp Test for browbeating.",
        SuggestedModifiers = new()
        {
            { HeroCode.B, 1 },
            { HeroCode.D, 2 },
            { HeroCode.E, -1 },
            { HeroCode.W, 0 }
        }
    };

    public static RoleplayWarriorAction Jump => new()
    {
        Name = "Jump",
        Description =
            "A Warrior may attempt to jump down a sheer surface, such as down into the Fighting Pit. Note that this 'jumping' is different to 'leaping'. Warriors jump up onto or off things (up onto tables or ledges, for instance, and down staircases or pits), and leap across things (firechasms, for example!). To succeed in making a jump, the Warrior must make an Initiative test, perhaps modified by -1 for every full 10' he is jumping. If he fails he could fall, suffering maybe 1D6+2 Wounds for every 10’ fallen. If the jump is successful, the Gamesmaster might allow the Warrior to continue to move and fight as usual. A jump can be made at any time during the Warrior's movement. For example, he could move 2 squares and then jump up onto the tomb to get a clear shot at the Vampire with his pistol.",
        Test = $"{Characteristics.I}, {Characteristics.T}",
        Notes = "Used to jump vertically. Modify by -1 for each 10’ jumped.",
        SuggestedModifiers = new()
        {
            { HeroCode.B, 0 },
            { HeroCode.D, -2 },
            { HeroCode.E, 0 },
            { HeroCode.W, 0 }
        }
    };

    public static RoleplayWarriorAction KickOver => new()
    {
        Name = "Kick Over",
        Description =
            "A Warrior might try to kick over any furniture or other heavy objects in the room. He would probably want to do this in order to hinder his enemies' progress or to use it as cover. This usually requires a Warrior to make a successful Strength test, perhaps modified by the weight of the object. An item that has been knocked over could hold up the enemy's progress by reducing his Movement through the squares it covers. For instance, a table blocking a doorway might take the Monsters 1 turn to clear. Some possible ways of dealing with 'fighting behind cover' are explained later. Kicking an item of furniture over usually takes no time at all, as it is done in the heat of battle.",
        Test = Characteristics.S.ToString(),
        Notes = "Warrior behind table gets +1 Armour. Opponent gets -1 to hit",
        SuggestedModifiers = new()
        {
            { HeroCode.B, 0 },
            { HeroCode.D, 0 },
            { HeroCode.E, 0 },
            { HeroCode.W, 0 }
        }
    };

    public static RoleplayWarriorAction Leap => new()
    {
        Name = "Leap",
        Description =
            "A Warrior might try to 'leap across the Firechasm' or other similar hazard. This sort of move can be seen as a combination of Initiative and Strength, requiring good co-ordination and quick reactions coupled with strong muscles. To succeed in making a leap safely the Warrior must make an Initiative test, modified by -1 for every square over and above the first two he is leaping. This test could be easier for very strong Warriors. It could also be made more difficult if the Warrior is loaded down with all sorts of treasure, armour and the like. If he fails then perhaps he just makes it, hanging down on the far side of the chasm, scrabbling desperately for a hand hold. Perhaps he loses an item or two as they plunge down into the abyss. Or perhaps he just falls in! A leap can be made at any time before, during or after your Warrior's movement and costs him some of his Movement allowance, depending on the obstacle's width",
        Test = Characteristics.I.ToString(),
        Notes = "Used to leap horizontally, modify by -1 for each square past 2",
        SuggestedModifiers = new()
        {
            { HeroCode.B, 0 },
            { HeroCode.D, -2 },
            { HeroCode.E, 2 },
            { HeroCode.W, -1 }
        }
    };

    public static RoleplayWarriorAction LiftTrapdoor => new()
    {
        Name = "Lift Trapdoor",
        Description =
            "Sometimes the Warriors might want to pull open a trapdoor, or lift up a stone slab. This typically requires a successful Strength test to complete, modified by the trapdoor's weight and whether it is seized or rusted shut - or even locked! Lifting a trapdoor takes a minimum of 1 turn to complete.",
        Test = Characteristics.S.ToString(),
        Notes = "Takes minimum of 1 turn to complete Action.",
        SuggestedModifiers = new()
        {
            { HeroCode.B, 1 },
            { HeroCode.D, 0 },
            { HeroCode.E, 0 },
            { HeroCode.W, 0 }
        }
    };

    public static RoleplayWarriorAction ListenAtDoor => new()
    {
        Name = "Listen at Door*",
        Description =
            "A Warrior who is standing by a doorway may try and determine what lies beyond it by listening at the door. This is usually done just before the Warriors 'explore'. To succeed requires a successful 'intellectual' Initiative test, perhaps modified by the thickness of the door and the volume of the noise. Of course, if there are no Monsters beyond the door, or they are aware of the Warriors and are deliberately being quiet, the Warriors won't hear them even if they make the test! In a pre-written dungeon this is easy to resolve as the Gamesmaster simply refers to his notes to determine if there is anything beyond the door that the Warriors are likely to hear. Even if the Warriors do hear something they should remain unsure of exactly what it is unless the sound is particularly easy to identify. It's up to the players how long the Warriors listen at a door. In general, the longer they listen the better their chance of hearing something - if there is anything there to hear. This is a really good opportunity for a Gamesmaster to wind the players up!",
        Test = Characteristics.I.ToString(),
        Notes = "Action does not allow Warrior to identify sound, only its presence.",
        SuggestedModifiers = new()
        {
            { HeroCode.B, 0 },
            { HeroCode.D, 0 },
            { HeroCode.E, 1 },
            { HeroCode.W, 0 }
        }
    };

    public static RoleplayWarriorAction LoosenTieBonds => new()
    {
        Name = "Loosen/Tie Bonds",
        Description =
            "If the Warriors are tied up, or have found some prisoners to free, they may want to loosen their bonds. This requires a successful Initiative and Strength test to complete, modified by the actions of the prisoner and the quality of the shackles chains or manacles are going to be trickier than rope! The test will typically be much, much more difficult if a Warrior is trying to untie himself. The time taken to loosen or tie a person's bonds depends on who has tied them and to what extent. It takes a matter of moments to slice through a pair of shoelaces holding a prisoner's wrists together, but a securely gagged, bound and chained prisoner takes a great deal longer to release. Tying up a Monster is the reverse of untying a prisoner, but the Warriors will have to subdue or knock out the Monster before they can shackle it. Also, bear in mind how tough or strong the Monster is when it wakes up. There are no bonds known to hold an Emperor Dragon for very long! It is up to the Gamesmaster to decide exactly how long it takes to untie or tie up a prisoner. If the Warriors fail, then maybe the Monster plays along, and escapes as soon as it is left alone. Perhaps the Monster just breaks loose immediately, getting a free attack or two against the surprised Warriors.",
        Test = $"{Characteristics.I}, {Characteristics.S}",
        Notes = "-",
        SuggestedModifiers = new()
        {
            { HeroCode.B, 0 },
            { HeroCode.D, 0 },
            { HeroCode.E, 0 },
            { HeroCode.W, 0 }
        }
    };

    public static RoleplayWarriorAction MakeBandages => new()
    {
        Name = "Make Bandages",
        Description =
            "In times of dire need, a Warrior can rip up clothes to make emergency bandages. A Warrior may only do this if he has some spare clothing (such as the Cloak Treasure card). This activity requires a successful Initiative test. The Warrior doing the bandaging must be in a square adjacent to the injured Warrior. The best effect such bandages have is to restore a Warrior to 1 Wound and keep him alive. They are no substitute for proper healing. The players should not expect such makeshift bandages to staunch deep wounds. This action is usually an act of desperation to stop a Warrior dying if the Warriors have no spells, potions etc. left capable of healing him. The Gamesmaster shouldn't let the players abuse this option, and should make it clear that he is doing the players a real favour letting them get away with it at all! This takes no time at all to complete.",
        Test = Characteristics.I.ToString(),
        Notes = "May only carry out Action if supply of raw materials available.",
        SuggestedModifiers = new()
        {
            { HeroCode.B, -1 },
            { HeroCode.D, -1 },
            { HeroCode.E, 1 },
            { HeroCode.W, 0 }
        }
    };

    public static RoleplayWarriorAction DifficultShot => new()
    {
        Name = "Difficult Shot",
        Description =
            "A skilled archer may sometimes try to make a difficult or seemingly impossible missile weapon shot. Shooting an arrow through a small window or tying a rope to an arrow and shooting it across a chasm are just the sort of thing we are talking about. To do this requires a successful Ballistic Skill to hit roll, modified by the difficulty of the shot being attempted. If he fails, then... the shot misses! This takes no more time to complete than making a normal shot.",
        Test = Characteristics.BS.ToString(),
        Notes = "-",
        SuggestedModifiers = new()
        {
            { HeroCode.B, 0 },
            { HeroCode.D, -2 },
            { HeroCode.E, 1 },
            { HeroCode.W, -1 }
        }
    };

    public static RoleplayWarriorAction MakeRope => new()
    {
        Name = "Make Rope",
        Description =
            "Warriors can sometimes try to construct a makeshift rope from materials they have to hand, such as cloaks. This requires completion of a successful Initiative and Strength test. It is up to the Gamesmaster to decide if it is possible, depending on what materials are available. Once a rope has been constructed, the Gamesmaster should decide whether there is any chance of it breaking when used, depending on the quality of the materials used. Note that a makeshift rope can only ever support the weight of one Warrior at a time. If they have the requisite materials, it takes 1 turn for a Warrior to make a 20’ rope (the maximum length achievable using cloaks or other items the Warriors have handy). If the Warriors fail their tests to make the rope, then the Gamesmaster can either say 'You get into a right mess' and leave it at that, or even 'As you are twenty feet down, you hear an ominous ripping sound...",
        Test = $"{Characteristics.I}/{Characteristics.S}",
        Notes = "May only carry out Action if supply of raw materials available.",
        SuggestedModifiers = new()
        {
            { HeroCode.B, -1 },
            { HeroCode.D, 2 },
            { HeroCode.E, -1 },
            { HeroCode.W, 0 }
        }
    };

    public static RoleplayWarriorAction MovingHeavyObjects => new()
    {
        Name = "Moving Heavy Objects",
        Description =
            "A Warrior can try to move a heavy object, such as a barrel or cupboard, around the dungeon, perhaps to block a doorway or passage. fhis requires a successful Strength test, modified by the weight of the object being moved. If the object is really big or heavy, two or more Warriors may need to combine their efforts to move it. This may take one or more turns to carry out, depending on what the Warriors are attempting, during which time the Warriors may do nothing else and have their Movement at least halved. For example, dragging the solid gold sarcophagus of the Mummy Rameses VIII back to the surface may take months, and the Warriors had better watch out for Rameses himself. If they fail, then the object is just too heavy. Perhaps they drop it on one of the Warriors' feet!",
        Test = Characteristics.S.ToString(),
        Notes = "While moving object Warrior's Movement is halved.",
        SuggestedModifiers = new()
        {
            { HeroCode.B, 0 },
            { HeroCode.D, 0 },
            { HeroCode.E, 0 },
            { HeroCode.W, 0 }
        }
    };

    public static RoleplayWarriorAction PickLock => new()
    {
        Name = "Pick Lock",
        Description =
            "The Warriors might want to open a locked chest, cupboard or door to which they do not have a key. To do so requires a successful 'intellectual' Initiative test, modified by the complexity of the lock, the tools available and how rapidly your Warrior carries out the action. If they fail then the lock stays resolutely shut. Now, was that lock the Warriors were fiddling with trapped at all...?",
        Test = Characteristics.I.ToString(),
        Notes = "-",
        SuggestedModifiers = new()
        {
            { HeroCode.B, -1 },
            { HeroCode.D, 2 },
            { HeroCode.E, -3 },
            { HeroCode.W, 0 }
        }
    };

    public static RoleplayWarriorAction PlayDead => new()
    {
        Name = "Play Dead",
        Description =
            "Playing dead is usually a last resort ('Don't hit me any more, I'm dead!') and is similar to the skill a Warrior can learn from the Kislevite Raider in the Alehouse (result 11 on the Alehouse Events Table). If a Warrior plays dead, Monsters will not usually attack him if there are still moving targets around. Playing dead successfully requires an Initiative test, perhaps at -3 to complete (Monsters are not all stupid). If the Warrior is successful, no Monsters attack him as long as at least one other Warrior is still standing. If all of the Warriors play dead at the same time the Monsters assume the fight is over. They will then attempt to loot the Warriors' 'corpses', discover they are still alive, and attack at +2 or more on their to hit rolls. It takes no time at all to play dead, but once down, a Warrior must stay there for at least a whole turn, or whole turns thereafter. As the Gamesmaster, do not let a player get away with cunning ploys such as Player: I'm going to smack the Gorgon, then fall over and play dead until the end of the turn, so I can get up next turn and do it again without the Gorgon attacking me. Gamesmaster: ‘Nice try, but I think not!",
        Test = Characteristics.I.ToString(),
        Notes = "Warrior playing dead must remain prone for at least a whole turn.",
        SuggestedModifiers = new()
        {
            { HeroCode.B, 0 },
            { HeroCode.D, 0 },
            { HeroCode.E, 0 },
            { HeroCode.W, 2 }
        }
    };

    public static RoleplayWarriorAction Read => new()
    {
        Name = "Read",
        Description =
            "Sometimes, the Warriors might try to read unknown scripts and runes they come across. This requires a successful 'intellectual' Initiative test, modified by the obscurity of the runes or script the Warrior is trying to decipher. If the runes or text are magical the Warrior might have to make a Willpower test to even see them at all. If the Warrior fails then the Gamesmaster can either string him along 'It tells of the great golden hat of power' (a very cruel thing to do), or just tell the player that his Warrior has no idea what the writing says. Often, it is important for the Warriors to read the script, as it may be a vital plot device. In this case, the Gamesmaster has to make sure that the Warriors find the writing, and that one of the Warriors reads and understands it.",
        Test = $"{Characteristics.I}, {Characteristics.WP}",
        Notes = "Willpower test required to read magic runes/script",
        SuggestedModifiers = new()
        {
            { HeroCode.B, -4 },
            { HeroCode.D, 0 },
            { HeroCode.E, 1 },
            { HeroCode.W, 2 }
        }
    };

    public static RoleplayWarriorAction SearchObject => new()
    {
        Name = "Search Object",
        Description =
            "Having found a particular item, a Warrior might want to thoroughly search it for traps, writing, runes, hidden compartments, etc. This requires a successful 'intellectual' Initiative test with the usual modifiers for Warrior type, complexity of traps etc. As the Gamesmaster it is sometimes fun to say to the player when it come to the Warriors' Phase, something along the lines of: Gamesmaster:' Ah yes, Grimbeard the Dwarf. You declared that you were going to search the black cube for traps did you not?' (Evil grin as he consults his notes.) P layer: 'Errr, yes.' (Worried look.) Gamesmaster: 'Let's see, are there any Warriors within two squares of the Dwarf?' (Looks at the board.) 'Oh my! You are standing right next to Shadrach, and he's a Wizard.' (Winces painfully as if not daring to look at his notes any more.) Player: 'Oh no, what have I done?' Other players (in unison):'You idiot!' Gamesmaster: 'Right, make an Initiative test at... -6 to the score. Of course, there is no trap, the cube opens safely, and all is well. The Gamesmaster kept the players on their toes though! Usually, If a Warrior fails, then he doesn't find anything. If he fails very badly, he might set off a trap after all...",
        Test = Characteristics.I.ToString(),
        Notes = "While searching a Warrior may do nothing else.",
        SuggestedModifiers = new()
        {
            { HeroCode.B, -2 },
            { HeroCode.D, 3 },
            { HeroCode.E, -2 },
            { HeroCode.W, 0 }
        }
    };

    public static RoleplayWarriorAction SearchingRooms => new()
    {
        Name = "Searching Rooms",
        Description =
            "The Warriors might decide to thoroughly search a room and uncover any secret doors, concealed crannies, vital clues etc. This requires a successful 'intellectual' Initiative test, modified by how well hidden the items the Warriors are trying to find are. There are also modifiers to be taken into account for which Warrior is searching (Dwarfs are good at this sort of thing, especially if there is any chance of finding some gold). The more specific the area that a Warrior searches ('I'm just searching the far wall', or 'I'm just searching that corner'), the better his chance will be of finding an item hidden there. Again, it will often be the case that the Gamesmaster has to ensure that the Warriors do find some secret doors, especially if they are vital to the next part of the adventure. Depending upon what your Warrior is searching for, failure could indicate anything from wasted time to setting off an alarm and drawing Monsters to the area. Having found any concealed items, these objects could be 'searched' or 'identified' next turn, to try and determine exactly what they are. It takes at least 1 turn to search a room, depending on its size and how many things it contains. Each Warrior searching may do nothing else while he searches",
        Test = Characteristics.I.ToString(),
        Notes = "While searching a Warrior may do nothing else.",
        SuggestedModifiers = new()
        {
            { HeroCode.B, 0 },
            { HeroCode.D, 1 },
            { HeroCode.E, 0 },
            { HeroCode.W, 0 }
        }
    };

    public static RoleplayWarriorAction StartingFires => new()
    {
        Name = "Starting Fires",
        Description =
            "The resourceful Warriors might want to start a fire using any available source of flame. This requires a successful 'intellectual' Initiative test, modified by conditions and by how wet the tinder is. A fire created in this way is unlikely to develop into a blazing inferno. However, the Gamesmaster should let the Warriors know what has happened to the fire from turn to turn. Under certain conditions the fire may simply fizzle out. In extreme cases it may set the whole dungeon ablaze. If the Warriors try and warm themselves by starting a fire in a Skaven gunpowder store they can expect a roaring fire! The time it takes to start a fire depends on the conditions and the materials to hand. In a warm, dry room with lots of straw and old paper a healthy blaze could be started in less than a turn. In a dank cave with a pile of sodden rags, the task could well be impossible.",
        Test = Characteristics.I.ToString(),
        Notes = "Source of flame required before Action can be attempted.",
        SuggestedModifiers = new()
        {
            { HeroCode.B, 1 },
            { HeroCode.D, 0 },
            { HeroCode.E, 0 },
            { HeroCode.W, 1 }
        }
    };

    public static RoleplayWarriorAction StunningEnemies => new()
    {
        Name = "Stunning Enemies",
        Description =
            "Sometimes, a Warrior might want to knock an opponent unconscious rather than kill him. This is likely when the Gamesmaster has made it clear one way or the other that this character holds the key to important information, or can perhaps be held to ransom. Maybe there is a bounty on his head over and above his gold value. There are many ways to convince the gold-hungry Warriors not to kill a Monster out of hand. This can be worked out as follows. Having declared that he wants his Warrior to stun his opponent, the player must roll to hit and determine damage as normal. If the Warrior succeeds and causes some Wounds make a test against his Weapon Skill. If the Weapon Skill test succeeds and the damage is enough to take the target down to 0 Wounds, it is successfully stunned (you don't deduct the Wounds caused as they are only temporary). The Monster remains stunned for at least 1 turn, but it can be longer depending upon the ease with which the Warrior made his Weapon Skill test, and how strong the Warrior is. If the Weapon Skill test succeeds but the damage is not enough to take the target down to 0 Wounds, the target is dazed and at -2 on his to hit rolls for 1 turn. You still don't deduct the Wounds caused as the Warrior was trying to stun, not kill. If the Weapon Skill test is a failure, the Warrior fails to stun at all, and makes a normal attack against his opponent, causing real Wounds as usual.",
        Test = Characteristics.WS.ToString(),
        Notes = "-",
        SuggestedModifiers = new()
        {
            { HeroCode.B, 0 },
            { HeroCode.D, 0 },
            { HeroCode.E, 0 },
            { HeroCode.W, 0 }
        }
    };

    public static RoleplayWarriorAction SwingOnRope => new()
    {
        Name = "Swing on Rope",
        Description =
            "If the opportunity presents itself, a Warrior might try to swing across a chasm, etc. on a rope. This requires a successful 'physical' Initiative test, modified by the distance of the swing. Failure indicates that perhaps the Warrior fails to let go of the rope at the far end of the swing, and comes flying back, or is left dangling over the chasm. In the most dire circumstances, the Warrior slips from the rope and crashes to his doom! A swing can be made at any time before, during or after a Warrior's movement and can cost him 1, 2 or 3 or more squares of Movement, depending on the obstacle's width and the generosity of the Gamesmaster.",
        Test = Characteristics.I.ToString(),
        Notes = "Action costs a number of squares equal to obstacle's width.",
        SuggestedModifiers = new()
        {
            { HeroCode.B, 1 },
            { HeroCode.D, -2 },
            { HeroCode.E, 0 },
            { HeroCode.W, -1 }
        }
    };

    public static RoleplayWarriorAction TakingCover => new()
    {
        Name = "Taking Cover",
        Description =
            "Warriors standing behind an up-ended table or other large object (or body) may want to use it as cover, getting perhaps +l Toughness or more from its protection. In combat a Warrior might be at 1 on all his attack dice rolls, and any Monsters attacking him might be at -1 on all their attack dice rolls too, so long as the cover is between them. At the Gamesmaster's discretion, if a Warrior hiding behind a table or other object of cover rolls a natural 1 on an attack, then perhaps he sticks his sword in the item (the table for example), and trips over it and falls flat on his face. It might take him the rest of the turn to get back up, and until then he is counted as Prone. Taking cover does not require a characteristic test.",
        Test = "-",
        Notes = "While hiding Warrior is at -1 to hit and -1 to be hit.",
        SuggestedModifiers = new()
    };

    public static RoleplayWarriorAction UnderstandSpeech => new()
    {
        Name = "Understand Speech",
        Description =
            "Sometimes a Warrior may try to pick out or comprehend the words spoken by strangers or Monsters, or at least to discern their approximate meaning. This requires a successful 'intellectual' Initiative test, modified by the volume and clarity of the words the Warrior is trying to understand. Failure might mean getting completely the wrong end of the stick, whilst success means the Warrior has some idea of what is going on. Understanding takes no time at all to complete.",
        Test = Characteristics.I.ToString(),
        Notes = "-",
        SuggestedModifiers = new()
        {
            { HeroCode.B, 0 },
            { HeroCode.D, 0 },
            { HeroCode.E, 0 },
            { HeroCode.W, 0 }
        }
    };

    public static RoleplayWarriorAction WaitInterrupt => new()
    {
        Name = "Wait/Interrupt",
        Description =
            "It is possible for a player to declare that he is going to try to act out of sequence by waiting for another Warrior to take his turn first, even if the other Warrior has a lower Initiative. A successful Initiative test indicates that the Warrior may wait until later in the Warriors' Phase than usual. Working the other way, a player might say that he really wants to go first, leaping in in front of the others. This is not usually advisable, as it will cause arguments amongst the players. However, sometimes you might be in the situation where the Dwarf player has whittled the Monster down to its last few Wounds in the last turn, and now he can see 'the gurly Elf' leaping in and dealing the coup de grace. In this situation he might say 'I want to go first!' If the Gamesmaster wants, he can resolve this with a curt 'No', or let both players roll a dice and add their respective Warrior's Initiative to the score - highest score goes first.",
        Test = Characteristics.I.ToString(),
        Notes = "-",
        SuggestedModifiers = new()
    };

    public static RoleplayWarriorAction WedgeDoorShutOpen => new()
    {
        Name = "Wedge Door Shut/Open",
        Description =
            "A Warrior can try to prop a door shut or open. This requires a suitable object to hand to wedge the door, such as an iron spike, a spare sword or dagger. A successful Strength test, modified by the size or weight of the door (plus any Monsters pushing against it from the other side), indicates that the door is jammed in position. Failure might indicate that the Monsters burst through, knocking the Warrior over, or that the item used to try and wedge the door is broken, and so on. Wedging a door takes a minimum of 1 turn",
        Test = Characteristics.S.ToString(),
        Notes = "Action used when shutting/opening door with no resistance",
        SuggestedModifiers = new()
        {
            { HeroCode.B, 1 },
            { HeroCode.D, 0 },
            { HeroCode.E, 0 },
            { HeroCode.W, 0 }
        }
    };


    public static IReadOnlyList<RoleplayWarriorAction> All => new List<RoleplayWarriorAction>
    {
        BargeAside,
        BluffingEnemies,
        ClimbOnShoulders,
        ClimbWall,
        Construction,
        Crawl,
        DisarmEnemy,
        DisarmTrap,
        DistractEnemy,
        Duck,
        FightDefensively,
        Hide,
        HoldDoorOpenClosed,
        Identify,
        ImproviseWeapon,
        Interrogate,
        Jump,
        KickOver,
        Leap,
        LiftTrapdoor,
        ListenAtDoor,
        LoosenTieBonds,
        MakeBandages,
        DifficultShot,
        MakeRope,
        MovingHeavyObjects,
        PickLock,
        PlayDead,
        Read,
        SearchObject,
        SearchingRooms,
        StartingFires,
        StunningEnemies,
        SwingOnRope,
        TakingCover,
        UnderstandSpeech,
        WaitInterrupt,
        WedgeDoorShutOpen
    };
}