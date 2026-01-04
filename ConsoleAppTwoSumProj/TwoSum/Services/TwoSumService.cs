namespace TwoSumProj.Services;

public class TwoSumService
{
    public int[] TwoSum(int[] nums, int target)
    {
        ArgumentNullException.ThrowIfNull(nums);

        for (int i = 0; i < nums.Length; i++)
        {
            int firstSelected = nums[i];
            for (int j = i + 1; j < nums.Length; j++)
            {
                int secondSelected = nums[j];
                if (firstSelected + secondSelected == target)
                {
                    return [i, j];
                }
            }
        }

        throw new ArgumentException("O array nao possui 02 itens cuja soma seja target!", nameof(nums));
    }
}
