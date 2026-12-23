namespace Phydelta.Ph4Blazor.Diffing;

/// <summary>
/// Myers difference algorithm in linear space (E. W. Myers, "An O(ND) Difference Algorithm and Its
/// Variations", 1986, section 4b: the "middle snake" and divide and conquer). It works on integer sequences
/// (each line or word is first converted to an identifier) and marks which elements on each side are not part
/// of the longest common subsequence.
/// </summary>
/// <remarks>
/// Cost O((N + M) · D) in time and O(N + M) in memory, where D is the number of differences: two files of thousands of
/// lines with few changes are compared in milliseconds.
/// </remarks>
internal static class MyersDiff
{
    /// <summary>
    /// Compares <paramref name="a"/> with <paramref name="b"/> and returns which positions of each one are changed
    /// (deleted in <paramref name="a"/>, inserted in <paramref name="b"/>). Unmarked ones are paired in order.
    /// </summary>
    public static (bool[] DeletedA, bool[] InsertedB) Compute(int[] a, int[] b)
    {
        ArgumentNullException.ThrowIfNull(a);
        ArgumentNullException.ThrowIfNull(b);

        var deleted = new bool[a.Length];
        var inserted = new bool[b.Length];
        var max = a.Length + b.Length + 1;
        var down = new int[(2 * max) + 2];
        var up = new int[(2 * max) + 2];

        Lcs(a, 0, a.Length, b, 0, b.Length, deleted, inserted, down, up);
        return (deleted, inserted);
    }

    private static void Lcs(int[] a, int lowerA, int upperA, int[] b, int lowerB, int upperB,
        bool[] deleted, bool[] inserted, int[] down, int[] up)
    {
        while (true)
        {
            // Common prefix and suffix removed.
            while (lowerA < upperA && lowerB < upperB && a[lowerA] == b[lowerB])
            {
                lowerA++;
                lowerB++;
            }

            while (lowerA < upperA && lowerB < upperB && a[upperA - 1] == b[upperB - 1])
            {
                upperA--;
                upperB--;
            }

            if (lowerA == upperA)
            {
                for (var j = lowerB; j < upperB; j++)
                {
                    inserted[j] = true;
                }
                return;
            }

            if (lowerB == upperB)
            {
                for (var i = lowerA; i < upperA; i++)
                {
                    deleted[i] = true;
                }
                return;
            }

            var (x, y) = MiddleSnake(a, lowerA, upperA, b, lowerB, upperB, down, up);
            Lcs(a, lowerA, x, b, lowerB, y, deleted, inserted, down, up);

            // The second half, in the same frame (less recursion depth).
            lowerA = x;
            lowerB = y;
        }
    }

    private static (int X, int Y) MiddleSnake(int[] a, int lowerA, int upperA, int[] b, int lowerB, int upperB,
        int[] down, int[] up)
    {
        var max = a.Length + b.Length + 1;
        var downK = lowerA - lowerB;
        var upK = upperA - upperB;
        var delta = (upperA - lowerA) - (upperB - lowerB);
        var oddDelta = (delta & 1) != 0;
        var downOffset = max - downK;
        var upOffset = max - upK;
        var maxD = ((upperA - lowerA + upperB - lowerB) / 2) + 1;

        down[downOffset + downK + 1] = lowerA;
        up[upOffset + upK - 1] = upperA;

        for (var d = 0; d <= maxD; d++)
        {
            // Hacia delante.
            for (var k = downK - d; k <= downK + d; k += 2)
            {
                int x;
                if (k == downK - d)
                {
                    x = down[downOffset + k + 1];
                }
                else
                {
                    x = down[downOffset + k - 1] + 1;
                    if (k < downK + d && down[downOffset + k + 1] >= x)
                    {
                        x = down[downOffset + k + 1];
                    }
                }

                var y = x - k;
                while (x < upperA && y < upperB && a[x] == b[y])
                {
                    x++;
                    y++;
                }

                down[downOffset + k] = x;

                if (oddDelta && upK - d < k && k < upK + d && up[upOffset + k] <= down[downOffset + k])
                {
                    return (down[downOffset + k], down[downOffset + k] - k);
                }
            }

            // Backwards.
            for (var k = upK - d; k <= upK + d; k += 2)
            {
                int x;
                if (k == upK + d)
                {
                    x = up[upOffset + k - 1];
                }
                else
                {
                    x = up[upOffset + k + 1] - 1;
                    if (k > upK - d && up[upOffset + k - 1] < x)
                    {
                        x = up[upOffset + k - 1];
                    }
                }

                var y = x - k;
                while (x > lowerA && y > lowerB && a[x - 1] == b[y - 1])
                {
                    x--;
                    y--;
                }

                up[upOffset + k] = x;

                if (!oddDelta && downK - d <= k && k <= downK + d && up[upOffset + k] <= down[downOffset + k])
                {
                    return (down[downOffset + k], down[downOffset + k] - k);
                }
            }
        }

        throw new InvalidOperationException("Myers: the middle snake was not found.");
    }
}
