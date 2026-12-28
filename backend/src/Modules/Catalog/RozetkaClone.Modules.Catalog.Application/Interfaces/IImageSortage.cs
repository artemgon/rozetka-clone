namespace RozetkaClone.Modules.Catalog.Application.Interfaces;

public interface IImageStorage
{
    /// <summary>
    /// Зберігає файл у вказану підпапку (наприклад, "products" або "categories")
    /// та повертає відносний шлях або повний URL для запису в БД.
    /// </summary>
    Task<string> SaveAsync(
        Stream fileStream,
        string originalFileName,
        string folder,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Видаляє файл за його відносним шляхом (наприклад, "/uploads/products/xxx.png").
    /// </summary>
    Task DeleteAsync(string imageUrl, CancellationToken cancellationToken = default);
}