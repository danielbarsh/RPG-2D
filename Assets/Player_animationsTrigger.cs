using UnityEngine;

public class Player_animationsTrigger : MonoBehaviour
{

    private Player Player;

    private void Awake()
    {
        Player = GetComponentInParent<Player>();
    }
    private void CurrentStateTrigger()
    {
        Player.callAnimationTrigger();
    }
}
