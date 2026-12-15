using System;

namespace GraffitiCatalog
{
    public class Tag : Piece
    {
        private string handStyle;

        public Tag(int id, string title, string artist, DateTime date,
                   string location, string style, string handStyle)
            : base(id, title, artist, date, location, style)
        {
            HandStyle = handStyle;
        }

        public string HandStyle
        {
            get { return handStyle; }
            set { handStyle = string.IsNullOrWhiteSpace(value) ? "Unknown" : Clean(value); }
        }

        public override string TypeName { get { return "Tag"; } }

        public override string Describe()
        {
            return GetBasicInfo() + Environment.NewLine +
                   "  Hand style: " + HandStyle;
        }

        public override string GetExtra()
        {
            return HandStyle;
        }
    }
}