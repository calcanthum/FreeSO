using FSO.SimAntics.Tests.Infrastructure;
using Xunit;

namespace FSO.SimAntics.Tests.VM
{
    /// <summary>
    /// Tests that the SimAntics VM is deterministic: saving state, ticking,
    /// restoring, and re-ticking produces identical byte-level snapshots.
    ///
    /// These tests require game content (TSO_PATH or TS1_PATH env var).
    /// </summary>
    public class DeterminismTests : SimAnticsTestBase
    {
        public DeterminismTests(ContentFixture content) : base(content) { }

        [SkipIfNoGameFiles]
        public void EmptyLot_ProducesSameBytesAfterRestoringSnapshot()
        {
            BootVM();

            // Take a snapshot of the initial state
            var snapshot = VM.Save().ToBytes();

            // Run forward
            Tick(100);
            var stateA = VM.Save().ToBytes();

            // Restore the snapshot and run the same number of ticks
            VM.Load(VMMarshalExtensions.FromBytes(snapshot));
            Tick(100);
            var stateB = VM.Save().ToBytes();

            Assert.Equal(stateA.Length, stateB.Length);
            Assert.Equal(stateA, stateB);
        }

        [SkipIfNoGameFiles]
        public void SaveAndLoad_RoundTrips_WithoutDataLoss()
        {
            BootVM();

            Tick(50);

            // Serialize → deserialize → re-serialize
            var bytesA = VM.Save().ToBytes();
            var restored = VMMarshalExtensions.FromBytes(bytesA);
            var bytesB = restored.ToBytes();

            Assert.Equal(bytesA, bytesB);
        }
    }
}
