namespace TallerMecanico.Domain.Common;

/// <summary>
/// Clase base abstracta para todas las entidades persistidas en la base de datos.
/// Encapsula el identificador único y la igualdad por identidad.
/// </summary>
public abstract class EntityBase
{
    /// <summary>
    /// Identificador único generado por SQL Server (columna IDENTITY).
    /// Un valor de 0 indica que la entidad aún no ha sido guardada.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Indica si la entidad es nueva (todavía no existe en la base de datos).
    /// </summary>
    public bool IsNew => Id == 0;

    /// <summary>
    /// Dos entidades del mismo tipo son iguales si comparten el mismo identificador persistido.
    /// </summary>
    /// <param name="obj">Objeto a comparar.</param>
    /// <returns><c>true</c> si representan el mismo registro.</returns>
    public override bool Equals(object? obj)
    {
        if (obj is not EntityBase other || other.GetType() != GetType())
        {
            return false;
        }

        // Las entidades nuevas solo son iguales por referencia.
        return IsNew ? ReferenceEquals(this, other) : Id == other.Id;
    }

    /// <summary>
    /// Código hash basado en el tipo y el identificador.
    /// </summary>
    /// <returns>Código hash de la entidad.</returns>
    public override int GetHashCode() => IsNew ? base.GetHashCode() : HashCode.Combine(GetType(), Id);
}
