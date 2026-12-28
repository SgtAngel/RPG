using System;
using System.IO;
using Microsoft.Xna.Framework;
using MonoGameLibrary;
using RPG.Generation;
using RPG.Scenes;
using static MonoGameLibrary.Generator.NoiseGenerator;

namespace RPG;

public class RPG : Core
{
    private readonly string PathToHeightMap = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "height_map.png");
    private readonly string PathToMoistMap = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "moisture_map.png");
    private readonly string PathToTemperatureMap = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "temperature_map.png");

    public static readonly int WorldSize = 3125;
    public int seed = 3456;

    private GameScene GameScene { get; set; }

    public RPG() : base("RPG", WorldSize / 2, WorldSize / 2, false)
    {
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        // TODO: Add your initialization logic here

        GameScene = new(this);
        base.Initialize();
        GameScene.Initialize();
    }

    protected override void LoadContent()
    {
        // TODO: use this.Content to load your game content here

        if (!File.Exists(PathToHeightMap))
        {
            PerlinNoise noise = new(seed);
            noise.GenerateNoiseImage(
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "height_map"),
                width: WorldSize,
                height: WorldSize,
                scale: 700,
                octaves: 8,
                persistence: 0.5
            );
        }

        if (!File.Exists(PathToMoistMap))
        {
            PerlinNoise noise = new(seed - 11 | 7);
            noise.GenerateNoiseImage(
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "moisture_map"),
                width: WorldSize,
                height: WorldSize,
                scale: 375,
                octaves: 6,
                persistence: 0.6
            );
        }

        if (!File.Exists(PathToTemperatureMap))
        {
            PerlinNoise noise = new(seed - 23 | 17);
            noise.GenerateNoiseImage(
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "temperature_map"),
                width: WorldSize,
                height: WorldSize,
                scale: 1234,
                octaves: 13,
                persistence: 0.8
            );
        }

        RegionGenerator.Initialize(
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "height_map.png"),
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "moisture_map.png"),
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "temperature_map.png")
        );

        GameScene.Tiles = RegionGenerator.Instance.Generate(Tiles.RegionTypes.Grasslands, 100, new Vector2(WorldSize / 2, WorldSize / 2));

        ChangeScene(GameScene);
    }
}
