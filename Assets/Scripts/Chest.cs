using UnityEngine;

public class Chest : Interactable
{
    [SerializeField] private Animator lidAnimator;
    private ItemData item;
    private bool isOpen;

    public void Fill(ItemData contents)
    {
        item = contents;
    }

    public override void Interact(Player player)
    {
        isOpen = !isOpen;
        if (lidAnimator != null)
            lidAnimator.SetBool("Open", isOpen);

        if (item != null && player.TryCollect(item))
            item = null;
    }
}
