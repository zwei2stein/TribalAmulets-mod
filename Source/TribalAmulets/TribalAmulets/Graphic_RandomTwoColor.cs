using UnityEngine;
using Verse;

namespace TribalAmulets
{
    // Vanilla Graphic_Random drops seccond color and logs red error
    public class Graphic_RandomTwoColor : Graphic_Random
    {
        public override Graphic GetColoredVersion(Shader newShader, Color newColor, Color newColorTwo)
        {
            return GraphicDatabase.Get<Graphic_RandomTwoColor>(path, newShader, drawSize, newColor, newColorTwo, data, maskPath);
        }
    }
}