namespace ApiEtudiants.Exceptions;

// Réutilisable pour toutes les entités (filière, étudiant, matière...)
public class RessourceIntrouvableException(string message) : Exception(message);
