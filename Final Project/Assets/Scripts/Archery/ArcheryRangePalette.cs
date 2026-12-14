using UnityEngine;

public static class ArcheryRangePalette
{
    public static readonly Color Timber = Hex("805638");
    public static readonly Color HoneyWood = Hex("B5804D");
    public static readonly Color Canvas = Hex("D8C7A2");
    public static readonly Color Moss = Hex("3D5946");
    public static readonly Color DarkMetal = Hex("28332F");
    public static readonly Color BrickRed = Hex("A64838");
    public static readonly Color TargetBlue = Hex("4D7591");
    public static readonly Color Gold = Hex("E7B850");
    public static readonly Color Ink = Hex("17231F");
    public static readonly Color Paper = Hex("F2E8D3");
    public static readonly Color SoftText = Hex("C6D0C1");

    private static Color Hex(string value)
    {
        ColorUtility.TryParseHtmlString("#" + value, out Color color);
        return color;
    }
}
