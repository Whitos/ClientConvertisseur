using System.ComponentModel.DataAnnotations;

namespace ClientConvertisseurV1.Models
{
    public class Devise
    {
		private int id;

		public int Id
		{
			get { return id; }
			set { id = value; }
		}

		private string nomDevise;

        public string NomDevise
		{
			get { return nomDevise; }
			set { nomDevise = value; }
        }

		private double taux;

		public double Taux
		{
			get { return taux; }
			set { taux = value; }
        }

        // Constructeur paramétré
        public Devise(int id, string nomDevise, double taux)
		{
			Id = id;
			NomDevise = nomDevise;
			Taux = taux;
        }

        // Constructeur sans paramètre
        public Devise() { }

        protected bool Equals(Devise other)
        {
            return Id == other.Id && NomDevise == other.NomDevise && Taux.Equals(other.Taux);
        }

        public override bool Equals(object? obj)
        {
            if (obj is null) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != GetType()) return false;
            return Equals((Devise)obj);
        }
    }
}
