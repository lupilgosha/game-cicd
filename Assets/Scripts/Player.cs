using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Player : MonoBehaviour
{
    [Min(0.1f)] public float speed = 5f;
    [Min(1)] public int capacity = 3;
    [SerializeField] private Transform view;
    public Cart cart;
    public GameHUD hud;

    private readonly List<ItemData> bag = new List<ItemData>();
    private readonly List<Interactable> nearby = new List<Interactable>();
    private Rigidbody body;
    private Vector3 movement;

    public int Cabbages { get; private set; }
    public int Materials => bag.Count - Cabbages;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (cart == null || !cart.Playing)
            return;

        Vector3 input = new Vector3(Input.GetAxisRaw("Horizontal"), 0f, Input.GetAxisRaw("Vertical"));
        float heading = view != null ? view.eulerAngles.y : 0f;
        movement = Quaternion.Euler(0f, heading, 0f) * Vector3.ClampMagnitude(input, 1f);
        if (Input.GetKeyDown(KeyCode.E))
        {
            Interactable target = FindNearest();
            if (target != null)
                target.Interact(this);
        }
    }

    private void FixedUpdate()
    {
        Vector3 velocity = cart != null && cart.Playing ? movement * speed : Vector3.zero;
        velocity.y = body.linearVelocity.y;
        body.linearVelocity = velocity;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.isTrigger && other.TryGetComponent(out Interactable target) && !nearby.Contains(target))
            nearby.Add(target);
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.isTrigger && other.TryGetComponent(out Interactable target))
            nearby.Remove(target);
    }

    private Interactable FindNearest()
    {
        Interactable nearest = null;
        float nearestDistanceSquared = float.PositiveInfinity;
        foreach (Interactable target in nearby)
        {
            if (target == null || !target.isActiveAndEnabled)
                continue;
            float distanceSquared = (target.transform.position - transform.position).sqrMagnitude;
            if (distanceSquared < nearestDistanceSquared)
            {
                nearest = target;
                nearestDistanceSquared = distanceSquared;
            }
        }
        return nearest;
    }

    public bool TryCollect(ItemData item)
    {
        if (item == null || bag.Count >= capacity || cart == null || !cart.Playing)
            return false;
        bag.Add(item);
        if (item.kind == ItemKind.Cabbage)
            Cabbages++;
        if (hud != null)
            hud.Refresh();
        return true;
    }

    public void Unload(out int cabbage, out int repair)
    {
        cabbage = Cabbages;
        repair = 0;
        foreach (ItemData item in bag)
            if (item.kind == ItemKind.Repair)
                repair += item.repairAmount;
        bag.Clear();
        Cabbages = 0;
    }
}
