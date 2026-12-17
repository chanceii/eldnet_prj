namespace helpDesk.Models
{
    public static class Codes
    {
        public static string ForTicket(int id) => $"TCK-{id:D3}";
        public static string ForUser(int id) => $"USR-{id:D3}";
        public static string ForRequest(int id) => $"REQ-{id:D3}";

        public static bool TryParseTicket(string text, out int id)
        {
            id = 0 ;
            return text.StartsWith("TCK-", StringComparison.OrdinalIgnoreCase) && int.TryParse(text.AsSpan(4), out id);
        }

        public static bool TryParseRequest(string? text, out int id)
        {
            id = 0;
            var t = text?.Trim() ?? "";
            return t.StartsWith("REQ-", StringComparison.OrdinalIgnoreCase) && int.TryParse(t.AsSpan(4), out id);
        }
    }
}
