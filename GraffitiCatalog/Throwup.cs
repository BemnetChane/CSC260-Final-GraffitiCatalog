using System;

namespace GraffitiCatalog
{
    public class Throwup : Piece
    {
        private int colorCount;

        public Throwup(int id, string title, string artist, DateTime date,
                       string location, string style, int colorCount)
            : base(id, title, artist, date, location, style)
        {
            ColorCount = colorCount;
        }

        public int ColorCount
        {
            get { return colorCount; }
            set
            {
                if (value < 1)
                    throw new ArgumentException("A throw-up needs at least 1 color.");
                colorCount = value;
            }
        }

        public override string TypeName { get { return "Throwup"; } }

        public override string Describe()
        {
            return GetBasicInfo() + Environment.NewLine +
                   "  Colors used: " + ColorCount;
        }

        public override string GetExtra()
        {
            return ColorCount.ToString();
        }
    }
}