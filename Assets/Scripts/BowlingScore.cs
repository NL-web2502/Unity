using System.Collections.Generic;

/// <summary>
/// Чистый C# класс: хранит результаты бросков и рассчитывает сумму очков.
/// Не является MonoBehaviour и не зависит от Unity UI или физики.
/// </summary>
public class BowlingScore
{
    private readonly List<int> rolls = new List<int>(21);

    public int RollCount => rolls.Count;

    public void AddRoll(int pinsKnockedDown)
    {
        int safeValue = pinsKnockedDown < 0 ? 0 : pinsKnockedDown;
        rolls.Add(safeValue);
    }

    public int GetRoll(int index)
    {
        if (index < 0 || index >= rolls.Count)
            return 0;

        return rolls[index];
    }

    public int Total()
    {
        int total = 0;
        int rollIndex = 0;

        for (int frame = 0; frame < 10; frame++)
        {
            if (rollIndex >= rolls.Count)
                break;

            // Strike
            if (rolls[rollIndex] == 10)
            {
                if (rollIndex + 2 < rolls.Count)
                    total += 10 + rolls[rollIndex + 1] + rolls[rollIndex + 2];

                rollIndex++;
            }
            // Spare
            else if (rollIndex + 1 < rolls.Count
                && rolls[rollIndex] + rolls[rollIndex + 1] == 10)
            {
                if (rollIndex + 2 < rolls.Count)
                    total += 10 + rolls[rollIndex + 2];

                rollIndex += 2;
            }
            // Обычный фрейм
            else
            {
                if (rollIndex + 1 < rolls.Count)
                    total += rolls[rollIndex] + rolls[rollIndex + 1];

                rollIndex += 2;
            }
        }

        return total;
    }

    public int GetTenthFrameStartIndex()
    {
        int frame = 1;
        int index = 0;

        while (frame < 10 && index < rolls.Count)
        {
            if (rolls[index] == 10)
                index++;
            else
                index += 2;

            frame++;
        }

        return index;
    }

    public void Reset()
    {
        rolls.Clear();
    }
}
