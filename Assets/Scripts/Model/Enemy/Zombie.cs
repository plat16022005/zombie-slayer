using UnityEngine;

public class Zombie : Enemy
{
    protected override void Init()
    {
        state = StateCharacter.Idle;
        maxHp = 80;
        hp = maxHp;
        attack = 8;
        speed = 5;
        defend = 0;
        moanTimer = Random.Range(moanIntervalMin, moanIntervalMax);
    }
}
