using System;
using System.Threading;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGameLibrary;

namespace RPG.UI;

public class Panel
{
    private Rectangle Rectangle;

    private static Texture2D Pixel;

    public string Title { get; private set; }

    public string InfoText { get; private set; }

    public Panel(Rectangle rectangle, string title = "", string infoText = "")
    {
        Rectangle = rectangle;
        SetTitle(title);
        SetInfoText(infoText);
    }

    public void Initialize()
    {
        if (Pixel == null)
        {
            Pixel = new(Core.GraphicsDevice, 1, 1);
            Pixel.SetData([Color.White]);
        }
    }

    public void Move(Point position)
    {
        Rectangle.Location = position;
    }

    public void SetTitle(string title)
    {
        Title = title;
        Console.WriteLine($"Title: {Title}");
    }

    public void SetInfoText(string infoText)
    {
        InfoText = infoText;
        Console.WriteLine($"InfoText: {InfoText}");
    }

    public void Update(GameTime gameTime)
    {

    }

    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(Pixel, Rectangle, Color.Gray);
        // TODO: Need Spritefont for this
        // spriteBatch.DrawString();
    }
}
