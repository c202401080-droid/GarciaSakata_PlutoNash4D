using UnityEngine;

public class PlaySoundEnter : StateMachineBehaviour
{

    [SerializeField] private SoundType sound;
    [SerializeField] private float volume = 1.0f;

    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        SoundManager.PlaySound(sound, volume);
    }

    /* public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        // Replace StopSound with whatever stop method your SoundManager uses
        SoundManager.StopSound(sound);
    } */
}
