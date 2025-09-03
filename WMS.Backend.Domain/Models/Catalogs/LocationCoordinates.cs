namespace WMS.Backend.Domain.Models.Catalogs
{
    public record LocationCoordinates(int X, int Y)
    {
        public double DistanceTo(LocationCoordinates other)
            => Math.Sqrt(Math.Pow(X - other.X, 2) + Math.Pow(Y - other.Y, 2));
    }
}
