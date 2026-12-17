namespace ApiEtudiants.Models;

public class Filiere
{
    public int Id { get; set; }
    public string Code { get; set; } = "";
    public string Nom { get; set; } = "";

    // Compare le code sans tenir compte des majuscules : "gl" == "GL"
    public bool ACode(string code) =>
        string.Equals(Code, code, StringComparison.OrdinalIgnoreCase);
}
