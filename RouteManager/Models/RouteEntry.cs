namespace RouteManager.Models;

public class RouteEntry
{
    public string Destination { get; set; } = string.Empty;
    public string Mask { get; set; } = string.Empty;
    public string Gateway { get; set; } = string.Empty;
    public string Interface { get; set; } = string.Empty;
    public int Metric { get; set; }
    public bool IsPersistent { get; set; }

    public string DisplayDestination => $"{Destination}/{MaskToCidr(Mask)}";

    private static int MaskToCidr(string mask)
    {
        if (string.IsNullOrEmpty(mask)) return 0;
        try
        {
            var parts = mask.Split('.');
            int bits = 0;
            foreach (var part in parts)
            {
                var b = byte.Parse(part);
                while (b != 0)
                {
                    bits += b & 1;
                    b >>= 1;
                }
            }
            return bits;
        }
        catch
        {
            return 0;
        }
    }
}
