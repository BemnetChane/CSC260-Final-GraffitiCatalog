using System;

namespace GraffitiCatalog
{
    public class Stencil : Piece
    {
        private int layers;

        public Stencil(int id, string title, string artist, DateTime date,
                       string location, string style, int layers)
            : base(id, title, artist, date, location, style)
        {
            Layers = layers;
        }

        public int Layers
        {
            get { return layers; }
            set
            {
                if (value < 1)
                    throw new ArgumentException("A stencil needs at least 1 layer.");
                layers = value;
            }
        }

        public override string TypeName { get { return "Stencil"; } }

        public override string Describe()
        {
            return GetBasicInfo() + Environment.NewLine +
                   "  Layers: " + Layers;
        }

        public override string GetExtra()
        {
            return Layers.ToString();
        }
    }
}