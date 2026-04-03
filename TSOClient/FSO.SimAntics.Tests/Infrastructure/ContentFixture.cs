using System;
using System.IO;
using FSO.Common;
using FSO.Content;

namespace FSO.SimAntics.Tests.Infrastructure
{
    /// <summary>
    /// Shared fixture that initializes the Content singleton once per test run.
    /// Content.Content is a static singleton with a guard (if INSTANCE != null return),
    /// so all test classes share one instance.
    ///
    /// For TSO mode (no TS1 game files needed), the basepath must contain
    /// objectdata/globals/global.iff which ships with a TSO install.
    ///
    /// If TSO_PATH or TS1_PATH environment variables are set, those paths
    /// are used. Otherwise, content initialization is skipped and tests
    /// requiring it will be skipped.
    /// </summary>
    public class ContentFixture : IDisposable
    {
        public bool ContentAvailable { get; }
        public bool TS1Available { get; }

        public ContentFixture()
        {
            var tsoPath = Environment.GetEnvironmentVariable("TSO_PATH");
            var ts1Path = Environment.GetEnvironmentVariable("TS1_PATH");
            TS1Available = !string.IsNullOrEmpty(ts1Path) && Directory.Exists(ts1Path);

            // Prefer TSO content since it doesn't require TS1 game install
            var basePath = tsoPath ?? ts1Path;
            if (string.IsNullOrEmpty(basePath) || !Directory.Exists(basePath))
            {
                ContentAvailable = false;
                return;
            }

            try
            {
                VM.UseWorld = false;
                FSOEnvironment.ContentDir = "Content/";
                FSOEnvironment.UserDir = Path.GetTempPath();

                if (TS1Available)
                {
                    Content.Content.Target = FSOEngineMode.TS1;
                    Content.Content.TS1HybridBasePath = ts1Path;
                }

                Content.Content.Init(basePath, ContentMode.SERVER);
                ContentAvailable = true;
            }
            catch (Exception)
            {
                ContentAvailable = false;
            }
        }

        public void Dispose() { }
    }
}
