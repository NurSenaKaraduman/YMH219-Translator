namespace Translator;

// ComboBox'ta Ad görünür, API'ye Kod gönderilir.
public record Dil(string Ad, string Kod)
{
    public override string ToString() => Ad;

    public static Dil[] Liste() =>
    [
        new("Türkçe", "tr"), new("İngilizce", "en"), new("Almanca", "de"),
        new("Fransızca", "fr"), new("İspanyolca", "es"), new("İtalyanca", "it")
    ];
}
