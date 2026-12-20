using UnityEngine;

public class ZombieHP : Zombie
{
    protected override void Init()
    {
        state = StateCharacter.Idle;
        maxHp = 200;
        hp = maxHp;
        attack = 15;
        speed = 6;
        defend = 0;
        moanTimer = Random.Range(moanIntervalMin, moanIntervalMax);
    }
}
