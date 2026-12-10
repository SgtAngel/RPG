using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using MonoGameLibrary.Generator;

namespace RPG.Tiles;

public class RegionTile(Vector2 axialPosition, RegionTypes regionType, int elevation, int moisture, int temperature, bool blocked = false) : Tile(axialPosition, elevation, moisture, temperature, blocked)
{
    public RegionTypes RegionType { get; private set; } = regionType;
    public List<JourneyActions> RestrictedActions { get; private set; } = regionType switch
    {
        RegionTypes.Badlands => [JourneyActions.Sail],
        RegionTypes.Desert => [JourneyActions.Sail],
        RegionTypes.Woodlands => [JourneyActions.Sail],
        RegionTypes.Highlands => [JourneyActions.Sail],
        RegionTypes.Jungle => [JourneyActions.Sail],
        RegionTypes.Mountains => [JourneyActions.Sail, JourneyActions.Ride],
        RegionTypes.Grasslands => [JourneyActions.Sail],
        RegionTypes.Savannah => [JourneyActions.Sail],
        RegionTypes.Sea => [JourneyActions.March, JourneyActions.Ride, JourneyActions.Camp, JourneyActions.Charge],
        RegionTypes.Steppes => [JourneyActions.Sail],
        RegionTypes.Wetlands => [JourneyActions.Sail, JourneyActions.Ride],
        RegionTypes.Volcano => [JourneyActions.Sail],
        _ => []
    };
    public int MovementCost { get; private set; } = regionType switch
    {
        RegionTypes.Badlands => 15,
        RegionTypes.Desert => 20,
        RegionTypes.Woodlands => 20,
        RegionTypes.Highlands => 15,
        RegionTypes.Jungle => 20,
        RegionTypes.Mountains => 30,
        RegionTypes.Grasslands => 10,
        RegionTypes.Savannah => 10,
        RegionTypes.Sea => 30,
        RegionTypes.Steppes => 10,
        RegionTypes.Wetlands => 30,
        RegionTypes.Volcano => 20,
        _ => throw new NotImplementedException($"MovementCost not implemented for '{regionType}'")
    };
    public List<TerrainTile> TerrainTiles { get; private set; } = [];
}
