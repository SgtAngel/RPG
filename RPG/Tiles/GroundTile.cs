using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using MonoGameLibrary.Generator;

namespace RPG.Tiles;

public class GroundTile(Vector2 axialPosition, GroundTypes groundType, int elevation, int moisture, int temperature, bool blocked = false) : Tile(axialPosition, elevation, moisture, temperature, blocked)
{
    public GroundTypes GroundType { get; private set; } = groundType;
    public List<GroupActions> RestrictedActions { get; private set; } = groundType switch
    {
        GroundTypes.Grass => [GroupActions.Swim],
        GroundTypes.DeepWater => [GroupActions.Walk, GroupActions.Run, GroupActions.Ride, GroupActions.Jump],
        GroundTypes.ShallowWater => [GroupActions.Run, GroupActions.Jump],
        GroundTypes.Mud => [GroupActions.Run, GroupActions.Swim],
        GroundTypes.Sand => [GroupActions.Swim],
        GroundTypes.Cobblestone => [GroupActions.Swim],
        GroundTypes.Rock => [GroupActions.Swim],
        GroundTypes.Lake => [GroupActions.Walk, GroupActions.Run, GroupActions.Ride, GroupActions.Jump],
        GroundTypes.Lava => [GroupActions.Walk, GroupActions.Run, GroupActions.Ride, GroupActions.Jump],
        GroundTypes.Ice => [GroupActions.Run, GroupActions.Ride, GroupActions.Swim],
        GroundTypes.Sea => [GroupActions.Walk, GroupActions.Run, GroupActions.Ride, GroupActions.Jump],
        GroundTypes.Snow => [GroupActions.Swim],
        GroundTypes.Swamp => [GroupActions.Run, GroupActions.Ride, GroupActions.Jump],
        GroundTypes.Dirt => [GroupActions.Swim],
        GroundTypes.Brick => [GroupActions.Swim],
        GroundTypes.Gravel => [GroupActions.Swim],
        GroundTypes.Tiles => [GroupActions.Swim, GroupActions.Ride],
        GroundTypes.WoodPlanks => [GroupActions.Swim],
        _ => throw new NotImplementedException($"RestrictedActions not implemented for '{groundType}'")
    };
    public int MovementCost { get; private set; } = groundType switch
    {
        GroundTypes.Grass => 10,
        GroundTypes.DeepWater => 30,
        GroundTypes.ShallowWater => 20,
        GroundTypes.Mud => 20,
        GroundTypes.Sand => 15,
        GroundTypes.Cobblestone => 9,
        GroundTypes.Rock => 11,
        GroundTypes.Lake => 10,
        GroundTypes.Lava => 30,
        GroundTypes.Ice => 15,
        GroundTypes.Sea => 30,
        GroundTypes.Snow => 20,
        GroundTypes.Swamp => 30,
        GroundTypes.Dirt => 10,
        GroundTypes.Brick => 9,
        GroundTypes.Gravel => 10,
        GroundTypes.Tiles => 9,
        GroundTypes.WoodPlanks => 9,
        _ => throw new NotImplementedException($"MovementCost not implemented for '{groundType}'")
    };
    public List<FloorTile> FloorTiles { get; private set; } = [];
}
