using Soenneker.Tests.Unit;

namespace Soenneker.Extensions.Spans.Generics.Tests;

public sealed class SpanGenericExtensionTests : UnitTest
{
    [Test]
    public async System.Threading.Tasks.Task ShufflePreservesElementsAcrossBufferBoundaries()
    {
        foreach (int length in new[] { 0, 1, 2, 63, 64, 65, 257, 1024 })
        {
            var values = new int[length];
            for (int i = 0; i < length; i++)
                values[i] = i;

            int[] expected = (int[])values.Clone();
            new System.Span<int>(values).SecureShuffle();
            System.Array.Sort(values);
            await Assert.That(values).IsEquivalentTo(expected);
        }
    }
}
