using System;
using Microsoft.Xna.Framework;
using MonoGameLibrary.Generator;

namespace RPG.Tiles;

public class GeneratorTile(Vector2 axialPosition, int elevation, int moisture, int temperature, bool blocked = false) : Tile(axialPosition, elevation, moisture, temperature, blocked)
{

}