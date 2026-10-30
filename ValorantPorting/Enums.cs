using System.ComponentModel;

namespace ValorantPorting;

public enum EInstallType
{
    [Description("Local")] Local,

    [Description("Valorant [Live]")] Live
}

public enum ERichPresenceAccess
{
    [Description("Always")] Always,

    [Description("Never")] Never
}

public enum EAssetType
{
    [Description("Characters")] Character,
    [Description("Weapons")] Weapon,
    [Description("Gunbuddies")] GunBuddy,
    [Description("Abilities")] Ability,
    [Description("Animations")] Animation, // must stay in tab order (tab index == enum value)
    [Description("Maps")] Map,
    [Description("Animation Presets")] Scene, // saved scenes (animation presets)
    [Description("Sounds")] Sound, // the game's sound effects and voice lines
    [Description("Mesh")] Mesh, // (no tab: its tab slot is an empty placeholder)
    [Description("Flexes")] Flex, // after the older ones, so saved presets keep their types
    [Description("Finishers")] Finisher
}

public enum ETreeItemType
{
    Folder,
    Asset
}