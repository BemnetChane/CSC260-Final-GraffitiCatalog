using System;

namespace GraffitiCatalog
{
    //Abstraction: we can onlky create only a specific type of piece
    //Encapsulation: all fields are private so access goes through validated properties
    public abstract class Piece
    {
        private int id;
        private string title;
        private string artist;
        private DateTime date;
        private string location;
        private string style;

        protected Piece(int id, string title, string artist, DateTime date, string location, string style)
        {
            Id = id;
            Title = title;
            Artist = artist;
            Date = date;
            Location = location;
            Style = style;
        }

        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        public string Title
        {
            get { return title; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Title cannot be empty.");
                title = Clean(value);
            }
        }

        public string Artist
        {
            get { return artist; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Artist cannot be empty.");
                artist = Clean(value);
            }
        }

        public DateTime Date
        {
            get { return date; }
            set { date = value.Date; }
        }

        public string Location
        {
            get { return location; }
            set { location = string.IsNullOrWhiteSpace(value) ? "Unknown" : Clean(value); }
        }

        public string Style
        {
            get { return style; }
            set { style = string.IsNullOrWhiteSpace(value) ? "Unknown" : Clean(value); }
        }

        //Each subclass must provide abstraction + polymorphism
        public abstract string TypeName { get; }
        public abstract string Describe();
        public abstract string GetExtra();   //type specific data used for saving

        //Shared helper the subclasses call inside their own Describe()
        protected string GetBasicInfo()
        {
            return "[" + TypeName + "] #" + Id + " \"" + Title + "\" by " + Artist + Environment.NewLine +
                   "  Location: " + Location + " | Date: " + Date.ToString("yyyy-MM-dd") + " | Style: " + Style;
        }

        //One line for save file
        public string ToFileLine()
        {
            return string.Join("|", TypeName, Id, Title, Artist,
                               Date.ToString("yyyy-MM-dd"), Location, Style, GetExtra());
        }

        //Strips characters we use as separators in the save file
        protected static string Clean(string text)
        {
            return text.Trim().Replace("|", "/").Replace("~", "-");
        }
    }
}