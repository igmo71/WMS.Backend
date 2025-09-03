namespace WMS.Backend.Domain.Models.Catalogs
{
    public record LocationDimension(double Height, double Width, double Depth, double MaxWeight)
    {
        public double Volume => Height * Width * Depth;

        public bool CanFit(double itemHeight, double itemWidth, double itemDepth, double itemWeight)
            => itemHeight <= Height && itemWidth <= Width && itemDepth <= Depth && itemWeight <= MaxWeight;
    }
}
