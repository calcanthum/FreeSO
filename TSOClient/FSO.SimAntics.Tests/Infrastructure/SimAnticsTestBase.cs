using System;
using FSO.SimAntics.Engine;
using FSO.SimAntics.Engine.TSOTransaction;
using FSO.SimAntics.Model;
using FSO.SimAntics.NetPlay.Drivers;
using Xunit;

namespace FSO.SimAntics.Tests.Infrastructure
{
    /// <summary>
    /// Base class for tests that need a fully booted SimAntics VM.
    /// Requires Content to be initialized (via ContentFixture).
    /// </summary>
    public abstract class SimAnticsTestBase : IClassFixture<ContentFixture>, IDisposable
    {
        protected readonly ContentFixture Content;
        protected VM VM { get; private set; }

        protected SimAnticsTestBase(ContentFixture content)
        {
            Content = content;
        }

        /// <summary>
        /// Creates and initializes a minimal VM with a 16x16 lot.
        /// Call this from tests decorated with [SkipIfNoGameFiles], which
        /// ensures the test is skipped before reaching this method if
        /// game content is not available.
        /// </summary>
        protected void BootVM(int width = 16, int height = 16, bool ts1 = false)
        {
            Assert.True(Content.ContentAvailable,
                "Content not available — set TSO_PATH or TS1_PATH env var. " +
                "Use [SkipIfNoGameFiles] attribute to skip this test automatically.");

            VMContext.InitVMConfig(ts1);

            var context = new VMContext(null);
            context.Architecture = new VMArchitecture(width, height, null, context);

            VM = new VM(context,
                new VMServerDriver(new VMTS1GlobalLinkStub()),
                new VMNullHeadlineProvider());
            VM.Init();
        }

        /// <summary>
        /// Advance the VM by a given number of ticks.
        /// </summary>
        protected void Tick(int count = 1)
        {
            for (int i = 0; i < count; i++)
            {
                VM.Tick();
            }
        }

        public virtual void Dispose()
        {
            // VM doesn't implement IDisposable, but clean up references
            VM = null;
        }
    }
}
