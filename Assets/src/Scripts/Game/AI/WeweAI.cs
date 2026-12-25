using UnityEngine;

public class WeweAI : GhostAIController
{
    protected override void Start()
    {
        base.Start();
        damage *= 2;
    }
}
