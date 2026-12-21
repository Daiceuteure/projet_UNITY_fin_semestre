using UnityEngine;

public class PlayerAnimationController : MonoBehaviour
{

    [SerializeField] private Animator _animator;

    public void SetWalking(bool isWalking)
    {
        _animator.SetBool("isWalking", isWalking);
    }

    public void SetRunning(bool isRunning)
    {
        _animator.SetBool("isRunning", isRunning);
    }
}
