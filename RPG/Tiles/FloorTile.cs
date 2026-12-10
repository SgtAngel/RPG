using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using MonoGameLibrary.Generator;
using MonoGameLibrary.Graphics;

namespace RPG.Tiles;

public class FloorTile(Vector2 axialPosition, FloorTypes floorType, int elevation, int moisture, int temperature, bool blocked = false) : Tile(axialPosition, elevation, moisture, temperature, blocked)
{
    public FloorTypes FloorType { get; private set; } = floorType;
    public List<Actions> RestrictedActions { get; private set; } = floorType switch
    {
        FloorTypes.Grass => [Actions.Swim],
        FloorTypes.DeepWater => [Actions.Walk, Actions.Run, Actions.Ride, Actions.Jump],
        FloorTypes.ShallowWater => [Actions.Run, Actions.Jump],
        FloorTypes.Sand => [Actions.Swim],
        FloorTypes.Cobblestone => [Actions.Swim],
        FloorTypes.Rock => [Actions.Swim],
        FloorTypes.Lava => [Actions.Walk, Actions.Run, Actions.Ride, Actions.Jump],
        FloorTypes.Ice => [Actions.Run, Actions.Ride, Actions.Swim],
        FloorTypes.Snow => [Actions.Swim],
        FloorTypes.Swamp => [Actions.Run, Actions.Ride, Actions.Jump],
        FloorTypes.Dirt => [Actions.Swim],
        FloorTypes.Brick => [Actions.Swim],
        FloorTypes.Gravel => [Actions.Swim],
        FloorTypes.Tiles => [Actions.Swim, Actions.Ride],
        FloorTypes.WoodPlanks => [Actions.Swim],
        _ => throw new NotImplementedException($"RestrictedActions not implemented for '{floorType}'")
    };
    public int MovementCost { get; private set; } = floorType switch
    {
        FloorTypes.Grass => 10,
        FloorTypes.DeepWater => 30,
        FloorTypes.ShallowWater => 20,
        FloorTypes.Sand => 15,
        FloorTypes.Cobblestone => 9,
        FloorTypes.Rock => 11,
        FloorTypes.Lava => 30,
        FloorTypes.Ice => 15,
        FloorTypes.Snow => 20,
        FloorTypes.Swamp => 30,
        FloorTypes.Dirt => 10,
        FloorTypes.Brick => 9,
        FloorTypes.Gravel => 10,
        FloorTypes.Tiles => 9,
        FloorTypes.WoodPlanks => 9,
        _ => throw new NotImplementedException($"MovementCost not implemented for '{floorType}'")
    };
    public Sprite Occupant { get; private set; } = null;
}