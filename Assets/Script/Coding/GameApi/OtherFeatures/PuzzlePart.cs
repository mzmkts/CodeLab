/// <summary>Часть головоломки, которую PuzzleZone сбрасывает и проверяет сам. Вешается на тот же объект, что и PuzzleZone.</summary>
public interface IPuzzlePart
{
    void ResetPart();

    /// <summary>null = всё верно, иначе текст ошибки для игрока.</summary>
    string Check();
}
