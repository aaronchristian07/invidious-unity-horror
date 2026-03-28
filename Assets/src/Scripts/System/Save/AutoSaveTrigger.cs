using UnityEngine;

public class AutoSaveTrigger : MonoBehaviour
{
    private float timer;
    private float maxTimer = 240f;

    void Start()
    {
        timer = maxTimer;
    }

    void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= 0)
        {
            TriggerSave();

            timer += maxTimer;
        }
    }

    public void TriggerSave()
    {
        GlobalPlayerData.Instance.SaveGameData();
        Debug.Log("Auto-save completed at " + Time.time);
    }
}
