
using PillSync.DTO;

namespace PillSync.Ai;

public static class AiTexts
{
    public const string ServiceUnavailable =
        "Сервис проверки временно недоступен. Попробуйте позже.";

    public const string IntakeLookupFailed =
        "Не удалось проверить условия приёма. Попробуйте позже или уточните у фармацевта.";

    public const string IntakeUnknown =
        "Условия приёма в инструкции не найдены. Уточните у врача или фармацевта.";
}