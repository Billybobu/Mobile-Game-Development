using UnityEngine;

public class destroyAfterAnimation : MonoBehaviour
{
    public Animator anim;

    void Awake() 
    {
        float animLength = anim.GetCurrentAnimatorStateInfo(0).length;
        Destroy(gameObject, animLength);
    }
}
