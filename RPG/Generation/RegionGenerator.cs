using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using MonoGameLibrary.Generator;
using RPG.Tiles;

namespace RPG.Generation;

public class RegionGenerator : GeneratorBase<RegionTypes, LandscapeTile>
{
    public static readonly RegionGenerator Instance = new();

    private static Dictionary<LandscapeTypes, int> AvailableLandscapes(RegionTypes regionType) => regionType switch
    {
        // RegionTypes.Badlands => new() { { LandscapeTypes.Badlands, 100 }, { LandscapeTypes.Plateau, 30 }, { LandscapeTypes.Desert, 20 }, { LandscapeTypes.Steppes, 20 }, { LandscapeTypes.Volcano, 10 }, { LandscapeTypes.Beach, 10 }, { LandscapeTypes.Sea, 5 } },
        // RegionTypes.Desert => [LandscapeTypes.Desert, LandscapeTypes.Badlands, LandscapeTypes.Beach, LandscapeTypes.Sea],
        // RegionTypes.Woodlands => [LandscapeTypes.Forest, LandscapeTypes.Hills, LandscapeTypes.Plains, LandscapeTypes.Swamp, LandscapeTypes.Marsh, LandscapeTypes.Jungle, LandscapeTypes.Lake, LandscapeTypes.Beach, LandscapeTypes.Sea],
        // RegionTypes.Highlands => [LandscapeTypes.Hills, LandscapeTypes.Mountains, LandscapeTypes.Plains, LandscapeTypes.Lake, LandscapeTypes.Sea, LandscapeTypes.Forest],
        // RegionTypes.Jungle => [LandscapeTypes.Jungle, LandscapeTypes.Forest, LandscapeTypes.Swamp, LandscapeTypes.Marsh, LandscapeTypes.Lake, LandscapeTypes.Beach, LandscapeTypes.Sea, LandscapeTypes.Plateau],
        // RegionTypes.Mountains => [LandscapeTypes.Mountains, LandscapeTypes.Hills, LandscapeTypes.Glacier, LandscapeTypes.Lake, LandscapeTypes.Forest, LandscapeTypes.Plateau, LandscapeTypes.Volcano],
        RegionTypes.Grasslands => new() { { LandscapeTypes.Plains, 100 }, { LandscapeTypes.Hills, 100 }, { LandscapeTypes.Forest, 50 }, { LandscapeTypes.Lake, 10 }, { LandscapeTypes.Marsh, 10 }, { LandscapeTypes.Steppes, 100 }, { LandscapeTypes.Beach, 5 }, { LandscapeTypes.Sea, 5 } },
        // RegionTypes.Savannah => [LandscapeTypes.Savannah, LandscapeTypes.Hills, LandscapeTypes.Jungle, LandscapeTypes.Lake, LandscapeTypes.Plateau, LandscapeTypes.Steppes, LandscapeTypes.Beach, LandscapeTypes.Sea],
        // RegionTypes.Sea => [LandscapeTypes.Beach, LandscapeTypes.Sea, LandscapeTypes.Volcano],
        // RegionTypes.Steppes => [LandscapeTypes.Steppes, LandscapeTypes.Plateau, LandscapeTypes.Savannah, LandscapeTypes.Beach, LandscapeTypes.Sea, LandscapeTypes.Volcano],
        // RegionTypes.Wetlands => [LandscapeTypes.Marsh, LandscapeTypes.Forest, LandscapeTypes.Jungle, LandscapeTypes.Lake, LandscapeTypes.Plains, LandscapeTypes.Beach, LandscapeTypes.Sea, LandscapeTypes.Swamp],
        // RegionTypes.Volcano => [LandscapeTypes.Badlands, LandscapeTypes.Desert, LandscapeTypes.Hills, LandscapeTypes.Mountains, LandscapeTypes.Plateau, LandscapeTypes.Volcano],
        _ => []
    };

    private static SortedDictionary<int, SortedDictionary<int, SortedDictionary<int, LandscapeTypes>>> ClimateMap { get; set; } = new(){
        { 0, new() {
            { 0, new() {
                { 0, LandscapeTypes.Sea }
            }},
            { 110, new() {
                {0, LandscapeTypes.Tundra },
                {127, LandscapeTypes.Icedesert}
            }},
            { 170, new(){
                {0, LandscapeTypes.Mountains}
            }}
        }},
        { 85, new() {
            { 0, new() {
                { 0, LandscapeTypes.Sea }
            }},
            { 109, new() {
                {0, LandscapeTypes.Beach },
            }},
            { 110, new() {
                {0, LandscapeTypes.Badlands },
                {85, LandscapeTypes.Plains},
                {127, LandscapeTypes.Swamp},
                {170, LandscapeTypes.Lake},
            }},
            { 168, new(){
                {0, LandscapeTypes.Badlands},
                {85, LandscapeTypes.Hills},
                {170, LandscapeTypes.Mountains}
            }},
            { 170, new(){
                {0, LandscapeTypes.Mountains}
            }}
        }},
        { 170, new() {
            { 0, new() {
                { 0, LandscapeTypes.Sea }
            }},
            { 110, new() {
                {0, LandscapeTypes.Desert },
                {85, LandscapeTypes.Savannah},
                {127, LandscapeTypes.Steppes},
                {170, LandscapeTypes.Jungle}
            }},
            { 170, new(){
                {0, LandscapeTypes.Mountains}
            }}
        }},
        { 240, new() {
            { 0, new() {
                { 0, LandscapeTypes.Sea }
            }},
            { 110, new() {
                {0, LandscapeTypes.Desert },
                {170, LandscapeTypes.Savannah},
            }},
            { 170, new(){
                {0, LandscapeTypes.Volcano}
            }}
        }}
    };

    private static LandscapeTypes GetLandscapeType(int temperature, int elevation, int moisture)
    {
        return ClimateMap.Last(t => t.Key <= temperature)
            .Value.Last(e => e.Key <= elevation)
            .Value.Last(m => m.Key <= moisture)
            .Value;
    }

    public override List<LandscapeTile> Generate(RegionTypes type, int size, Vector2 origin)
    {
        // var landscapes = AvailableLandscapes(type);
        // var cumulative = 0;
        // foreach (var landscape in landscapes)
        // {
        //     landscapes[landscape.Key] = cumulative;
        //     cumulative += landscape.Value;
        // }

        // var index = RandomInt(0, cumulative);
        // var landscapeType = landscapes.Last(landscape => landscape.Value <= index).Key;

        List<LandscapeTile> tiles = [];

        for (int r = size * -1; r < size; r++)
            for (int q = size * -1; q <= size; q++)
            {
                var position = Tile.ToOddR(q, r) + origin;
#pragma warning disable CA1416 // Validate platform compatibility
                int elevation = Math.Abs(HeightMap.GetPixel((int)position.X, (int)position.Y).R - 255);
                int moisture = Math.Abs(MoistureMap.GetPixel((int)position.X, (int)position.Y).R - 255);
                int temperature = Math.Abs(TemperatureMap.GetPixel((int)position.X, (int)position.Y).R - 255);
#pragma warning restore CA1416 // Validate platform compatibility

                tiles.Add(new LandscapeTile(Tile.ToAxial(position), GetLandscapeType(temperature, elevation, moisture), elevation, moisture, temperature));
            }

        return tiles;
    }
}
