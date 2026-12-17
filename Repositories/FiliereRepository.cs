using ApiEtudiants.Models;

namespace ApiEtudiants.Repositories;

// Accès aux données : aucune règle métier ici
public class FiliereRepository
{
    // Les filières sont fixes : un tableau suffit
    private readonly Filiere[] _filieres =
    [
        new() { Id = 1, Code = "GL", Nom = "Génie logiciel" },
        new() { Id = 2, Code = "RS", Nom = "Réseaux et sécurité" },
        new() { Id = 3, Code = "IG", Nom = "Informatique de gestion" }
    ];

    public IReadOnlyList<Filiere> Lister() => _filieres;

    public Filiere? Trouver(int id) => Array.Find(_filieres, f => f.Id == id);

    public Filiere? TrouverParCode(string code) => Array.Find(_filieres, f => f.ACode(code));
}
