using System.Text;

public static class Identifier
{

    public static string Clean(string identifier)
    {
        StringBuilder sb = new StringBuilder(identifier.Length);
        bool lastWasDash = false;
        foreach (var x in identifier)
        {
            if (x == ' ')
            {
                sb.Append('_');
            }
            else if (char.IsControl(x))
            {
                sb.Append("CTRL");
            }
            else if (x == '-')
            {
            }
            else if (!char.IsLetter(x))
            {
            }
            else if ((x >= 'α' && x <= 'ω'))
            {
            }
            else if (lastWasDash)
            {
                sb.Append(char.ToUpperInvariant(x));
            }
            else
            {
                sb.Append(x);
            }
            lastWasDash = (x == '-');
        }
        
        return sb.ToString();
    }
}
