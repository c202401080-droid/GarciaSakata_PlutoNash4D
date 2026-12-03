using UnityEngine;

public class PlaySoundExit : StateMachineBehaviour
{

    [SerializeField] private SoundType sound;
    [SerializeField] private float volume = 1.0f;

    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        SoundManager.PlaySound(sound, volume);
    }
}
