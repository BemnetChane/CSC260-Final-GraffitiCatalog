using System;

namespace GraffitiCatalog
{
    public class Mural : Piece
    {
        private string dimensions;
        private bool commissioned;

        public Mural(int id, string title, string artist, DateTime date,
                     string location, string style, string dimensions, bool commissioned)
            : base(id, title, artist, date, location, style)
        {
            Dimensions = dimensions;
            Commissioned = commissioned;
        }

        public string Dimensions
        {
            get { return dimensions; }
            set { dimensions = string.IsNullOrWhiteSpace(value) ? "Unknown" : Clean(value); }
        }

        public bool Commissioned
        {
            get { return commissioned; }
            set { commissioned = value; }
        }

        public override string TypeName { get { return "Mural"; } }

        public override string Describe()
        {
            return GetBasicInfo() + Environment.NewLine +
                   "  Size: " + Dimensions + " | Commissioned: " + (Commissioned ? "Yes" : "No");
        }

        public override string GetExtra()
        {
            return Dimensions + "~" + Commissioned;
        }
    }
}