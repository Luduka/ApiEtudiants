using ApiEtudiants.Exceptions;
using ApiEtudiants.Models;
using ApiEtudiants.Repositories;

namespace ApiEtudiants.Services;

public class FiliereService(FiliereRepository repository)
{
    public IReadOnlyList<Filiere> Lister() => repository.Lister();

    public Filiere Trouver(int id) =>
        repository.Trouver(id)
        ?? throw new RessourceIntrouvableException($"Aucune filière avec l'identifiant {id}.");

    public Filiere TrouverParCode(string code) =>
        repository.TrouverParCode(code)
        ?? throw new RessourceIntrouvableException($"Aucune filière avec le code {code}.");
}
