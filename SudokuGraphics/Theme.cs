using Microsoft.Xna.Framework;

namespace SudokuGraphics
{
    public static class Theme
    {
        public static readonly Color Background = new Color(125, 125, 125);
        public static readonly Color ScreenAccent = Color.DeepPink;
        public static readonly Color HighlightColor = Color.DodgerBlue;
        public static readonly Color InvalidColor = Color.Red;
        public static readonly Color ButtonPrimary = Color.RoyalBlue;
        public static readonly Color ButtonSecondary = Color.DimGray;
        public static readonly Color TextPrimary = Color.White;
        public static readonly Color TextSecondary = Color.Black;
        public static readonly Color TextAccent = Color.DarkBlue;
        public static readonly Color BoardBorder = Color.Black;
        public static readonly Color TileGiven = Color.LightGray;
        public static readonly Color TileGivenSelected = Color.SlateBlue;
        public static readonly Color TileGivenHighlighted = Color.Lerp(TileGiven, Color.LightBlue, 0.5f);
        public static readonly Color TileEmpty = Color.WhiteSmoke;
        public static readonly Color TileEmptySelected = Color.LightSkyBlue;
        public static readonly Color TileEmptyHighlighted = Color.Lerp(TileEmpty, Color.LightBlue, 0.5f);
        public static readonly Color TileSolutionIncorrect = Color.MistyRose;
        public static readonly Color NoteNormal = Color.DarkGray;
        public static readonly Color PileUsedUpBackground = Color.DarkGray;
        public static readonly Color PileAvailableBackground = Color.LightGray;
        public static readonly Color PileUsedUpText = Color.Gray;
        public static readonly Color PileAvailableText = Color.Black;
        public static readonly Color RenderTargetTint = Color.White;
    }
}
