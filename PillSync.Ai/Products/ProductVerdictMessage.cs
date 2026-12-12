using PillSync.Models;

namespace PillSync.Ai;

public static class ProductVerdictMessage
{
    public static string For(ProductVerdict verdict) => verdict switch
    {
        ProductVerdict.Forbidden => "По инструкции сочетание противопоказано. Не принимайте вместе, пока не обсудите с врачом.",
        ProductVerdict.Limited => "Есть ограничения. Уточните условия у врача или фармацевта.",
        ProductVerdict.Allowed => "В инструкции прямо разрешено. Это не гарантия безопасности.",
        _ => "Не удалось подтвердить по инструкции. Это не значит, что можно."
    };
}