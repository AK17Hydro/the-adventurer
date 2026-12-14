using UnityEngine;

public class UnsyncTree : MonoBehaviour
{
    void Start()
    {
        Animator anim = GetComponent<Animator>();
        // Randomly offsets where in the animation cycle this tree starts (between 0.0 and 1.0)
        anim.Play("tree animation", 0, Random.Range(0f, 1f));
    }
}