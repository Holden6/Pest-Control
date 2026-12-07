using UnityEngine;

public class TimerSounds : MonoBehaviour
{
    public AudioClip oneMinuteSound;
    public AudioClip countdownSound;
    public AudioClip finalSecondSound;

    int lastSecond = -1;

    void Update()
    {
        FoodManager food = FoodManager.Instance;
        if (food == null || !food.DayActive)
        {
            lastSecond = -1;
            return;
        }

        int second = Mathf.CeilToInt(food.TimeLeft);
        if (second == lastSecond) return;

        if (lastSecond != -1)
        {
            if (second == 60) SoundManager.PlayUISound(oneMinuteSound);

            if (second <= 10 && second >= 1)
            {
                if (second == 1 && finalSecondSound != null) SoundManager.PlayUISound(finalSecondSound);
                else SoundManager.PlayUISound(countdownSound);
            }
        }

        lastSecond = second;
    }
}
