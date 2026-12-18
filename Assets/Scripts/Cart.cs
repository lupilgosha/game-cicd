using UnityEngine;

public class Cart : Interactable
{
    [Min(1)] public int maxDurability = 100;
    [Min(1)] public int cabbageGoal = 4;
    [Min(0.1f)] public float damageInterval = 2f;
    [Min(1)] public int damagePerTick = 2;
    public ChestSpawner spawner;
    public GameHUD hud;

    public int Durability { get; private set; }
    public int Delivered { get; private set; }
    public bool Playing { get; private set; }
    public bool Finished { get; private set; }
    public float RoundTime { get; private set; }
    public static float BestTime => PlayerPrefs.GetFloat(BestTimeKey);

    private const string BestTimeKey = "CabbageCart.BestSeconds";
    private float elapsed;

    private void Start()
    {
        Durability = maxDurability;
        if (spawner == null || !spawner.Spawn(cabbageGoal))
        {
            Finished = true;
            Debug.LogError("Проверьте префаб, предметы и точки в Chest Spawner.", this);
        }
    }

    public void Begin()
    {
        if (!Finished)
            Playing = true;
    }

    private void Update()
    {
        if (!Playing)
            return;

        RoundTime += Time.deltaTime;
        elapsed += Time.deltaTime;
        float interval = Mathf.Max(0.1f, damageInterval);
        while (elapsed >= interval && Playing)
        {
            elapsed -= interval;
            Durability = Mathf.Max(0, Durability - damagePerTick);
            if (Durability == 0)
                Finish(false);
            if (hud != null)
                hud.Refresh();
        }
    }

    public override void Interact(Player player)
    {
        if (!Playing)
            return;
        player.Unload(out int cabbage, out int repair);
        Delivered += cabbage;
        Durability = Mathf.Min(maxDurability, Durability + repair);
        if (Delivered >= cabbageGoal)
            Finish(true);
        if (hud != null)
            hud.Refresh();
    }

    private void Finish(bool won)
    {
        Playing = false;
        Finished = true;
        if (won && (BestTime <= 0f || RoundTime < BestTime))
        {
            PlayerPrefs.SetFloat(BestTimeKey, RoundTime);
            PlayerPrefs.Save();
        }
        if (hud != null)
            hud.ShowResult(won);
    }
}
