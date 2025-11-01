using System;
using Lidarr.Plugin.Common.Services.Globalization;
using Microsoft.Extensions.Logging.Abstractions;

namespace Lidarr.Plugin.Qobuzarr.Utilities
{
    /// <summary>
    /// String similarity helper that delegates to the shared implementation in
    /// Lidarr.Plugin.Common for consistent international matching across plugins.
    /// Returns a normalized score in [0,1], where 1.0 is an exact match.
    /// </summary>
    public static class CommonStringSimilarity
    {
        private static readonly UnicodeNormalizer Normalizer = new(NullLogger<UnicodeNormalizer>.Instance);

        public static double Calculate(string a, string b)
        {
            if (string.IsNullOrWhiteSpace(a) && string.IsNullOrWhiteSpace(b)) return 1.0;
            if (string.IsNullOrWhiteSpace(a) || string.IsNullOrWhiteSpace(b)) return 0.0;

            // Delegate to Common's Unicode-aware similarity to unify behavior.
            // It internally normalizes (diacritics, scripts, case) and applies
            // Levenshtein-based similarity with known-variation shortcuts.
            return Normalizer.CalculateInternationalSimilarity(a, b);
        }
    }
}
