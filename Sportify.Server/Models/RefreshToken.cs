using System.ComponentModel.DataAnnotations.Schema;

namespace Sportify.Server.Models;

public class RefreshToken
{

    public int Id { get; set; }
    public int UserId { get; set; } // Linkea el token a un usuario específico.
    public string Token { get; set; } // El refresh token en sí, que es un string aleatorio.
    public string JwtId { get; set; } // Almacena el jti del JWT al que corresponde este refresh token, para poder invalidar el refresh token si el JWT es invalidado.
    public bool isRevoked { get; set; } // Indica si el refresh token ha sido revocado, lo que significa que ya no es válido para obtener un nuevo JWT.
    public DateTime DateAdded { get; set; } // La fecha en que se creó el refresh token, para poder implementar la expiración del refresh token.
    public DateTime DateExpire { get; set; } // La fecha en que expira el refresh token, después de esta fecha el refresh token ya no es válido.

    [ForeignKey(nameof(UserId))]
    public Usuario Usuario { get; set; } // La relación con el usuario al que pertenece este refresh token.
}