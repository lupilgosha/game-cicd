using System.Collections.Generic;
using UnityEngine;

public class ChestSpawner : MonoBehaviour
{
    [Min(1)] public int chestCount = 8;
    public Chest prefab;
    public ItemData cabbage;
    public ItemData repair;
    public Transform[] points;

    public bool Spawn(int goal)
    {
        if (prefab == null || cabbage == null || repair == null || points == null ||
            cabbage.kind != ItemKind.Cabbage || repair.kind != ItemKind.Repair)
            return false;

        var freePoints = new List<Transform>();
        foreach (Transform point in points)
            if (point != null && !freePoints.Contains(point))
                freePoints.Add(point);

        if (freePoints.Count < goal)
            return false;

        int count = Mathf.Clamp(chestCount, goal, freePoints.Count);
        for (int i = 0; i < count; i++)
        {
            int index = Random.Range(0, freePoints.Count);
            Transform point = freePoints[index];
            freePoints.RemoveAt(index);
            Chest chest = Instantiate(prefab, point.position, point.rotation, transform);
            // Сначала резервируем капусту для победы. Все точки выбираются случайно.
            ItemData item = i < goal ? cabbage : repair;
            chest.Fill(item);
        }
        return true;
    }
}
