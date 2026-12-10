using UnityEngine;

public class DelayCard : MonoBehaviour
{
   public Animator animator;
   public string statName = "activate";
    public void Awake()
    {
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }
    }

    public void OnEnable()
    {
        if (animator != null && !string.IsNullOrEmpty(statName))
        {
            animator.Play(statName, 0, 0f);
        }
    }
}
