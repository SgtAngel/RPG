using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using MonoGameLibrary.Generator;

namespace RPG.Tiles;

public class TerrainTile(Vector2 axialPosition, TerrainTypes TerrainType, int elevation, int moisture, int temperature, bool blocked = false) : Tile(axialPosition, elevation, moisture, temperature, blocked)
{
    public TerrainTypes TerrainType { get; private set; } = TerrainType;
    public List<JourneyActions> RestrictedActions { get; private set; } = TerrainType switch
    {
        TerrainTypes.Badlands => [JourneyActions.Sail],
        TerrainTypes.Desert => [JourneyActions.Sail],
        TerrainTypes.Forest => [JourneyActions.Ride, JourneyActions.Sail],
        TerrainTypes.Glacier => [JourneyActions.Ride, JourneyActions.Sail],
        TerrainTypes.Hills => [JourneyActions.Sail],
        TerrainTypes.Jungle => [JourneyActions.Ride, JourneyActions.Sail],
        TerrainTypes.Lake => [JourneyActions.March, JourneyActions.Ride, JourneyActions.Camp, JourneyActions.Charge],
        TerrainTypes.Marsh => [JourneyActions.Sail, JourneyActions.Ride],
        TerrainTypes.Mountains => [JourneyActions.Sail, JourneyActions.Ride],
        TerrainTypes.Oasis => [JourneyActions.Sail],
        TerrainTypes.Plains => [JourneyActions.Sail],
        TerrainTypes.Plateau => [JourneyActions.Sail],
        TerrainTypes.Savannah => [JourneyActions.Sail],
        TerrainTypes.Sea => [JourneyActions.March, JourneyActions.Ride, JourneyActions.Camp, JourneyActions.Charge],
        TerrainTypes.Steppes => [JourneyActions.Sail],
        TerrainTypes.Swamp => [JourneyActions.Sail, JourneyActions.Ride],
        TerrainTypes.Volcano => [JourneyActions.Ride, JourneyActions.Sail],
        _ => []
    };
    public int MovementCost { get; private set; } = TerrainType switch
    {
        TerrainTypes.Badlands => 15,
        TerrainTypes.Desert => 20,
        TerrainTypes.Forest => 20,
        TerrainTypes.Glacier => 30,
        TerrainTypes.Hills => 15,
        TerrainTypes.Jungle => 20,
        TerrainTypes.Lake => 20,
        TerrainTypes.Marsh => 25,
        TerrainTypes.Mountains => 30,
        TerrainTypes.Oasis => 10,
        TerrainTypes.Plains => 10,
        TerrainTypes.Plateau => 15,
        TerrainTypes.Savannah => 10,
        TerrainTypes.Sea => 30,
        TerrainTypes.Steppes => 10,
        TerrainTypes.Swamp => 30,
        TerrainTypes.Volcano => 20,
        _ => throw new NotImplementedException($"MovementCost not implemented for '{TerrainType}'")
    };
    public List<GroundTile> GroundTiles { get; private set; } = [];
}
