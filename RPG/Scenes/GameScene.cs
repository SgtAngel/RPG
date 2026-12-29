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
using RPG.UI;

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
    private float ScrollSpeed { get; set; } = 1f;
    private float CurrentScrollX { get; set; } = 0f;
    private float CurrentScrollY { get; set; } = 0f;
    private readonly Dictionary<LandscapeTypes, string> RegionNames = [];

    /* 
     * ###############################
     * # NOTE: Center Camera for now #
     * ###############################
     */
    private Rectangle Camera;

    private Game Game { get; set; }

    private Panel InfoPanel { get; set; }

    public GameScene(Game game)
    {
        Game = game;
        TileSize = 32;
        int scaledCulling = (int)Math.Max(TileSizeDouble * Scale, TileSizeDouble);
        XCullingMin = -scaledCulling;
        XCullingMax = scaledCulling + Core.Graphics.PreferredBackBufferWidth;
        YCullingMin = -scaledCulling;
        YCullingMax = scaledCulling + Core.Graphics.PreferredBackBufferHeight;
        InfoPanel = new(new(20, 20, 200, 200), "Info Panel");
    }

    public new void Initialize()
    {
        Texture = new(Core.GraphicsDevice, 1, 1);
        Texture.SetData([Color.White]);
        Camera = new(new((int)(RPG.WorldSize * 0.5), (int)(RPG.WorldSize * 0.5)), AdjustCameraSize());
        InfoPanel.Initialize();
    }

    public override void LoadContent()
    {
        TextureAtlas = TextureAtlas.FromFile(Content, "graphics/tiles/atlas-definition.xml");
        RegionNames.Add(LandscapeTypes.Plains, "grass");
        RegionNames.Add(LandscapeTypes.Hills, "dry-grass");
        RegionNames.Add(LandscapeTypes.Steppes, "dry-grass");
        RegionNames.Add(LandscapeTypes.Beach, "sand");
        RegionNames.Add(LandscapeTypes.Desert, "sand");
        RegionNames.Add(LandscapeTypes.Badlands, "badland");
        RegionNames.Add(LandscapeTypes.Savannah, "badland");
        RegionNames.Add(LandscapeTypes.Sea, "water");
        RegionNames.Add(LandscapeTypes.Lake, "water");
        RegionNames.Add(LandscapeTypes.ShallowWater, "shallow-water");
        RegionNames.Add(LandscapeTypes.Tundra, "earth");
        RegionNames.Add(LandscapeTypes.Mountains, "rock");
        RegionNames.Add(LandscapeTypes.Icedesert, "snow");
        RegionNames.Add(LandscapeTypes.Volcano, "volcano");
        RegionNames.Add(LandscapeTypes.Swamp, "swamp");
    }

    public override void Update(GameTime gameTime)
    {
        if (Core.Input.GamePads.Any(gp => gp.IsButtonDown(Buttons.Back)))
            Game.Exit();
        ProcessScroll();
        ProcessZoom();
        InfoPanel.Update(gameTime);
    }

    public override void Draw(GameTime gameTime)
    {
        Core.GraphicsDevice.Clear(Color.Black);
        Core.SpriteBatch.Begin();
        foreach (LandscapeTile tile in Tiles.Cast<LandscapeTile>())
        {
            var scaledPosition = tile.OddRPosition;
            scaledPosition -= Camera.Location.ToVector2();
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
        InfoPanel.Draw(Core.SpriteBatch);
        Core.SpriteBatch.End();
    }

    private Point AdjustCameraSize() => new((int)(Core.Graphics.PreferredBackBufferWidth / TileSize / Scale), (int)(Core.Graphics.PreferredBackBufferHeight / TileSize / Scale));

    private void ProcessScroll()
    {
        var updated = false;
        if (Core.Input.Keyboard.IsKeyDown(Keys.Down))
            CurrentScrollY += ScrollSpeed;
        else if (Core.Input.GamePads.Any(gp => gp.IsButtonDown(Buttons.LeftThumbstickDown)))
            CurrentScrollY += ScrollSpeed * -Core.Input.GamePads.Sum(gp => gp.LeftThumbStick.Y);

        if (Core.Input.Keyboard.IsKeyDown(Keys.Up))
            CurrentScrollY -= ScrollSpeed;
        else if (Core.Input.GamePads.Any(gp => gp.IsButtonDown(Buttons.LeftThumbstickUp)))
            CurrentScrollY += ScrollSpeed * -Core.Input.GamePads.Sum(gp => gp.LeftThumbStick.Y);

        if (Math.Abs(CurrentScrollY) >= 1)
        {
            int tmp = (int)CurrentScrollY;
            Camera.Y += tmp;
            CurrentScrollY -= tmp;
            updated |= true;
        }

        if (Core.Input.Keyboard.IsKeyDown(Keys.Left))
            CurrentScrollX -= ScrollSpeed;
        else if (Core.Input.GamePads.Any(gp => gp.IsButtonDown(Buttons.LeftThumbstickLeft)))
            CurrentScrollX += ScrollSpeed * Core.Input.GamePads.Sum(gp => gp.LeftThumbStick.X);

        if (Core.Input.Keyboard.IsKeyDown(Keys.Right))
            CurrentScrollX += ScrollSpeed;
        else if (Core.Input.GamePads.Any(gp => gp.IsButtonDown(Buttons.LeftThumbstickRight)))
            CurrentScrollX += ScrollSpeed * Core.Input.GamePads.Sum(gp => gp.LeftThumbStick.X);

        if (Math.Abs(CurrentScrollX) >= 1)
        {
            int tmp = (int)CurrentScrollX;
            Camera.X += tmp;
            CurrentScrollX -= tmp;
            updated |= true;
        }

        if (updated)
            UpdateInfoPanel();
    }

    private void ProcessZoom()
    {
        if (Core.Input.Mouse.ScrollWheelDelta == 0
         && !Core.Input.GamePads.Any(gp => gp.IsButtonDown(Buttons.LeftTrigger)) && !Core.Input.GamePads.Any(gp => gp.IsButtonDown(Buttons.RightTrigger)))
            return;

        var cameraCenter = Camera.Center;
        var scale = Scale;
        if (Core.Input.Mouse.ScrollWheelDelta > 0)
            scale = Math.Min(scale + 0.1f, 2);
        else if (Core.Input.Mouse.ScrollWheelDelta < 0)
            scale = Math.Max(scale - 0.1f, 0.1f);
        else if (Core.Input.GamePads.Any(gp => gp.IsButtonDown(Buttons.RightTrigger)))
            scale = Math.Min(scale + 0.01f, 2);
        else if (Core.Input.GamePads.Any(gp => gp.IsButtonDown(Buttons.LeftTrigger)))
            scale = Math.Max(scale - 0.01f, 0.1f);

        if (scale != Scale)
        {
            Scale = scale;
            Camera.Size = AdjustCameraSize();
            Camera.Location = new(cameraCenter.X - (int)(Camera.Size.X * 0.5), cameraCenter.Y - (int)(Camera.Size.Y * 0.5));
            UpdateInfoPanel();
        }
    }

    private void UpdateInfoPanel()
    {
        InfoPanel.SetInfoText(Camera.ToString());
    }
}
