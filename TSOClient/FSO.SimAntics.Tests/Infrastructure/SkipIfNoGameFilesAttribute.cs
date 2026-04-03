using System;

namespace FSO.SimAntics.Tests.Infrastructure
{
    /// <summary>
    /// Marks a test as requiring TS1 game files. The test is skipped if
    /// the TS1_PATH environment variable is not set.
    /// </summary>
    public sealed class SkipIfNoGameFilesAttribute : Xunit.FactAttribute
    {
        public SkipIfNoGameFilesAttribute()
        {
            if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("TS1_PATH")))
            {
                Skip = "TS1_PATH environment variable not set — TS1 game files required.";
            }
        }
    }
}
