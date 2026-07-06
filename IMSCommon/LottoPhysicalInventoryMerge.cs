using System.Collections.Generic;

namespace IMSCommon
{
    /// <summary>
    /// Lotto physical inventory item merge: source SKU rolls up into consolidated target row.
    /// </summary>
    public static class LottoPhysicalInventoryMerge
    {
        public const decimal TwentyDollarFivePackItemId = 29;
        public const decimal TwentyDollarTenPackItemId = 30;
        public const decimal FiveDollarLotterySkuItemId = 351;
        public const decimal FiveDollarScratchLottoItemId = 26;
        public const decimal ThirtyDollarFivePackItemId = 352;
        public const decimal ThirtyDollarScratchLottoItemId = 31;

        private static readonly Dictionary<decimal, decimal> MergeMap = new Dictionary<decimal, decimal>
        {
            { TwentyDollarFivePackItemId, TwentyDollarTenPackItemId },
            { FiveDollarLotterySkuItemId, FiveDollarScratchLottoItemId },
            { ThirtyDollarFivePackItemId, ThirtyDollarScratchLottoItemId }
        };

        public static bool IsMergeSource(decimal pkItemId)
        {
            return MergeMap.ContainsKey(pkItemId);
        }

        public static bool ShouldDisplayItem(decimal pkItemId)
        {
            return !IsMergeSource(pkItemId);
        }

        public static decimal? GetMergeSource(decimal targetPkItemId)
        {
            foreach (var mergePair in MergeMap)
            {
                if (mergePair.Value == targetPkItemId)
                    return mergePair.Key;
            }
            return null;
        }
    }
}
