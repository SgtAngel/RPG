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
