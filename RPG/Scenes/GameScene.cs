using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGameLibrary;
using MonoGameLibrary.Generator;
using MonoGameLibrary.Graphics;
using MonoGameLibrary.Scenes;
using RPG.Tiles;

namespace RPG.Scenes;

public class GameScene : Scene
{
    private Texture2D Texture { get; set; }
    private TextureAtlas TextureAtlas { get; set; }
    public IReadOnlyList<Tile> Tiles { get; set; }
    public float Scale { get; set; } = 0.5f;
    private int tileSize = 0;
    public int TileSize
    {
        get => tileSize;
        set
        {
            tileSize = value;
            TileSizeDouble = value * 2;
            TileSizeHalf = (int)(value * 0.5);
        }
    }
    private int TileSizeDouble { get; set; }
    private int TileSizeHalf { get; set; }
    private int XCullingMin { get; set; }
    private int XCullingMax { get; set; }
    private int YCullingMin { get; set; }
    private int YCullingMax { get; set; }
    private float ScrollSpeed { get; set; } = 2f;
    private readonly Dictionary<LandscapeTypes, string> RegionNames = [];

    /* 
     * ###############################
     * # NOTE: Center Camera for now #
     * ###############################
     */
    private Vector2 CameraPosition { get; set; }

    public GameScene()
    {
        TileSize = 32;
        XCullingMin = -(int)(TileSizeDouble * Scale);
        XCullingMax = (int)(TileSizeDouble * Scale) + Core.Graphics.PreferredBackBufferWidth;
        YCullingMin = -(int)(TileSizeDouble * Scale);
        YCullingMax = (int)(TileSizeDouble * Scale) + Core.Graphics.PreferredBackBufferHeight;
    }

    public new void Initialize()
    {
        Texture = new(Core.GraphicsDevice, 1, 1);
        Texture.SetData([Color.White]);
        CameraPosition = new(RPG.WorldSize * 0.5f - (Core.Graphics.PreferredBackBufferWidth / TileSize / Scale / 2), RPG.WorldSize * 0.5f - (Core.Graphics.PreferredBackBufferHeight / TileSize / Scale / 2));
    }

    public override void LoadContent()
    {
        TextureAtlas = TextureAtlas.FromFile(Content, "graphics/tiles/atlas-definition.xml");
        RegionNames.Add(LandscapeTypes.Plains, "grass");
        RegionNames.Add(LandscapeTypes.Hills, "dry-grass");
        RegionNames.Add(LandscapeTypes.Steppes, "dry-grass");
        RegionNames.Add(LandscapeTypes.Desert, "sand");
        RegionNames.Add(LandscapeTypes.Badlands, "badland");
        RegionNames.Add(LandscapeTypes.Savannah, "badland");
        RegionNames.Add(LandscapeTypes.Sea, "water");
        RegionNames.Add(LandscapeTypes.Lake, "water");
        RegionNames.Add(LandscapeTypes.Tundra, "earth");
        RegionNames.Add(LandscapeTypes.Mountains, "rock");
        RegionNames.Add(LandscapeTypes.Icedesert, "snow");
        RegionNames.Add(LandscapeTypes.Volcano, "volcano");
        RegionNames.Add(LandscapeTypes.Swamp, "swamp");
    }

    public override void Update(GameTime gameTime)
    {
        if (Core.Input.Keyboard.IsKeyDown(Keys.Down))
            CameraPosition += new Vector2(0, ScrollSpeed);
        if (Core.Input.Keyboard.IsKeyDown(Keys.Up))
            CameraPosition += new Vector2(0, -ScrollSpeed);
        if (Core.Input.Keyboard.IsKeyDown(Keys.Left))
            CameraPosition += new Vector2(-ScrollSpeed, 0);
        if (Core.Input.Keyboard.IsKeyDown(Keys.Right))
            CameraPosition += new Vector2(ScrollSpeed, 0);

        if (Core.Input.Mouse.ScrollWheelDelta > 0)
            Scale = Math.Min(Scale + 0.1f, 2);
        else if (Core.Input.Mouse.ScrollWheelDelta < 0)
            Scale = Math.Max(Scale - 0.1f, 0.1f);
    }

    public override void Draw(GameTime gameTime)
    {
        Core.GraphicsDevice.Clear(Color.Black);
        Core.SpriteBatch.Begin();
        foreach (LandscapeTile tile in Tiles.Cast<LandscapeTile>())
        {
            var scaledPosition = tile.OddRPosition;
            scaledPosition -= CameraPosition;
            scaledPosition *= Scale * TileSize;
            scaledPosition.Y *= 0.75f;
            if (((int)tile.OddRPosition.Y & 1) == 1)
            {
                scaledPosition.X += TileSizeHalf * Scale;
            }

            if (scaledPosition.X < XCullingMin
                || scaledPosition.Y < YCullingMin
                || scaledPosition.X > XCullingMax
                || scaledPosition.Y > YCullingMax)
                continue;
            TextureAtlas.GetRegion(RegionNames[tile.LandscapeType]).Draw(Core.SpriteBatch, scaledPosition, Color.White, 0f, Vector2.Zero, Scale, SpriteEffects.None, 0f);
        }
        Core.SpriteBatch.End();
    }
}
