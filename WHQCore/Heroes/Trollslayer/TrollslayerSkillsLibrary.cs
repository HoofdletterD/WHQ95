using WHQCore.Models;

namespace WHQCore.Heroes.Trollslayer;

public static class TrollslayerSkillsLibrary
{
    public static Skill Slayer = new(
        "Slayer",
        "Exploit a Monster's weakness with devastating precision.",
        "Years of hunting monsters have taught the Trollslayer exactly where to strike to inflict maximum damage.",
        "In addition to any other skills that they may have, all Trollslayers are able to identify weak spots in any Monster's defence and strike them with almost unerring accuracy. Whenever a Trollslayer hits with a natural 6, his Strength is modified to the following value when determining damage for that blow. In addition, the Monster may not use its Ignore Blow or Ignore Pain abilities, if it has them, against this blow. Slayers modify their strength with 6. Trollslayer with 7, Giantslayer with 8, Dragonslayer with 9, and Daemonslayer add 10.",
        categories: ["Combat", "Buff"],
        value: "Default",
        imagePath: "images/skills/Slayer.png"
    );

    public static Skill BruteStrength = new(
        "Brute Strength",
        "Shove an enemy away",
        "With a mighty shove, you push enemies out of the way into unfavourable positions, before continuing your relentless assault.",
        "This skill allows the Trollslayer to attempt to shove a Monster out of his way. Roll 1D6 and add your Warrior's Strength. If the total Is less than or equal to the Monster's Strength it is too big to move and your Warrior fails. If the total is greater than the Monster's Strength it is pushed back into any one of the three squares behind it that is unoccupied (your choice). Having pushed his foe back, your Warrior may now make his normal attacks.",
        categories: ["Combat", "Buff"],
        value: "2",
        imagePath: "images/skills/BruteStrength_icon.png"
    );

    public static Skill Berserk = new(
    "Berserk",
    "Enter a deadly berserk rage during Combat.",
    "Consumed by battle-lust, the Trollslayer hurls himself into Combat with reckless abandon, seeking a glorious death amongst his foes.",
    "Each turn, before Combat, the Trollslayer may try to go berserk. Roll 1D6, adding +1 for each Monster he has killed during this Combat. On an unmodified roll of 1 he is so mad he attacks any Warriors in adjacent squares- each takes 1 Wound, with no modifiers for Toughness or armour. On a modified score of the value in the table below he becomes berserk for the rest of the Combat. While berserk, he gets +1 Attacks. Trollslayer 6+ Giantslayer 5+ Dragonslayer 4+ Daemonslayer 4+",
    categories: ["Combat", "Buff"],
    value: "3",
    imagePath: "images/skills/Berserk.png"
);

    public static Skill ReactionStrike = new(
        "Reaction Strike",
        "Attack a Monster the moment it appears.",
        "Years of battling horrors have sharpened the Trollslayer's instincts to a razor's edge, allowing him to strike before others can react.",
        "This skill allows the Trollslayer to make one immediate attack on a single Monster as soon as it is placed on the board next to him. If there is more than one eligible target you may choose which your Warrior attacks. The attack is in addition to any attacks that he would make in normal Combat. Because this skill is an instinctive reaction to being ambushed, your Warrior cannot make a death-blow with this attack and is not subject to any Psychology effects caused by the target.",
        categories: ["Combat"],
        value: "4",
        imagePath: "images/skills/ReactionStrike.png"
    );

    public static Skill Frenzy = new(
        "Frenzy",
        "Attempt to enter a state of uncontrollable rage.",
        "By summoning every ounce of hatred and determination, the Trollslayer may become a whirlwind of destruction for a brief moment.",
        "Each turn, before Combat, the Trollslayer may attempt to become frenzied and enter a state of utter rage for 1 turn. Roll 1D6 on the following table. A Trollslayer is at -1 to the roll, a Trollslayer at +0, a Dragonslayer and a Daemonslayer at +1. A natural roll of 1 always fails. 1 Your Warrior loses his senses completely. Instead of attacking a Monster this turn, he attempts to injure himself. He suffers the effect of 1 automatic hit upon himself, resolved just as if he had hit a Monster, including any of his weapon's special abilities and any skills that he has declared he is using 2-4 Your Warrior fails to work himself into a frenzy, and is left feeling morose and grumpy. With a wistful sigh, he pulls himself together and fights as normal this turn. 5-6 Your Warrior gets double his normal number of Attacks this turn.",
        categories: ["Combat", "Buff"],
        value: "5",
        imagePath: "images/skills/Frenzy.png"
    );

    public static Skill IgnoreFear = new(
        "Ignore Fear",
        "Resist the effects of Fear and Terror.",
        "A Trollslayer dreams of facing monstrous foes, making fear an almost welcome companion on the battlefield.",
        "Your Warrior is largely unaffected by Fear and Terror. His ultimate wish is to die fighting a terrible Monster, so he is often quite cheerful about the prospect of fighting such a beast. Your Warrior has the following modifiers to any Fear and Terror rolls: Trollslayer +1 +1. Giantslayer +2 +1. Dragonslayer +2 +2. Daemonslayer +3 +2.",
        categories: ["Defence", "Passive"],
        value: "6",
        imagePath: "images/skills/IgnoreFear.png"
    );

    public static Skill LessenBlow = new(
        "Lessen Blow",
        "Reduce the Wounds caused by incoming attacks.",
        "The Trollslayer shrugs off injuries that would cripple lesser warriors, enduring pain through sheer determination.",
        "Your Warrior has such a high pain threshold that even the hardest blows have less effect on him than on other Warriors. Every time your Warrior is hit subtract the number indicated on the table below from the number of Wounds caused (in addition to subtracting his Toughness, if applicable). Trollslayer: -2 Wounds. Giantslayer: -3 Wounds Dragonslayer: -4 Wounds Daemonslayer: -5 Wounds",
        categories: ["Defence", "Passive"],
        value: "7",
        imagePath: "images/skills/LessenBlow.png"
    );

    public static Skill Ambidextrous = new(
        "Ambidextrous",
        "Fight effectively with an axe in each hand.",
        "The Trollslayer's mastery of battle allows him to wield two axes with deadly precision and speed.",
        "Your Warrior may now fight with two single-handed axes at the same time. Whilst doing so, he gains the following number of extra attacks each turn, according to his Battle-level. If the weapons differ in the amount of damage they do, you must nominate which the Dwarf is using for each attack. Trollslayer +1 Attack Giantslayer +1 Attack Dragonslayer +2 Attacks Daemonslayer +3 Attacks",
        categories: ["Combat", "Buff"],
        value: "8",
        imagePath: "images/skills/Ambidextrous.png"
    );

    public static Skill IgnoreBlow = new(
        "Ignore Blow",
        "Completely ignore some incoming attacks.",
        "Whether through stubbornness or madness, the Trollslayer simply refuses to acknowledge certain injuries.",
        "The Trollslayer has such a high pain threshold that he simply doesn't feel some blows at all. Each turn your Warrior may try to ignore as many blows as he has Attacks. Roll 1D6 for each incoming Attack he is trying to ignore. On a score equal to or greater the value listed in the table below he may completely ignore any damage caused by that blow. Trollslayer 6+ Giantslayer 5+ Dragonslayer 5+ Daemonslayer 4+",
        categories: ["Defence", "Passive"],
        value: "9",
        imagePath: "images/skills/IgnoreBlow.png"
    );

    public static Skill MightyBlow = new(
        "Mighty Blow",
        "Sacrifice attacks to inflict devastating damage.",
        "Every swing is delivered with overwhelming force, capable of smashing through even the toughest opponents.",
        "This skill allows the Trollslayer to increase the Strength of his blows by trading the number of Attacks he makes. For each Attack your Warrior gives up, he may roll an extra 1D6 Wounds on one of his remaining Attacks. You must declare that your Warrior is using this skill before rolling his to hit dice. This skill may be used once per turn.",
        categories: ["Combat"],
        value: "10",
        imagePath: "images/skills/MightyBlow.png"
    );

    public static Skill Deathsong = new(
        "Deathsong",
        "Fight on even after suffering mortal wounds.",
        "The grim battle hymn of a dying Slayer echoes across the battlefield as he continues to fight beyond all reason.",
        "This skill allows the Trollslayer to survive below zero Wounds by drawing on his inner reserves of Strength and Willpower. As soon as your Warrior is knocked to zero Wounds or below he begins to sing a fearful, grim battledirge - his deathsong. Rather than falling down unconscious, your Warrior remains standing and can continue to fight. Place him on 1 Wound. Each time your Warrior is hit while singing his deathsong roll 1D6. On a score of 1, 2, 3 or 4 the blow has its normal effect: taking your Warrior below 0 Wounds and into unconsciousness. On a score of 5 or 6 he ignores the blow's effects, remains standing and on 1 Wound. Your Warrior continues to sing his deathsong and remain on 1 Wound until he is healed in the normal manner.",
        categories: ["Defence", "Passive"],
        value: "11",
        imagePath: "images/skills/Deathsong.png"
    );

    public static Skill BloodFever = new(
        "Blood Fever",
        "Chain attacks from one slain enemy to the next.",
        "Driven by an uncontrollable thirst for battle, the Trollslayer surges from foe to foe in a relentless killing spree.",
        "This skill allows the Trollslayer to trade in all of his Attacks each turn for a single blood-fever attack. Make an Attack as normal. If you hit the target and kill it with that one blow, your Warrior can step forward one square and, if this takes him into contact with another Monster, he may make another Attack. This process continues until your Warrior fails to kill his opponent. This skill may be used once per turn",
        categories: ["Combat"],
        value: "12",
        imagePath: "images/skills/BloodFever.png"
    );

    public static IReadOnlyList<Skill> All => new[]
    {
        Slayer,
        BruteStrength,
        Berserk,
        ReactionStrike,
        Frenzy,
        IgnoreFear,
        LessenBlow,
        Ambidextrous,
        IgnoreBlow,
        MightyBlow,
        Deathsong,
        BloodFever
    };

    public static Skill? GetSkillByValue(string value)
    {
        return All.FirstOrDefault(s => s.Value == value);
    }
}