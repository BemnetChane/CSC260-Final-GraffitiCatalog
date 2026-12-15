using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace GraffitiCatalog
{
	//Abstraction: Hides list and file handling from menu code
	public class Catalog
	{
		private List<Piece> pieces = new List<Piece>();
		private int nextId = 1;
		private string filePath;

		public Catalog(string filePath)
		{
			this.filePath = filePath;
		}

		public int Count
		{
			get { return pieces.Count; }
		}

		public int GetNextId()
		{
			int id = 1;
			while (pieces.Any(p => p.Id == id))
				id++;
			return id;
		}

		public void AddPiece(Piece piece)
		{
			pieces.Add(piece);
			nextId = Math.Max(nextId, piece.Id + 1);
			SaveToFile();
		}

		public bool DeletePiece(int id)
		{
			Piece found = pieces.FirstOrDefault(p => p.Id == id);
			if (found == null)
				return false;

			pieces.Remove(found);
			SaveToFile();
			return true;
		}

		public Piece FindById(int id)
		{
			return pieces.FirstOrDefault(p => p.Id == id);
		}

		public List<Piece> GetAll()
		{
			return pieces.OrderBy(p => p.Id).ToList();
		}

		public List<Piece> SearchByArtist(string name)
		{
			return pieces
				.Where(p => p.Artist.IndexOf(name, StringComparison.OrdinalIgnoreCase) >= 0)
				.OrderBy(p => p.Date)
				.ToList();
		}

		public List<Piece> SearchByDateRange(DateTime from, DateTime to)
		{
			return pieces
				.Where(p => p.Date >= from.Date && p.Date <= to.Date)
				.OrderBy(p => p.Date)
				.ToList();
		}

		public string GetStats()
		{
			if (pieces.Count == 0)
				return "No pieces logged yet.";

			string result = "Total pieces: " + pieces.Count + Environment.NewLine;

			var byType = pieces
				.GroupBy(p => p.TypeName)
				.OrderBy(g => g.Key)
				.Select(g => g.Key + "s: " + g.Count());
			result += "  " + string.Join(" | ", byType) + Environment.NewLine;

			var topArtist = pieces
				.GroupBy(p => p.Artist, StringComparer.OrdinalIgnoreCase)
				.OrderByDescending(g => g.Count())
				.First();
			result += "Most logged artist: " + topArtist.Key + " (" + topArtist.Count() + ")" + Environment.NewLine;

			Piece oldest = pieces.OrderBy(p => p.Date).First();
			Piece newest = pieces.OrderByDescending(p => p.Date).First();
			result += "Date range: " + oldest.Date.ToString("yyyy-MM-dd") +
					  " to " + newest.Date.ToString("yyyy-MM-dd");

			return result;
		}

		//Saving and loading 

		public void SaveToFile()
		{
			try
			{
				File.WriteAllLines(filePath, pieces.Select(p => p.ToFileLine()));
			}
			catch (IOException ex)
			{
				Console.WriteLine("Could not save: " + ex.Message);
			}
		}

		public void LoadFromFile()
		{
			if (!File.Exists(filePath))
				return;

			foreach (string line in File.ReadAllLines(filePath))
			{
				if (string.IsNullOrWhiteSpace(line))
					continue;

				try
				{
					Piece piece = ParseLine(line);
					if (piece != null)
					{
						pieces.Add(piece);
						nextId = Math.Max(nextId, piece.Id + 1);
					}
				}
				catch (Exception)
				{
					Console.WriteLine("Skipped a damaged line in the save file.");
				}
			}
		}

		//Format: Type|Id|Title|Artist|Date|Location|Style|Extra
		private Piece ParseLine(string line)
		{
			string[] f = line.Split('|');
			if (f.Length < 8)
				return null;

			string type = f[0];
			int id = int.Parse(f[1]);
			string title = f[2];
			string artist = f[3];
			DateTime date = DateTime.ParseExact(f[4], "yyyy-MM-dd", CultureInfo.InvariantCulture);
			string location = f[5];
			string style = f[6];
			string extra = f[7];

			switch (type)
			{
				case "Tag":
					return new Tag(id, title, artist, date, location, style, extra);
				case "Throwup":
					return new Throwup(id, title, artist, date, location, style, int.Parse(extra));
				case "Mural":
					string[] parts = extra.Split('~');
					return new Mural(id, title, artist, date, location, style, parts[0], bool.Parse(parts[1]));
				case "Stencil":
					return new Stencil(id, title, artist, date, location, style, int.Parse(extra));
				default:
					return null;
			}
		}
	}
}