using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using MonoGameLibrary.Generator;

namespace RPG.Tiles;

public class LandscapeTile(Vector2 axialPosition, LandscapeTypes landscapeType, int elevation, int moisture, int temperature, bool blocked = false) : Tile(axialPosition, elevation, moisture, temperature, blocked)
{
    public LandscapeTypes LandscapeType { get; private set; } = landscapeType;
    public List<JourneyActions> RestrictedActions { get; private set; } = landscapeType switch
    {
        LandscapeTypes.Badlands => [JourneyActions.Sail],
        LandscapeTypes.Desert => [JourneyActions.Sail],
        LandscapeTypes.Forest => [JourneyActions.Ride, JourneyActions.Sail],
        LandscapeTypes.Glacier => [JourneyActions.Ride, JourneyActions.Sail],
        LandscapeTypes.Hills => [JourneyActions.Sail],
        LandscapeTypes.Jungle => [JourneyActions.Ride, JourneyActions.Sail],
        LandscapeTypes.Lake => [JourneyActions.March, JourneyActions.Ride, JourneyActions.Camp, JourneyActions.Charge],
        LandscapeTypes.Marsh => [JourneyActions.Sail, JourneyActions.Ride],
        LandscapeTypes.Mountains => [JourneyActions.Sail, JourneyActions.Ride],
        LandscapeTypes.Plains => [JourneyActions.Sail],
        LandscapeTypes.Plateau => [JourneyActions.Sail],
        LandscapeTypes.Savannah => [JourneyActions.Sail],
        LandscapeTypes.Sea => [JourneyActions.March, JourneyActions.Ride, JourneyActions.Camp, JourneyActions.Charge],
        LandscapeTypes.Steppes => [JourneyActions.Sail],
        LandscapeTypes.Swamp => [JourneyActions.Sail, JourneyActions.Ride],
        LandscapeTypes.Volcano => [JourneyActions.Ride, JourneyActions.Sail],
        _ => []
    };
    public int MovementCost { get; private set; } = landscapeType switch
    {
        LandscapeTypes.Badlands => 15,
        LandscapeTypes.Beach => 15,
        LandscapeTypes.Desert => 20,
        LandscapeTypes.Forest => 20,
        LandscapeTypes.Glacier => 30,
        LandscapeTypes.Hills => 15,
        LandscapeTypes.Jungle => 20,
        LandscapeTypes.Lake => 20,
        LandscapeTypes.Marsh => 25,
        LandscapeTypes.Mountains => 30,
        LandscapeTypes.Plains => 10,
        LandscapeTypes.Plateau => 15,
        LandscapeTypes.Savannah => 10,
        LandscapeTypes.Sea => 30,
        LandscapeTypes.Steppes => 10,
        LandscapeTypes.Swamp => 30,
        LandscapeTypes.Volcano => 20,
        LandscapeTypes.Icedesert => 20,
        LandscapeTypes.ShallowWater => 30,
        LandscapeTypes.Tundra => 20,
        _ => throw new NotImplementedException($"MovementCost not implemented for '{landscapeType}'")
    };
    public List<TerrainTile> AreaTiles { get; private set; } = [];
}
