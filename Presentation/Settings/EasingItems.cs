using System.Collections.Generic;
using CursorTrail.Core.Models;

namespace CursorTrail.Presentation.Settings;

public static class EasingItems
{
    public static IEnumerable<EasingType> Items => (EasingType[])System.Enum.GetValues(typeof(EasingType));
}
