using FSO.SimAntics.Tests.Infrastructure;
using Xunit;

namespace FSO.SimAntics.Tests.VM
{
    /// <summary>
    /// Tests basic VM tick mechanics: initialization, ticking without
    /// crashes, and clock advancement.
    ///
    /// These tests require game content (TSO_PATH or TS1_PATH env var).
    /// </summary>
    public class TickTests : SimAnticsTestBase
    {
        public TickTests(ContentFixture content) : base(content) { }

        [SkipIfNoGameFiles]
        public void VM_Initializes_WithoutErrors()
        {
            BootVM();

            Assert.NotNull(VM);
            Assert.NotNull(VM.Context);
            Assert.NotNull(VM.Context.Architecture);
        }

        [SkipIfNoGameFiles]
        public void VM_CanTickEmptyLot_WithoutCrash()
        {
            BootVM();

            // Ticking an empty lot should not throw
            Tick(200);

            Assert.Empty(VM.Entities);
        }

        [SkipIfNoGameFiles]
        public void VM_Save_ReturnsNonNullMarshal()
        {
            BootVM();
            Tick(10);

            var marshal = VM.Save();

            Assert.NotNull(marshal);
            Assert.NotNull(marshal.Context);
            Assert.NotNull(marshal.GlobalState);
            Assert.Equal(38, marshal.GlobalState.Length);
        }
    }
}
